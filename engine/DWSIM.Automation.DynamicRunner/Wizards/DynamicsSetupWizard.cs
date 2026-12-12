//    The Dynamics wizard, written once for both interfaces on the welcome wizard framework.
//    Copyright 2026 Daniel Wagner Oliveira de Medeiros
//
//    This file is part of DWSIM.
//
//    DWSIM is free software: you can redistribute it and/or modify
//    it under the terms of the GNU General Public License as published by
//    the Free Software Foundation, either version 3 of the License, or
//    (at your option) any later version.
//
//    DWSIM is distributed in the hope that it will be useful,
//    but WITHOUT ANY WARRANTY; without even the implied warranty of
//    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//    GNU General Public License for more details.
//
//    You should have received a copy of the GNU General Public License
//    along with DWSIM.  If not, see <http://www.gnu.org/licenses/>.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using DWSIM.Automation.DynamicRunner.Setup;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums;
using DWSIM.Localization;
using DWSIM.SharedClasses.SystemsOfUnits;

namespace DWSIM.Automation.DynamicRunner.Wizards
{
    /// <summary>
    /// The Dynamics wizard: it scans a steady-state simulation and lists the changes that the dynamic model needs.
    /// The separators, the valves and the streams have engineering tables of their own, one row per object, that
    /// calculate the design again when the user changes a value; the other findings come one step per category,
    /// each one a table with the value that the wizard proposes. Finish applies the ticked changes, solves the
    /// simulation again at steady state and can run a short test of the integration, and the window shows the
    /// result before it closes. The wizard doesn't change the simulation before Finish.
    /// </summary>
    public sealed partial class DynamicsSetupWizard
    {
        public const string ScanSummaryId = "scan-summary";
        public const string OverviewId = "overview";
        public const string ScanActionsId = "scan-actions";
        public const string ResidenceTimeId = "residence-time";
        public const string ValveOpeningId = "valve-opening";
        public const string IntegrationStepId = "integration-step";
        public const string DurationId = "duration";
        public const string SummaryId = "summary";
        public const string RunTestId = "run-test";
        public const string AppliedId = "applied";
        public const string ProblemsId = "problems";
        public const string TestResultId = "test-result";

        /// <summary>The columns of the tables of findings.</summary>
        public const int ApplyColumn = 0, SeverityColumn = 1, ObjectColumn = 2, ProblemColumn = 3, SettingColumn = 4, ValueColumn = 5, UnitColumn = 6;

        /// <summary>The test integrates at most this many steps.</summary>
        public const int TestSteps = 20;

        /// <summary>The categories that have a step of their own, in the order the wizard applies them.</summary>
        public static readonly DynamicsIssueCategory[] Categories =
        {
            DynamicsIssueCategory.Holdup, DynamicsIssueCategory.Hydraulics,
            DynamicsIssueCategory.Control, DynamicsIssueCategory.Integrator,
        };

        /// <summary>The id of the table of a category.</summary>
        public static string TableId(DynamicsIssueCategory category) => "issues-" + category.ToString().ToLowerInvariant();

        private sealed class RowState
        {
            public bool Ticked;
            public string Text;
            public string SuggestedText;
        }

        private readonly Dictionary<DynamicsIssueCategory, List<DynamicsIssue>> _rowsOf = new Dictionary<DynamicsIssueCategory, List<DynamicsIssue>>();
        private readonly Dictionary<string, RowState> _state = new Dictionary<string, RowState>(StringComparer.Ordinal);
        private readonly List<string> _applied = new List<string>();
        private readonly List<string> _failures = new List<string>();
        private string _scannedWith;
        private bool _done;
        private readonly HashSet<DynamicsIssueCategory> _shownAtFinish = new HashSet<DynamicsIssueCategory>();

        public IFlowsheet Flowsheet { get; }
        public WelcomeWizard Wizard { get; }
        public DynamicsSetupOptions Options { get; } = new DynamicsSetupOptions();

