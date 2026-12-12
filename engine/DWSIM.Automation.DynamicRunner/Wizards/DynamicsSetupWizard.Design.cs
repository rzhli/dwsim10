//    The engineering steps of the Dynamics wizard: separators, valves and streams.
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
using DWSIM.UnitOperations.UnitOperations;
using DynEnums = DWSIM.Interfaces.Enums.Dynamics;

namespace DWSIM.Automation.DynamicRunner.Wizards
{
    public sealed partial class DynamicsSetupWizard
    {
        public const string SeparatorsTableId = "separators", ValvesTableId = "valves", StreamsTableId = "streams";
        public const string SolveResultId = "solve-result";

        /// <summary>The columns of the separators table.</summary>
        public static class SeparatorColumns
        {
            public const int Apply = 0, Severity = 1, Vessel = 2, Orientation = 3, Diameter = 4, Length = 5, Level = 6,
                             Residence = 7, GasLoad = 8, PressureLoop = 9, LevelLoop = 10;
        }

        /// <summary>The columns of the valves table.</summary>
        public static class ValveColumns
        {
            public const int Apply = 0, Severity = 1, Valve = 2, Flow = 3, P1 = 4, P2 = 5, DeltaP = 6,
                             Opening = 7, Kv = 8, Characteristic = 9;
        }

        /// <summary>The columns of the streams table.</summary>
        public static class StreamColumns
        {
            public const int Apply = 0, Severity = 1, Stream = 2, Role = 3, Now = 4, Spec = 5, Pressure = 6, Flow = 7;
        }

        /// <summary>The findings that the separators, valves and streams steps settle, kept out of the tables of findings.</summary>
        public static readonly HashSet<string> CoveredCodes = new HashSet<string>(StringComparer.Ordinal)
        {
            "VALVE_NO_KV", "VALVE_PRESSURE_DROP_MODE", "VALVE_OPENING_IGNORED", "VESSEL_NO_VOLUME",
            "STREAM_BOUNDARY_SPEC", "NO_LEVEL_CONTROL", "NO_PRESSURE_SPEC", "ALL_FLOW_SPECS",
        };

        private List<SeparatorDesign> _separators = new List<SeparatorDesign>();
        private List<ValveDesign> _valves = new List<ValveDesign>();
        private List<StreamSpecDesign> _streams = new List<StreamSpecDesign>();
        /// <summary>The valve designs that Finish applied, which the steady-state solve after them reads.</summary>
        private readonly List<ValveDesign> _appliedValves = new List<ValveDesign>();

        private readonly Dictionary<string, bool> _designTicks = new Dictionary<string, bool>(StringComparer.Ordinal);
        private bool _refreshing;
        private bool _separatorsShownAtFinish, _valvesShownAtFinish, _streamsShownAtFinish;

        /// <summary>The message of the steady-state solve after Finish: null when it converged or didn't run.</summary>
        public string SolveError { get; private set; }

        /// <summary>True when Finish solved the simulation again at steady state.</summary>
        public bool Resolved { get; private set; }

        public IReadOnlyList<SeparatorDesign> Separators => _separators;
        public IReadOnlyList<ValveDesign> Valves => _valves;
        public IReadOnlyList<StreamSpecDesign> Streams => _streams;

        // ---------------------------------------------------------------------------------------------------------
        // the steps

        private string UnitOf(UnitOfMeasure kind)
        {
            try { return Flowsheet.FlowsheetOptions.SelectedUnitSystem.GetCurrentUnits(kind) ?? ""; }
            catch { return ""; }
        }

        /// <summary>The number columns of a design table show four significant digits.</summary>
        private static void ShowFourDigits(WizardTableField t)
        {
            foreach (var c in t.Columns) if (c.Kind == WizardColumnKind.Number) c.Digits = 4;
        }

        private static WizardColumn ReadOnlyColumn(WizardColumn c, double weight, bool wrap = false)
        {
            c.ReadOnly = true;
            c.Weight = weight;
            c.Wrap = wrap;
            return c;
        }

        private static string Vertical => L10n.T("Vertical");
        private static string Horizontal => L10n.T("Horizontal");
        private static string Linear => L10n.T("Linear");
        private static string EqualPercentage => L10n.T("Equal percentage");
        private static string QuickOpening => L10n.T("Quick opening");
        // L10n: a valve characteristic that the user wrote as an expression of the opening.
        private static string Expression => L10n.T("Expression");
        // L10n: a valve characteristic that the user entered as a table of opening and flow coefficient.
        private static string DataTable => L10n.T("Table");
        // L10n: the dynamic specification of a stream that holds its pressure.
        private static string PressureSpec => L10n.T("Pressure");
        // L10n: the dynamic specification of a stream that holds its flow.
        private static string FlowSpec => L10n.T("Flow");

