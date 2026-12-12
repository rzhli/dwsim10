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

using System.Collections.Generic;
using System.Linq;
using DWSIM.Automation.DynamicRunner.Wizards;
using DWSIM.GlobalSettings;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums;
using DWSIM.SharedClasses.ProcessCatalog;
using NUnit.Framework;

namespace DWSIM.Engine.SmokeTests
{
    [TestFixture]
    public class NewSimulationWizardTests
    {
        [OneTimeSetUp]
        public void Setup()
        {
            Settings.AutomationMode = true;
            Settings.InspectorEnabled = false;
            Settings.CultureInfo = "en";
            FlowsheetBase.FlowsheetBase.AddPropPacks();
        }

        private static DWSIM.DynamicRunner.Flowsheet NewFlowsheet()
        {
            var fs = new DWSIM.DynamicRunner.Flowsheet(null, null);
            fs.Init();
            return fs;
        }

        /// <summary>The name of a compound of the databank by its CAS number.</summary>
        private static string Name(IFlowsheet fs, string cas) =>
            fs.AvailableCompounds.Values.First(c => c.CAS_Number == cas).Name;

        private static List<ICompoundConstantProperties> Compounds(IFlowsheet fs, params string[] cas) =>
            cas.Select(x => fs.AvailableCompounds.Values.First(c => c.CAS_Number == x)).ToList();

        private const string Water = "7732-18-5";
        private const string Methane = "74-82-8";
        private const string Ethane = "74-84-0";
        private const string Hexane = "110-54-3";
        private const string Ethanol = "64-17-5";
        private const string Hydrogen = "1333-74-0";

        /// <summary>Shows a step as a window would: the step must be visible, and it runs its Entering action.</summary>
        private static WizardStep Enter(NewSimulationWizard s, int index)
        {
            var st = s.Wizard.Steps[index];
            Assert.That(st.Visible(), Is.True, st.Title);
            st.Entering?.Invoke();
            return st;
        }

        private static void Tick(NewSimulationWizard s, params string[] names)
        {
            var f = s.Wizard.Pick(NewSimulationWizard.CompoundsId);
            foreach (var n in names) f.Toggle(n);
            f.RaiseChanged();
        }

        private static void AddPackage(NewSimulationWizard s, string name)
        {
            var f = (WizardChoiceField)s.Wizard.Field(NewSimulationWizard.OtherPackageId);
            f.Value = name;
            f.RaiseChanged();
        }

        private static ProcessDefinition Process(string id, string[] compounds, string package, string units = "")
        {
            var p = new ProcessDefinition { Id = id, Name = id, Industry = "Chemicals", Description = id, UnitSystem = units };
            p.Compounds.AddRange(compounds);
            p.PropertyPackage.Name = package;
            return p;
        }