        /// <summary>What the last scan found.</summary>
        public IReadOnlyList<DynamicsIssue> Issues { get; private set; } = new List<DynamicsIssue>();

        /// <summary>The message of the scan when it failed, or null.</summary>
        public string ScanError { get; private set; }

        /// <summary>The changes that Finish applied, one line each.</summary>
        public IReadOnlyList<string> AppliedChanges => _applied;

        /// <summary>The changes that Finish couldn't apply, one line each.</summary>
        public IReadOnlyList<string> Failures => _failures;

        /// <summary>True when the test ran and the flowsheet integrated without error; null when the test didn't run.</summary>
        public bool? TestPassed { get; private set; }

        /// <summary>What the test reported, or null when it didn't run.</summary>
        public string TestMessage { get; private set; }

        /// <summary>Called after Finish has applied the changes, so that the interface reloads its views (the Dynamics Manager).</summary>
        public Action<DynamicsSetupWizard> Applied { get; set; }

        private DynamicsSetupWizard(IFlowsheet flowsheet)
        {
            Flowsheet = flowsheet;
            foreach (var c in Categories) _rowsOf[c] = new List<DynamicsIssue>();
            Wizard = Build();
            Rescan();
        }

        /// <summary>Creates the wizard over a flowsheet and scans it.</summary>
        public static DynamicsSetupWizard Create(IFlowsheet flowsheet)
        {
            if (flowsheet == null) throw new ArgumentNullException(nameof(flowsheet));
            return new DynamicsSetupWizard(flowsheet);
        }

        // ---------------------------------------------------------------------------------------------------------
        // the steps