        private void AddSeparatorsStep(WelcomeWizard w)
        {
            var st = w.AddStep(L10n.T("Separators"),
                L10n.T("The level of a vessel moves with the difference between what comes in and what leaves, so the vessel needs a real size. The wizard sizes the gas space for the Souders-Brown limit and the liquid space for the residence time of the first step at the normal level, and adds the loops that hold the pressure and the level. Change a size or the level, and the table calculates the rest again."));
            st.IsVisible = () => _done ? _separatorsShownAtFinish : _separators.Count > 0;
            var t = st.Add(new WizardTableField { Id = SeparatorsTableId, CanAddRows = false });
            t.AddColumn("apply", L10n.T("Resize"), WizardColumnKind.Check).Weight = 0.5;
            t.AddColumn("severity", "", WizardColumnKind.Severity).Weight = 0.3;
            ReadOnlyColumn(t.AddColumn("vessel", L10n.T("Vessel")), 0.8);
            var orientation = t.AddColumn("orientation", L10n.T("Orientation"), WizardColumnKind.Choice);
            orientation.Choices.Add(Vertical);
            orientation.Choices.Add(Horizontal);
            orientation.Weight = 0.9;
            var distance = UnitOf(UnitOfMeasure.distance);
            t.AddColumn("diameter", L10n.T("Diameter"), WizardColumnKind.Number, UnitOfMeasure.distance).DisplayUnit = distance;
            t.AddColumn("length", L10n.T("Length or height"), WizardColumnKind.Number, UnitOfMeasure.distance).DisplayUnit = distance;
            t.AddColumn("level", L10n.T("Normal level (%)"), WizardColumnKind.Number).Weight = 0.8;
            ReadOnlyColumn(t.AddColumn("residence", L10n.T("Liquid residence time"), WizardColumnKind.Number, UnitOfMeasure.time), 0.9).DisplayUnit = "min.";
            ReadOnlyColumn(t.AddColumn("gas-load", L10n.T("Gas load (%)"), WizardColumnKind.Number), 0.7);
            t.AddColumn("pressure-loop", L10n.T("Pressure loop"), WizardColumnKind.Check).Weight = 0.7;
            t.AddColumn("level-loop", L10n.T("Level loop"), WizardColumnKind.Check).Weight = 0.7;
            t.CellReadOnly = (r, c) =>
            {
                if (r < 0 || r >= _separators.Count) return true;
                var d = _separators[r];
                switch (c)
                {
                    case SeparatorColumns.Apply: return !(d.LiquidMassFlow > 0.0);
                    case SeparatorColumns.Orientation: return d.IsTank || !(d.LiquidMassFlow > 0.0);
                    case SeparatorColumns.Diameter:
                    case SeparatorColumns.Length:
                    case SeparatorColumns.Level: return !(d.LiquidMassFlow > 0.0);
                    case SeparatorColumns.PressureLoop: return !LoopPossible(d, 0);
                    case SeparatorColumns.LevelLoop: return !LoopPossible(d, d.IsTank ? 0 : 1);
                }
                return false;
            };
            ShowFourDigits(t);
            t.CellChanged = SeparatorCellChanged;
            st.Add(new WizardInfoField { Id = SeparatorsTableId + "-notes", Content = SeparatorNotesText });
        }

        private void AddValvesStep(WelcomeWizard w)
        {
            var st = w.AddStep(L10n.T("Valves"),
                L10n.T("In dynamic mode a valve calculates its flow from the pressures on its two sides, so it needs a pressure drop that gives it authority, a flow coefficient that passes the flow at an opening with room both ways, and a characteristic. When an outlet of a separator or a tank goes straight to a product, the wizard inserts a valve on it. Change a pressure, the opening or the flow coefficient, and the table calculates the rest again."));
            st.IsVisible = () => _done ? _valvesShownAtFinish : _valves.Count > 0;
            var t = st.Add(new WizardTableField { Id = ValvesTableId, CanAddRows = false });
            t.AddColumn("apply", L10n.T("Apply"), WizardColumnKind.Check).Weight = 0.5;
            t.AddColumn("severity", "", WizardColumnKind.Severity).Weight = 0.3;
            ReadOnlyColumn(t.AddColumn("valve", L10n.T("Valve")), 0.9);
            ReadOnlyColumn(t.AddColumn("flow", L10n.T("Mass flow"), WizardColumnKind.Number, UnitOfMeasure.massflow), 0.8).DisplayUnit = UnitOf(UnitOfMeasure.massflow);
            var pressure = UnitOf(UnitOfMeasure.pressure);
            t.AddColumn("p1", L10n.T("Inlet pressure"), WizardColumnKind.Number, UnitOfMeasure.pressure).DisplayUnit = pressure;
            t.AddColumn("p2", L10n.T("Outlet pressure"), WizardColumnKind.Number, UnitOfMeasure.pressure).DisplayUnit = pressure;
            ReadOnlyColumn(t.AddColumn("dp", L10n.T("Pressure drop"), WizardColumnKind.Number, UnitOfMeasure.deltaP), 0.8).DisplayUnit = UnitOf(UnitOfMeasure.deltaP);
            t.AddColumn("opening", L10n.T("Design opening (%)"), WizardColumnKind.Number).Weight = 0.8;
            t.AddColumn("kv", L10n.T("Kv"), WizardColumnKind.Number).Weight = 0.7;
            var characteristic = t.AddColumn("characteristic", L10n.T("Characteristic"), WizardColumnKind.Choice);
            characteristic.Choices.AddRange(new[] { Linear, EqualPercentage, QuickOpening, Expression, DataTable });
            characteristic.Weight = 1.1;
            t.CellReadOnly = (r, c) =>
            {
                if (r < 0 || r >= _valves.Count) return true;
                var d = _valves[r];
                var sizable = d.MassFlow > 0.0;
                switch (c)
                {
                    case ValveColumns.Apply: return !sizable;
                    case ValveColumns.P1: return !sizable || d.FreeSide != ValveFreeSide.Inlet;
                    case ValveColumns.P2: return !sizable || d.FreeSide != ValveFreeSide.Outlet;
                    case ValveColumns.Characteristic: return !sizable || d.KeepsCharacteristic;
                    case ValveColumns.Opening:
                    case ValveColumns.Kv: return !sizable;
                }
                return false;
            };
            ShowFourDigits(t);
            t.CellChanged = ValveCellChanged;
            st.Add(new WizardInfoField { Id = ValvesTableId + "-notes", Content = ValveNotesText });
        }

