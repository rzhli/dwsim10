//    The wizards of the welcome screen cards: the steps, the checks and the flowsheets they build, without any interface.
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
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DWSIM.Automation.DynamicRunner;
using DWSIM.Automation.DynamicRunner.Depressurization;
using DWSIM.GlobalSettings;
using DWSIM.Interfaces;
using DWSIM.SharedClasses.Welcome;
using NUnit.Framework;

namespace DWSIM.Engine.SmokeTests
{
    [TestFixture]
    public class WelcomeWizardTests
    {
        /// <summary>A context without an interface: it records what the handler asked for.</summary>
        private sealed class FakeContext : IWelcomeContext
        {
            public IFlowsheet Active;
            public List<string> Recent = new List<string>();
            public string Host => "test";
            public object MainWindow => null;
            public IFlowsheet ActiveFlowsheet => Active;
            public IList<string> RecentFiles => Recent;
            public Task<IFlowsheet> NewFlowsheetAsync() => Task.FromResult<IFlowsheet>(NewFlowsheet());
            public Task<IFlowsheet> OpenFlowsheetAsync(string path) => Task.FromResult<IFlowsheet>(null);
            public Task<string> PickSimulationFileAsync() => Task.FromResult<string>(null);
            public Task<bool> RunWizardAsync(WelcomeWizard wizard) => Task.FromResult(true);
            public Task ShowMessageAsync(string text, bool isError) => Task.CompletedTask;
            public void ShowExamples(string study) { }
            public Task ShowDynamicsWizardAsync(IFlowsheet flowsheet) => Task.CompletedTask;
        }

        private static DWSIM.DynamicRunner.Flowsheet NewFlowsheet()
        {
            var fs = new DWSIM.DynamicRunner.Flowsheet(null, null);
            fs.Init();
            return fs;
        }

        [OneTimeSetUp]
        public void Setup()
        {
            Settings.AutomationMode = true;
            Settings.InspectorEnabled = false;
            Settings.CultureInfo = "en";
            FlowsheetBase.FlowsheetBase.AddPropPacks();
        }

        private static List<WizardStep> Visible(WelcomeWizard w) => w.Steps.Where(s => s.Visible()).ToList();

        [Test]
        public void FlowsheetSourceListsTheOpenSimulationAndTheRecentFiles()
        {
            var tmp = Path.Combine(Path.GetTempPath(), "dwsim-welcome-" + Guid.NewGuid().ToString("N") + ".dwxmz");
            File.WriteAllText(tmp, "");
            try
            {
                var ctx = new FakeContext { Active = NewFlowsheet() };
                ctx.Recent.Add(tmp);
                ctx.Recent.Add(Path.Combine(Path.GetTempPath(), "this file doesn't exist.dwxmz"));
                var w = new WelcomeWizard();
                var choice = WelcomeFlowsheetSource.Add(w.AddStep("s"), ctx, "New");
                Assert.That(choice.Options.Select(o => o.Value).ToArray(), Is.EqualTo(new[] { WelcomeFlowsheetSource.ActiveValue, WelcomeFlowsheetSource.RecentPrefix + tmp, WelcomeFlowsheetSource.FileValue, WelcomeFlowsheetSource.NewValue }));
                Assert.That(choice.Value, Is.EqualTo(WelcomeFlowsheetSource.ActiveValue));
                Assert.That(w.Field(WelcomeFlowsheetSource.FileFieldId).Visible(), Is.False);

                choice.Value = WelcomeFlowsheetSource.FileValue;
                Assert.That(w.Field(WelcomeFlowsheetSource.FileFieldId).Visible(), Is.True);
                Assert.That(w.Steps[0].Check(), Is.Not.Null, "an empty file field must stop the step");
                ((WizardFileField)w.Field(WelcomeFlowsheetSource.FileFieldId)).Value = tmp;
                Assert.That(w.Steps[0].Check(), Is.Null);
                Assert.That(WelcomeFlowsheetSource.SelectedPath(w), Is.EqualTo(tmp));

                choice.Value = WelcomeFlowsheetSource.RecentPrefix + tmp;
                Assert.That(WelcomeFlowsheetSource.SelectedPath(w), Is.EqualTo(tmp));
                Assert.That(WelcomeFlowsheetSource.Validate(w), Is.Null);
            }
            finally { File.Delete(tmp); }
        }

        [Test]
        public void DynamicWizardEndsOnTheFirstStepForAnExample()
        {
            var ctx = new FakeContext();
            var w = DynamicSimulationWizard.Create(ctx);
            Assert.That(Visible(w).Count, Is.EqualTo(2));
            ((WizardChoiceField)w.Field(WelcomeFlowsheetSource.FieldId)).Value = DynamicSimulationWizard.ExampleValue;
            Assert.That(Visible(w).Count, Is.EqualTo(1));
            Assert.That(DynamicSimulationWizard.StartsFromExample(w), Is.True);
        }

        [Test]
        public void AssistantWizardKeepsTheDescription()
        {
            var w = AssistantWizard.Create();
            var text = (WizardTextField)w.Field(AssistantWizard.DescriptionId);
            Assert.That(text.Examples.Count, Is.GreaterThan(0));
            text.Value = "  " + text.Examples[0] + "  ";
            Assert.That(AssistantWizard.Description(w), Is.EqualTo(text.Examples[0]));
        }