        private WelcomeWizard Build()
        {
            var w = new WelcomeWizard { Title = L10n.T("Dynamics Wizard"), PreferredWidth = 1240, PreferredHeight = 720 };

            // 1. the check
            var s1 = w.AddStep(L10n.T("Check"), L10n.T("The wizard reads the simulation and lists the changes that the dynamic model needs. Solve the simulation at steady state first, because the suggested volumes and flow coefficients come from the converged operating point."));
            s1.Add(new WizardInfoField { Id = ScanSummaryId, Content = ScanSummary });
            s1.Add(new WizardInfoField
            {
                Id = OverviewId,
                IsWarning = true,
                IsVisible = () => Issues.Any(i => i.Category == DynamicsIssueCategory.Overview && i.Code != "UNSUPPORTED_OBJECT"),
                Content = () => string.Join(Environment.NewLine, Issues.Where(i => i.Category == DynamicsIssueCategory.Overview && i.Code != "UNSUPPORTED_OBJECT").Select(Line)),
            });
            var scan = s1.Add(new WizardActionField { Id = ScanActionsId });
            scan.AddAction(L10n.T("Scan Again"), "dynamics.rescan", _ =>
            {
                ReadOptions();
                Rescan();
                return Task.CompletedTask;
            });
            s1.Add(new WizardInfoField { Id = "options-note", Content = () => L10n.T("These values set the numbers that the next steps suggest. You can still change each value row by row.") });
            s1.Add(new WizardNumberField
            {
                Id = ResidenceTimeId, Label = L10n.T("Target residence time of a vessel"), Unit = UnitOfMeasure.time, DisplayUnit = "min.",
                Value = Options.TargetResidenceTimeSeconds, Minimum = 1e-6, RangeMessage = L10n.T("The residence time must be above zero."),
                RequiredMessage = L10n.T("Enter the residence time."),
            });
            s1.Add(new WizardNumberField
            {
                Id = ValveOpeningId, Label = L10n.T("Design opening of a valve (%)"),
                Value = Options.DesignValveOpeningPct, Minimum = 1, Maximum = 100, RangeMessage = L10n.T("The valve opening must be between 1 and 100 %."),
                RequiredMessage = L10n.T("Enter the valve opening."),
            });
            s1.Add(new WizardNumberField
            {
                Id = IntegrationStepId, Label = L10n.T("Integration step"), Unit = UnitOfMeasure.time, DisplayUnit = "s",
                Value = Options.IntegrationStep.TotalSeconds, Minimum = 1e-6, RangeMessage = L10n.T("The integration step must be above zero."),
                RequiredMessage = L10n.T("Enter the integration step."),
            });
            s1.Add(new WizardNumberField
            {
                Id = DurationId, Label = L10n.T("Duration of the run"), Unit = UnitOfMeasure.time, DisplayUnit = "min.",
                Value = Options.Duration.TotalSeconds, Minimum = 1e-6, RangeMessage = L10n.T("The duration must be above zero."),
                RequiredMessage = L10n.T("Enter the duration."),
            });
            s1.Validate = () =>
            {
                ReadOptions();
                if (OptionsKey() != _scannedWith) Rescan();
                return null;
            };

            // 2 to 4. the engineering tables
            AddSeparatorsStep(w);
            AddValvesStep(w);
            AddStreamsStep(w);

            // 5 to 8. one step per category of the other findings
            AddCategoryStep(w, DynamicsIssueCategory.Holdup, L10n.T("Holdup"),
                L10n.T("Reactors, heaters, coolers, exchangers, machines and column drums hold material too, and the wizard checks each volume against the flow that the unit carries. The suggested volume holds the current flow for the residence time of this kind of equipment."));
            AddCategoryStep(w, DynamicsIssueCategory.Hydraulics, L10n.T("Hydraulics"),
                L10n.T("In dynamic mode the pressures decide the flows. A heater or an exchanger needs a flow conductance that gives its steady-state pressure drop, and a pump or a compressor needs one that gives it a small internal loss."));
            AddCategoryStep(w, DynamicsIssueCategory.Control, L10n.T("Control"),
                L10n.T("Control loops keep the process where you want it. The Separators step builds the loops of the vessels, and this table lists the problems of the loops that the simulation already has."));
            AddCategoryStep(w, DynamicsIssueCategory.Integrator, L10n.T("Integrator"),
                L10n.T("The integrator sets the step, the duration and the variables that the run records. If a run doesn't record any variable, it finishes normally but it doesn't leave any results."));

            // 9. the summary
            var s7 = w.AddStep(L10n.T("Summary"), L10n.T("When you click Finish, the wizard applies the ticked changes in the order of the steps, solves the simulation again at steady state, and runs the test if you ask for it."));
            s7.Entering = SaveState;
            s7.Add(new WizardInfoField { Id = SummaryId, Content = Summary });
            s7.Add(new WizardCheckField { Id = RunTestId, Label = L10n.T("Run a short test after applying the changes ({0} steps at most)", TestSteps), Value = true });

            w.FinishingAsync = FinishAsync;

            // the result, after Finish
            var result = w.AddResultStep(L10n.T("Result"), L10n.T("The wizard applied the changes to the simulation."));
            result.IsVisible = () => _done;
            result.Add(new WizardInfoField { Id = AppliedId, Content = AppliedText });
            result.Add(new WizardInfoField
            {
                Id = ProblemsId,
                IsWarning = true,
                IsVisible = () => _failures.Count > 0 || Blockers().Count > 0,
                Content = ProblemsText,
            });
            result.Add(new WizardInfoField
            {
                Id = SolveResultId,
                IsWarning = true,
                IsVisible = () => Resolved && SolveError != null,
                Content = SolveText,
            });
            result.Add(new WizardInfoField
            {
                Id = SolveResultId + "-ok",
                IsVisible = () => Resolved && SolveError == null,
                Content = SolveText,
            });
            result.Add(new WizardInfoField
            {
                Id = TestResultId,
                IsVisible = () => TestMessage != null,
                Content = () => TestMessage ?? "",
            });
            return w;
        }