        private void AddStreamsStep(WelcomeWizard w)
        {
            var st = w.AddStep(L10n.T("Streams"),
                L10n.T("Each stream holds either its pressure or its flow, and the network calculates the other. A feed holds its flow, and the unit it enters calculates its pressure. A product holds its pressure, and the unit it leaves calculates its flow. The table lists the feeds, the products, and the streams in between that hold their flow."));
            st.IsVisible = () => _done ? _streamsShownAtFinish : _streams.Count > 0;
            var t = st.Add(new WizardTableField { Id = StreamsTableId, CanAddRows = false });
            t.AddColumn("apply", L10n.T("Apply"), WizardColumnKind.Check).Weight = 0.5;
            t.AddColumn("severity", "", WizardColumnKind.Severity).Weight = 0.3;
            ReadOnlyColumn(t.AddColumn("stream", L10n.T("Stream")), 1.0);
            ReadOnlyColumn(t.AddColumn("role", L10n.T("Role")), 0.8);
            ReadOnlyColumn(t.AddColumn("now", L10n.T("Holds now")), 0.8);
            var spec = t.AddColumn("spec", L10n.T("Should hold"), WizardColumnKind.Choice);
            spec.Choices.Add(PressureSpec);
            spec.Choices.Add(FlowSpec);
            spec.Weight = 0.9;
            ReadOnlyColumn(t.AddColumn("pressure", L10n.T("Pressure"), WizardColumnKind.Number, UnitOfMeasure.pressure), 0.9).DisplayUnit = UnitOf(UnitOfMeasure.pressure);
            ReadOnlyColumn(t.AddColumn("flow", L10n.T("Mass flow"), WizardColumnKind.Number, UnitOfMeasure.massflow), 0.9).DisplayUnit = UnitOf(UnitOfMeasure.massflow);
            ShowFourDigits(t);
            t.CellChanged = StreamCellChanged;
            st.Add(new WizardInfoField { Id = StreamsTableId + "-notes", Content = StreamNotesText });
        }

        // ---------------------------------------------------------------------------------------------------------
        // the scan

        private static string Key(SeparatorDesign d) => "sep|" + d.Holdup.Name;
        private static string PressureLoopKey(SeparatorDesign d) => "pic|" + d.Holdup.Name;
        private static string LevelLoopKey(SeparatorDesign d) => "lic|" + d.Holdup.Name;
        private static string Key(ValveDesign d) => d.IsNew ? "new-valve|" + d.Holdup.Name + "|" + d.HoldupPort.ToString(CultureInfo.InvariantCulture) : "valve|" + d.Valve.Name;
        private static string Key(StreamSpecDesign d) => "stream|" + d.Stream.Name;

        private bool Ticked(string key, bool proposed) => _designTicks.TryGetValue(key, out var v) ? v : proposed;

        /// <summary>Calculates the designs of the separators, valves and streams again, and fills their tables, keeping the ticks.</summary>
        private void RescanDesigns()
        {
            SaveDesignTicks();
            try
            {
                _valves = ValveDesigner.Propose(Flowsheet, Options);
                _separators = SeparatorDesigner.Propose(Flowsheet, _valves, Options);
                _streams = BoundaryStreams.Propose(Flowsheet)
                    .Where(s => s.Role != StreamRole.Interior || s.NeedsChange)
                    .ToList();
                BoundaryStreams.TakePressuresFromValves(_streams, _valves, ValveTicked);
            }
            catch (Exception ex)
            {
                _valves = new List<ValveDesign>();
                _separators = new List<SeparatorDesign>();
                _streams = new List<StreamSpecDesign>();
                if (ScanError == null) ScanError = L10n.T("The wizard couldn't scan the simulation: {0}", ex.Message);
            }

            _refreshing = true;
            try
            {
                var tv = Wizard.Table(ValvesTableId);
                tv.Rows.Clear();
                foreach (var d in _valves)
                {
                    var row = tv.CreateRow();
                    row[ValveColumns.Apply] = d.MassFlow > 0.0 && Ticked(Key(d), d.NeedsChange);
                    tv.Rows.Add(row);
                    FillValveRow(tv.Rows.Count - 1);
                }
                tv.RowsChanged();

                var ts = Wizard.Table(SeparatorsTableId);
                ts.Rows.Clear();
                foreach (var d in _separators)
                {
                    var row = ts.CreateRow();
                    row[SeparatorColumns.Apply] = d.LiquidMassFlow > 0.0 && Ticked(Key(d), d.ChangeGeometry);
                    row[SeparatorColumns.PressureLoop] = Ticked(PressureLoopKey(d), d.AddPressureControl);
                    row[SeparatorColumns.LevelLoop] = Ticked(LevelLoopKey(d), d.AddLevelControl);
                    ts.Rows.Add(row);
                    FillSeparatorRow(ts.Rows.Count - 1);
                }
                ts.RowsChanged();

                var tt = Wizard.Table(StreamsTableId);
                tt.Rows.Clear();
                foreach (var d in _streams)
                {
                    var row = tt.CreateRow();
                    row[StreamColumns.Apply] = Ticked(Key(d), d.NeedsChange);
                    tt.Rows.Add(row);
                    FillStreamRow(tt.Rows.Count - 1);
                }
                tt.RowsChanged();
            }
            finally { _refreshing = false; }
        }

