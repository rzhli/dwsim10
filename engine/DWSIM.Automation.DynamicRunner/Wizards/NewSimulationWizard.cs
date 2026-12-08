//    The New Simulation wizard, written once for both interfaces.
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
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using DWSIM.Extensions.ReactionFinder.Logic;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums;
using DWSIM.Localization;
using DWSIM.SharedClasses.ProcessCatalog;
using PP = DWSIM.Thermodynamics.PropertyPackages.PropertyPackage;

namespace DWSIM.Automation.DynamicRunner.Wizards
{
    /// <summary>What the user chose when the New Simulation wizard closed.</summary>
    public enum NewSimulationOutcome
    {
        /// <summary>The user closed the wizard without Finish, and the flowsheet is back as it was.</summary>
        Cancelled,
        /// <summary>The flowsheet has the compounds, the packages and the options of the wizard.</summary>
        Finished,
        /// <summary>The caller opens the Examples and Cases page of the welcome screen.</summary>
        ShowExamples,
        /// <summary>The caller opens the AI Assistant with <see cref="NewSimulationWizard.AssistantPrompt"/>.</summary>
        AskAssistant,
    }

    /// <summary>
    /// The New Simulation wizard: the starting point, the process of the catalog, the compounds, the reactions, the
    /// property packages, and the units and options. The wizard works on the flowsheet as the user goes, because
    /// the editors of the packages and the importers of compounds need the compounds in it, and it keeps a snapshot
    /// of the flowsheet from the moment it opened: when the user cancels, the flowsheet goes back to the snapshot.
    /// The actions that need a window (the importers, the editors) run through the <see cref="IWizardActionHost"/>
    /// of each interface, by the ids of <see cref="Actions"/>.
    /// </summary>
    public sealed class NewSimulationWizard
    {
        public const string StartId = "start";
        public const string AssistantPromptId = "assistant-prompt";
        public const string ProcessId = "process";
        public const string ProcessStartId = "process-start";
        public const string CompoundsId = "compounds";
        public const string CompoundActionsId = "compound-actions";
        public const string ImportId = "compound-import";
        public const string CompoundSummaryId = "compound-summary";
        public const string ReactionsId = "reactions";
        public const string RecommendedId = "pp-recommended";
        public const string OtherPackageId = "pp-other";
        public const string PackagesId = "packages";
        public const string FlashId = "flash";
        public const string UnitsId = "units";
        public const string UnitActionsId = "unit-actions";
        public const string DoubleClickId = "double-click";
        public const string SmartSolvingId = "smart-solving";
        public const string FailSafeId = "fail-safe";
        public const string UndoId = "undo";
        public const string NameId = "name";
        public const string NumberFormatId = "number-format";
        public const string FractionFormatId = "fraction-format";
        public const string SummaryId = "summary";

        public const string Blank = "blank";
        public const string Catalog = "catalog";
        public const string Example = "example";
        public const string Assistant = "assistant";

        public const string StartEmpty = "empty";
        public const string StartSkeleton = "skeleton";

        /// <summary>The ids of the actions that each interface runs with its own windows.</summary>
        public static class Actions
        {
            /// <summary>Shows the properties of <see cref="FocusedCompound"/>.</summary>
            public const string CompoundProperties = "compound.properties";
            public const string ImportThermo = "compounds.thermo";
            public const string ImportOnline = "compounds.online";
            public const string ImportJson = "compounds.json";
            public const string ImportThermoData = "compounds.thermodata";
            public const string Petroleum = "compounds.c7";
            public const string DistillationCurves = "compounds.curves";
            public const string Unifac = "compounds.unifac";
            /// <summary>Opens the editor of the package of the row in the argument (the index of the row).</summary>
            public const string ConfigurePackage = "pp.configure";
            public const string PackageDetails = "pp.details";
            /// <summary>Edits <see cref="SelectedUnits"/>.</summary>
            public const string EditUnits = "units.edit";
            /// <summary>Creates a system of units, adds it to the systems of the flowsheet and calls <see cref="UnitsChanged"/> with it.</summary>
            public const string NewUnits = "units.new";
        }

        public static readonly string[] NumberFormats =
            { "F", "G", "G2", "G3", "G4", "G5", "G6", "G7", "G8", "G9", "G10", "N", "N2", "N3", "N4", "N5", "N6", "R", "E", "E1", "E2", "E3", "E4", "E5", "E6" };

        private static readonly ConditionalWeakTable<WelcomeWizard, NewSimulationWizard> Sessions = new ConditionalWeakTable<WelcomeWizard, NewSimulationWizard>();

        // the snapshots of the parts of the flowsheet that the wizard changes, in the order they go back
        private static readonly SnapshotType[] SnapshotParts =
            { SnapshotType.SimulationSettings, SnapshotType.Compounds, SnapshotType.PropertyPackages, SnapshotType.ReactionSubsystem };
        private readonly List<KeyValuePair<SnapshotType, XDocument>> _snapshots = new List<KeyValuePair<SnapshotType, XDocument>>();
        private readonly XDocument _objects;
        private readonly HashSet<string> _objectsAtOpen;
        private readonly bool _undoWasEnabled;
        private bool _dirty;
        private bool _syncing;

        private ProcessDefinition _appliedProcess;
        private readonly List<string> _processCompounds = new List<string>();
        private readonly List<string> _processPackages = new List<string>();
        private readonly List<string> _processReactions = new List<string>();
        private IUnitsOfMeasure _unitsBeforeProcess;

        private string _suggestionKey;
        private List<SuggestedReaction> _suggestions = new List<SuggestedReaction>();
        private readonly HashSet<string> _checkedSuggestions = new HashSet<string>();
        private readonly List<SuggestedReaction> _shownSuggestions = new List<SuggestedReaction>();