        private void AddCategoryStep(WelcomeWizard w, DynamicsIssueCategory category, string title, string description)
        {
            var st = w.AddStep(title, description);
            st.IsVisible = () => _done ? _shownAtFinish.Contains(category) : _rowsOf[category].Count > 0;
            var t = st.Add(new WizardTableField { Id = TableId(category), CanAddRows = false });
            t.AddColumn("apply", L10n.T("Apply"), WizardColumnKind.Check).Weight = 0.5;
            t.AddColumn("severity", "", WizardColumnKind.Severity).Weight = 0.3;
            var obj = t.AddColumn("object", L10n.T("Object"));
            obj.ReadOnly = true;
            obj.Weight = 1.0;
            var problem = t.AddColumn("problem", L10n.T("What is wrong"));
            problem.ReadOnly = true;
            problem.Wrap = true;
            problem.Weight = 3.6;
            var setting = t.AddColumn("setting", L10n.T("Setting"));
            setting.ReadOnly = true;
            setting.Weight = 1.0;
            t.AddColumn("value", L10n.T("Value")).Weight = 0.9;
            var unit = t.AddColumn("unit", L10n.T("Unit"));
            unit.ReadOnly = true;
            unit.Weight = 0.5;
            t.CellReadOnly = (r, c) =>
            {
                var rows = _rowsOf[category];
                if (r < 0 || r >= rows.Count) return true;
                var issue = rows[r];
                if (c == ApplyColumn) return !issue.CanAutoFix;
                if (c == ValueColumn) return !issue.CanAutoFix || !IsNumber(issue.SuggestedValue);
                return false;
            };
            var actions = st.Add(new WizardActionField { Id = TableId(category) + "-actions" });
            actions.AddAction(L10n.T("Tick All"), "", _ =>
            {
                t.CheckAll(ApplyColumn, true);
                return Task.CompletedTask;
            });
            actions.AddAction(L10n.T("Untick All"), "", _ =>
            {
                t.CheckAll(ApplyColumn, false);
                return Task.CompletedTask;
            });
        }

        // ---------------------------------------------------------------------------------------------------------
        // the scan

        private void ReadOptions()
        {
            double v;
            v = Wizard.Number(ResidenceTimeId);
            if (v > 0) Options.TargetResidenceTimeSeconds = v;
            v = Wizard.Number(ValveOpeningId);
            if (v > 0 && v <= 100) Options.DesignValveOpeningPct = v;
            v = Wizard.Number(IntegrationStepId);
            if (v > 0) Options.IntegrationStep = TimeSpan.FromSeconds(v);
            v = Wizard.Number(DurationId);
            if (v > 0) Options.Duration = TimeSpan.FromSeconds(v);
        }

        private string OptionsKey() => string.Join("|", Options.TargetResidenceTimeSeconds.ToString("R", CultureInfo.InvariantCulture),
            Options.DesignValveOpeningPct.ToString("R", CultureInfo.InvariantCulture), Options.IntegrationStep.Ticks, Options.Duration.Ticks);

        /// <summary>Scans the simulation again and fills the tables, keeping the ticks and the values that the user changed.</summary>
        public void Rescan()
        {
            SaveState();
            ScanError = null;
            try
            {
                Issues = DynamicsSetupPlan.Propose(Flowsheet, Options);
            }
            catch (Exception ex)
            {
                Issues = new List<DynamicsIssue>();
                ScanError = L10n.T("The wizard couldn't scan the simulation: {0}", ex.Message);
            }
            _scannedWith = OptionsKey();
            foreach (var category in Categories)
            {
                var t = Wizard.Table(TableId(category));
                var rows = _rowsOf[category];
                rows.Clear();
                t.Rows.Clear();
                foreach (var issue in Issues.Where(i => i.Category == category && !CoveredCodes.Contains(i.Code)))
                {
                    var suggested = FormatValue(issue, issue.SuggestedValue);
                    var ticked = issue.CanAutoFix;
                    var text = suggested;
                    if (_state.TryGetValue(Key(issue), out var st))
                    {
                        ticked = st.Ticked && issue.CanAutoFix;
                        // a value the user typed stays; one the user left follows the new suggestion
                        if (st.Text != st.SuggestedText) text = st.Text;
                    }
                    rows.Add(issue);
                    t.Rows.Add(new object[] { ticked, SeverityKey(issue.Severity), Tag(issue), Problem(issue), issue.ValueLabel ?? "", text, UnitOf(issue) });
                }
                t.RowsChanged();
            }
            RescanDesigns();
        }