        /// <summary>Keeps the ticks of the design tables, so that a new scan keeps them.</summary>
        private void SaveDesignTicks()
        {
            if (Wizard == null) return;
            var ts = Wizard.Table(SeparatorsTableId);
            for (int r = 0; r < _separators.Count && r < ts.Rows.Count; r++)
            {
                _designTicks[Key(_separators[r])] = ts.IsChecked(r, SeparatorColumns.Apply);
                _designTicks[PressureLoopKey(_separators[r])] = ts.IsChecked(r, SeparatorColumns.PressureLoop);
                _designTicks[LevelLoopKey(_separators[r])] = ts.IsChecked(r, SeparatorColumns.LevelLoop);
            }
            var tv = Wizard.Table(ValvesTableId);
            for (int r = 0; r < _valves.Count && r < tv.Rows.Count; r++) _designTicks[Key(_valves[r])] = tv.IsChecked(r, ValveColumns.Apply);
            var tt = Wizard.Table(StreamsTableId);
            for (int r = 0; r < _streams.Count && r < tt.Rows.Count; r++) _designTicks[Key(_streams[r])] = tt.IsChecked(r, StreamColumns.Apply);
        }

        // ---------------------------------------------------------------------------------------------------------
        // the rows

        private static double Cell(object[] row, int column)
        {
            var v = row[column];
            if (v is double d) return d;
            if (v is string s && double.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out var p)) return p;
            return double.NaN;
        }

        private static string SeverityKey(DynamicsIssueSeverity severity, bool warn) =>
            severity == DynamicsIssueSeverity.Blocker ? "error" : warn || severity == DynamicsIssueSeverity.Warning ? "warning" : "info";

        private void FillSeparatorRow(int r)
        {
            var d = _separators[r];
            var row = Wizard.Table(SeparatorsTableId).Rows[r];
            row[SeparatorColumns.Severity] = SeverityKey(d.Severity, false);
            row[SeparatorColumns.Vessel] = d.Tag;
            row[SeparatorColumns.Orientation] = d.Orientation == VesselOrientation.Horizontal ? Horizontal : Vertical;
            row[SeparatorColumns.Diameter] = d.Diameter;
            row[SeparatorColumns.Length] = d.Length;
            row[SeparatorColumns.Level] = 100.0 * d.LevelFraction;
            row[SeparatorColumns.Residence] = d.LiquidResidenceSeconds;
            row[SeparatorColumns.GasLoad] = d.GasLoadPct;
            if (!LoopPossible(d, 0)) row[SeparatorColumns.PressureLoop] = false;
            if (!LoopPossible(d, d.IsTank ? 0 : 1)) row[SeparatorColumns.LevelLoop] = false;
        }

        /// <summary>The notes under the separators table, one line per vessel.</summary>
        private string SeparatorNotesText()
        {
            var t = Wizard.Table(SeparatorsTableId);
            return string.Join(Environment.NewLine, _separators.Select((d, r) =>
                "\u2022 " + L10n.T("{0}: {1}", d.Tag, SeparatorNotes(d, r < t.Rows.Count && t.IsChecked(r, SeparatorColumns.Apply)))));
        }

        private string SeparatorNotes(SeparatorDesign d, bool resize)
        {
            var notes = new List<string> { d.Reason };
            // L10n: {0} is a volume with its unit, such as "3.6 m3".
            if (resize && d.LiquidMassFlow > 0.0) notes.Add(L10n.T("At the size in the table, the vessel holds {0}.", Show(UnitOfMeasure.volume, d.Volume)));
            // L10n: {0} is a volume with its unit, such as "3.6 m3".
            if (!resize && d.LiquidMassFlow > 0.0 && d.ChangeGeometry)
                notes.Add(L10n.T("Without the new size, the vessel keeps its present volume of {0}.", Show(UnitOfMeasure.volume, d.CurrentVolume)));
            if (d.PressureControl == LoopChoice.Exists) notes.Add(L10n.T("A controller already holds the pressure."));
            if (d.LevelControl == LoopChoice.Exists) notes.Add(L10n.T("A controller already holds the level."));
            if (d.InterfaceControl == LoopChoice.Exists) notes.Add(L10n.T("A controller already holds the interface."));
            if (d.IsThreePhase && d.InterfaceControl == LoopChoice.NotPossible)
                notes.Add(L10n.T("The heavy liquid doesn't leave through a valve, so the wizard can't build a loop for the interface between the two liquids."));
            if (d.InterfaceControl == LoopChoice.Create)
                // L10n: {0} is a height with its unit, such as "0.35 m".
                notes.Add(L10n.T("The vessel has a third outlet for the heavy liquid, so the level loop comes with an interface loop that holds the interface at {0} by moving the valve on that outlet.",
                    Show(UnitOfMeasure.distance, d.InterfaceFor(resize ? d.LevelSetpoint : LevelNow(d)))));
            if (d.PressureControl == LoopChoice.Create && !LoopPossible(d, 0))
                notes.Add(L10n.T("The pressure loop needs the valve on the gas outlet, so tick it in the Valves step."));
            if (d.LevelControl == LoopChoice.Create && !LoopPossible(d, d.IsTank ? 0 : 1))
                notes.Add(L10n.T("The level loop needs the valve on the liquid outlet, so tick it in the Valves step."));
            return string.Join(" ", notes.Where(n => !string.IsNullOrEmpty(n)));
        }