        private List<PackageRecommendation> _recommendations = new List<PackageRecommendation>();
        private readonly List<string> _packageRows = new List<string>();

        public IFlowsheet Flowsheet { get; }

        public WelcomeWizard Wizard { get; }

        public IReadOnlyList<ProcessDefinition> Processes { get; }

        public NewSimulationOutcome Outcome { get; private set; } = NewSimulationOutcome.Cancelled;

        /// <summary>The request to the AI Assistant when <see cref="Outcome"/> is <see cref="NewSimulationOutcome.AskAssistant"/>.</summary>
        public string AssistantPrompt { get; private set; } = "";

        /// <summary>The process of the catalog that the wizard applied, or Nothing.</summary>
        public ProcessDefinition AppliedProcess => _appliedProcess;

        /// <summary>True when Finish built the starting flowsheet of the process: the caller fits the drawing in the window.</summary>
        public bool BuiltSkeleton { get; private set; }

        /// <summary>What couldn't be applied from the process or from the starting flowsheet.</summary>
        public List<string> Report { get; } = new List<string>();

        /// <summary>Adds an external unit operation of a starting flowsheet to the drawing of the interface. Without it, those objects are skipped.</summary>
        public ProcessApplier.AddExternalHandler AddExternal { get; set; }

        /// <summary>Called at the end of Finish, so that an interface saves its own settings (for example the double click of the classic one).</summary>
        public Action<NewSimulationWizard> Applied { get; set; }

        /// <summary>True when the user wants to edit an object with a double click, as the last step chose it.</summary>
        public bool DoubleClickToEdit => Wizard.Checked(DoubleClickId);

        private NewSimulationWizard(IFlowsheet flowsheet, IReadOnlyList<ProcessDefinition> processes)
        {
            Flowsheet = flowsheet;
            Processes = processes;
            _undoWasEnabled = flowsheet.FlowsheetOptions.EnabledUndoRedo;
            foreach (var part in SnapshotParts)
            {
                try { _snapshots.Add(new KeyValuePair<SnapshotType, XDocument>(part, flowsheet.GetSnapshot(part))); }
                catch { }
            }
            _objectsAtOpen = new HashSet<string>(flowsheet.SimulationObjects.Keys);
            try { _objects = flowsheet.GetSnapshot(SnapshotType.ObjectAddedOrRemoved); }
            catch { _objects = null; }
            Wizard = new WelcomeWizard { Title = L10n.T("New Simulation"), PreferredWidth = 1000, PreferredHeight = 700 };
            Sessions.Add(Wizard, this);
        }

        /// <summary>The session of a wizard that <see cref="Create"/> built, or Nothing. The action hosts use it.</summary>
        public static NewSimulationWizard Of(WelcomeWizard wizard)
        {
            if (wizard == null) return null;
            return Sessions.TryGetValue(wizard, out var s) ? s : null;
        }

        /// <summary>The folder where the user keeps processes of their own, one catalog file per industry.</summary>
        public static string UserProcessCatalogFolder() =>
            System.IO.Path.Combine(DWSIM.GlobalSettings.Settings.GetConfigFileDir(), "Process Catalog");

        /// <summary>
        /// Builds the wizard for a new flowsheet. <paramref name="canShowExamples"/> shows the tile that opens the
        /// Examples and Cases page; <paramref name="processes"/> replaces the catalog (the tests pass their own).
        /// </summary>
        public static NewSimulationWizard Create(IFlowsheet flowsheet, IWizardActionHost host = null, bool canShowExamples = true,
                                                 IReadOnlyList<ProcessDefinition> processes = null)
        {
            if (processes == null)
            {
                var errors = new List<string>();
                try { processes = ProcessCatalogLoader.LoadAll(UserProcessCatalogFolder(), errors); }
                catch { processes = new List<ProcessDefinition>(); }
            }
            var s = new NewSimulationWizard(flowsheet, processes);
            s.Wizard.ActionHost = host;
            s.Build(canShowExamples);
            return s;
        }

        private static bool AssistantAvailable => DWSIM.GlobalSettings.Settings.AskAssistant != null;

        private string Start => Wizard.Choice(StartId);

        private bool SetsUp => Start == Blank || Start == Catalog;