        /// <summary>Keeps the ticks and the values of the tables, so that a new scan or Finish can read them.</summary>
        private void SaveState()
        {
            if (Wizard == null) return;
            foreach (var category in Categories)
            {
                var t = Wizard.Table(TableId(category));
                var rows = _rowsOf[category];
                for (int r = 0; r < rows.Count && r < t.Rows.Count; r++)
                {
                    var issue = rows[r];
                    _state[Key(issue)] = new RowState
                    {
                        Ticked = t.IsChecked(r, ApplyColumn),
                        Text = Convert.ToString(t.Rows[r][ValueColumn], CultureInfo.CurrentCulture) ?? "",
                        SuggestedText = FormatValue(issue, issue.SuggestedValue),
                    };
                }
            }
        }

        private static string Key(DynamicsIssue issue) => issue.Code + "|" + issue.ObjectId;

        private List<DynamicsIssue> Blockers() => Issues.Where(i => i.Severity == DynamicsIssueSeverity.Blocker).ToList();

        // ---------------------------------------------------------------------------------------------------------
        // the texts

        private string ScanSummary()
        {
            if (ScanError != null) return ScanError;
            var designs = DesignChanges();
            var findings = Issues.Where(i => !CoveredCodes.Contains(i.Code)).ToList();
            if (findings.Count == 0 && designs == 0) return L10n.T("There isn't anything to change: this simulation is ready to run dynamically.");
            int blockers = findings.Count(i => i.Severity == DynamicsIssueSeverity.Blocker);
            int warnings = findings.Count(i => i.Severity == DynamicsIssueSeverity.Warning);
            var lines = new List<string>
            {
                L10n.N("The separators, valves and streams steps propose {0} change.", "The separators, valves and streams steps propose {0} changes.", designs, designs),
                L10n.N("The other steps list {0} blocker, and the run can't start until it is settled.", "The other steps list {0} blockers, and the run can't start until they are settled.", blockers, blockers),
                L10n.N("They list {0} warning: the run starts, but the result may mislead.", "They list {0} warnings: the run starts, but the result may mislead.", warnings, warnings),
            };
            var unsupported = Issues.Where(i => i.Code == "UNSUPPORTED_OBJECT").Select(i => i.ObjectTag).ToList();
            lines.Add(unsupported.Count == 0
                ? L10n.T("Every object of the simulation has a dynamic model.")
                : L10n.T("These objects don't have a dynamic model, so DWSIM solves them at steady state on every step: {0}.", string.Join(", ", unsupported)));
            if (Categories.Any(c => _rowsOf[c].Count > 0) || designs > 0) lines.Add(L10n.T("The next steps list the findings in the order they matter."));
            return string.Join(Environment.NewLine, lines);
        }

        /// <summary>The rows of the design tables that the wizard proposes to change.</summary>
        private int DesignChanges() =>
            _separators.Count(d => d.ChangeGeometry) + _valves.Count(d => d.NeedsChange) + _streams.Count(d => d.NeedsChange);