        /// <summary>True when a loop on this outlet can be built: a valve sits on it, or the valves step inserts one and it is ticked.</summary>
        private bool LoopPossible(SeparatorDesign d, int port)
        {
            var choice = port == 0 && !d.IsTank ? d.PressureControl : port == 2 ? d.InterfaceControl : d.LevelControl;
            if (choice != LoopChoice.Create) return false;
            var tv = Wizard.Table(ValvesTableId);
            for (int r = 0; r < _valves.Count && r < tv.Rows.Count; r++)
            {
                var v = _valves[r];
                if (v.IsNew && v.Holdup == d.Holdup && v.HoldupPort == port) return tv.IsChecked(r, ValveColumns.Apply);
            }
            return true;
        }

        private void FillValveRow(int r)
        {
            var d = _valves[r];
            var row = Wizard.Table(ValvesTableId).Rows[r];
            var outOfBand = d.Opening < ValveDesigner.MinimumGoodOpening || d.Opening > ValveDesigner.MaximumGoodOpening || double.IsNaN(d.Opening);
            row[ValveColumns.Severity] = SeverityKey(d.Severity, d.MassFlow > 0.0 && outOfBand);
            // L10n: a valve that the wizard inserts; {0} is its tag.
            row[ValveColumns.Valve] = d.IsNew ? L10n.T("{0} (new)", d.Tag) : d.Tag;
            row[ValveColumns.Flow] = d.MassFlow;
            row[ValveColumns.P1] = d.P1;
            row[ValveColumns.P2] = d.P2;
            row[ValveColumns.DeltaP] = d.DeltaP;
            row[ValveColumns.Characteristic] = CharacteristicName(d);
            row[ValveColumns.Opening] = d.Opening;
            row[ValveColumns.Kv] = d.Kv;
        }

        /// <summary>What the user should know about a valve: why it changes, or what is wrong with the values in its row.</summary>
        private static string ValveNote(ValveDesign d)
        {
            var outOfBand = d.Opening < ValveDesigner.MinimumGoodOpening || d.Opening > ValveDesigner.MaximumGoodOpening || double.IsNaN(d.Opening);
            if (d.MassFlow > 0.0 && double.IsPositiveInfinity(d.Opening))
                return L10n.T("This flow coefficient can't pass the flow even with the valve wide open.");
            if (d.MassFlow > 0.0 && outOfBand)
                return L10n.T("At {0} % open the valve has little room to move one way. Aim between {1} and {2} %.",
                    FlowsheetTopology.Round(d.Opening), FlowsheetTopology.Round(ValveDesigner.MinimumGoodOpening), FlowsheetTopology.Round(ValveDesigner.MaximumGoodOpening));
            return d.Reason;
        }

        /// <summary>True when the row of the valve is ticked, or when the table doesn't have the row yet.</summary>
        private bool ValveTicked(ValveDesign d)
        {
            var i = _valves.IndexOf(d);
            var t = Wizard?.Table(ValvesTableId);
            if (t == null || i < 0 || i >= t.Rows.Count) return Ticked(Key(d), d.NeedsChange);
            return t.IsChecked(i, ValveColumns.Apply);
        }

        /// <summary>The notes under the valves table, one line per valve.</summary>
        private string ValveNotesText() =>
            // L10n: a note under the Valves table; {0} is the valve's tag, {1} what it does, such as "liquid outlet of V-01", and {2} the note.
            string.Join(Environment.NewLine, _valves.Select(d => "\u2022 " + L10n.T("{0}, {1}: {2}", d.Tag, Service(d), ValveNote(d))));

        /// <summary>The notes under the streams table: the streams that change, one line each.</summary>
        private string StreamNotesText()
        {
            var lines = _streams.Where(d => d.NeedsChange).Select(d => "\u2022 " + L10n.T("{0}: {1}", d.Tag, d.Reason)).ToList();
            return lines.Count == 0 ? L10n.T("Each stream in the table already holds what it should.") : string.Join(Environment.NewLine, lines);
        }

        private static string Service(ValveDesign d)
        {
            var holdup = d.Holdup?.GraphicObject?.Tag ?? "";
            switch (d.Role)
            {
                // L10n: what a valve does, after its tag in the notes of the Valves step; {0} is the tag of the separator or tank.
                case ValveRole.LiquidDrain: return L10n.T("liquid outlet of {0}", holdup);
                // L10n: what a valve does, after its tag in the notes of the Valves step; {0} is the tag of the separator.
                case ValveRole.GasOutlet: return L10n.T("gas outlet of {0}", holdup);
                // L10n: what a valve does, after its tag in the notes of the Valves step.
                case ValveRole.Feed: return L10n.T("on a feed");
                // L10n: what a valve does, after its tag in the notes of the Valves step.
                case ValveRole.Product: return L10n.T("on a product");
                // L10n: what a valve does, after its tag in the notes of the Valves step.
                default: return L10n.T("between two units");
            }
        }

