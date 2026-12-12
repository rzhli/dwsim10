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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using DWSIM.Automation.DynamicRunner;
using DWSIM.Automation.DynamicRunner.Setup;
using DWSIM.Automation.DynamicRunner.Wizards;
using DWSIM.Automation.FluentAPI;
using DWSIM.GlobalSettings;
using DWSIM.Interfaces;
using DWSIM.UnitOperations.SpecialOps;
using MaterialStream = DWSIM.Thermodynamics.Streams.MaterialStream;
using Tank = DWSIM.UnitOperations.UnitOperations.Tank;
using Valve = DWSIM.UnitOperations.UnitOperations.Valve;
using NUnit.Framework;

namespace DWSIM.Engine.SmokeTests
{
    /// <summary>The Dynamics wizard without a window: the scan fills the steps, and Finish applies what the user ticked.</summary>
    [TestFixture]
    public class DynamicsSetupWizardTests
    {
        [OneTimeSetUp]
        public void Setup()
        {
            Settings.AutomationMode = true;
            Settings.InspectorEnabled = false;
            Settings.CultureInfo = "en";
            FlowsheetBase.FlowsheetBase.AddPropPacks();
        }

        /// <summary>The three-phase separator of the tests: gas, oil and water go straight to products.</summary>
        private static IFlowsheet ThreePhase()
        {
            var folder = TestContext.CurrentContext.TestDirectory;
            while (folder != null && !Directory.Exists(Path.Combine(folder, "tests", "flowsheets"))) folder = Path.GetDirectoryName(folder);
            Assert.That(folder, Is.Not.Null, "could not find tests/flowsheets above the test directory");
            var fs = new DWSIM.DynamicRunner.Flowsheet(null, null);
            fs.Init();
            fs.LoadFromXML(XDocument.Load(Path.Combine(folder, "tests", "flowsheets", "ThreePhaseSeparator.dwxml")));
            Assert.That(fs.SolveFlowsheet2(), Is.Empty, "the sample did not solve");
            return fs;
        }