        [Test]
        public void BlankSimulationGetsTheCompoundsThePackageAndTheOptionsOnFinish()
        {
            var fs = NewFlowsheet();
            var s = NewSimulationWizard.Create(fs, processes: new List<ProcessDefinition>());
            Assert.That(s.Wizard.Choice(NewSimulationWizard.StartId), Is.EqualTo(NewSimulationWizard.Blank));
            Assert.That(s.Wizard.Steps[1].Visible(), Is.False, "the process step shows only for the catalog");

            var compounds = Enter(s, 2);
            Assert.That(compounds.Check(), Is.Not.Null, "a simulation needs a compound");
            Tick(s, Name(fs, Water), Name(fs, Ethanol));
            Assert.That(fs.SelectedCompounds.Keys, Is.EquivalentTo(new[] { Name(fs, Water), Name(fs, Ethanol) }));
            Assert.That(compounds.Check(), Is.Null);

            var packages = Enter(s, 4);
            var tiles = (WizardChoiceField)s.Wizard.Field(NewSimulationWizard.RecommendedId);
            Assert.That(tiles.Options.Select(o => o.Value), Has.Some.EqualTo("NRTL").Or.Some.EqualTo("UNIQUAC"), "ethanol and water need an activity model");
            Assert.That(packages.Check(), Is.Not.Null, "a simulation needs a property package");
            tiles.Value = tiles.Options[0].Value;
            tiles.RaiseChanged();
            AddPackage(s, "Peng-Robinson (PR)");
            Assert.That(fs.PropertyPackages.Count, Is.EqualTo(2));
            Assert.That(s.Wizard.Table(NewSimulationWizard.PackagesId).Rows.Count, Is.EqualTo(2));
            AddPackage(s, "Peng-Robinson (PR)");
            Assert.That(fs.PropertyPackages.Count, Is.EqualTo(2), "the same package isn't added twice");
            Assert.That(packages.Check(), Is.Null);

            ((WizardChoiceField)s.Wizard.Field(NewSimulationWizard.FlashId)).Value = "VLE";
            Enter(s, 5);
            var units = s.Wizard.Pick(NewSimulationWizard.UnitsId);
            Assert.That(units.Items.Count, Is.GreaterThan(1));
            units.Value = units.Items.Last().Id;
            ((WizardCheckField)s.Wizard.Field(NewSimulationWizard.SmartSolvingId)).Value = false;
            ((WizardTextField)s.Wizard.Field(NewSimulationWizard.NameId)).Value = "Ethanol dehydration";

            Assert.That(s.Wizard.Finishing(), Is.Null);
            Assert.That(s.Outcome, Is.EqualTo(NewSimulationOutcome.Finished));
            Assert.That(fs.FlowsheetOptions.SelectedUnitSystem.Name, Is.EqualTo(units.Value));
            Assert.That(fs.FlowsheetOptions.ForceObjectSolving, Is.True);
            Assert.That(fs.FlowsheetOptions.SimulationName, Is.EqualTo("Ethanol dehydration"));
            foreach (var pp in fs.PropertyPackages.Values.OfType<DWSIM.Thermodynamics.PropertyPackages.PropertyPackage>())
                Assert.That(pp.FlashSettings[FlashSetting.ForceEquilibriumCalculationType], Is.EqualTo("VLE"));
        }

        [Test]
        public void ProcessOfTheCatalogIsReplacedWhenTheUserPicksAnother()
        {
            var fs = NewFlowsheet();
            var a = Process("a", new[] { "Water", "Ethanol" }, "NRTL");
            var b = Process("b", new[] { "Methane", "Ethane" }, "Peng-Robinson (PR)");
            var s = NewSimulationWizard.Create(fs, processes: new List<ProcessDefinition> { a, b });
            var start = (WizardChoiceField)s.Wizard.Field(NewSimulationWizard.StartId);
            start.Value = NewSimulationWizard.Catalog;

            var step = Enter(s, 1);
            Assert.That(step.Check(), Is.Not.Null, "the user must pick a process");
            var pick = s.Wizard.Pick(NewSimulationWizard.ProcessId);
            pick.Value = "a";
            pick.RaiseChanged();
            Assert.That(step.Check(), Is.Null);
            Assert.That(s.AppliedProcess, Is.SameAs(a));
            Assert.That(fs.SelectedCompounds.Count, Is.EqualTo(2));
            Assert.That(fs.PropertyPackages.Values.Single().Tag, Does.Contain("NRTL"));

            Enter(s, 2);
            Assert.That(s.Wizard.Pick(NewSimulationWizard.CompoundsId).Selected.Count, Is.EqualTo(2), "the list ticks the compounds of the process");

            pick.Value = "b";
            pick.RaiseChanged();
            Assert.That(step.Check(), Is.Null);
            Assert.That(fs.SelectedCompounds.Keys, Is.EquivalentTo(new[] { Name(fs, Methane), Name(fs, Ethane) }));
            Assert.That(fs.PropertyPackages.Values.Single().Tag, Does.Contain("Peng-Robinson"));

            // going back to a blank simulation takes the process out
            start.Value = NewSimulationWizard.Blank;
            Assert.That(s.Wizard.Steps[0].Check(), Is.Null);
            Assert.That(s.AppliedProcess, Is.Null);
            Assert.That(fs.SelectedCompounds.Count, Is.EqualTo(0));
            Assert.That(fs.PropertyPackages.Count, Is.EqualTo(0));
        }