        private static string CharacteristicName(ValveDesign d)
        {
            switch (d.Characteristic)
            {
                case Valve.OpeningKvRelationshipType.Linear: return Linear;
                case Valve.OpeningKvRelationshipType.EqualPercentage: return EqualPercentage;
                case Valve.OpeningKvRelationshipType.QuickOpening: return QuickOpening;
                case Valve.OpeningKvRelationshipType.DataTable: return DataTable;
                default: return Expression;
            }
        }

        private void FillStreamRow(int r)
        {
            var d = _streams[r];
            var row = Wizard.Table(StreamsTableId).Rows[r];
            row[StreamColumns.Severity] = d.NeedsChange ? "warning" : "info";
            row[StreamColumns.Stream] = d.Tag;
            row[StreamColumns.Role] = d.Role == StreamRole.Feed ? L10n.T("Feed") : d.Role == StreamRole.Product ? L10n.T("Product") : L10n.T("Between two units");
            row[StreamColumns.Now] = d.Current == DynEnums.DynamicsSpecType.Flow ? FlowSpec : PressureSpec;
            row[StreamColumns.Spec] = d.Spec == DynEnums.DynamicsSpecType.Flow ? FlowSpec : PressureSpec;
            row[StreamColumns.Pressure] = d.Pressure;
            row[StreamColumns.Flow] = d.MassFlow;
        }

        // ---------------------------------------------------------------------------------------------------------
        // live recalculation

        private void SeparatorCellChanged(int r, int c)
        {
            if (_refreshing || r < 0 || r >= _separators.Count) return;
            var t = Wizard.Table(SeparatorsTableId);
            var row = t.Rows[r];
            var d = _separators[r];
            var v = Cell(row, c);
            switch (c)
            {
                case SeparatorColumns.Orientation:
                    var o = Equals(row[c], Horizontal) ? VesselOrientation.Horizontal : VesselOrientation.Vertical;
                    if (!d.IsTank && o != d.Orientation)
                    {
                        d.Orientation = o;
                        SeparatorDesigner.Size(d);
                    }
                    break;
                case SeparatorColumns.Diameter:
                    if (v > 0.0) d.Diameter = v;
                    break;
                case SeparatorColumns.Length:
                    if (v > 0.0) d.Length = v;
                    break;
                case SeparatorColumns.Level:
                    if (v >= 5.0 && v <= 95.0) d.LevelFraction = v / 100.0;
                    break;
                case SeparatorColumns.Apply:
                    break;
                default:
                    return;
            }
            // a size the user typed is one the user wants
            if (c != SeparatorColumns.Apply) row[SeparatorColumns.Apply] = true;
            _refreshing = true;
            try { FillSeparatorRow(r); }
            finally { _refreshing = false; }
            t.RowsChanged();
        }

        private void ValveCellChanged(int r, int c)
        {
            if (_refreshing || r < 0 || r >= _valves.Count) return;
            var t = Wizard.Table(ValvesTableId);
            var row = t.Rows[r];
            var d = _valves[r];
            var v = Cell(row, c);
            switch (c)
            {
                case ValveColumns.P1:
                    if (v > d.P2) { d.P1 = v; ValveDesigner.Size(d); }
                    break;
                case ValveColumns.P2:
                    if (v >= 0.0 && v < d.P1) { d.P2 = v; ValveDesigner.Size(d); }
                    break;
                case ValveColumns.Characteristic:
                    var name = row[c] as string;
                    if (!d.KeepsCharacteristic)
                    {
                        if (name == Linear) d.Characteristic = Valve.OpeningKvRelationshipType.Linear;
                        else if (name == EqualPercentage) d.Characteristic = Valve.OpeningKvRelationshipType.EqualPercentage;
                        else if (name == QuickOpening) d.Characteristic = Valve.OpeningKvRelationshipType.QuickOpening;
                        ValveDesigner.Size(d);
                    }
                    break;
                case ValveColumns.Opening:
                    if (v > 0.0 && v <= 100.0) { d.Opening = v; ValveDesigner.Size(d); }
                    break;
                case ValveColumns.Kv:
                    if (v > 0.0) { d.Kv = v; ValveDesigner.UpdateOpening(d); }
                    break;
                case ValveColumns.Apply:
                    break;
                default:
                    return;
            }
            if (c != ValveColumns.Apply) row[ValveColumns.Apply] = true;
            _refreshing = true;
            try
            {
                FillValveRow(r);
                // a product takes the outlet pressure of its valve, and a loop needs its valve
                BoundaryStreams.TakePressuresFromValves(_streams, _valves, ValveTicked);
                for (int i = 0; i < _streams.Count; i++) FillStreamRow(i);
                for (int i = 0; i < _separators.Count; i++) FillSeparatorRow(i);
            }
            finally { _refreshing = false; }
            t.RowsChanged();
            Wizard.Table(StreamsTableId).RowsChanged();
            Wizard.Table(SeparatorsTableId).RowsChanged();
        }

        private void StreamCellChanged(int r, int c)
        {
            if (_refreshing || r < 0 || r >= _streams.Count || c != StreamColumns.Spec) return;
            var t = Wizard.Table(StreamsTableId);
            var row = t.Rows[r];
            var d = _streams[r];
            d.Spec = Equals(row[c], FlowSpec) ? DynEnums.DynamicsSpecType.Flow : DynEnums.DynamicsSpecType.Pressure;
            row[StreamColumns.Apply] = d.NeedsChange;
            _refreshing = true;
            try { FillStreamRow(r); }
            finally { _refreshing = false; }
            t.RowsChanged();
        }