        private void Build(bool canShowExamples)
        {
            var w = Wizard;

            // 1. the starting point
            var s1 = w.AddStep(L10n.T("Starting Point"), L10n.T("Start from a blank simulation or from a process of the catalog. You can change everything on the next steps."));
            var start = s1.Add(new WizardChoiceField { Id = StartId, Value = Blank });
            start.AddOption(Blank, L10n.T("Blank Simulation"), L10n.T("Choose the compounds, the property package, the reactions and the units yourself."), "new-simulation");
            start.AddOption(Catalog, L10n.T("A Process of the Catalog"), L10n.T("Pick an industrial process, and DWSIM fills in its compounds, property package, reactions and units."), "active-sim");
            if (canShowExamples)
                start.AddOption(Example, L10n.T("Open a Ready-Made Example"), L10n.T("The Examples and Cases page of the welcome screen lists the samples and the cases of the Case Library."), "examples");
            if (AssistantAvailable)
                start.AddOption(Assistant, L10n.T("Describe the Process to the AI Assistant"), L10n.T("The assistant builds the simulation from your description."), "learn");
            s1.Add(new WizardTextField
            {
                Id = AssistantPromptId,
                Label = L10n.T("Process"),
                Multiline = true,
                Placeholder = L10n.T("Describe the process: the feed, the equipment and the products."),
                RequiredMessage = L10n.T("Describe the process for the assistant."),
                IsVisible = () => Start == Assistant,
            });
            s1.Validate = () =>
            {
                // a process applied before stays only while the user starts from the catalog
                if (Start != Catalog) UndoProcess();
                return null;
            };

            // 2. the process of the catalog
            var s2 = w.AddStep(L10n.T("Process"), L10n.T("Pick the industry and the process. On the next steps you can change the compounds, the package and the units that it brings."));
            s2.IsVisible = () => Start == Catalog;
            var process = s2.Add(new WizardPickField
            {
                Id = ProcessId,
                MultiSelect = false,
                TitleHeader = L10n.T("Process"),
                FilterTitle = L10n.T("All industries"),
                SearchPlaceholder = L10n.T("Search the processes"),
                ShowDescription = true,
                VisibleRows = 11,
                RequiredMessage = L10n.T("Pick a process of the catalog, or go back and start from a blank simulation."),
            });
            process.Score = (item, text) =>
            {
                var p = item.Tag as ProcessDefinition;
                if (p == null) return WizardPickField.DefaultScore(item, text);
                return DWSIM.SharedClasses.Utility.PaletteSearchMatches(text, p.Name, p.Description, p.Industry, string.Join(" ", p.Compounds)) ? 1 : 0;
            };
            int userLevel = DWSIM.SharedClasses.Utility.GetUserAccessLevel();
            foreach (var p in Processes)
            {
                var item = new WizardPickItem { Id = p.Id, Title = p.Name, Group = p.Industry, Tag = p };
                DescribeProcess(item, p);
                item.Facets.Add(p.Industry);
                int level = ProcessApplier.GetRequiredLevel(Flowsheet, p);
                if (level > 0) item.Badge = L10n.T("L{0}", level);
                process.Items.Add(item);
            }
            var processStart = s2.Add(new WizardChoiceField { Id = ProcessStartId, Label = L10n.T("When you click Finish"), Style = WizardChoiceStyle.Inline, Value = StartEmpty });
            processStart.AddOption(StartEmpty, L10n.T("Leave the flowsheet empty"));
            processStart.AddOption(StartSkeleton, L10n.T("Build the starting flowsheet"));
            if (AssistantAvailable) processStart.AddOption(Assistant, L10n.T("Ask the AI Assistant for it"));
            process.Changed = () =>
            {
                var p = SelectedProcess;
                var skeleton = processStart.Options.First(o => o.Value == StartSkeleton);
                skeleton.Enabled = HasSkeleton(p);
                skeleton.DisabledReason = L10n.T("This process doesn't have a starting flowsheet.");
                processStart.Value = HasSkeleton(p) ? StartSkeleton : StartEmpty;
            };
            s2.Validate = () =>
            {
                ApplyProcess(SelectedProcess);
                return null;
            };

            // 3. the compounds
            var s3 = w.AddStep(L10n.T("Compounds"), L10n.T("Tick the compounds of the simulation. Search by name, formula or CAS number, and press Enter to tick the first result."));
            s3.IsVisible = () => SetsUp;
            var compounds = s3.Add(new WizardPickField
            {
                Id = CompoundsId,
                MultiSelect = true,
                TitleHeader = L10n.T("Name"),
                SearchPlaceholder = L10n.T("Search the compounds"),
                VisibleRows = 10,
                RequiredMessage = L10n.T("Add at least one compound."),
            });
            compounds.Columns.AddRange(new[] { L10n.T("CAS Number"), L10n.T("Formula"), L10n.T("Type"), L10n.T("Database") });
            compounds.Weights.AddRange(new[] { 2.0, 1.3, 1.4, 1.0, 1.0 });
            compounds.Changed = SyncCompounds;
            var compoundActions = s3.Add(new WizardActionField { Id = CompoundActionsId });
            var props = compoundActions.AddAction(L10n.T("Show the Properties"), Actions.CompoundProperties);
            props.IsEnabled = () => FocusedCompound != null;
            var import = s3.Add(new WizardActionField { Id = ImportId, AsMenu = true, Label = L10n.T("Add From Other Sources") });
            import.AddAction(L10n.T("Thermo and Chemicals Libraries..."), Actions.ImportThermo);
            import.AddAction(L10n.T("Online Sources..."), Actions.ImportOnline);
            import.AddAction(L10n.T("JSON File..."), Actions.ImportJson);
            import.AddAction(L10n.T("Local ThermoData Index..."), Actions.ImportThermoData);
            import.AddAction(L10n.T("Petroleum Fractions (C7+)..."), Actions.Petroleum);
            import.AddAction(L10n.T("Petroleum Fractions From Distillation Curves..."), Actions.DistillationCurves);
            import.AddAction(L10n.T("New Compound From UNIFAC Groups..."), Actions.Unifac);
            s3.Add(new WizardInfoField { Id = CompoundSummaryId, Content = CompoundSummary });
            s3.Entering = () =>
            {
                RefreshCompoundItems();
                TickCompounds();
            };

            // 4. the reactions the finder suggests
            var s4 = w.AddStep(L10n.T("Reactions"), L10n.T("DWSIM found reactions between the compounds of the simulation. Tick the ones that the simulation needs, and Finish adds them to the default reaction set."));
            s4.IsVisible = () => SetsUp && Suggestions().Count > 0;
            var reactions = s4.Add(new WizardTableField { Id = ReactionsId, CanAddRows = false });
            reactions.AddColumn("add", L10n.T("Add"), WizardColumnKind.Check).Weight = 0.4;
            var rxName = reactions.AddColumn("name", L10n.T("Reaction"));
            rxName.ReadOnly = true;
            rxName.Wrap = true;
            rxName.Weight = 2;
            reactions.AddColumn("category", L10n.T("Kind")).ReadOnly = true;
            var rxEq = reactions.AddColumn("equation", L10n.T("Equation"));
            rxEq.ReadOnly = true;
            rxEq.Wrap = true;
            rxEq.Weight = 2.4;
            reactions.Changed = () =>
            {
                for (int i = 0; i < Math.Min(reactions.Rows.Count, _shownSuggestions.Count); i++)
                {
                    var sig = Signature(_shownSuggestions[i]);
                    if (reactions.IsChecked(i, 0)) _checkedSuggestions.Add(sig); else _checkedSuggestions.Remove(sig);
                }
            };
            s4.Entering = FillReactions;

            // 5. the property packages
            var s5 = w.AddStep(L10n.T("Property Package"), L10n.T("The property package calculates the phase equilibrium and the properties of the compounds. Pick a recommended one or any other from the list."));
            s5.IsVisible = () => SetsUp;
            var recommended = s5.Add(new WizardChoiceField { Id = RecommendedId, Label = L10n.T("Recommended for these compounds") });
            recommended.IsVisible = () => recommended.Options.Count > 0;
            recommended.Changed = () => AddPackage(recommended.Value);
            var other = s5.Add(new WizardChoiceField { Id = OtherPackageId, Label = L10n.T("Add another property package"), Style = WizardChoiceStyle.List });
            foreach (var name in AvailablePackages()) other.AddOption(name, name);
            other.Changed = () =>
            {
                var name = other.Value;
                other.Value = null;
                AddPackage(name);
            };
            var packages = s5.Add(new WizardTableField
            {
                Id = PackagesId,
                Label = L10n.T("Property packages of the simulation"),
                CanAddRows = false,
                EmptyMessage = L10n.T("Add at least one property package."),
            });
            var ppName = packages.AddColumn("name", L10n.T("Name"));
            ppName.Weight = 1.6;
            packages.AddColumn("model", L10n.T("Model")).ReadOnly = true;
            packages.Columns[1].Weight = 1.6;
            packages.AddColumn("configure", "", WizardColumnKind.Action).Action =
                new WizardAction { Id = Actions.ConfigurePackage, Title = L10n.T("Configure") };
            packages.AddColumn("details", "", WizardColumnKind.Action).Action =
                new WizardAction { Id = Actions.PackageDetails, Title = L10n.T("Details") };
            packages.AddColumn("remove", "", WizardColumnKind.Action).Action = new WizardAction
            {
                Title = L10n.T("Remove"),
                Run = ctx =>
                {
                    if (ctx.Argument is int row) RemovePackage(row);
                    return System.Threading.Tasks.Task.CompletedTask;
                },
            };
            packages.Changed = () =>
            {
                // the user may rename a package in the first column
                for (int i = 0; i < Math.Min(packages.Rows.Count, _packageRows.Count); i++)
                {
                    var pp = PackageAt(i);
                    var tag = packages.Rows[i][0] as string;
                    if (pp != null && !string.IsNullOrWhiteSpace(tag)) pp.Tag = tag.Trim();
                }
            };
            var flash = s5.Add(new WizardChoiceField { Id = FlashId, Label = L10n.T("Phases in the flash"), Style = WizardChoiceStyle.Inline, Value = "Default" });
            flash.AddOption("Default", L10n.T("Vapor, liquids and solid"));
            flash.AddOption("VLE", L10n.T("Vapor and liquid"));
            flash.AddOption("VLLE", L10n.T("Vapor and two liquids"));
            flash.AddOption("NoFlash", L10n.T("Don't calculate"));
            s5.Entering = EnterPackages;

            // 6. the units and the options
            var s6 = w.AddStep(L10n.T("Units and Options"), L10n.T("Pick the system of units of the simulation and how DWSIM behaves while you build it."));
            s6.IsVisible = () => SetsUp;
            var units = s6.Add(new WizardPickField
            {
                Id = UnitsId,
                MultiSelect = false,
                TitleHeader = L10n.T("System of units"),
                SearchPlaceholder = L10n.T("Search the systems of units"),
                VisibleRows = 6,
                RequiredMessage = L10n.T("Pick a system of units."),
            });
            var unitActions = s6.Add(new WizardActionField { Id = UnitActionsId });
            unitActions.AddAction(L10n.T("Edit..."), Actions.EditUnits).IsEnabled = () => SelectedUnits != null;
            unitActions.AddAction(L10n.T("New System of Units..."), Actions.NewUnits);
            s6.Add(new WizardCheckField { Id = DoubleClickId, Label = L10n.T("Edit an object with a double click"), Value = !DWSIM.GlobalSettings.Settings.EditOnSelect });
            s6.Add(new WizardCheckField
            {
                Id = SmartSolvingId,
                Label = L10n.T("Smart solving: calculate only the objects that changed"),
                Value = !Flowsheet.FlowsheetOptions.ForceObjectSolving,
            });
            s6.Add(new WizardCheckField { Id = FailSafeId, Label = L10n.T("Fail-safe flash: try other methods when a flash doesn't converge"), Value = true });
            s6.Add(new WizardCheckField { Id = UndoId, Label = L10n.T("Undo and redo"), Value = _undoWasEnabled });
            var name0 = Flowsheet.FlowsheetOptions.SimulationName ?? "";
            s6.Add(new WizardTextField { Id = NameId, Label = L10n.T("Simulation name"), Value = name0 });
            s6.Add(FormatField(NumberFormatId, L10n.T("Number format"), Flowsheet.FlowsheetOptions.NumberFormat));
            s6.Add(FormatField(FractionFormatId, L10n.T("Fraction format"), Flowsheet.FlowsheetOptions.FractionNumberFormat));
            s6.Add(new WizardInfoField { Id = SummaryId, Content = Summary });
            s6.Entering = () => FillUnits(null);

            w.Finishing = Finish;
            w.Cancelled = Cancel;
        }