        [Test]
        public void CancelPutsTheFlowsheetBackAsItWas()
        {
            var fs = NewFlowsheet();
            var units = fs.FlowsheetOptions.SelectedUnitSystem.Name;
            var undo = fs.FlowsheetOptions.EnabledUndoRedo;
            var s = NewSimulationWizard.Create(fs, processes: new List<ProcessDefinition>());
            Enter(s, 2);
            Tick(s, Name(fs, Methane), Name(fs, Hexane));
            Enter(s, 4);
            AddPackage(s, "Peng-Robinson (PR)");
            Assert.That(fs.SelectedCompounds.Count, Is.EqualTo(2));
            Assert.That(fs.PropertyPackages.Count, Is.EqualTo(1));

            s.Wizard.Cancelled();
            Assert.That(s.Outcome, Is.EqualTo(NewSimulationOutcome.Cancelled));
            Assert.That(fs.SelectedCompounds.Count, Is.EqualTo(0));
            Assert.That(fs.PropertyPackages.Count, Is.EqualTo(0));
            Assert.That(fs.FlowsheetOptions.SelectedUnitSystem.Name, Is.EqualTo(units));
            Assert.That(fs.FlowsheetOptions.EnabledUndoRedo, Is.EqualTo(undo));
        }

        [Test]
        public void ExampleTileLeavesTheFlowsheetAsItWas()
        {
            var fs = NewFlowsheet();
            var s = NewSimulationWizard.Create(fs, processes: new List<ProcessDefinition>());
            Enter(s, 2);
            Tick(s, Name(fs, Water));
            ((WizardChoiceField)s.Wizard.Field(NewSimulationWizard.StartId)).Value = NewSimulationWizard.Example;
            Assert.That(s.Wizard.Steps.Skip(1).Any(st => st.Visible()), Is.False, "the example tile is the only step");
            Assert.That(s.Wizard.Finishing(), Is.Null);
            Assert.That(s.Outcome, Is.EqualTo(NewSimulationOutcome.ShowExamples));
            Assert.That(fs.SelectedCompounds.Count, Is.EqualTo(0));
        }

        [Test]
        public void ImportedCompoundIsTickedAndAddedToTheSimulation()
        {
            var fs = NewFlowsheet();
            var s = NewSimulationWizard.Create(fs, processes: new List<ProcessDefinition>());
            Enter(s, 2);
            var water = fs.AvailableCompounds[Name(fs, Water)];
            var copy = (ICompoundConstantProperties)((DWSIM.Thermodynamics.BaseClasses.ConstantProperties)water).Clone();
            copy.Name = "Heavy water test";
            Assert.That(s.AddCompound(copy), Is.True);
            Assert.That(fs.SelectedCompounds.ContainsKey("Heavy water test"), Is.True);
            var pick = s.Wizard.Pick(NewSimulationWizard.CompoundsId);
            Assert.That(pick.Selected, Does.Contain("Heavy water test"));
            Assert.That(pick.Item("Heavy water test"), Is.Not.Null);
            Assert.That(s.FocusedCompound, Is.SameAs(copy));
        }

        [Test]
        public void RecommenderFollowsTheRulesOfTheCompounds()
        {
            var fs = NewFlowsheet();
            var available = fs.GetAvailablePropertyPackages();

            var waterOnly = PackageRecommender.Recommend(Compounds(fs, Water), available);
            Assert.That(waterOnly[0].Package, Does.Contain("Steam Tables"));

            var gas = PackageRecommender.Recommend(Compounds(fs, Methane, Ethane), available);
            Assert.That(gas[0].Package, Is.EqualTo("Peng-Robinson (PR)"));
            Assert.That(gas.Count, Is.LessThanOrEqualTo(PackageRecommender.MaxRecommendations));

            var withWater = PackageRecommender.Recommend(Compounds(fs, Hexane, Water), available);
            Assert.That(withWater[0].Package, Is.EqualTo("Peng-Robinson (PR)"));
            Assert.That(withWater[0].NeedsVlle, Is.True);

            var heavyWithHydrogen = PackageRecommender.Recommend(Compounds(fs, Hydrogen, Hexane, "142-82-5"), available);
            Assert.That(heavyWithHydrogen[0].Package, Is.EqualTo("Grayson-Streed"));

            var polar = PackageRecommender.Recommend(Compounds(fs, Ethanol, Water), available, PackageRecommender.CountBinaryPairs);
            Assert.That(new[] { "NRTL", "UNIQUAC" }, Does.Contain(polar[0].Package));

            Assert.That(polar.Select(r => r.Package).Distinct().Count(), Is.EqualTo(polar.Count), "a package shows once");
        }
    }
}