        // ---------------------------------------------------------------------------------------------------------
        // the texts

        private string Show(UnitOfMeasure kind, double si) => FlowsheetTopology.Show(Flowsheet, kind, si);

        private string Describe(SeparatorDesign d)
        {
            if (d.IsTank)
                return L10n.T("{0}: {1} wide and {2} high, normal level {3}", d.Tag, Show(UnitOfMeasure.distance, d.Diameter), Show(UnitOfMeasure.distance, d.Length), Show(UnitOfMeasure.distance, d.LevelSetpoint));
            return d.Orientation == VesselOrientation.Horizontal
                ? L10n.T("{0}: horizontal, {1} wide and {2} long, normal level {3}", d.Tag, Show(UnitOfMeasure.distance, d.Diameter), Show(UnitOfMeasure.distance, d.Length), Show(UnitOfMeasure.distance, d.LevelSetpoint))
                : L10n.T("{0}: vertical, {1} wide and {2} high, normal level {3}", d.Tag, Show(UnitOfMeasure.distance, d.Diameter), Show(UnitOfMeasure.distance, d.Length), Show(UnitOfMeasure.distance, d.LevelSetpoint));
        }

        private string Describe(ValveDesign d)
        {
            var text = L10n.T("{0}: Kv = {1} at {2} % open, {3}, drop of {4}", d.Tag, FlowsheetTopology.Round(d.Kv), FlowsheetTopology.Round(d.Opening),
                CharacteristicName(d).ToLower(CultureInfo.CurrentCulture), Show(UnitOfMeasure.deltaP, d.DeltaP));
            return d.IsNew ? L10n.T("{0} (new, on {1})", text, d.Inlet?.GraphicObject?.Tag ?? "") : text;
        }

        private string Describe(StreamSpecDesign d) =>
            d.Spec == DynEnums.DynamicsSpecType.Flow ? L10n.T("{0}: holds its flow", d.Tag) : L10n.T("{0}: holds its pressure", d.Tag);

        /// <summary>The ticked rows of the design tables, one line each.</summary>
        private List<string> ChosenDesigns()
        {
            var lines = new List<string>();
            var ts = Wizard.Table(SeparatorsTableId);
            for (int r = 0; r < _separators.Count && r < ts.Rows.Count; r++)
            {
                var d = _separators[r];
                if (ts.IsChecked(r, SeparatorColumns.Apply)) lines.Add(Describe(d));
                if (ts.IsChecked(r, SeparatorColumns.PressureLoop))
                    lines.Add(L10n.T("{0}: a pressure loop holds {1}", d.Tag, Show(UnitOfMeasure.pressure, d.Pressure)));
                if (ts.IsChecked(r, SeparatorColumns.LevelLoop))
                {
                    var level = ts.IsChecked(r, SeparatorColumns.Apply) ? d.LevelSetpoint : LevelNow(d);
                    lines.Add(L10n.T("{0}: a level loop holds {1}", d.Tag, Show(UnitOfMeasure.distance, level)));
                    if (d.InterfaceControl == LoopChoice.Create && LoopPossible(d, 2))
                        lines.Add(L10n.T("{0}: an interface loop holds {1}", d.Tag, Show(UnitOfMeasure.distance, d.InterfaceFor(level))));
                }
            }
            var tv = Wizard.Table(ValvesTableId);
            for (int r = 0; r < _valves.Count && r < tv.Rows.Count; r++)
                if (tv.IsChecked(r, ValveColumns.Apply)) lines.Add(Describe(_valves[r]));
            var tt = Wizard.Table(StreamsTableId);
            for (int r = 0; r < _streams.Count && r < tt.Rows.Count; r++)
                if (tt.IsChecked(r, StreamColumns.Apply)) lines.Add(Describe(_streams[r]));
            return lines;
        }

        private static double LevelNow(SeparatorDesign d) => d.CurrentLevel > 0.0 ? d.CurrentLevel : d.LevelFraction * d.CurrentHeight;

        private string SolveText()
        {
            if (!Resolved) return "";
            return SolveError == null
                ? L10n.T("The wizard solved the simulation again at steady state, so the dynamic run starts from the new operating point.")
                : L10n.T("The steady state didn't converge after the changes: {0}", SolveError);
        }

        // ---------------------------------------------------------------------------------------------------------
        // Finish

