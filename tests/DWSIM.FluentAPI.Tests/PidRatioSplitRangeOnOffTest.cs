//    The PID controller's ratio, split-range and on-off modes.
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
using DWSIM.Automation.FluentAPI;
using DWSIM.Automation.FluentAPI.Builders;
using DWSIM.UnitOperations.SpecialOps;
using Valve = DWSIM.UnitOperations.UnitOperations.Valve;
using Flowsheet = DWSIM.Automation.FluentAPI.Flowsheet;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>
    /// One vessel, 4 m3 and 2 m high, water under a nitrogen blanket at 2 bar (Peng-Robinson): feed A (water) through
    /// FV-A, nitrogen through XV-N2, the vent PV and the drain LV. The PID's three modes on it:
    /// a ratio (the methanol feed B held at 0.25 A), a split range (the blanket's pressure on the nitrogen valve
    /// below 50 % and the vent above), and on-off (the drain opened fully at 1.2 m and shut at 0.8 m).
    /// </summary>
    [TestFixture]
    public class PidRatioSplitRangeOnOffTest
    {
        private const double Area = 4.0 / 2.0;     // m2: the vessel's volume over its height

        private static void AddValve(Flowsheet fs, string tag, MaterialStreamBuilder from, MaterialStreamBuilder to,
            double kv, bool gas = false)
        {
            fs.AddValve(tag)
                .WithCalcMode(gas ? Valve.CalculationMode.Kv_Gas : Valve.CalculationMode.Kv_Liquid)
                .WithKv(kv).WithOpeningKvRelationship(Valve.OpeningKvRelationshipType.Linear, 50.0)
                .WithOpeningPercent(50.0).ConnectFeed(from).ConnectProduct(to);
        }

        private static Flowsheet Vessel(string name, bool feedB)
        {
            var compounds = new List<string> { "Water", "Nitrogen" };
            if (feedB) compounds.Add("Methanol");
            var fs = Flowsheet.Create(name).WithCompounds(compounds.ToArray())
                .WithPropertyPackage(PropertyPackages.PengRobinson);

            MaterialStreamBuilder Feed(string tag, double pa, double kgs, string compound) =>
                fs.AddMaterialStream(tag).At(25.0.Celsius(), pa.Pascal()).WithMassFlow(kgs.KgPerSecond())
                    .WithComposition(c => { foreach (var x in compounds) c.Mole(x, x == compound ? 1.0 : 0.0); });

            var s = new[] { "A1", "N1", "Vap", "Liq", "Vent", "Out" }.ToDictionary(t => t, t => fs.AddMaterialStream(t));
            AddValve(fs, "FV-A", Feed("A", 4.0e5, 1.0, "Water"), s["A1"], 5.1);
            AddValve(fs, "XV-N2", Feed("N2", 3.0e5, 0.002, "Nitrogen"), s["N1"], 0.6, gas: true);
            MaterialStreamBuilder b1 = null;
            if (feedB)
            {
                b1 = fs.AddMaterialStream("B1");
                AddValve(fs, "FV-B", Feed("B", 4.0e5, 0.25, "Methanol"), b1, 1.6);
            }
            fs.Solve();
            var vessel = fs.AddSeparator("V-100").ConnectFeed(s["A1"], 0).ConnectFeed(s["N1"], 1)
                .ConnectProduct(s["Vap"], 0).ConnectProduct(s["Liq"], 1)
                .WithVolume(4.0.CubicMeters()).WithHeight(2.0.Meters()).WithMinimumPressure(1.0e5.Pascal())
                .InitializeFromInlet(true);
            if (feedB) vessel.ConnectFeed(b1, 2);
            AddValve(fs, "PV", s["Vap"], s["Vent"], 0.45, gas: true);
            AddValve(fs, "LV", s["Liq"], s["Out"], 9.0);
            fs.Solve();
            return fs;
        }

        private static void LevelPid(Flowsheet fs) =>
            fs.AddPIDController("LIC").Controls("V-100", "Liquid Level", "m").Manipulates("LV", "PROP_VA_5", "")
                .WithSetPoint(1.0).WithTuning(10.0, 0.04, 0.0).WithOffset(50.0).ReverseActing()
                .WithOutputLimits(0.0, 100.0).WithSpan(100.0);

        private static void BlanketPid(Flowsheet fs) =>
            fs.AddPIDController("PIC").Controls("V-100", "Operating Pressure", "bar").Manipulates("XV-N2", "PROP_VA_5", "")
                .WithSetPoint(2.0).WithTuning(20.0, 0.1, 0.0).WithOffset(50.0).ReverseActing()
                .WithOutputLimits(0.0, 100.0).WithSpan(100.0)
                .SplitRange("PV", "PROP_VA_5", 50.0, 100.0, 0.0, 0.0, 100.0, "");

        private static Dictionary<string, double[]> Run(Flowsheet fs, double seconds, double step,
            IEnumerable<(string tag, string prop, string units)> monitors,
            IEnumerable<(string tag, string prop, double value, double at)> events = null)
        {
            var integrator = fs.Dynamics.DefineIntegrator("I").WithIntegrationStep(step.Seconds()).WithDuration(seconds.Seconds());
            foreach (var m in monitors) integrator.Monitor(m.tag, m.prop, m.units, m.tag + "." + m.prop);
            var ev = fs.Dynamics.DefineEventSet("E");
            foreach (var e in events ?? Enumerable.Empty<(string, string, double, double)>())
                ev.AddStepChange(e.tag, e.prop, e.value, e.at.Seconds(), null, "");
            fs.Dynamics.DefineSchedule("S").WithIntegrator("I").WithEventSet("E").UseCurrentStateAsInitial(true).MakeCurrent();
            fs.Dynamics.EnableDynamicMode(true);
            foreach (var t in new[] { "Vent", "Out" })
                fs.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == t)
                    .SetPropertyValue("PROP_MS_1", 1.0e5);
            var result = fs.RunDynamics("S").Execute();
            if (result.Errors.Count > 0) throw new Exception(string.Join("; ", result.Errors.Select(e => e.Message)));
            var series = result.Series.ToDictionary(x => x.Name, x => x.Values.ToArray());
            series["t"] = result.Series[0].TimeSeconds.ToArray();
            return series;
        }

        // the schedule of the last Run again, from the state the last run left (no stored state is restored)
        private static Dictionary<string, double[]> RunAgain(Flowsheet fs)
        {
            var result = fs.RunDynamics("S").Execute();
            if (result.Errors.Count > 0) throw new Exception(string.Join("; ", result.Errors.Select(e => e.Message)));
            var series = result.Series.ToDictionary(x => x.Name, x => x.Values.ToArray());
            series["t"] = result.Series[0].TimeSeconds.ToArray();
            return series;
        }

        // a ratio of 18 kg/h of B per kW of the energy stream W, which is at 0 kW; 900 kg/h entered as the setpoint
        private static Flowsheet RatioOnAZeroWildVariable(string name)
        {
            var fs = Vessel(name, feedB: true);
            LevelPid(fs);
            fs.AddEnergyStream("W");
            fs.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == "W").SetPropertyValue("PROP_ES_0", 0.0);
            fs.Solve();
            fs.AddPIDController("FIC-B").Controls("B1", "PROP_MS_2", "kg/h").Manipulates("FV-B", "PROP_VA_5", "")
                .WithSetPoint(900.0).WithTuning(0.2, 0.1, 0.0).WithOffset(50.0).WithOutputLimits(0.0, 100.0)
                .WithSpan(100.0).WithRatio("W", "PROP_ES_0", 18.0, 0.0, "kW");
            return fs;
        }

        private static PIDController Pid(Flowsheet fs, string tag) =>
            (PIDController)fs.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == tag);

        [Test]
        public void ARatioHoldsTheFlowAtRTimesTheWildFlowFromTheNextStep()
        {
            var fs = Vessel("PIDRatio", feedB: true);
            LevelPid(fs);
            fs.AddPIDController("FIC-B").Controls("B1", "PROP_MS_2", "kg/h").Manipulates("FV-B", "PROP_VA_5", "")
                .WithSetPoint(900.0).WithTuning(0.2, 0.1, 0.0).WithOffset(50.0).WithOutputLimits(0.0, 100.0)
                .WithSpan(100.0).WithRatio("A1", "PROP_MS_2", 0.25, 0.0, "kg/h");

            var s = Run(fs, 1000.0, 2.0,
                new[] { ("A1", "PROP_MS_2", "kg/h"), ("B1", "PROP_MS_2", "kg/h"), ("FIC-B", "SetPointAbs", "") },
                new[] { ("FV-A", "PROP_VA_5", 70.0, 200.0), ("FV-A", "PROP_VA_5", 30.0, 500.0) });
            double[] t = s["t"], a = s["A1.PROP_MS_2"], b = s["B1.PROP_MS_2"], sp = s["FIC-B.SetPointAbs"];

            foreach (var at in new[] { 198.0, 498.0, 1000.0 })
            {
                var i = Array.IndexOf(t, at);
                TestContext.WriteLine($"t = {at} s: A {a[i]:F1} kg/h, B {b[i]:F1} kg/h, B/A {b[i] / a[i]:F5}, SP {sp[i]:F1}");
                Assert.That(b[i] / a[i], Is.EqualTo(0.25).Within(5e-4), "the ratio holds");
            }
            // the setpoint is read in the PID's own step: B moves in the record right after A's
            var ia = Enumerable.Range(1, t.Length - 1).First(i => Math.Abs(a[i] - a[i - 1]) > 500.0);
            var ib = Enumerable.Range(ia, t.Length - ia).First(i => Math.Abs(b[i] - b[i - 1]) > 50.0);
            TestContext.WriteLine($"A stepped in the record at {t[ia]} s, B followed at {t[ib]} s");
            Assert.That(ib, Is.EqualTo(ia + 1));
        }

        [Test]
        public void TheRatioIsInTheUnitsChosenForTheTwoVariables()
        {
            // the same loop with the wild flow read in kg/s: the ratio is then kg/h of B per kg/s of A, 0.25 x 3600
            double[] Flows(string wildUnits, double ratio)
            {
                var fs = Vessel("PIDRatioUnits" + wildUnits.Replace("/", ""), feedB: true);
                LevelPid(fs);
                fs.AddPIDController("FIC-B").Controls("B1", "PROP_MS_2", "kg/h").Manipulates("FV-B", "PROP_VA_5", "")
                    .WithSetPoint(900.0).WithTuning(0.2, 0.1, 0.0).WithOffset(50.0).WithOutputLimits(0.0, 100.0)
                    .WithSpan(100.0).WithRatio("A1", "PROP_MS_2", ratio, 0.0, wildUnits);
                var s = Run(fs, 400.0, 2.0, new[] { ("B1", "PROP_MS_2", "kg/h") },
                    new[] { ("FV-A", "PROP_VA_5", 70.0, 200.0) });
                return s["B1.PROP_MS_2"];
            }
            var perHour = Flows("kg/h", 0.25);
            var perSecond = Flows("kg/s", 0.25 * 3600.0);
            TestContext.WriteLine($"B at the end: {perHour.Last():F3} kg/h with A in kg/h, {perSecond.Last():F3} kg/h with A in kg/s");
            Assert.That(perSecond, Is.EqualTo(perHour).Within(1e-6));
        }

        [Test]
        public void ASplitRangeOpensTheNitrogenBelowTheSplitAndTheVentAboveIt()
        {
            var fs = Vessel("PIDSplitRange", feedB: false);
            LevelPid(fs);
            BlanketPid(fs);
            var s = Run(fs, 1500.0, 2.0,
                new[] { ("V-100", "Operating Pressure", "bar"), ("V-100", "Liquid Level", "m"), ("PIC", "OutputAbs", ""),
                        ("XV-N2", "PROP_VA_5", ""), ("PV", "PROP_VA_5", ""), ("N1", "PROP_MS_2", "kg/h"), ("Vent", "PROP_MS_2", "kg/h") },
                new[] { ("LIC", "SetPointAbs", 0.6, 300.0), ("LIC", "SetPointAbs", 1.4, 1000.0) });
            double[] t = s["t"], p = s["V-100.Operating Pressure"], level = s["V-100.Liquid Level"], u = s["PIC.OutputAbs"];
            double[] n2 = s["XV-N2.PROP_VA_5"], vent = s["PV.PROP_VA_5"], wn2 = s["N1.PROP_MS_2"], wv = s["Vent.PROP_MS_2"];
            var pid = Pid(fs, "PIC");

            // the record carries the openings written from the output of the record before
            for (int i = 2; i < t.Length; i++)
            {
                Assert.That(n2[i], Is.EqualTo(pid.SplitFirstValue(u[i])).Within(1e-9), "the nitrogen valve follows the map");
                Assert.That(vent[i], Is.EqualTo(pid.SplitSecondValue(u[i])).Within(1e-9), "the vent follows the map");
                Assert.That(n2[i] > 0.0 && vent[i] > 0.0, Is.False, "never both open");
            }
            Assert.That(u.Skip(1).Min(), Is.LessThan(50.0));
            Assert.That(u.Skip(1).Max(), Is.GreaterThan(50.0));
            Assert.That(p.Skip(1).Max(x => Math.Abs(x - 2.0)), Is.LessThan(0.05), "the blanket is held at 2 bar");

            // the nitrogen let in while the level fell fills the headspace it left, at the blanket's pressure
            int i0 = Array.IndexOf(t, 300.0), i1 = Array.IndexOf(t, 1000.0);
            double inN2 = 0.0, outVent = 0.0;
            for (int i = i0 + 1; i <= i1; i++) inN2 += wn2[i] * 2.0 / 3600.0;
            for (int i = i0 + 2; i <= i1 + 1; i++) outVent += wv[i] * 2.0 / 3600.0;
            var grown = (level[i0] - level[i1]) * Area;
            var ideal = grown * p[i1] * 1e5 * 0.0280134 / (8.314462 * 298.15);
            TestContext.WriteLine($"pump-out: nitrogen in {inN2 - outVent:F3} kg for {grown:F3} m3 at {p[i1]:F3} bar, ideal gas {ideal:F3} kg");
            Assert.That((inN2 - outVent) / ideal, Is.EqualTo(1.0).Within(0.05));
        }

        [Test]
        public void OnOffSwitchesAtTheTwoPointsAndHoldsBetweenThem()
        {
            var fs = Vessel("PIDOnOff", feedB: false);
            BlanketPid(fs);
            fs.AddPIDController("LSHL").Controls("V-100", "Liquid Level", "m").Manipulates("LV", "PROP_VA_5", "")
                .WithSetPoint(1.0).WithOutputLimits(0.0, 100.0).OnOff(0.8, 1.2, 0.0, 100.0);
            // the drain is shut at the start; between the switch points the controller holds what it finds
            var s = Run(fs, 3600.0, 5.0,
                new[] { ("V-100", "Liquid Level", "m"), ("LV", "PROP_VA_5", ""), ("A1", "PROP_MS_4", "m3/h") },
                new[] { ("LV", "PROP_VA_5", 0.0, 0.0) });
            double[] t = s["t"], level = s["V-100.Liquid Level"], open = s["LV.PROP_VA_5"], qa = s["A1.PROP_MS_4"];

            Assert.That(open.Skip(3).All(x => x == 0.0 || x == 100.0), Is.True, "only shut or fully open");
            var switches = Enumerable.Range(2, t.Length - 2).Where(i => open[i] != open[i - 1] && (open[i] == 0.0 || open[i] == 100.0)).ToList();
            foreach (var i in switches)
            {
                var opened = open[i] == 100.0;
                TestContext.WriteLine($"t = {t[i]} s: drain {(opened ? "opened" : "shut")}, level {level[i - 1]:F4} m in the record before");
                if (opened) Assert.That(level[i - 1], Is.GreaterThanOrEqualTo(1.2)); else Assert.That(level[i - 1], Is.LessThanOrEqualTo(0.8));
            }
            Assert.That(switches.Count, Is.GreaterThanOrEqualTo(4));
            // while it is shut, away from the switches, the level rises by A's volume over the cross-section
            var shut = switches.Where(i => open[i] == 0.0).First();
            var next = switches.First(i => i > shut);
            int x = shut + 10, y = next - 10;
            double fed = 0.0;
            for (int i = x; i < y; i++) fed += qa[i] * 5.0 / 3600.0 / Area;
            Assert.That((level[y - 1] - level[x - 1]) / fed, Is.EqualTo(1.0).Within(0.002));
        }

        [Test]
        public void TheModesSurviveSaveAndOpen()
        {
            var fs = Vessel("PIDModesFile", feedB: true);
            BlanketPid(fs);
            fs.AddPIDController("FIC-B").Controls("B1", "PROP_MS_2", "kg/h").Manipulates("FV-B", "PROP_VA_5", "")
                .WithSetPoint(900.0).WithOutputLimits(0.0, 100.0).WithRatio("A1", "PROP_MS_2", 0.25, 3.0, "kg/h");
            fs.AddPIDController("LSHL").Controls("V-100", "Liquid Level", "m").Manipulates("LV", "PROP_VA_5", "")
                .WithOutputLimits(0.0, 100.0).OnOff(0.8, 1.2, 10.0, 90.0);

            var path = Path.Combine(Path.GetTempPath(), "dwsim-pid-modes-" + Guid.NewGuid().ToString("N") + ".dwxmz");
            try
            {
                fs.Save(path);
                var reopened = Flowsheet.Load(path);
                var a1 = reopened.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == "A1");
                var pv = reopened.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == "PV");

                var ratio = Pid(reopened, "FIC-B");
                Assert.That(ratio.RatioActive, Is.True);
                Assert.That(ratio.RatioObjectData.ID, Is.EqualTo(a1.Name));
                Assert.That(ratio.RatioObjectData.PropertyName, Is.EqualTo("PROP_MS_2"));
                Assert.That(ratio.RatioObjectData.Units, Is.EqualTo("kg/h"));
                Assert.That(ratio.Ratio, Is.EqualTo(0.25));
                Assert.That(ratio.RatioBias, Is.EqualTo(3.0));

                var split = Pid(reopened, "PIC");
                Assert.That(split.SplitRangeActive, Is.True);
                Assert.That(split.SplitRangeObjectData.ID, Is.EqualTo(pv.Name));
                Assert.That(split.SplitPoint, Is.EqualTo(50.0));
                Assert.That(split.SplitFirstAtMinimum, Is.EqualTo(100.0));

                var onoff = Pid(reopened, "LSHL");
                Assert.That(onoff.OnOffControl, Is.True);
                Assert.That(onoff.OnOffSwitchLow, Is.EqualTo(0.8));
                Assert.That(onoff.OnOffSwitchHigh, Is.EqualTo(1.2));
                Assert.That(onoff.OnOffOutputLow, Is.EqualTo(10.0));
                Assert.That(onoff.OnOffOutputHigh, Is.EqualTo(90.0));
                Assert.That(Pid(reopened, "PIC").RatioActive, Is.False, "a controller without a ratio stays without one");
            }
            finally { try { File.Delete(path); } catch (Exception) { } }

            // a file saved before the modes opens with all three off, without an error
            var legacy = new PIDController();
            legacy.LoadData(Pid(fs, "PIC").SaveData().Where(e => e.Name != "SplitRangeObjectData" && e.Name != "RatioObjectData").ToList());
            Assert.That(legacy.SplitRangeActive, Is.False);
            Assert.That(legacy.RatioActive, Is.False);
            Assert.That(legacy.OnOffControl, Is.False);
        }

        [Test]
        public void ASplitRangeGoesToManualWithoutABump()
        {
            // DanWBR/dwsim11#175 review: the editor's drawing calls UpdateVars on every redraw, which read the first
            // manipulated variable's opening as the controller's output; ticking Manual then sent it through the map
            var fs = Vessel("PIDSplitManual", feedB: false);
            LevelPid(fs);
            BlanketPid(fs);
            Run(fs, 1200.0, 2.0, new[] { ("V-100", "Operating Pressure", "bar") },
                new[] { ("LIC", "SetPointAbs", 1.4, 300.0) });
            var pid = Pid(fs, "PIC");
            var n2 = fs.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == "XV-N2");
            var vent = fs.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == "PV");
            double n2Before = Convert.ToDouble(n2.GetPropertyValue("PROP_VA_5")), ventBefore = Convert.ToDouble(vent.GetPropertyValue("PROP_VA_5"));
            var outputBefore = pid.OutputAbs;

            pid.UpdateVars();              // what PIDControllerGraphic does on every draw
            pid.ManualOverride = true;     // the operator ticks Manual
            pid.Solve();

            double n2After = Convert.ToDouble(n2.GetPropertyValue("PROP_VA_5")), ventAfter = Convert.ToDouble(vent.GetPropertyValue("PROP_VA_5"));
            TestContext.WriteLine($"automatic: output {outputBefore:F2}, nitrogen {n2Before:F2} %, vent {ventBefore:F2} %; manual: output {pid.OutputAbs:F2}, nitrogen {n2After:F2} %, vent {ventAfter:F2} %");
            Assert.That(ventBefore, Is.GreaterThan(0.0), "the run ends with the vent open");
            Assert.That(n2After, Is.EqualTo(n2Before).Within(1e-9));
            Assert.That(ventAfter, Is.EqualTo(ventBefore).Within(1e-9));
            Assert.That(pid.OutputAbs, Is.EqualTo(outputBefore).Within(1e-9));
        }

        [Test]
        public void ARatioWhoseWildVariableStartsAtZeroTakesOverWhenItRises()
        {
            // DanWBR/dwsim11#175 review: a wild variable at 0 on the first step left BaseSP at 0, the error infinite
            // and the output NaN for the rest of the run
            var fs = Vessel("PIDRatioFromZero", feedB: true);
            LevelPid(fs);
            fs.AddEnergyStream("W");
            fs.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == "W").SetPropertyValue("PROP_ES_0", 0.0);
            fs.Solve();
            fs.AddPIDController("FIC-B").Controls("B1", "PROP_MS_2", "kg/h").Manipulates("FV-B", "PROP_VA_5", "")
                .WithSetPoint(900.0).WithTuning(0.2, 0.1, 0.0).WithOffset(50.0).WithOutputLimits(0.0, 100.0)
                .WithSpan(100.0).WithRatio("W", "PROP_ES_0", 18.0, 0.0, "kW");
            var s = Run(fs, 400.0, 2.0, new[] { ("B1", "PROP_MS_2", "kg/h"), ("FIC-B", "SetPointAbs", ""), ("FV-B", "PROP_VA_5", "") },
                new[] { ("W", "PROP_ES_0", 50.0, 20.0) });
            double[] b = s["B1.PROP_MS_2"], sp = s["FIC-B.SetPointAbs"], open = s["FV-B.PROP_VA_5"];
            var pid = Pid(fs, "FIC-B");
            double[] t = s["t"];
            for (int k = 0; k < t.Length && t[k] <= 30.0; k++)
                TestContext.WriteLine($"t {t[k],5:F0} s: SP {sp[k],7:F1} kg/h, B {b[k],7:F1} kg/h, FV-B {open[k],6:F2} %");
            TestContext.WriteLine($"end: SP {sp.Last():F1} kg/h, B {b.Last():F1} kg/h, FV-B {open.Last():F1} %, BaseSP {pid.BaseSP}, output {pid.OutputAbs}");
            Assert.That(b.Concat(open).All(x => !double.IsNaN(x) && !double.IsInfinity(x)), Is.True, "no NaN anywhere");
            // while the wild variable is zero the setpoint is zero and FV-B closes from its offset (50 %) at the pace
            // of the tuning; measured against a scale of 1 (DanWBR/dwsim11#175, second review) the error was the
            // flow in kg/h and FV-B chattered between 0 and 50 % on alternate steps, B between 0 and 1000 kg/h
            int[] zero = Enumerable.Range(1, t.Length - 1).Where(k => sp[k] == 0.0).ToArray();
            Assert.That(zero.Length, Is.GreaterThanOrEqualTo(10), "the setpoint is zero for the first 20 s");
            Assert.That(zero.Max(k => open[k]), Is.LessThan(25.0), "FV-B never goes back to its offset");
            Assert.That(zero.Skip(zero.Length - 2).Max(k => b[k]), Is.LessThan(0.04 * 900.0), "B is below 4 % of the later setpoint over the last two steps of the zero setpoint");
            Assert.That(pid.BaseSP.GetValueOrDefault(), Is.EqualTo(900.0), "the base is the setpoint entered");
            Assert.That(double.IsNaN(pid.OutputAbs), Is.False);
            Assert.That(sp.Last(), Is.EqualTo(900.0).Within(1e-9), "18 kg/h per kW x 50 kW");
            Assert.That(b.Last(), Is.EqualTo(900.0).Within(9.0), "the loop holds B once the wild variable rises");
            Assert.That(pid.BaseSP.GetValueOrDefault(), Is.GreaterThan(0.0));
        }

        [Test]
        public void ARatioRunAgainStartsFromTheSetPointEntered()
        {
            // DanWBR/dwsim11#175, Daniel's approval: a run whose ratio setpoint ended at 0 left AdjustValue at 0, and
            // the next run took that as the setpoint entered - a scale of 1 and FV-B chattering between 0 and 50 %
            var fs = RatioOnAZeroWildVariable("PIDRatioRunAgain");
            var monitors = new[] { ("B1", "PROP_MS_2", "kg/h"), ("FIC-B", "SetPointAbs", ""), ("FV-B", "PROP_VA_5", "") };
            Run(fs, 60.0, 2.0, monitors);
            var pid = Pid(fs, "FIC-B");
            TestContext.WriteLine($"after the first run: setpoint in use {pid.AdjustValue}, entered {pid.EnteredSetPoint}");
            Assert.That(pid.AdjustValue, Is.EqualTo(0.0), "the ratio's setpoint is in use at the end of the run");
            Assert.That(pid.EnteredSetPoint, Is.EqualTo(900.0), "the setpoint entered is kept apart");

            var s = RunAgain(fs);
            double[] open = s["FV-B.PROP_VA_5"], b = s["B1.PROP_MS_2"], sp = s["FIC-B.SetPointAbs"];
            TestContext.WriteLine($"second run: FV-B {string.Join(" ", open.Take(8).Select(x => x.ToString("F2")))} %; BaseSP {pid.BaseSP}");
            Assert.That(sp[0], Is.EqualTo(900.0), "the run starts from the setpoint entered");
            // the reset sends the output back to its offset on the first step, as in the first run; from there FV-B
            // closes at the pace of the tuning, without going back to the offset
            Assert.That(open.Skip(2).Max(), Is.LessThan(25.0), "FV-B doesn't chatter");
            Assert.That(b.Skip(b.Length - 2).Max(), Is.LessThan(0.04 * 900.0));
            Assert.That(pid.BaseSP.GetValueOrDefault(), Is.EqualTo(900.0));
        }

        [Test]
        public void ARatioKeepsTheBaseOfItsErrorWhateverTheLastRunEndedOn()
        {
            // a run that ended at a ratio setpoint of 500 made 500 the base of the next run instead of the 900 entered
            var fs = RatioOnAZeroWildVariable("PIDRatioSameBase");
            var w = fs.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == "W");
            w.SetPropertyValue("PROP_ES_0", 500.0 / 18.0);
            var monitors = new[] { ("B1", "PROP_MS_2", "kg/h"), ("FIC-B", "SetPointAbs", "") };
            var first = Run(fs, 200.0, 2.0, monitors);
            var pid = Pid(fs, "FIC-B");
            TestContext.WriteLine($"first run: SP {first["FIC-B.SetPointAbs"].Last():F1}, B {first["B1.PROP_MS_2"].Last():F1} kg/h, BaseSP {pid.BaseSP}");
            Assert.That(pid.BaseSP.GetValueOrDefault(), Is.EqualTo(900.0), "the base is the setpoint entered");
            var second = RunAgain(fs);
            TestContext.WriteLine($"second run: SP {second["FIC-B.SetPointAbs"].Last():F1}, B {second["B1.PROP_MS_2"].Last():F1} kg/h, BaseSP {pid.BaseSP}");
            Assert.That(pid.BaseSP.GetValueOrDefault(), Is.EqualTo(900.0), "and again in the next run");
            Assert.That(second["B1.PROP_MS_2"].Last(), Is.EqualTo(500.0).Within(5.0));
        }

        [Test]
        public void TheSetPointEnteredSurvivesSaveAndOpen()
        {
            var fs = RatioOnAZeroWildVariable("PIDRatioEnteredFile");
            Run(fs, 30.0, 2.0, new[] { ("FV-B", "PROP_VA_5", "") });
            Assert.That(Pid(fs, "FIC-B").AdjustValue, Is.EqualTo(0.0));
            var path = Path.Combine(Path.GetTempPath(), "dwsim-pid-entered-" + Guid.NewGuid().ToString("N") + ".dwxmz");
            try
            {
                fs.Save(path);
                var reopened = Flowsheet.Load(path);
                var pid = Pid(reopened, "FIC-B");
                Assert.That(pid.EnteredSetPoint, Is.EqualTo(900.0), "the setpoint entered is saved");
                Assert.That(pid.AdjustValue, Is.EqualTo(0.0), "and the one in use, as it was");
                pid.Reset();
                Assert.That(pid.AdjustValue, Is.EqualTo(900.0), "a reset goes back to the setpoint entered");
            }
            finally { try { File.Delete(path); } catch (Exception) { } }

            // a file saved before it has no setpoint entered, and the saved setpoint stays in use through a reset
            var legacy = new PIDController();
            legacy.LoadData(Pid(fs, "FIC-B").SaveData().Where(e => e.Name != "EnteredSetPoint").ToList());
            Assert.That(legacy.EnteredSetPoint, Is.Null);
            legacy.Reset();
            Assert.That(legacy.AdjustValue, Is.EqualTo(0.0));
        }

        [Test]
        public void ARatioWithNoSetPointEnteredTakesItsBaseFromItsFirstSetPoint()
        {
            // a controller made without a setpoint keeps the default 1.0 in AdjustValue: that isn't a setpoint
            // entered, and a base of 1 would measure the error in kg/h
            var fs = Vessel("PIDRatioNothingEntered", feedB: true);
            LevelPid(fs);
            fs.AddEnergyStream("W");
            fs.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == "W").SetPropertyValue("PROP_ES_0", 500.0 / 18.0);
            fs.Solve();
            // tuned for a base of 500: the 0.2 and 0.1 of the other tests, made for 900, are 1.8 times stronger here
            fs.AddPIDController("FIC-B").Controls("B1", "PROP_MS_2", "kg/h").Manipulates("FV-B", "PROP_VA_5", "")
                .WithTuning(0.1, 0.05, 0.0).WithOffset(50.0).WithOutputLimits(0.0, 100.0)
                .WithSpan(100.0).WithRatio("W", "PROP_ES_0", 18.0, 0.0, "kW");
            Assert.That(Pid(fs, "FIC-B").EnteredSetPoint, Is.Null);
            // saved and reopened as a controller made in the editor is: the default 1.0 is saved as the setpoint in
            // use, and must not come back as a setpoint entered
            var path = Path.Combine(Path.GetTempPath(), "dwsim-pid-nothing-entered-" + Guid.NewGuid().ToString("N") + ".dwxmz");
            try
            {
                fs.Save(path);
                var reopened = Flowsheet.Load(path);
                var pid = Pid(reopened, "FIC-B");
                Assert.That(pid.AdjustValue, Is.EqualTo(1.0), "the default, saved");
                Assert.That(pid.EnteredSetPoint, Is.Null, "and not taken as entered");
                var s = Run(reopened, 200.0, 2.0, new[] { ("B1", "PROP_MS_2", "kg/h") });
                TestContext.WriteLine($"B {s["B1.PROP_MS_2"].Last():F1} kg/h, BaseSP {pid.BaseSP}");
                Assert.That(pid.BaseSP.GetValueOrDefault(), Is.EqualTo(500.0).Within(1e-6), "the first ratio setpoint");
                Assert.That(s["B1.PROP_MS_2"].Last(), Is.EqualTo(500.0).Within(5.0));
            }
            finally { try { File.Delete(path); } catch (Exception) { } }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ACascadeSlaveKeepsTheSetPointEnteredForIt(bool masterChosenForTheSlave)
        {
            // the master writes the slave's setpoint at every step through the slave's setpoint as its manipulated
            // variable, and also through the cascade when it is chosen as the slave's cascade master; neither
            // replaces the setpoint entered for the slave
            var fs = Vessel("PIDCascadeEntered", feedB: false);
            fs.AddPIDController("FIC").Controls("Out", "PROP_MS_2", "kg/h").Manipulates("LV", "PROP_VA_5", "")
                .WithSetPoint(3000.0).WithTuning(0.5, 0.2, 0.0).WithOffset(50.0).WithOutputLimits(0.0, 100.0)
                .WithSpan(100.0).WithExecutionOrder(2);
            fs.AddPIDController("LIC-M").Controls("V-100", "Liquid Level", "m").Manipulates("FIC", "SetPointAbs", "")
                .WithSetPoint(0.9).WithTuning(2.0, 0.01, 0.0).WithOffset(3600.0).ReverseActing()
                .WithOutputLimits(0.0, 7200.0).WithSpan(3600.0).WithExecutionOrder(1);
            if (masterChosenForTheSlave) Pid(fs, "FIC").CascadeMasterID = Pid(fs, "LIC-M").Name;
            var s = Run(fs, 120.0, 2.0, new[] { ("FIC", "SetPointAbs", ""), ("LIC-M", "OutputAbs", "") });
            var slave = Pid(fs, "FIC");
            double[] sp = s["FIC.SetPointAbs"], master = s["LIC-M.OutputAbs"];
            TestContext.WriteLine($"slave setpoint in use {sp.Last():F1} kg/h, master output {master.Last():F1} kg/h, entered {slave.EnteredSetPoint}");
            Assert.That(sp.Skip(2).Zip(master.Skip(2), (a, b) => Math.Abs(a - b)).Max(), Is.LessThan(1e-6),
                "the slave's setpoint in use is the master's output, as before");
            Assert.That(sp.Last(), Is.Not.EqualTo(3000.0).Within(1.0), "the master moved it");
            Assert.That(slave.EnteredSetPoint, Is.EqualTo(3000.0), "the setpoint entered for the slave is kept");
            slave.Reset();
            Assert.That(slave.AdjustValue, Is.EqualTo(3000.0));
        }

        [Test]
        public void OnOffHandsOverToThePidWithoutABump()
        {
            var fs = Vessel("PIDOnOffToPid", feedB: false);
            BlanketPid(fs);
            fs.AddPIDController("LSHL").Controls("V-100", "Liquid Level", "m").Manipulates("LV", "PROP_VA_5", "")
                .WithSetPoint(1.0).WithTuning(1.0, 0.1, 0.0).WithOffset(50.0).ReverseActing().WithOutputLimits(0.0, 100.0)
                .WithSpan(100.0).OnOff(0.8, 1.2, 0.0, 100.0);
            // the handover sets the integral to what holds the last output; the wind-up guard (20) bounds it, so a
            // handover needing more - an integral gain of 0.01 here - bumps, as one from manual does
            // switched to PID at 1500 s, while on-off holds the drain shut and the level, between the switch points,
            // is above the PID's setpoint: the PID starts from the shut drain and opens it gradually
            var s = Run(fs, 1600.0, 5.0, new[] { ("LV", "PROP_VA_5", ""), ("V-100", "Liquid Level", "m") },
                new[] { ("LV", "PROP_VA_5", 0.0, 0.0), ("LSHL", "OnOffControl", 0.0, 1500.0) });
            double[] t = s["t"], open = s["LV.PROP_VA_5"], level = s["V-100.Liquid Level"];
            int i = Array.IndexOf(t, 1505.0);      // the event acts after the controllers of the 1500 s step
            TestContext.WriteLine($"level {level[i]:F3} m; drain {open[i - 1]:F2} % before the PID takes over, then {open[i]:F2}, {open[i + 1]:F2}, {open[i + 2]:F2} %");
            Assert.That(open[i - 1], Is.EqualTo(0.0), "on-off holds the drain shut");
            Assert.That(level[i], Is.GreaterThan(1.0).And.LessThan(1.2), "between the switch points, above the setpoint");
            Assert.That(open[i + 1], Is.EqualTo(open[i]).Within(1e-6), "the PID's first output is the on-off's last one");
            // and it acts at once: an integral wound up while on-off ran (DanWBR/dwsim11#175 review) held the drain
            // shut at its limit here, with the level above the setpoint
            Assert.That(open[i + 2], Is.GreaterThan(0.0), "the PID opens the drain on the next step");
        }

        [Test]
        public void TheLogSaysWhatTheModesCannotDo()
        {
            var fs = Vessel("PIDModeWarnings", feedB: true);
            var messages = new List<string>();
            fs.Inner.SetMessageListener((text, type) => messages.Add(text));
            // a split range over the default output limits, -1000 to 1000
            fs.AddPIDController("PIC").Controls("V-100", "Operating Pressure", "bar").Manipulates("XV-N2", "PROP_VA_5", "")
                .WithSetPoint(2.0).WithTuning(20.0, 0.1, 0.0).WithOffset(50.0).ReverseActing().WithSpan(100.0)
                .SplitRange("PV", "PROP_VA_5", 50.0, 100.0, 0.0, 0.0, 100.0, "");
            // on-off with the switch points the wrong way round, set as the editor or an event would
            fs.AddPIDController("LSHL").Controls("V-100", "Liquid Level", "m").Manipulates("LV", "PROP_VA_5", "")
                .WithOutputLimits(0.0, 100.0).OnOff(0.8, 1.2);
            Pid(fs, "LSHL").SetPropertyValue("OnOffSwitchLow", 1.5);
            // a ratio whose object was deleted
            fs.AddPIDController("FIC-B").Controls("B1", "PROP_MS_2", "kg/h").Manipulates("FV-B", "PROP_VA_5", "")
                .WithSetPoint(900.0).WithOutputLimits(0.0, 100.0).WithSpan(100.0).WithRatio("A1", "PROP_MS_2", 0.25, 0.0, "kg/h");
            Pid(fs, "FIC-B").RatioObjectData.ID = "a deleted stream";
            Run(fs, 20.0, 2.0, new[] { ("V-100", "Liquid Level", "m") });
            foreach (var m in messages.Where(m => m.StartsWith("PIC") || m.StartsWith("LSHL") || m.StartsWith("FIC-B")).Distinct())
                TestContext.WriteLine(m);
            Assert.That(messages.Count(m => m.StartsWith("PIC:") && m.Contains("output limits")), Is.EqualTo(1), "split range over the default limits, said once");
            Assert.That(messages.Count(m => m.StartsWith("LSHL:") && m.Contains("switch point")), Is.EqualTo(1), "inverted switch points, said once");
            Assert.That(messages.Count(m => m.StartsWith("FIC-B:") && m.Contains("ratio variable")), Is.EqualTo(1), "missing ratio object, said once");
        }

        [Test]
        public void TheSplitMapCoversBothArrangements()
        {
            var pid = new PIDController { OutputMin = 0.0, OutputMax = 100.0, SplitPoint = 50.0 };
            // opposed (blanketing): the first shuts as the output rises to the split, the second opens above it
            Assert.That(pid.SplitFirstValue(0.0), Is.EqualTo(100.0));
            Assert.That(pid.SplitFirstValue(25.0), Is.EqualTo(50.0));
            Assert.That(pid.SplitFirstValue(75.0), Is.EqualTo(0.0));
            Assert.That(pid.SplitSecondValue(25.0), Is.EqualTo(0.0));
            Assert.That(pid.SplitSecondValue(75.0), Is.EqualTo(50.0));
            Assert.That(pid.SplitSecondValue(120.0), Is.EqualTo(100.0));
            // sequenced (a small valve, then a large one): the first opens fully below the split and stays open
            pid.SplitFirstAtMinimum = 0.0; pid.SplitFirstAtSplit = 100.0;
            Assert.That(pid.SplitFirstValue(25.0), Is.EqualTo(50.0));
            Assert.That(pid.SplitFirstValue(75.0), Is.EqualTo(100.0));
            Assert.That(pid.SplitSecondValue(75.0), Is.EqualTo(50.0));
        }
    }
}
