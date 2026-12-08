//    The framework of the wizards: navigation, pick lists, tables and actions, without any interface.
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
using System.Threading.Tasks;
using DWSIM.Interfaces;
using NUnit.Framework;

namespace DWSIM.Engine.SmokeTests
{
    [TestFixture]
    public class WizardFrameworkTests
    {
        /// <summary>A host that knows one action and records the calls.</summary>
        private sealed class FakeHost : IWizardActionHost
        {
            public readonly List<string> Calls = new List<string>();
            public bool Supports(string actionId) => actionId == "configure";
            public Task RunAsync(string actionId, WizardActionContext context)
            {
                Calls.Add(actionId + ":" + context.Argument);
                return Task.CompletedTask;
            }
        }

        private static (WelcomeWizard Wizard, WizardTextField Name, WizardCheckField Extra) ThreeSteps()
        {
            var w = new WelcomeWizard { Title = "Test" };
            var s1 = w.AddStep("One");
            var name = s1.Add(new WizardTextField { Id = "name", RequiredMessage = "Enter a name." });
            var extra = s1.Add(new WizardCheckField { Id = "extra" });
            var s2 = w.AddStep("Two");
            s2.IsVisible = () => extra.Value;
            w.AddStep("Three");
            return (w, name, extra);
        }

        [Test]
        public void NavigationJumpsOnlyToVisitedSteps()
        {
            var (w, name, _) = ThreeSteps();
            var nav = new WizardNavigation(w);
            nav.Enter(nav.First());
            var three = w.Steps[2];
            Assert.That(nav.CanJumpTo(three), Is.False, "a step the user didn't see doesn't take a click");
            Assert.That(nav.CanGoBack(), Is.False);
            name.Value = "Plant";
            nav.Enter(three);
            Assert.That(nav.IsLast(), Is.True);
            Assert.That(nav.Previous(), Is.SameAs(w.Steps[0]), "the hidden step is skipped");
            Assert.That(nav.CanJumpTo(w.Steps[0]), Is.True);
            string msg = null;
            Assert.That(nav.JumpTarget(w.Steps[0], ref msg), Is.SameAs(w.Steps[0]));
            Assert.That(msg, Is.Null);
        }

        [Test]
        public void JumpForwardStopsAtTheFirstStepThatFails()
        {
            var (w, name, _) = ThreeSteps();
            var nav = new WizardNavigation(w);
            name.Value = "Plant";
            nav.Enter(w.Steps[0]);
            nav.Enter(w.Steps[2]);
            nav.Enter(w.Steps[0]);
            name.Value = "";
            string msg = null;
            Assert.That(nav.JumpTarget(w.Steps[2], ref msg), Is.Null, "the current step fails, so the window stays on it");
            Assert.That(msg, Is.EqualTo("Enter a name."));
            name.Value = "Plant";
            msg = null;
            Assert.That(nav.JumpTarget(w.Steps[2], ref msg), Is.SameAs(w.Steps[2]));
            Assert.That(msg, Is.Null);
        }

        private static WizardPickField Compounds()
        {
            var f = new WizardPickField { Id = "compounds", RequiredMessage = "Pick a compound." };
            f.Columns.Add("CAS");
            f.Columns.Add("Formula");
            f.Items.Add(new WizardPickItem { Id = "1", Title = "Methane", Details = new[] { "74-82-8", "CH4" } });
            f.Items.Add(new WizardPickItem { Id = "2", Title = "Ethane", Details = new[] { "74-84-0", "C2H6" } });
            f.Items.Add(new WizardPickItem { Id = "3", Title = "Methanol", Details = new[] { "67-56-1", "CH4O" } });
            f.Items.Add(new WizardPickItem { Id = "4", Title = "Dimethyl ether", Details = new[] { "115-10-6", "C2H6O" } });
            return f;
        }