        /// <summary>
        /// Applies the ticked rows of the design tables: the separators first, then the valves (the new ones are
        /// inserted), the streams, and the loops last, because a loop needs its valve.
        /// </summary>
        private void ApplyDesigns()
        {
            SaveDesignTicks();
            var ts = Wizard.Table(SeparatorsTableId);
            var tv = Wizard.Table(ValvesTableId);
            var tt = Wizard.Table(StreamsTableId);

            for (int r = 0; r < _separators.Count && r < ts.Rows.Count; r++)
            {
                if (!ts.IsChecked(r, SeparatorColumns.Apply)) continue;
                var d = _separators[r];
                try
                {
                    SeparatorDesigner.ApplyGeometry(d);
                    _applied.Add(Describe(d));
                }
                catch (Exception ex) { _failures.Add(L10n.T("{0}: {1}", d.Tag, ex.Message)); }
            }
            for (int r = 0; r < _valves.Count && r < tv.Rows.Count; r++)
            {
                if (!tv.IsChecked(r, ValveColumns.Apply)) continue;
                var d = _valves[r];
                try
                {
                    ValveDesigner.Apply(Flowsheet, d);
                    _appliedValves.Add(d);
                    _applied.Add(Describe(d));
                }
                catch (Exception ex) { _failures.Add(L10n.T("{0}: {1}", d.Tag, ex.Message)); }
            }
            for (int r = 0; r < _streams.Count && r < tt.Rows.Count; r++)
            {
                if (!tt.IsChecked(r, StreamColumns.Apply)) continue;
                var d = _streams[r];
                try
                {
                    BoundaryStreams.Apply(d);
                    _applied.Add(Describe(d));
                }
                catch (Exception ex) { _failures.Add(L10n.T("{0}: {1}", d.Tag, ex.Message)); }
            }
            for (int r = 0; r < _separators.Count && r < ts.Rows.Count; r++)
            {
                var d = _separators[r];
                d.AddPressureControl = ts.IsChecked(r, SeparatorColumns.PressureLoop);
                d.AddLevelControl = ts.IsChecked(r, SeparatorColumns.LevelLoop);
                if (!d.AddPressureControl && !d.AddLevelControl) continue;
                if (!ts.IsChecked(r, SeparatorColumns.Apply)) d.ChangeGeometry = false;
                try
                {
                    foreach (var pid in SeparatorDesigner.ApplyLoops(Flowsheet, d, Options.IntegrationStep.TotalSeconds))
                    {
                        var tag = pid.GraphicObject?.Tag ?? pid.Name;
                        var valve = pid.ManipulatedObjectData?.Name ?? "";
                        var property = pid.ControlledObjectData.PropertyName;
                        _applied.Add(property == "Operating Pressure"
                            ? L10n.T("{0}: holds the pressure of {1} by moving {2}", tag, d.Tag, valve)
                            : property == "Interface Level"
                                ? L10n.T("{0}: holds the interface of {1} by moving {2}", tag, d.Tag, valve)
                                : L10n.T("{0}: holds the level of {1} by moving {2}", tag, d.Tag, valve));
                    }
                }
                catch (Exception ex) { _failures.Add(L10n.T("{0}: {1}", d.Tag, ex.Message)); }
            }
        }

        /// <summary>Solves the simulation at steady state, so that the dynamic run starts from the operating point of the new valves.</summary>
        private async Task ResolveAsync(IProgress<WizardProgress> progress)
        {
            Resolved = true;
            SolveError = null;
            progress?.Report(new WizardProgress(double.NaN, L10n.T("Solving the simulation at steady state...")));
            await Task.Yield();
            // the valves of the design solve at their design drops, so that the feeds, the vessels and the products
            // keep the pressures of the design: when the flow through a valve is choked (a liquid at its bubble point
            // chokes after a small drop), a Kv mode at steady state stops at the pressure where the flow chokes, and
            // that pressure isn't the pressure of the product
            var modes = new List<(DWSIM.UnitOperations.UnitOperations.Valve Valve, DWSIM.UnitOperations.UnitOperations.Valve.CalculationMode Mode)>();
            foreach (var d in _appliedValves)
            {
                if (d.Valve == null || !(d.DeltaP > 0.0)) continue;
                modes.Add((d.Valve, d.Valve.CalcMode));
                d.Valve.CalcMode = DWSIM.UnitOperations.UnitOperations.Valve.CalculationMode.DeltaP;
                d.Valve.DeltaP = d.DeltaP;
            }
            try
            {
                Flowsheet.ResetCalculationStatus();
                var errors = Flowsheet.RequestCalculationAndWait();
                if (errors != null && errors.Count > 0)
                {
                    var first = errors[0];
                    while (first.InnerException != null) first = first.InnerException;
                    SolveError = first.Message;
                }
            }
            catch (Exception ex)
            {
                SolveError = ex.Message;
            }
            finally
            {
                foreach (var (valve, mode) in modes) valve.CalcMode = mode;
                _appliedValves.Clear();
            }
        }

        /// <summary>Drops the designs and their ticks, so that the scan after Finish shows the new state as it is.</summary>
        /// <summary>
        /// If the schedule starts from a stored state, that state comes from before the design changed the simulation,
        /// so the run would load it and undo the changes. The schedule starts from the current state instead, and the
        /// stored state stays in the simulation.
        /// </summary>
        private void StartFromCurrentState()
        {
            try
            {
                var schedule = IntegratorRunner.ResolveSchedule(Flowsheet, null);
                if (schedule == null || schedule.UseCurrentStateAsInitial) return;
                var id = schedule.InitialFlowsheetStateID;
                if (string.IsNullOrEmpty(id) || !Flowsheet.StoredSolutions.ContainsKey(id)) return;
                schedule.UseCurrentStateAsInitial = true;
                // L10n: a line of the list of changes; {0} is the name of a dynamics schedule and {1} the name of the flowsheet state that it loaded at the start of a run.
                _applied.Add(L10n.T("{0}: starts from the current state, because the stored state {1} comes from before the changes", schedule.Description, id));
            }
            catch { }
        }

        private void ForgetDesigns()
        {
            _designTicks.Clear();
            _separators.Clear();
            _valves.Clear();
            _streams.Clear();
        }

        private void KeepDesignStepsAtFinish()
        {
            _separatorsShownAtFinish = _separators.Count > 0;
            _valvesShownAtFinish = _valves.Count > 0;
            _streamsShownAtFinish = _streams.Count > 0;
        }
    }
}