        private static WizardChoiceField FormatField(string id, string label, string value)
        {
            var f = new WizardChoiceField { Id = id, Label = label, Style = WizardChoiceStyle.List };
            foreach (var n in NumberFormats) f.AddOption(n, n);
            if (!string.IsNullOrEmpty(value) && !NumberFormats.Contains(value)) f.AddOption(value, value);
            f.Value = string.IsNullOrEmpty(value) ? "G6" : value;
            return f;
        }

        // ---------------------------------------------------------------------------------------------------------
        // the process

        private ProcessDefinition SelectedProcess => Wizard.Pick(ProcessId)?.Item(Wizard.Pick(ProcessId).Value ?? "")?.Tag as ProcessDefinition;

        private static bool HasSkeleton(ProcessDefinition p) => p?.Skeleton != null && p.Skeleton.Objects.Count > 0;

        /// <summary>
        /// Fills the panel of a process: its description, what it brings to the simulation, and what this
        /// installation can't apply of it.
        /// </summary>
        private void DescribeProcess(WizardPickItem item, ProcessDefinition p)
        {
            item.Description = p.Description;
            if (p.IsExampleOnly)
            {
                item.Note = L10n.T("The wizard doesn't set this process up. Open one of its ready-made simulations on the Examples and Cases page, or go on and choose everything yourself.");
                return;
            }
            item.AddFact(L10n.T("Compounds"), string.Join(", ", p.Compounds))
                .AddFact(L10n.T("Property Package"), p.PropertyPackage?.Name)
                .AddFact(L10n.T("Reactions"), string.Join("; ", p.Reactions.Select(r => r.Name)))
                .AddFact(L10n.T("System of units"), p.UnitSystem);
            if (HasSkeleton(p))
                item.AddFact(L10n.T("Starting flowsheet"), string.Join(", ", p.Skeleton.Objects.Where(o => o.Type != "MaterialStream" && o.Type != "EnergyStream").Select(o => o.Tag)));
            List<string> problems;
            try { problems = ProcessApplier.Validate(Flowsheet, p); }
            catch (Exception ex) { problems = new List<string> { ex.Message }; }
            if (problems.Count > 0)
                item.Note = L10n.T("This installation can't apply all of it:") + Environment.NewLine + string.Join(Environment.NewLine, problems.Select(x => "\u2022 " + x));
        }