        [Test]
        public void PickListRanksTheMatches()
        {
            var f = Compounds();
            Assert.That(f.Visible("").Count, Is.EqualTo(4));
            Assert.That(f.Visible("meth").Select(i => i.Title), Is.EqualTo(new[] { "Methane", "Methanol", "Dimethyl ether" }));
            Assert.That(f.Visible("CH4").Select(i => i.Title), Is.EqualTo(new[] { "Methane", "Methanol" }), "the exact formula comes first");
            Assert.That(f.Visible("74-84-0").Single().Title, Is.EqualTo("Ethane"));
            Assert.That(f.Visible("xenon"), Is.Empty);
            f.Score = (item, text) => item.Title.EndsWith(text, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            Assert.That(f.Visible("ane").Select(i => i.Title), Is.EqualTo(new[] { "Methane", "Ethane" }));
        }

        [Test]
        public void PickListPicksOneOrMany()
        {
            var f = Compounds();
            Assert.That(f.Check(), Is.EqualTo("Pick a compound."));
            f.Toggle("1");
            f.Toggle("3");
            Assert.That(f.Selected, Is.EquivalentTo(new[] { "1", "3" }));
            f.Toggle("1");
            Assert.That(f.Selected, Is.EquivalentTo(new[] { "3" }));
            Assert.That(f.Check(), Is.Null);
            f.MultiSelect = false;
            f.Toggle("2");
            Assert.That(f.Value, Is.EqualTo("2"));
            f.Value = "4";
            Assert.That(f.Selected, Is.EquivalentTo(new[] { "4" }));
        }

        [Test]
        public void PickListFiltersAndKeepsTheGroups()
        {
            var f = new WizardPickField { MultiSelect = false, FilterTitle = "All industries" };
            var a = new WizardPickItem { Id = "a", Title = "Gas sweetening", Group = "Oil and Gas" };
            a.Facets.Add("Oil and Gas");
            var b = new WizardPickItem { Id = "b", Title = "Ethanol distillation", Group = "Biofuels" };
            b.Facets.Add("Biofuels");
            var c = new WizardPickItem { Id = "c", Title = "Gas dehydration", Group = "Oil and Gas" };
            c.Facets.Add("Oil and Gas");
            var d = new WizardPickItem { Id = "d", Title = "Biogas upgrading", Group = "Biofuels" };
            d.Facets.Add("Biofuels");
            d.Facets.Add("Oil and Gas");
            f.Items.AddRange(new[] { a, b, c, d });
            Assert.That(f.FilterValues(), Is.EqualTo(new[] { "Oil and Gas", "Biofuels" }));
            Assert.That(f.Visible("gas").Select(i => i.Id), Is.EqualTo(new[] { "a", "c", "d" }), "the groups keep their order");
            f.Filter = "Biofuels";
            Assert.That(f.Visible("").Select(i => i.Id), Is.EqualTo(new[] { "b", "d" }));
        }

        [Test]
        public void TableTellsTheHandlerWhichCellChanged()
        {
            var t = new WizardTableField { CanAddRows = false };
            t.AddColumn("flow", "Flow", WizardColumnKind.Number);
            t.AddColumn("double", "Twice the flow", WizardColumnKind.Number).ReadOnly = true;
            t.Rows.Add(new object[] { 2.0, 4.0 });
            t.Rows.Add(new object[] { 3.0, 6.0 });
            var calls = new List<(int, int)>();
            t.CellChanged = (row, column) =>
            {
                calls.Add((row, column));
                t.Rows[row][1] = (double)t.Rows[row][0] * 2.0;
                t.RowsChanged();
            };
            var version = t.RowsVersion;
            t.Rows[1][0] = 5.0;
            t.RaiseCellChanged(1, 0);
            Assert.That(calls, Is.EqualTo(new[] { (1, 0) }));
            Assert.That(t.Rows[1][1], Is.EqualTo(10.0));
            Assert.That(t.RowsVersion, Is.GreaterThan(version), "the window reloads the calculated cell");
            t.RaiseCellChanged(2, 0);
            t.RaiseCellChanged(0, 5);
            Assert.That(calls.Count, Is.EqualTo(1), "a cell outside the table doesn't reach the handler");
        }

        [Test]
        public void TableKnowsItsReadOnlyCellsAndCheckColumns()
        {
            var t = new WizardTableField { CanAddRows = false };
            var apply = t.AddColumn("apply", "Apply", WizardColumnKind.Check);
            t.AddColumn("severity", "", WizardColumnKind.Severity);
            t.AddColumn("message", "What is wrong").ReadOnly = true;
            t.AddColumn("value", "Value");
            t.AddColumn("details", "", WizardColumnKind.Action).Action = new WizardAction { Id = "configure", Title = "Configure" };
            t.CellReadOnly = (row, column) => column == 3 && row == 1;
            t.Rows.Add(new object[] { true, "error", "The valve doesn't have a Kv.", "12", "" });
            t.Rows.Add(new object[] { false, "info", "The vessel is fine.", "", "" });
            Assert.That(t.IsReadOnly(0, 0), Is.False);
            Assert.That(t.IsReadOnly(0, 1), Is.True, "a severity column is always read-only");
            Assert.That(t.IsReadOnly(0, 2), Is.True);
            Assert.That(t.IsReadOnly(0, 3), Is.False);
            Assert.That(t.IsReadOnly(1, 3), Is.True);
            Assert.That(t.IsReadOnly(0, 4), Is.True, "an action column is always read-only");
            var version = t.RowsVersion;
            t.CheckAll(0, true);
            Assert.That(t.IsChecked(0, 0) && t.IsChecked(1, 0), Is.True);
            Assert.That(t.RowsVersion, Is.GreaterThan(version));
            t.CellReadOnly = (row, column) => row == 1;
            t.CheckAll(0, false);
            Assert.That(t.IsChecked(0, 0), Is.False);
            Assert.That(t.IsChecked(1, 0), Is.True, "Select None leaves a read-only row as it is");
            var row = t.CreateRow();
            Assert.That(row[0], Is.EqualTo(false));
            Assert.That(apply.Kind, Is.EqualTo(WizardColumnKind.Check));
        }

        [Test]
        public async Task ActionsRunThroughTheirFunctionOrTheHost()
        {
            var w = new WelcomeWizard();
            var s = w.AddStep("One");
            var buttons = s.Add(new WizardActionField { Id = "buttons" });
            var ran = 0;
            var local = buttons.AddAction("Scan Again", run: ctx => { ran++; ctx.Progress?.Report(new WizardProgress(0.5, "Scanning")); return Task.CompletedTask; });
            var host = buttons.AddAction("Configure", "configure");
            var missing = buttons.AddAction("Import", "import");
            Assert.That(buttons.Available(), Is.EqualTo(new[] { local }), "without a host only the actions with a function show");
            var fake = new FakeHost();
            w.ActionHost = fake;
            Assert.That(buttons.Available(), Is.EqualTo(new[] { local, host }));
            Assert.That(w.CanRun(missing), Is.False);
            WizardProgress last = null;
            await w.RunActionAsync(local, new WizardActionContext { Progress = new SyncProgress(p => last = p) });
            await w.RunActionAsync(host, new WizardActionContext { Argument = 2 });
            Assert.That(ran, Is.EqualTo(1));
            Assert.That(last?.Text, Is.EqualTo("Scanning"));
            Assert.That(fake.Calls, Is.EqualTo(new[] { "configure:2" }));
            var enabled = false;
            local.IsEnabled = () => enabled;
            Assert.That(local.Enabled(), Is.False);
        }

        /// <summary>A progress that reports on the calling thread, so that the test sees the report at once.</summary>
        private sealed class SyncProgress : IProgress<WizardProgress>
        {
            private readonly Action<WizardProgress> _report;
            public SyncProgress(Action<WizardProgress> report) { _report = report; }
            public void Report(WizardProgress value) => _report(value);
        }
    }
}