        private string Summary()
        {
            var lines = new List<string>();
            var chosen = ChosenDesigns().Select(l => "\u2022 " + l).ToList();
            foreach (var category in Categories)
            {
                var t = Wizard.Table(TableId(category));
                var rows = _rowsOf[category];
                for (int r = 0; r < rows.Count && r < t.Rows.Count; r++)
                {
                    if (!rows[r].CanAutoFix || !t.IsChecked(r, ApplyColumn)) continue;
                    chosen.Add("\u2022 " + Describe(rows[r], Convert.ToString(t.Rows[r][ValueColumn], CultureInfo.CurrentCulture)));
                }
            }
            if (chosen.Count == 0)
            {
                lines.Add(L10n.T("You didn't tick any change, so Finish doesn't change the simulation."));
            }
            else
            {
                lines.Add(L10n.N("Finish applies {0} change:", "Finish applies {0} changes:", chosen.Count, chosen.Count));
                lines.AddRange(chosen.Take(40));
                if (chosen.Count > 40) lines.Add(L10n.N("and {0} more.", "and {0} more.", chosen.Count - 40, chosen.Count - 40));
            }
            int left = Issues.Count(i => i.Severity == DynamicsIssueSeverity.Blocker && !CoveredCodes.Contains(i.Code) && !WillApply(i));
            if (left > 0)
            {
                lines.Add("");
                lines.Add(L10n.N("{0} blocker stays after Finish, and the run fails until it is settled.", "{0} blockers stay after Finish, and the run fails until they are settled.", left, left));
            }
            return string.Join(Environment.NewLine, lines);
        }

        private bool WillApply(DynamicsIssue issue)
        {
            if (!issue.CanAutoFix || !_rowsOf.TryGetValue(issue.Category, out var rows)) return false;
            int r = rows.IndexOf(issue);
            return r >= 0 && Wizard.Table(TableId(issue.Category)).IsChecked(r, ApplyColumn);
        }

        private string AppliedText()
        {
            if (_applied.Count == 0) return L10n.T("The wizard didn't change the simulation.");
            var lines = new List<string> { L10n.N("The wizard applied {0} change:", "The wizard applied {0} changes:", _applied.Count, _applied.Count) };
            lines.AddRange(_applied.Take(40).Select(a => "\u2022 " + a));
            if (_applied.Count > 40) lines.Add(L10n.N("and {0} more.", "and {0} more.", _applied.Count - 40, _applied.Count - 40));
            return string.Join(Environment.NewLine, lines);
        }

        private string ProblemsText()
        {
            var lines = new List<string>();
            if (Resolved && SolveError != null) lines.Add(SolveText());
            if (_failures.Count > 0)
            {
                lines.Add(L10n.N("The wizard couldn't apply {0} change:", "The wizard couldn't apply {0} changes:", _failures.Count, _failures.Count));
                lines.AddRange(_failures.Take(10).Select(f => "\u2022 " + f));
            }
            var blockers = Blockers();
            if (blockers.Count > 0)
            {
                if (lines.Count > 0) lines.Add("");
                lines.Add(L10n.N("{0} blocker is left, and the run fails until it is settled:", "{0} blockers are left, and the run fails until they are settled:", blockers.Count, blockers.Count));
                lines.AddRange(blockers.Take(10).Select(Line));
            }
            return string.Join(Environment.NewLine, lines);
        }

        private string Line(DynamicsIssue issue)
        {
            var text = string.IsNullOrEmpty(issue.ObjectTag) ? issue.Message : L10n.T("{0}: {1}", issue.ObjectTag, issue.Message);
            if (!string.IsNullOrEmpty(issue.Fix)) text += " " + issue.Fix;
            return "\u2022 " + text;
        }

        private static string Tag(DynamicsIssue issue) => string.IsNullOrEmpty(issue.ObjectTag) ? L10n.T("(simulation)") : issue.ObjectTag;

        private static string Problem(DynamicsIssue issue) =>
            string.IsNullOrEmpty(issue.Fix) ? issue.Message ?? "" : (issue.Message ?? "") + Environment.NewLine + issue.Fix;

        private static string SeverityKey(DynamicsIssueSeverity severity) =>
            severity == DynamicsIssueSeverity.Blocker ? "error" : severity == DynamicsIssueSeverity.Warning ? "warning" : "info";

        /// <summary>One line for a change: the object, the setting and its value, or the finding when the change doesn't have a value.</summary>
        private string Describe(DynamicsIssue issue, string text)
        {
            if (string.IsNullOrEmpty(issue.ValueLabel) || string.IsNullOrEmpty(text))
                return L10n.T("{0}: {1}", Tag(issue), issue.Message);
            var unit = UnitOf(issue);
            return string.IsNullOrEmpty(unit)
                ? L10n.T("{0}: {1} = {2}", Tag(issue), issue.ValueLabel, text)
                : L10n.T("{0}: {1} = {2} {3}", Tag(issue), issue.ValueLabel, text, unit);
        }