        /// <summary>Applies a process of the catalog, after taking out what the process applied before had added.</summary>
        private void ApplyProcess(ProcessDefinition p)
        {
            if (ReferenceEquals(p, _appliedProcess)) return;
            UndoProcess();
            if (p == null) return;
            _dirty = true;
            var comps = Flowsheet.SelectedCompounds.Keys.ToList();
            var pps = Flowsheet.PropertyPackages.Keys.ToList();
            var rxs = Flowsheet.Reactions.Keys.ToList();
            _unitsBeforeProcess = Flowsheet.FlowsheetOptions.SelectedUnitSystem;
            List<string> report;
            try { report = ProcessApplier.ApplySetup(Flowsheet, p); }
            catch (Exception ex) { report = new List<string> { ex.Message }; }
            // the streams that the flowsheet already has get the new compounds too
            foreach (var c in Flowsheet.SelectedCompounds.Keys.Except(comps).ToList())
                FlowsheetCompounds.AddToStreams(Flowsheet, Flowsheet.SelectedCompounds[c]);
            _processCompounds.AddRange(Flowsheet.SelectedCompounds.Keys.Except(comps));
            _processPackages.AddRange(Flowsheet.PropertyPackages.Keys.Except(pps));
            _processReactions.AddRange(Flowsheet.Reactions.Keys.Except(rxs));
            foreach (var r in report) Report.Add(L10n.T("{0}: {1}", p.Name, r));
            _appliedProcess = p;
        }

        private void UndoProcess()
        {
            if (_appliedProcess == null) return;
            foreach (var c in _processCompounds)
                if (Flowsheet.SelectedCompounds.TryGetValue(c, out var comp)) FlowsheetCompounds.Remove(Flowsheet, comp);
            foreach (var id in _processPackages) Flowsheet.PropertyPackages.Remove(id);
            foreach (var id in _processReactions)
            {
                Flowsheet.Reactions.Remove(id);
                foreach (var rs in Flowsheet.ReactionSets.Values)
                    if (rs.Reactions.ContainsKey(id)) rs.Reactions.Remove(id);
            }
            if (_unitsBeforeProcess != null) Flowsheet.FlowsheetOptions.SelectedUnitSystem = _unitsBeforeProcess;
            Report.RemoveAll(r => r.StartsWith(_appliedProcess.Name + ":", StringComparison.Ordinal));
            _processCompounds.Clear();
            _processPackages.Clear();
            _processReactions.Clear();
            _unitsBeforeProcess = null;
            _appliedProcess = null;
        }

        // ---------------------------------------------------------------------------------------------------------
        // the compounds

        private static string CompoundType(ICompoundConstantProperties c)
        {
            if (c.IsHYPO == 1) return L10n.T("Hypothetical");
            if (c.IsPF == 1) return L10n.T("Pseudocompound");
            if (c.IsBlackOil) return L10n.T("Black oil");
            if (c.IsIon) return L10n.T("Ion");
            if (c.IsSalt || c.IsHydratedSalt) return L10n.T("Salt");
            return L10n.T("Compound");
        }

        private int _itemsFor = -1;