        [Test]
        public void DepressurizationChecksTheVesselAndTheTarget()
        {
            var w = DepressurizationWizard.Create(new FakeContext());
            Assert.That(Visible(w).Count, Is.EqualTo(4));
            Assert.That(w.Steps[1].Check(), Is.Null, "the defaults are valid");
            ((WizardNumberField)w.Field(DepressurizationWizard.DiameterId)).Value = 0;
            Assert.That(w.Steps[1].Check(), Is.Not.Null);
            ((WizardNumberField)w.Field(DepressurizationWizard.DiameterId)).Value = 2;

            Assert.That(w.Steps[2].Check(), Is.Null);
            ((WizardNumberField)w.Field(DepressurizationWizard.BackPressureId)).Value = 80e5;
            Assert.That(w.Steps[2].Check(), Is.Not.Null, "a back pressure above the initial pressure must stop the step");
            ((WizardNumberField)w.Field(DepressurizationWizard.BackPressureId)).Value = 101325;

            ((WizardChoiceField)w.Field(DepressurizationWizard.TargetId)).Value = "half";
            Assert.That(w.Field(DepressurizationWizard.DesignPressureId).Visible(), Is.True);
            Assert.That(DepressurizationWizard.TargetPressure(w), Is.EqualTo(0.5 * 80e5 + 101325).Within(1e-6));
            ((WizardChoiceField)w.Field(DepressurizationWizard.TargetId)).Value = "none";
            Assert.That(w.Field(DepressurizationWizard.TargetTimeId).Visible(), Is.False);
            Assert.That(DepressurizationWizard.Summary(w, new FakeContext()), Does.Contain("Lean natural gas"));
        }

        [Test]
        public void DepressurizationBuildsATypicalFluidAndRuns()
        {
            var w = DepressurizationWizard.Create(new FakeContext());
            ((WizardChoiceField)w.Field(DepressurizationWizard.FluidId)).Value = "condensate";
            ((WizardChoiceField)w.Field(DepressurizationWizard.OrientationId)).Value = "horizontal";
            ((WizardNumberField)w.Field(DepressurizationWizard.DiameterId)).Value = 1.0;
            ((WizardNumberField)w.Field(DepressurizationWizard.LengthId)).Value = 3.0;
            ((WizardNumberField)w.Field(DepressurizationWizard.PressureId)).Value = 40e5;
            ((WizardNumberField)w.Field(DepressurizationWizard.TemperatureId)).Value = 320;
            ((WizardChoiceField)w.Field(DepressurizationWizard.ScenarioId)).Value = "adiabatic";
            ((WizardNumberField)w.Field(DepressurizationWizard.OrificeId)).Value = 0.03;

            var fs = NewFlowsheet();
            var input = DepressurizationWizard.Prepare(fs, w);

            Assert.That(fs.SelectedCompounds.Count, Is.EqualTo(8));
            Assert.That(fs.PropertyPackages.Count, Is.EqualTo(1));
            var stream = (IMaterialStream)fs.SimulationObjects[input.SourceStreamName];
            Assert.That(((ISimulationObject)stream).GraphicObject.Tag, Is.EqualTo(DepressurizationWizard.StreamTag));
            Assert.That(stream.GetOverallComposition().Sum(), Is.EqualTo(1.0).Within(1e-9));
            Assert.That(input.Horizontal, Is.True);
            Assert.That(input.Diameter, Is.EqualTo(1.0));
            Assert.That(input.Length, Is.EqualTo(3.0));
            Assert.That(input.InitialPressure, Is.EqualTo(40e5));
            Assert.That(input.Mode, Is.EqualTo(DepressurizationMode.Adiabatic));
            Assert.That(input.OrificeDiameter, Is.EqualTo(0.03));
            Assert.That(input.FlowCoefficientCv, Is.EqualTo(0));
            Assert.That(input.StopAtPressure, Is.EqualTo(690e3 + 101325).Within(1e-6));

            // a short run proves that the flowsheet that the wizard built is enough for the study
            input.Duration = 20;
            input.TimeStep = 2;
            var result = DepressurizationStudy.Run(fs, input);
            Assert.That(result.Points.Count, Is.GreaterThan(1));
            Assert.That(result.Points.Last().Pressure, Is.LessThan(40e5));
        }

        [Test]
        public void DepressurizationRejectsAnUnknownCompound()
        {
            var w = DepressurizationWizard.Create(new FakeContext());
            ((WizardChoiceField)w.Field(DepressurizationWizard.FluidSourceId)).Value = DepressurizationWizard.Typed;
            var table = w.Table(DepressurizationWizard.CompositionId);
            table.Rows.Clear();
            table.Rows.Add(new object[] { "Methane", 0.5 });
            table.Rows.Add(new object[] { "Unobtainium", 0.5 });
            Assert.That(w.Steps[0].Check(), Is.Null);
            var ex = Assert.Throws<InvalidOperationException>(() => DepressurizationWizard.Prepare(NewFlowsheet(), w));
            Assert.That(ex.Message, Does.Contain("Unobtainium"));
        }

        [Test]
        public void DepressurizationFindsTheStreamOfASimulation()
        {
            var fs = NewFlowsheet();
            var name = DepressurizationWizard.AddFluid(fs, new[] { new KeyValuePair<string, double>("Methane", 1.0) }, 50e5, 300);
            fs.SimulationObjects[name].GraphicObject.Tag = "GAS-01";
            Assert.That(DepressurizationWizard.FindStream(fs, "gas-01"), Is.EqualTo(name));
            Assert.That(DepressurizationWizard.FindStream(fs, ""), Is.EqualTo(name));
            Assert.Throws<InvalidOperationException>(() => DepressurizationWizard.FindStream(fs, "GAS-02"));
        }
    }
}