        // ---------------------------------------------------------------------------------------------------------
        // the values, in the units of the simulation

        private static bool IsNumber(object v) => v is double || v is float || v is int || v is long;

        private string UnitOf(DynamicsIssue issue)
        {
            if (issue.UnitType == UnitOfMeasure.none || !IsNumber(issue.SuggestedValue)) return "";
            try { return Flowsheet.FlowsheetOptions.SelectedUnitSystem.GetCurrentUnits(issue.UnitType) ?? ""; }
            catch { return ""; }
        }

        private string FormatValue(DynamicsIssue issue, object value)
        {
            if (value == null) return "";
            if (value is bool b) return b ? L10n.T("Yes") : L10n.T("No");
            if (IsNumber(value))
            {
                var v = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                var unit = UnitOf(issue);
                if (!string.IsNullOrEmpty(unit))
                {
                    try { v = Converter.ConvertFromSI(unit, v); } catch { }
                }
                return value is int || value is long ? v.ToString("G", CultureInfo.CurrentCulture) : v.ToString("G6", CultureInfo.CurrentCulture);
            }
            return value.ToString();
        }

        /// <summary>The value that the user typed, in SI, or null when the text can't be read (then the suggestion applies).</summary>
        private object ResolveValue(DynamicsIssue issue, string text)
        {
            if (!IsNumber(issue.SuggestedValue)) return null;
            if (!double.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out var v)) return null;
            var unit = UnitOf(issue);
            if (!string.IsNullOrEmpty(unit))
            {
                try { v = Converter.ConvertToSI(unit, v); } catch { }
            }
            return v;
        }

        // ---------------------------------------------------------------------------------------------------------
        // Finish

        /// <summary>
        /// Applies the ticked changes: the separators, the valves, the streams and the loops of the design tables
        /// first, then the other findings one category after the other. Before each category the wizard scans the
        /// simulation again, so that a suggestion that depends on an earlier change comes from the new state; a value
        /// that the user typed wins over it. Then the wizard solves the simulation at steady state, so that the run
        /// starts from the operating point of the new valves, and runs the test when the user asked for it.
        /// </summary>
        private async Task<string> FinishAsync(IProgress<WizardProgress> progress)
        {
            SaveState();
            _applied.Clear();
            _failures.Clear();
            TestPassed = null;
            TestMessage = null;
            SolveError = null;
            Resolved = false;
            progress?.Report(new WizardProgress(double.NaN, L10n.T("Applying the changes...")));
            await Task.Yield();

            KeepDesignStepsAtFinish();
            ApplyDesigns();
            if (_applied.Count > 0) StartFromCurrentState();

            foreach (var category in Categories)
            {
                IReadOnlyList<DynamicsIssue> fresh;
                try { fresh = DynamicsSetupPlan.Propose(Flowsheet, Options); }
                catch (Exception ex)
                {
                    _failures.Add(L10n.T("The wizard couldn't scan the simulation: {0}", ex.Message));
                    break;
                }
                foreach (var issue in fresh.Where(i => i.Category == category && i.CanAutoFix && !CoveredCodes.Contains(i.Code)))
                {
                    if (!_state.TryGetValue(Key(issue), out var st) || !st.Ticked) continue;
                    var typed = st.Text != st.SuggestedText ? ResolveValue(issue, st.Text) : null;
                    try
                    {
                        if (DynamicsSetupPlan.Apply(issue, typed))
                            _applied.Add(Describe(issue, typed != null ? st.Text : FormatValue(issue, issue.SuggestedValue)));
                    }
                    catch (Exception ex)
                    {
                        _failures.Add(L10n.T("{0}: {1}", Tag(issue), ex.Message));
                    }
                }
            }

            // the step list of the result keeps the steps that the user went through, although the new scan empties some
            _shownAtFinish.Clear();
            foreach (var category in Categories) if (_rowsOf[category].Count > 0) _shownAtFinish.Add(category);
            await ResolveAsync(progress);
            ForgetDesigns();
            Rescan();
            _done = true;
            try { Flowsheet.UpdateInterface(); } catch { }
            try { Applied?.Invoke(this); } catch { }
            foreach (var f in _failures.Take(5)) Flowsheet.ShowMessage(L10n.T("The Dynamics Wizard couldn't apply {0}", f), IFlowsheet.MessageType.GeneralError);
            if (_applied.Count > 0)
                Flowsheet.ShowMessage(L10n.N("The Dynamics Wizard applied {0} change.", "The Dynamics Wizard applied {0} changes.", _applied.Count, _applied.Count), IFlowsheet.MessageType.Information);
            if (SolveError != null) Flowsheet.ShowMessage(SolveText(), IFlowsheet.MessageType.GeneralError);

            if (Wizard.Checked(RunTestId)) await RunTestAsync(progress);
            return null;
        }