        /// <summary>Lists the compounds that the flowsheet knows, again when an importer added one.</summary>
        private void RefreshCompoundItems()
        {
            var f = Wizard.Pick(CompoundsId);
            var all = Flowsheet.AvailableCompounds;
            if (_itemsFor == all.Count && f.Items.Count == all.Count) return;
            _itemsFor = all.Count;
            f.Items.Clear();
            foreach (var c in all.Values.OrderBy(c => c.ChemSepFamily).ThenBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase))
            {
                f.Items.Add(new WizardPickItem
                {
                    Id = c.Name,
                    Title = c.Name,
                    Details = new[] { c.CAS_Number ?? "", c.Formula ?? "", CompoundType(c), c.CurrentDB ?? "" },
                    Tag = c,
                });
            }
            f.ItemsChanged();
        }

        /// <summary>Makes the compounds of the flowsheet the ones ticked in the list.</summary>
        private void SyncCompounds()
        {
            if (_syncing) return;
            _syncing = true;
            try
            {
                var f = Wizard.Pick(CompoundsId);
                foreach (var name in f.Selected.ToList())
                {
                    if (Flowsheet.SelectedCompounds.ContainsKey(name)) continue;
                    if (!Flowsheet.AvailableCompounds.TryGetValue(name, out var c)) { f.Selected.Remove(name); continue; }
                    _dirty = true;
                    FlowsheetCompounds.Add(Flowsheet, c);
                }
                foreach (var kv in Flowsheet.SelectedCompounds.ToList())
                {
                    if (f.Selected.Contains(kv.Key)) continue;
                    _dirty = true;
                    FlowsheetCompounds.Remove(Flowsheet, kv.Value);
                }
            }
            finally
            {
                _syncing = false;
            }
        }

        private string CompoundSummary()
        {
            var names = Flowsheet.SelectedCompounds.Keys.ToList();
            if (names.Count == 0) return L10n.T("The simulation doesn't have any compound yet.");
            return L10n.N("{0} compound in the simulation: {1}", "{0} compounds in the simulation: {1}", names.Count, names.Count, string.Join(", ", names));
        }

        /// <summary>The compound of the row that has the focus in the list of compounds, or Nothing.</summary>
        public ICompoundConstantProperties FocusedCompound
        {
            get
            {
                var id = Wizard.Pick(CompoundsId)?.Focused;
                if (string.IsNullOrEmpty(id)) return null;
                return Flowsheet.AvailableCompounds.TryGetValue(id, out var c) ? c : null;
            }
        }

        /// <summary>
        /// Adds a compound that an importer created (an online source, a JSON file, the petroleum fractions) to the
        /// compounds that the flowsheet knows, ticks it and adds it to the simulation. Returns False when a compound
        /// with the same name is already known; then the wizard only ticks it.
        /// </summary>
        public bool AddCompound(ICompoundConstantProperties compound)
        {
            if (compound == null) return false;
            bool known = Flowsheet.AvailableCompounds.ContainsKey(compound.Name);
            if (!known) Flowsheet.AvailableCompounds.Add(compound.Name, compound);
            _dirty = true;
            if (!Flowsheet.SelectedCompounds.ContainsKey(compound.Name))
                FlowsheetCompounds.Add(Flowsheet, Flowsheet.AvailableCompounds[compound.Name]);
            RefreshCompoundItems();
            TickCompounds();
            Wizard.Pick(CompoundsId).Focused = compound.Name;
            return !known;
        }

        /// <summary>
        /// Lists and ticks the compounds of the flowsheet again, after a tool of the interface (the petroleum
        /// fractions, for example) added compounds to the flowsheet by itself.
        /// </summary>
        public void CompoundsChanged()
        {
            _dirty = true;
            RefreshCompoundItems();
            TickCompounds();
        }

        /// <summary>Ticks the compounds of the flowsheet, and lists them first, so that the user sees what the simulation has.</summary>
        private void TickCompounds()
        {
            var f = Wizard.Pick(CompoundsId);
            f.Selected.Clear();
            foreach (var name in Flowsheet.SelectedCompounds.Keys) f.Selected.Add(name);
            var ordered = f.Items.Where(i => f.Selected.Contains(i.Id)).Concat(f.Items.Where(i => !f.Selected.Contains(i.Id))).ToList();
            f.Items.Clear();
            f.Items.AddRange(ordered);
            f.ItemsChanged();
        }

        // ---------------------------------------------------------------------------------------------------------
        // the reactions

        private static string Signature(SuggestedReaction s) => string.IsNullOrEmpty(s.Signature) ? s.DisplayName + "|" + s.Equation : s.Signature;

        /// <summary>The suggestions of the reaction finder for the compounds of the flowsheet, kept until the compounds change.</summary>
        private List<SuggestedReaction> Suggestions()
        {
            var key = string.Join("|", Flowsheet.SelectedCompounds.Keys.OrderBy(k => k, StringComparer.Ordinal));
            if (key == _suggestionKey) return _suggestions;
            _suggestionKey = key;
            try
            {
                _suggestions = Flowsheet.SelectedCompounds.Count < 2 ? new List<SuggestedReaction>() : ReactionSuggester.SuggestAll(Flowsheet);
            }
            catch
            {
                _suggestions = new List<SuggestedReaction>();
            }
            // a reaction of the process is already in the flowsheet
            var existing = new HashSet<string>(Flowsheet.Reactions.Values.Select(r => r.Name), StringComparer.OrdinalIgnoreCase);
            _suggestions = _suggestions.Where(s => s.Reaction == null || !existing.Contains(s.Reaction.Name)).ToList();
            return _suggestions;
        }