        /// <summary>A tank that drains through a valve, solved at steady state, without anything that dynamics needs.</summary>
        private static IFlowsheet SteadyState()
        {
            var fs = Flowsheet.Create("DynamicsWizardTest")
                .WithCompound("Water")
                .WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("feed").At(25.Celsius(), 3.Atm()).WithMassFlow(1.0.KgPerSecond());
            var outlet = fs.AddMaterialStream("tank-outlet").At(25.Celsius(), 2.Atm());
            var product = fs.AddMaterialStream("product").At(25.Celsius(), 1.Atm());
            fs.AddTank("TK-01").ConnectFeed(feed, 0).ConnectProduct(outlet, 0);
            fs.AddValve("V-01").WithCalcMode(Valve.CalculationMode.OutletPressure).ConnectFeed(outlet, 0).ConnectProduct(product, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs.Inner;
        }

        private static T Object<T>(IFlowsheet fs, string tag) where T : class =>
            fs.SimulationObjects.Values.First(o => o.GraphicObject.Tag == tag) as T;

        private static string Finish(DynamicsSetupWizard s, bool test = false)
        {
            ((WizardCheckField)s.Wizard.Field(DynamicsSetupWizard.RunTestId)).Value = test;
            return s.Wizard.FinishingAsync(null).GetAwaiter().GetResult();
        }

        [Test]
        public void ScanFillsTheStepsWithoutChangingTheSimulation()
        {
            var fs = SteadyState();
            var s = DynamicsSetupWizard.Create(fs);

            Assert.That(s.ScanError, Is.Null);
            Assert.That(s.Issues.Any(i => i.Severity == DynamicsIssueSeverity.Blocker), Is.True);
            var separators = s.Wizard.Table(DynamicsSetupWizard.SeparatorsTableId);
            Assert.That(separators.Rows.Count, Is.EqualTo(1));
            Assert.That(s.Wizard.Steps.First(st => st.Fields.Contains(separators)).Visible(), Is.True);
            Assert.That(separators.IsChecked(0, DynamicsSetupWizard.SeparatorColumns.Apply), Is.True, "a change the wizard can make starts ticked");
            Assert.That(separators.IsChecked(0, DynamicsSetupWizard.SeparatorColumns.LevelLoop), Is.True);
            var valves = s.Wizard.Table(DynamicsSetupWizard.ValvesTableId);
            Assert.That(valves.Rows.Count, Is.EqualTo(1));
            Assert.That(valves.IsChecked(0, DynamicsSetupWizard.ValveColumns.Apply), Is.True, "a valve in outlet-pressure mode needs a change");
            var streams = s.Wizard.Table(DynamicsSetupWizard.StreamsTableId);
            Assert.That(streams.Rows.Select(r => (string)r[DynamicsSetupWizard.StreamColumns.Stream]), Is.EquivalentTo(new[] { "feed", "product" }));
            // the findings that the new steps settle stay out of the tables of findings
            foreach (var category in DynamicsSetupWizard.Categories)
            {
                var t = s.Wizard.Table(DynamicsSetupWizard.TableId(category));
                Assert.That(t.Rows.Select(r => (string)r[DynamicsSetupWizard.ProblemColumn]).Any(p => p.Contains("V-01")), Is.False);
            }

            Assert.That(Object<Valve>(fs, "V-01").CalcMode, Is.EqualTo(Valve.CalculationMode.OutletPressure));
            Assert.That(fs.DynamicsManager.ScheduleList.Count, Is.Zero);
            Assert.That(s.Wizard.ShowsResult(), Is.False);
        }

        [Test]
        public void FinishAppliesTheTickedChangesAndShowsTheResult()
        {
            var fs = SteadyState();
            var s = DynamicsSetupWizard.Create(fs);
            Assert.That(Finish(s), Is.Null);

            Assert.That(s.AppliedChanges.Count, Is.GreaterThan(0));
            Assert.That(s.Failures, Is.Empty);
            Assert.That(s.Issues.Where(i => i.Severity == DynamicsIssueSeverity.Blocker), Is.Empty,
                string.Join(" | ", s.Issues.Where(i => i.Severity == DynamicsIssueSeverity.Blocker)));
            Assert.That(Object<Valve>(fs, "V-01").CalcMode, Is.Not.EqualTo(Valve.CalculationMode.OutletPressure));
            Assert.That(fs.DynamicsManager.ScheduleList.Count, Is.GreaterThan(0));
            Assert.That(s.Wizard.ShowsResult(), Is.True);
            var separators = s.Wizard.Table(DynamicsSetupWizard.SeparatorsTableId);
            Assert.That(s.Wizard.Steps.First(st => st.Fields.Contains(separators)).Visible(), Is.True,
                "the step list of the result keeps the steps that the user went through");
            Assert.That(s.TestMessage, Is.Null, "the test runs only when the user asks for it");

            // the tank got a size, the valve a flow coefficient, the feed holds its flow, and a loop holds the level
            // 1 kg/s of water for 5 min at half level
            Assert.That(Object<Tank>(fs, "TK-01").Volume, Is.InRange(0.6, 0.7));
            Assert.That(Object<Valve>(fs, "V-01").CalcMode, Is.EqualTo(Valve.CalculationMode.Kv_General));
            Assert.That(Object<IMaterialStream>(fs, "feed") is ISimulationObject feed && feed.DynamicsSpec == DWSIM.Interfaces.Enums.Dynamics.DynamicsSpecType.Flow, Is.True);
            Assert.That(fs.SimulationObjects.Values.OfType<PIDController>().Count(), Is.EqualTo(1));
            Assert.That(s.Resolved, Is.True, "Finish solves the steady state again");
            Assert.That(s.SolveError, Is.Null);
        }

        [Test]
        public void UntickedChangesAreLeftAlone()
        {
            var fs = SteadyState();
            var s = DynamicsSetupWizard.Create(fs);
            s.Wizard.Table(DynamicsSetupWizard.ValvesTableId).CheckAll(DynamicsSetupWizard.ValveColumns.Apply, false);
            var separators = s.Wizard.Table(DynamicsSetupWizard.SeparatorsTableId);
            separators.CheckAll(DynamicsSetupWizard.SeparatorColumns.Apply, false);
            separators.CheckAll(DynamicsSetupWizard.SeparatorColumns.LevelLoop, false);
            var volume = Object<Tank>(fs, "TK-01").Volume;
            Finish(s);

            Assert.That(Object<Valve>(fs, "V-01").CalcMode, Is.EqualTo(Valve.CalculationMode.OutletPressure));
            Assert.That(Object<Tank>(fs, "TK-01").Volume, Is.EqualTo(volume));
            Assert.That(fs.SimulationObjects.Values.OfType<PIDController>(), Is.Empty);
            Assert.That(s.Valves.Single().NeedsChange, Is.True, "the scan after Finish still proposes the change");
        }

        [Test]
        public void ValueTheUserTypedWinsOverTheSuggestion()
        {
            var fs = SteadyState();
            var s = DynamicsSetupWizard.Create(fs);
            var t = s.Wizard.Table(DynamicsSetupWizard.SeparatorsTableId);
            Assert.That(t.IsReadOnly(0, DynamicsSetupWizard.SeparatorColumns.Diameter), Is.False);
            // what the window does when the user types a value: the cell gets it, then the table hears of it
            t.Rows[0][DynamicsSetupWizard.SeparatorColumns.Diameter] = 2.0;
            t.RaiseCellChanged(0, DynamicsSetupWizard.SeparatorColumns.Diameter);
            t.Rows[0][DynamicsSetupWizard.SeparatorColumns.Length] = 3.0;
            t.RaiseCellChanged(0, DynamicsSetupWizard.SeparatorColumns.Length);
            var volume = Math.PI * 2.0 * 2.0 / 4.0 * 3.0;
            Assert.That(s.Separators.Single().Volume, Is.EqualTo(volume).Within(1e-9), "the table calculates the volume again");
            Finish(s);

            Assert.That(Object<Tank>(fs, "TK-01").Volume, Is.EqualTo(volume).Within(1e-9));
        }

        [Test]
        public void TheValvesTableCalculatesAgainWhenTheUserTypes()
        {
            var fs = SteadyState();
            var s = DynamicsSetupWizard.Create(fs);
            var t = s.Wizard.Table(DynamicsSetupWizard.ValvesTableId);
            var d = s.Valves.Single();
            Assert.That(d.Characteristic, Is.EqualTo(Valve.OpeningKvRelationshipType.Linear));
            var kv = (double)t.Rows[0][DynamicsSetupWizard.ValveColumns.Kv];

            // a linear valve sized to pass the flow at 25 % open is twice as large
            t.Rows[0][DynamicsSetupWizard.ValveColumns.Opening] = 25.0;
            t.RaiseCellChanged(0, DynamicsSetupWizard.ValveColumns.Opening);
            Assert.That((double)t.Rows[0][DynamicsSetupWizard.ValveColumns.Kv], Is.EqualTo(2.0 * kv).Within(1e-6 * kv));
            Assert.That((string)t.Rows[0][DynamicsSetupWizard.ValveColumns.Severity], Is.EqualTo("warning"), "25 % leaves little room to close");

            // a product takes the outlet pressure of its valve
            t.Rows[0][DynamicsSetupWizard.ValveColumns.P2] = 1.5e5;
            t.RaiseCellChanged(0, DynamicsSetupWizard.ValveColumns.P2);
            var streams = s.Wizard.Table(DynamicsSetupWizard.StreamsTableId);
            var product = streams.Rows.First(r => (string)r[DynamicsSetupWizard.StreamColumns.Stream] == "product");
            Assert.That((double)product[DynamicsSetupWizard.StreamColumns.Pressure], Is.EqualTo(1.5e5).Within(1e-6));
            Assert.That((double)t.Rows[0][DynamicsSetupWizard.ValveColumns.DeltaP], Is.EqualTo(d.P1 - 1.5e5).Within(1e-6));

            // unticking the valve leaves the level loop without a valve it can build on
            t.Rows[0][DynamicsSetupWizard.ValveColumns.Apply] = false;
            t.RaiseCellChanged(0, DynamicsSetupWizard.ValveColumns.Apply);
            var separators = s.Wizard.Table(DynamicsSetupWizard.SeparatorsTableId);
            Assert.That(separators.IsReadOnly(0, DynamicsSetupWizard.SeparatorColumns.LevelLoop), Is.False, "the valve exists, so the loop can still be built");

            Finish(s);
            Assert.That(Object<Valve>(fs, "V-01").CalcMode, Is.EqualTo(Valve.CalculationMode.OutletPressure));
        }

        [Test]
        public void TheWizardInsertsAValveWhereAnOutletGoesStraightToAProduct()
        {
            var fs = Flowsheet.Create("DynamicsWizardInsert")
                .WithCompound("Water")
                .WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("feed").At(25.Celsius(), 3.Atm()).WithMassFlow(2.0.KgPerSecond());
            var outlet = fs.AddMaterialStream("tank-outlet").At(25.Celsius(), 3.Atm());
            fs.AddTank("TK-02").ConnectFeed(feed, 0).ConnectProduct(outlet, 0);
            fs.AutoLayout();
            fs.Solve();
            var s = DynamicsSetupWizard.Create(fs.Inner);
            var valves = s.Wizard.Table(DynamicsSetupWizard.ValvesTableId);
            Assert.That(s.Valves.Single().IsNew, Is.True);
            Assert.That(valves.IsChecked(0, DynamicsSetupWizard.ValveColumns.Apply), Is.True);
            var separators = s.Wizard.Table(DynamicsSetupWizard.SeparatorsTableId);
            Assert.That(separators.IsChecked(0, DynamicsSetupWizard.SeparatorColumns.LevelLoop), Is.True);

            // the product leaves the new valve at the valve's outlet pressure
            var streams = s.Wizard.Table(DynamicsSetupWizard.StreamsTableId);
            var product = streams.Rows.Single(r => (string)r[DynamicsSetupWizard.StreamColumns.Stream] == "tank-outlet");
            Assert.That((double)product[DynamicsSetupWizard.StreamColumns.Pressure], Is.EqualTo(s.Valves.Single().P2).Within(1.0));
            Assert.That(s.Valves.Single().P2, Is.LessThan(3.0 * 101325.0 - 1000.0));

            // without the new valve the level loop can't be built, and the product keeps its pressure
            valves.Rows[0][DynamicsSetupWizard.ValveColumns.Apply] = false;
            valves.RaiseCellChanged(0, DynamicsSetupWizard.ValveColumns.Apply);
            Assert.That(separators.IsChecked(0, DynamicsSetupWizard.SeparatorColumns.LevelLoop), Is.False);
            Assert.That(separators.IsReadOnly(0, DynamicsSetupWizard.SeparatorColumns.LevelLoop), Is.True);
            product = streams.Rows.Single(r => (string)r[DynamicsSetupWizard.StreamColumns.Stream] == "tank-outlet");
            Assert.That((double)product[DynamicsSetupWizard.StreamColumns.Pressure], Is.EqualTo(3.0 * 101325.0).Within(1.0));

            valves.Rows[0][DynamicsSetupWizard.ValveColumns.Apply] = true;
            valves.RaiseCellChanged(0, DynamicsSetupWizard.ValveColumns.Apply);
            separators.Rows[0][DynamicsSetupWizard.SeparatorColumns.LevelLoop] = true;
            Finish(s, test: true);

            Assert.That(s.Failures, Is.Empty, string.Join(" | ", s.Failures));
            Assert.That(s.SolveError, Is.Null);
            var valve = Object<Valve>(fs.Inner, "LV-TK-02");
            Assert.That(valve, Is.Not.Null);
            Assert.That(fs.Inner.SimulationObjects.Values.OfType<PIDController>().Single().ManipulatedObjectData.ID, Is.EqualTo(valve.Name));
            Assert.That(s.TestPassed, Is.True, s.TestMessage);
        }

        [Test]
        public void ANumberColumnShowsTheDigitsItAsksFor()
        {
            var culture = System.Globalization.CultureInfo.CurrentCulture;
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
            try
            {
                var c = new WizardColumn { Kind = WizardColumnKind.Number, Digits = 4 };
                Assert.That(c.FormatNumber(13145.62), Is.EqualTo("13146"));
                Assert.That(c.FormatNumber(20.7221), Is.EqualTo("20.72"));
                Assert.That(c.FormatNumber(0.95), Is.EqualTo("0.95"));
                Assert.That(c.FormatNumber(0.0012346), Is.EqualTo("0.001235"));
                Assert.That(c.FormatNumber(0.0), Is.EqualTo("0"));
                Assert.That(c.FormatNumber(-7.24669), Is.EqualTo("-7.247"));
                Assert.That(c.FormatNumber(double.NaN), Is.EqualTo(""));
                Assert.That(new WizardColumn { Kind = WizardColumnKind.Number }.FormatNumber(20.7221), Is.EqualTo("20.7221"));
            }
            finally
            {
                System.Globalization.CultureInfo.CurrentCulture = culture;
            }
        }

        [Test]
        public void AThreePhaseSeparatorGetsAnInterfaceLoopAndHoldsAFeedStep()
        {
            var fs = ThreePhase();
            var s = DynamicsSetupWizard.Create(fs);
            var tags = s.Valves.Where(v => v.IsNew).Select(v => v.Tag).ToList();
            Assert.That(tags.Count, Is.EqualTo(3));
            Assert.That(tags.Distinct().Count(), Is.EqualTo(3), string.Join(", ", tags));
            var sep = s.Separators.Single();
            Assert.That(sep.InterfaceControl, Is.EqualTo(LoopChoice.Create));

            Finish(s, test: true);
            Assert.That(s.Failures, Is.Empty, string.Join(" | ", s.Failures));
            Assert.That(s.SolveError, Is.Null);
            Assert.That(s.TestPassed, Is.True, s.TestMessage);

            var pids = fs.SimulationObjects.Values.OfType<PIDController>().ToList();
            Assert.That(pids.Count, Is.EqualTo(3));
            var lif = pids.Single(p => p.ControlledObjectData.PropertyName == "Interface Level");
            var boot = fs.SimulationObjects[lif.ManipulatedObjectData.ID];
            var water = fs.SimulationObjects[boot.GraphicObject.InputConnectors[0].AttachedConnector.AttachedFrom.Name];
            Assert.That(water.GraphicObject.Tag, Is.EqualTo("water"));
            var units = fs.FlowsheetOptions.SelectedUnitSystem;
            Assert.That(lif.SetPoint, Is.EqualTo(DWSIM.SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(units.distance, sep.InterfaceFor(sep.LevelSetpoint))).Within(1e-9));

            // the product of the new gas valve sits at the design outlet pressure, so the pressure loop takes its
            // tuning from the valve: the reset time is a few seconds, not twice the closed-loop time
            var pic = pids.Single(p => p.ControlledObjectData.PropertyName == "Operating Pressure");
            Assert.That(pic.Kp / pic.Ki, Is.LessThan(20.0));

            // a 20 % step in the feed: the three loops bring the pressure, the level and the interface back
            var feed = fs.SimulationObjects.Values.OfType<MaterialStream>().Single(m => m.GraphicObject.Tag == "feed");
            feed.SetMassFlow(1.2 * feed.GetMassFlow());
            var schedule = IntegratorRunner.ResolveSchedule(fs, null);
            fs.DynamicsManager.IntegratorList[schedule.CurrentIntegrator].Duration = TimeSpan.FromSeconds(300);
            fs.DynamicMode = true;
            try
            {
                var run = new IntegratorRunner(fs).Run(new IntegratorRunOptions { EnableHistorian = false });
                Assert.That(run.Exceptions, Is.Empty, string.Join(" | ", run.Exceptions.Select(e => e.Message)));
            }
            finally { fs.DynamicMode = false; }
            foreach (var p in pids)
                Assert.That(p.PVValue, Is.EqualTo(p.SetPoint).Within(0.03 * p.SetPoint), p.GraphicObject.Tag);
        }

        [Test]
        public void TheDesignSurvivesAScheduleThatStartsFromAStoredState()
        {
            var fs = SteadyState();
            fs.DynamicsManager.IntegratorList["int"] = new DWSIM.DynamicsManager.Integrator
            {
                ID = "int", Description = "Int1", IntegrationStep = TimeSpan.FromSeconds(5), Duration = TimeSpan.FromSeconds(60),
                ShouldCalculateEquilibrium = true, ShouldCalculatePressureFlow = true, ShouldCalculateControl = true
            };
            fs.DynamicsManager.ScheduleList["sch"] = new DWSIM.DynamicsManager.Schedule
            {
                ID = "sch", Description = "Sch1", CurrentIntegrator = "int", InitialFlowsheetStateID = "before", UseCurrentStateAsInitial = false
            };
            fs.DynamicsManager.CurrentSchedule = "sch";
            fs.StoredSolutions["before"] = fs.GetProcessData();

            var s = DynamicsSetupWizard.Create(fs);
            var kv = s.Valves.Single(v => v.Tag == "V-01").Kv;
            var level = s.Separators.Single().LevelSetpoint;
            Finish(s, test: true);
            Assert.That(s.TestPassed, Is.True, s.TestMessage);

            // the stored state comes from before the changes, so the schedule starts from the current state
            Assert.That(fs.DynamicsManager.ScheduleList["sch"].UseCurrentStateAsInitial, Is.True);
            Assert.That(s.AppliedChanges.Any(a => a.StartsWith("Sch1:")), Is.True, string.Join(" | ", s.AppliedChanges));
            Assert.That(fs.StoredSolutions.ContainsKey("before"), Is.True, "the stored state stays");
            // the test didn't load the old state, and it left the state it found
            var valve = Object<Valve>(fs, "V-01");
            Assert.That(valve.Kv, Is.EqualTo(kv).Within(1e-6 * kv));
            Assert.That(valve.CalcMode, Is.Not.EqualTo(Valve.CalculationMode.OutletPressure));
            Assert.That(Convert.ToDouble(Object<Tank>(fs, "TK-01").GetDynamicProperty("Liquid Level")), Is.EqualTo(level).Within(1e-6));
        }

        [Test]
        public void ATankThatKeepsItsSizeStartsAtTheLevelOfItsLoop()
        {
            var fs = SteadyState();
            var s = DynamicsSetupWizard.Create(fs);
            var separators = s.Wizard.Table(DynamicsSetupWizard.SeparatorsTableId);
            separators.Rows[0][DynamicsSetupWizard.SeparatorColumns.Apply] = false;
            separators.RaiseCellChanged(0, DynamicsSetupWizard.SeparatorColumns.Apply);
            Finish(s);

            var tank = Object<Tank>(fs, "TK-01");
            var lic = fs.SimulationObjects.Values.OfType<PIDController>().Single();
            Assert.That(Convert.ToDouble(tank.GetDynamicProperty("Liquid Level")), Is.EqualTo(lic.SetPoint).Within(1e-9));
            Assert.That(Convert.ToBoolean(tank.GetDynamicProperty("Initialize at Liquid Level")), Is.True);
            Assert.That(Convert.ToBoolean(tank.GetDynamicProperty("Reset Content")), Is.True);
        }

        [Test]
        public void TestRunsAfterFinishWhenTheUserAsksForIt()
        {
            var fs = SteadyState();
            var s = DynamicsSetupWizard.Create(fs);
            Finish(s, test: true);

            Assert.That(s.TestMessage, Is.Not.Null);
            Assert.That(s.TestPassed, Is.True, s.TestMessage);
            Assert.That(fs.DynamicMode, Is.False, "dynamic mode goes back to what it was");
        }
    }
}