        /// <summary>
        /// Integrates a few steps, bounded in steps and in time, so that a simulation that can't move says so in
        /// seconds. Afterwards the simulation goes back to the state it had before the test, and dynamic mode goes back
        /// to what it was.
        /// </summary>
        public async Task RunTestAsync(IProgress<WizardProgress> progress)
        {
            var blockers = Blockers();
            if (blockers.Count > 0)
            {
                TestPassed = false;
                TestMessage = L10n.N("The wizard didn't run the test, because {0} blocker is left.", "The wizard didn't run the test, because {0} blockers are left.", blockers.Count, blockers.Count);
                return;
            }
            progress?.Report(new WizardProgress(0, L10n.T("Running the test...")));
            var wasDynamic = Flowsheet.DynamicMode;
            // the run that the user starts afterwards begins at the steady state, not where the test stopped
            List<System.Xml.Linq.XElement> before = null;
            try { before = Flowsheet.GetProcessData(); } catch { }
            Flowsheet.DynamicMode = true;
            var options = new IntegratorRunOptions
            {
                RealTime = false,
                EnableHistorian = Flowsheet.DynamicsManager.EnableHistorian,
                MaxSteps = TestSteps,
                MaxWallTime = TimeSpan.FromSeconds(60),
                OnProgress = p => progress?.Report(new WizardProgress(Math.Min(1.0, p.Step / (double)TestSteps),
                    L10n.T("Running the test: t = {0} s", p.CurrentSeconds.ToString("G4", CultureInfo.CurrentCulture)))),
            };
            try
            {
                var result = await new IntegratorRunner(Flowsheet).RunAsync(options);
                if (result.Exceptions.Any())
                {
                    var first = result.Exceptions.First();
                    while (first.InnerException != null) first = first.InnerException;
                    TestPassed = false;
                    TestMessage = L10n.N("The test stopped after {0} step: {1}", "The test stopped after {0} steps: {1}", result.Steps, result.Steps, first.Message);
                }
                else
                {
                    TestPassed = true;
                    TestMessage = L10n.N("The test ran {0} step to t = {1} s without an error, so the simulation integrates.", "The test ran {0} steps to t = {1} s without an error, so the simulation integrates.",
                        result.Steps, result.Steps, result.FinalTimeSeconds.ToString("G4", CultureInfo.CurrentCulture));
                }
            }
            catch (IntegratorBusyException)
            {
                TestPassed = false;
                TestMessage = L10n.T("Another integration is already running. Stop it with the integrator controls, and run the test again.");
            }
            catch (Exception ex)
            {
                TestPassed = false;
                TestMessage = L10n.T("The test couldn't start: {0}", ex.Message);
            }
            finally
            {
                Flowsheet.DynamicMode = wasDynamic;
                if (before != null)
                {
                    try { Flowsheet.LoadProcessData(before); } catch { }
                }
                try { Flowsheet.UpdateInterface(); } catch { }
            }
        }
    }
}