        private void FillReactions()
        {
            var t = Wizard.Table(ReactionsId);
            _shownSuggestions.Clear();
            _shownSuggestions.AddRange(Suggestions());
            t.Rows.Clear();
            foreach (var s in _shownSuggestions)
                t.Rows.Add(new object[] { _checkedSuggestions.Contains(Signature(s)), s.DisplayName, CategoryTitle(s.Category), s.Equation ?? "" });
            t.RowsChanged();
        }

        private static string CategoryTitle(SuggestionCategory c)
        {
            switch (c)
            {
                case SuggestionCategory.Combustion: return L10n.T("Combustion");
                case SuggestionCategory.Kinetic: return L10n.T("Kinetic");
                case SuggestionCategory.Catalytic: return L10n.T("Catalytic");
                case SuggestionCategory.AcidBase: return L10n.T("Acid and base");
                case SuggestionCategory.Precipitation: return L10n.T("Precipitation");
                default: return L10n.T("Library");
            }
        }

        /// <summary>The suggestions that the user ticked.</summary>
        private List<SuggestedReaction> CheckedReactions()
        {
            var t = Wizard.Table(ReactionsId);
            var list = new List<SuggestedReaction>();
            for (int i = 0; i < Math.Min(t.Rows.Count, _shownSuggestions.Count); i++)
                if (t.IsChecked(i, 0)) list.Add(_shownSuggestions[i]);
            return list;
        }

        // ---------------------------------------------------------------------------------------------------------
        // the property packages

        private List<string> AvailablePackages()
        {
            try { return Flowsheet.GetAvailablePropertyPackages().OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).ToList(); }
            catch { return new List<string>(); }
        }

        private void EnterPackages()
        {
            var compounds = Flowsheet.SelectedCompounds.Values.ToList();
            _recommendations = PackageRecommender.Recommend(compounds, AvailablePackages(), PackageRecommender.CountBinaryPairs);
            var tiles = Wizard.Field(RecommendedId) as WizardChoiceField;
            tiles.Options.Clear();
            foreach (var r in _recommendations)
                tiles.AddOption(r.Package, r.Package, string.IsNullOrEmpty(r.Reason) ? L10n.T("A good general choice.") : r.Reason);
            if (_recommendations.Any(r => r.NeedsVlle) && Wizard.Choice(FlashId) == "Default")
                ((WizardChoiceField)Wizard.Field(FlashId)).Value = "VLLE";
            RefreshPackages();
        }

        /// <summary>Adds a package by its name in the list of the available packages, unless the flowsheet has it already.</summary>
        public void AddPackage(string name)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (Flowsheet.PropertyPackages.Values.OfType<PP>().Any(p => p.ComponentName == name))
            {
                RefreshPackages();
                return;
            }
            try
            {
                _dirty = true;
                var pp = Flowsheet.CreateAndAddPropertyPackage(name);
                pp.Tag = L10n.T("{0} ({1})", ((PP)pp).ComponentName, Flowsheet.PropertyPackages.Count);
            }
            catch (Exception ex)
            {
                Report.Add(L10n.T("{0}: {1}", name, ex.Message));
            }
            RefreshPackages();
        }

        private void RemovePackage(int row)
        {
            var pp = PackageAt(row);
            if (pp == null) return;
            _dirty = true;
            Flowsheet.PropertyPackages.Remove(pp.UniqueID);
            RefreshPackages();
        }

        /// <summary>The package of a row of the table of packages, or Nothing.</summary>
        public IPropertyPackage PackageAt(int row)
        {
            if (row < 0 || row >= _packageRows.Count) return null;
            return Flowsheet.PropertyPackages.TryGetValue(_packageRows[row], out var pp) ? pp : null;
        }

        /// <summary>Fills the table of packages again from the flowsheet; an action host calls it after an editor closed.</summary>
        public void PackagesChanged()
        {
            _dirty = true;
            RefreshPackages();
        }

        private void RefreshPackages()
        {
            var t = Wizard.Table(PackagesId);
            _packageRows.Clear();
            t.Rows.Clear();
            foreach (var pp in Flowsheet.PropertyPackages.Values)
            {
                _packageRows.Add(pp.UniqueID);
                t.Rows.Add(new object[] { pp.Tag ?? "", (pp as PP)?.ComponentName ?? pp.Name, "", "", "" });
            }
            t.RowsChanged();
            var tiles = Wizard.Field(RecommendedId) as WizardChoiceField;
            var present = new HashSet<string>(Flowsheet.PropertyPackages.Values.OfType<PP>().Select(p => p.ComponentName));
            tiles.Value = tiles.Options.Select(o => o.Value).FirstOrDefault(present.Contains);
        }

        // ---------------------------------------------------------------------------------------------------------
        // the units

        /// <summary>The system of units picked in the last step, or Nothing.</summary>
        public IUnitsOfMeasure SelectedUnits
        {
            get
            {
                var id = Wizard.Pick(UnitsId)?.Value;
                return string.IsNullOrEmpty(id) ? null : Flowsheet.AvailableSystemsOfUnits?.FirstOrDefault(u => u.Name == id);
            }
        }

        /// <summary>Lists the systems of units of the flowsheet again, after an action added or renamed one, and picks <paramref name="select"/>.</summary>
        public void UnitsChanged(IUnitsOfMeasure select = null)
        {
            _dirty = true;
            FillUnits(select);
        }

        private void FillUnits(IUnitsOfMeasure select)
        {
            var f = Wizard.Pick(UnitsId);
            var current = select?.Name ?? f.Value ?? Flowsheet.FlowsheetOptions.SelectedUnitSystem?.Name;
            f.Items.Clear();
            foreach (var u in Flowsheet.AvailableSystemsOfUnits ?? new List<IUnitsOfMeasure>())
                if (!string.IsNullOrEmpty(u.Name) && f.Item(u.Name) == null)
                    f.Items.Add(new WizardPickItem { Id = u.Name, Title = u.Name, Tag = u });
            f.ItemsChanged();
            f.Value = f.Item(current ?? "") != null ? current : f.Items.FirstOrDefault()?.Id;
            f.Focused = f.Value;
        }

        private string Summary()
        {
            var lines = new List<string>();
            if (_appliedProcess != null) lines.Add(L10n.T("Process: {0}", _appliedProcess.Name));
            lines.Add(L10n.T("Compounds: {0}", Flowsheet.SelectedCompounds.Count));
            lines.Add(L10n.T("Property packages: {0}", string.Join(", ", Flowsheet.PropertyPackages.Values.Select(p => p.Tag))));
            var rx = CheckedReactions().Count + Flowsheet.Reactions.Count;
            if (rx > 0) lines.Add(L10n.T("Reactions: {0}", rx));
            if (Report.Count > 0)
            {
                lines.Add("");
                lines.Add(L10n.T("These parts of the process couldn't be applied:"));
                lines.AddRange(Report.Select(r => "  " + r));
            }
            return string.Join(Environment.NewLine, lines);
        }

        // ---------------------------------------------------------------------------------------------------------
        // Finish and Cancel

        private string Finish()
        {
            switch (Start)
            {
                case Example:
                    Restore();
                    Outcome = NewSimulationOutcome.ShowExamples;
                    return null;
                case Assistant:
                    Restore();
                    AssistantPrompt = Wizard.Text(AssistantPromptId)?.Trim() ?? "";
                    Outcome = NewSimulationOutcome.AskAssistant;
                    return null;
            }

            var opt = Flowsheet.FlowsheetOptions;

            // the reactions the user ticked go to the default reaction set
            var target = Flowsheet.ReactionSets.Values.FirstOrDefault();
            foreach (var s in CheckedReactions())
            {
                if (!(s.Reaction is DWSIM.Thermodynamics.BaseClasses.Reaction rx)) continue;
                if (!Flowsheet.Reactions.ContainsKey(rx.ID)) Flowsheet.Reactions.Add(rx.ID, rx);
                if (target != null && !target.Reactions.ContainsKey(rx.ID))
                    target.Reactions.Add(rx.ID, new DWSIM.Thermodynamics.BaseClasses.ReactionSetBase(rx.ID, 0, true));
            }

            var units = SelectedUnits;
            if (units != null) opt.SelectedUnitSystem = units;

            var flash = Wizard.Choice(FlashId) ?? "Default";
            var failSafe = Wizard.Checked(FailSafeId) ? "1" : "3";
            foreach (var pp in Flowsheet.PropertyPackages.Values.OfType<PP>())
            {
                pp.FlashSettings[FlashSetting.ForceEquilibriumCalculationType] = flash;
                pp.FlashSettings[FlashSetting.FailSafeCalculationMode] = failSafe;
                pp.Flowsheet = Flowsheet;
            }

            opt.ForceObjectSolving = !Wizard.Checked(SmartSolvingId);
            opt.EnabledUndoRedo = Wizard.Checked(UndoId);
            DWSIM.GlobalSettings.Settings.EditOnSelect = !Wizard.Checked(DoubleClickId);
            var name = Wizard.Text(NameId)?.Trim();
            if (!string.IsNullOrEmpty(name)) opt.SimulationName = name;
            var nf = Wizard.Choice(NumberFormatId);
            if (!string.IsNullOrEmpty(nf)) opt.NumberFormat = nf;
            var ff = Wizard.Choice(FractionFormatId);
            if (!string.IsNullOrEmpty(ff)) opt.FractionNumberFormat = ff;

            if (_appliedProcess != null)
            {
                switch (Wizard.Choice(ProcessStartId))
                {
                    case StartSkeleton when HasSkeleton(_appliedProcess):
                        List<string> report;
                        try { report = ProcessApplier.BuildSkeleton(Flowsheet, _appliedProcess, AddExternal); }
                        catch (Exception ex) { report = new List<string> { ex.Message }; }
                        foreach (var r in report) Report.Add(L10n.T("{0}: {1}", _appliedProcess.Name, r));
                        BuiltSkeleton = true;
                        break;
                    case Assistant:
                        AssistantPrompt = L10n.T("Build a basic starting flowsheet for this process: {0}. {1} The compounds, the property package and the reactions are already in the simulation.",
                                                 _appliedProcess.Name, _appliedProcess.Description);
                        Outcome = NewSimulationOutcome.AskAssistant;
                        Applied?.Invoke(this);
                        return null;
                }
            }

            Outcome = NewSimulationOutcome.Finished;
            Applied?.Invoke(this);
            return null;
        }

        private void Cancel()
        {
            Restore();
            Outcome = NewSimulationOutcome.Cancelled;
        }

        /// <summary>Puts the flowsheet back as it was when the wizard opened.</summary>
        private void Restore()
        {
            if (!_dirty) return;
            foreach (var kv in _snapshots)
            {
                try { Flowsheet.RestoreSnapshot(kv.Value, kv.Key); }
                catch { }
            }
            // an importer (the petroleum fractions) may have added a stream to the drawing
            if (_objects != null && !Flowsheet.SimulationObjects.Keys.ToList().All(_objectsAtOpen.Contains))
            {
                try { Flowsheet.RestoreSnapshot(_objects, SnapshotType.ObjectAddedOrRemoved); }
                catch { }
            }
            Flowsheet.FlowsheetOptions.EnabledUndoRedo = _undoWasEnabled;
            _dirty = false;
            _appliedProcess = null;
        }
    }
}
