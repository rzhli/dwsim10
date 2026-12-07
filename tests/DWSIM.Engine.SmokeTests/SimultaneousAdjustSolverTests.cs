//    The simultaneous adjust solver: two coupled adjusts, one of them on a negative manipulated variable.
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
using DWSIM.Automation.FluentAPI;
using NUnit.Framework;
using FluentFlowsheet = DWSIM.Automation.FluentAPI.Flowsheet;

namespace DWSIM.Engine.SmokeTests
{
    [TestFixture]
    public class SimultaneousAdjustSolverTests
    {
        /// <summary>
        /// Water heated by H-1 to 60 C and then cooled by H-2 (negative heat added) to 40 C, both duties found by
        /// simultaneous adjusts that are coupled - H-2's inlet is H-1's outlet. Both targets are met, and the flowsheet
        /// is solved a handful of times: the Jacobian is built once (four solves) and then updated.
        /// </summary>
        [Test]
        public void TwoCoupledAdjustsMeetTheirTargets()
        {
            var fs = FluentFlowsheet.Create("SADJ").WithCompound("Water")
                .WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("Feed").At(25.0.Celsius(), 3.0.Bar()).WithMassFlow(2.0.KgPerSecond());
            var warm = fs.AddMaterialStream("Warm");
            var cooled = fs.AddMaterialStream("Cooled");
            var q1 = fs.AddEnergyStream("Q-1");
            var q2 = fs.AddEnergyStream("Q-2");
            fs.AddHeater("H-1").WithHeatAdded(100.0.Kilowatts()).ConnectFeed(feed).ConnectProduct(warm).ConnectEnergyFeed(q1, 1);
            var h2 = fs.AddHeater("H-2").WithHeatAdded((-10.0).Kilowatts()).ConnectFeed(warm).ConnectProduct(cooled).ConnectEnergyFeed(q2, 1);

            var adj1 = fs.AddAdjust("ADJ-1").Manipulates("H-1", "PROP_HT_3").Controls("Warm", "PROP_MS_0")
                .WithTargetValue(60.0.Celsius()).WithTolerance(0.001);
            var adj2 = fs.AddAdjust("ADJ-2").Manipulates("H-2", "PROP_HT_3").Controls("Cooled", "PROP_MS_0")
                .WithTargetValue(40.0.Celsius()).WithTolerance(0.001);

            int solves = 0;
            DWSIM.FlowsheetSolver.CustomEvent count = (sender, e, extra) =>
            {
                if (extra is DWSIM.Interfaces.ICalculationArgs a && a.Tag == "H-1") solves++;
            };
            DWSIM.FlowsheetSolver.FlowsheetSolver.UnitOpCalculationStarted += count;
            try { fs.Solve(); }
            finally { DWSIM.FlowsheetSolver.FlowsheetSolver.UnitOpCalculationStarted -= count; }

            TestContext.WriteLine($"Warm {warm.TemperatureK - 273.15:F4} C, cooled {cooled.TemperatureK - 273.15:F4} C, H-1 solved {solves} times");
            Assert.That(adj1.Object.SimultaneousAdjust && adj2.Object.SimultaneousAdjust, Is.True);
            Assert.That(warm.TemperatureK, Is.EqualTo(333.15).Within(0.01));
            Assert.That(cooled.TemperatureK, Is.EqualTo(313.15).Within(0.01));
            Assert.That(solves, Is.LessThanOrEqualTo(15));
        }

        /// <summary>
        /// A trial point at which the flowsheet cannot be solved - here a manipulated variable above 1, as a split fraction
        /// would be - is a rejected step and is halved, not the end of the solve: x^3 = 0.5 from 0.3, whose first Newton
        /// step lands at 2.05.
        /// </summary>
        [Test]
        public void ATrialPointThatFailsIsARejectedStep()
        {
            Func<double[], double[]> f = x =>
            {
                if (x[0] > 1.0) throw new Exception("split fraction above 1");
                return new[] { x[0] * x[0] * x[0] - 0.5 };
            };
            var x = DWSIM.FlowsheetSolver.SimultaneousAdjustSolver.Solve(new[] { 0.3 }, new[] { 1e-9 }, f, (i, e) => { }, 25, "ADJ-1");
            Assert.That(x[0], Is.EqualTo(Math.Pow(0.5, 1.0 / 3.0)).Within(1e-6));
        }

        /// <summary>
        /// A manipulated variable that starts at zero, far from its answer, gets there in one Newton step when the
        /// adjust is linear - whatever the answer's size: 3e7 is a pressure of 300 bar in Pa. With the step capped at
        /// the variable's own size first, it could only double per iteration, and 3e7 was not reached in 25.
        /// </summary>
        [TestCase(1e3)]
        [TestCase(1e5)]
        [TestCase(1e7)]
        [TestCase(3e7)]
        public void ALinearAdjustFromZeroTakesTheWholeStep(double target)
        {
            int iterations = 0;
            Func<double[], double[]> f = x => new[] { x[0] - target };
            var x = DWSIM.FlowsheetSolver.SimultaneousAdjustSolver.Solve(new[] { 0.0 }, new[] { 1e-6 * target }, f,
                (i, e) => iterations = i, 25, "ADJ-1");
            TestContext.WriteLine($"target {target:G3}: x = {x[0]:G6} after {iterations} iteration(s)");
            Assert.That(x[0], Is.EqualTo(target).Within(1e-6 * target));
            Assert.That(iterations, Is.LessThanOrEqualTo(2));
        }

        /// <summary>
        /// A heater whose duty starts at zero and has to reach about 100 kW (2 kg/s of water from 25 C to 37 C): the
        /// target is met, in a few flowsheet solves.
        /// </summary>
        [Test]
        public void AHeaterDutyFromZeroMeetsItsTarget()
        {
            var fs = FluentFlowsheet.Create("SADJ0").WithCompound("Water")
                .WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("Feed").At(25.0.Celsius(), 3.0.Bar()).WithMassFlow(2.0.KgPerSecond());
            var warm = fs.AddMaterialStream("Warm");
            var q1 = fs.AddEnergyStream("Q-1");
            var h1 = fs.AddHeater("H-1").WithHeatAdded(0.0.Kilowatts()).ConnectFeed(feed).ConnectProduct(warm).ConnectEnergyFeed(q1, 1);
            var adj = fs.AddAdjust("ADJ-1").Manipulates("H-1", "PROP_HT_3").Controls("Warm", "PROP_MS_0")
                .WithTargetValue(37.0.Celsius()).WithTolerance(0.001);

            int solves = 0;
            DWSIM.FlowsheetSolver.CustomEvent count = (sender, e, extra) =>
            {
                if (extra is DWSIM.Interfaces.ICalculationArgs a && a.Tag == "H-1") solves++;
            };
            DWSIM.FlowsheetSolver.FlowsheetSolver.UnitOpCalculationStarted += count;
            try { fs.Solve(); }
            finally { DWSIM.FlowsheetSolver.FlowsheetSolver.UnitOpCalculationStarted -= count; }

            double duty = h1.Object.DeltaQ.GetValueOrDefault();
            TestContext.WriteLine($"Warm {warm.TemperatureK - 273.15:F4} C, duty {duty:F2} kW, H-1 solved {solves} times");
            Assert.That(adj.Object.SimultaneousAdjust, Is.True);
            Assert.That(warm.TemperatureK, Is.EqualTo(310.15).Within(0.01));
            Assert.That(duty, Is.EqualTo(100.0).Within(5.0));
            Assert.That(solves, Is.LessThanOrEqualTo(10));
        }

        /// <summary>
        /// A manipulated variable that starts at zero and cannot go below it - a flow, a pressure, a split fraction: the
        /// Jacobian is taken at zero and above it, never at a negative value, as the solver's loop always did.
        /// </summary>
        [Test]
        public void AVariableThatStartsAtZeroIsNeverTriedBelowIt()
        {
            double lowest = 0.0;
            Func<double[], double[]> f = x =>
            {
                lowest = Math.Min(lowest, x[0]);
                if (x[0] < 0.0) throw new Exception("negative flow");
                return new[] { 2.0 * x[0] - 3.0 };
            };
            var x = DWSIM.FlowsheetSolver.SimultaneousAdjustSolver.Solve(new[] { 0.0 }, new[] { 1e-6 }, f, (i, e) => { }, 25, "ADJ-1");
            Assert.That(lowest, Is.EqualTo(0.0));
            Assert.That(x[0], Is.EqualTo(1.5).Within(1e-6));
        }

        /// <summary>
        /// Two adjusts whose errors are in different units - a pressure in Pa (tolerance 100) beside a temperature in K
        /// (tolerance 0.001) - and nonlinear. The step is judged by the errors over their tolerances: by their plain
        /// squares the pressure, within its tolerance but tens of Pa off, hides the temperature, and the solver gave up
        /// with "no step along the Newton direction lowers the errors".
        /// </summary>
        [Test]
        public void ErrorsInDifferentUnitsAreWeighedByTheirTolerances()
        {
            int solves = 0;
            Func<double[], double[]> f = x =>
            {
                solves++;
                double p = x[0] - 3e7, t = x[1] - 350.0;
                return new[] { p + 4e4 * Math.Tanh(t), t * t * t + 0.2 * t + 2e-9 * p };
            };
            var tols = new[] { 100.0, 0.001 };
            var x = DWSIM.FlowsheetSolver.SimultaneousAdjustSolver.Solve(new[] { 3e7, 349.0 }, tols, f, (i, e) => { }, 25, "ADJ-P, ADJ-T");
            var fx = f(x);
            TestContext.WriteLine($"P = {x[0]:G9} Pa, T = {x[1]:F5} K after {solves - 1} solves; errors {fx[0]:G3} Pa, {fx[1]:G3} K");
            Assert.That(Math.Abs(fx[0]), Is.LessThan(tols[0]));
            Assert.That(Math.Abs(fx[1]), Is.LessThan(tols[1]));
            Assert.That(solves - 1, Is.LessThanOrEqualTo(20));
        }

        /// <summary>
        /// A small manipulated variable - a trace flow of 0.0005 kg/s that the flowsheet accepts only up to 0.004 - whose
        /// Newton step overshoots: the step is shortened to the variable's own size, not to 1 kg/s, which with four
        /// halvings never came back into the range.
        /// </summary>
        [Test]
        public void AStepIsMeasuredAgainstTheVariablesOwnSize()
        {
            Func<double[], double[]> f = x =>
            {
                if (x[0] <= 0.0 || x[0] > 0.004) throw new Exception("flow out of range");
                return new[] { Math.Pow(x[0] / 0.0035, 3) - 1.0 };
            };
            var x = DWSIM.FlowsheetSolver.SimultaneousAdjustSolver.Solve(new[] { 0.0005 }, new[] { 1e-6 }, f, (i, e) => { }, 25, "ADJ-1");
            Assert.That(x[0], Is.EqualTo(0.0035).Within(1e-8));
        }

        /// <summary>
        /// A pump's pressure increase, from 0 to about 3e7 Pa, beside a heater's duty, from 0 to about 290 kW: two
        /// manipulated variables five orders of magnitude apart in SI, both starting at zero, with their errors in the
        /// flowsheet's units - bar and C as the Fluent API creates it, Pa and K in SI. Both targets are met in a few
        /// solves either way.
        /// </summary>
        [TestCase(false)]
        [TestCase(true)]
        public void APressureInPaBesideADutyInKWBothFromZero(bool si)
        {
            var fs = FluentFlowsheet.Create("SADJPQ").WithCompound("Water")
                .WithPropertyPackage(PropertyPackages.SteamTables);
            if (si) fs.Inner.FlowsheetOptions.SelectedUnitSystem = new DWSIM.SharedClasses.SystemsOfUnits.SI();
            var feed = fs.AddMaterialStream("Feed").At(25.0.Celsius(), 1.0.Bar()).WithMassFlow(2.0.KgPerSecond());
            var pumped = fs.AddMaterialStream("Pumped");
            var warm = fs.AddMaterialStream("Warm");
            var w1 = fs.AddEnergyStream("W-1");
            var q1 = fs.AddEnergyStream("Q-1");
            fs.AddPump("P-1").WithPressureIncrease(0.0.Pascal()).ConnectFeed(feed).ConnectProduct(pumped).ConnectEnergyFeed(w1, 1);
            fs.AddHeater("H-1").WithHeatAdded(0.0.Kilowatts()).ConnectFeed(pumped).ConnectProduct(warm).ConnectEnergyFeed(q1, 1);

            // the tolerances are in the flowsheet's units, as the errors are: 0.001 bar is 100 Pa
            var adjP = fs.AddAdjust("ADJ-P").Manipulates("P-1", "PROP_PU_0").Controls("Pumped", "PROP_MS_1")
                .WithTargetValue(300.0.Bar()).WithTolerance(si ? 100.0 : 0.001);
            var adjT = fs.AddAdjust("ADJ-T").Manipulates("H-1", "PROP_HT_3").Controls("Warm", "PROP_MS_0")
                .WithTargetValue(60.0.Celsius()).WithTolerance(0.001);

            int solves = 0;
            DWSIM.FlowsheetSolver.CustomEvent count = (sender, e, extra) =>
            {
                if (extra is DWSIM.Interfaces.ICalculationArgs a && a.Tag == "H-1") solves++;
            };
            DWSIM.FlowsheetSolver.FlowsheetSolver.UnitOpCalculationStarted += count;
            try { fs.Solve(); }
            finally { DWSIM.FlowsheetSolver.FlowsheetSolver.UnitOpCalculationStarted -= count; }

            TestContext.WriteLine($"{(si ? "SI" : "C, bar")}: pumped {pumped.PressurePa:F0} Pa, warm {warm.TemperatureK - 273.15:F4} C, H-1 solved {solves} times");
            Assert.That(adjP.Object.SimultaneousAdjust && adjT.Object.SimultaneousAdjust, Is.True);
            Assert.That(pumped.PressurePa, Is.EqualTo(3e7).Within(100.0));
            Assert.That(warm.TemperatureK, Is.EqualTo(333.15).Within(0.01));
            Assert.That(solves, Is.LessThanOrEqualTo(15));
        }

        /// <summary>A target no manipulated value reaches stops the solve with a message that names the adjusts.</summary>
        [Test]
        public void TheFailureNamesTheAdjusts()
        {
            Func<double[], double[]> f = x => new[] { x[0] * x[0] + 1.0, x[1] - 2.0 };
            var ex = Assert.Throws<Exception>(() =>
                DWSIM.FlowsheetSolver.SimultaneousAdjustSolver.Solve(new[] { 0.5, 1.0 }, new[] { 1e-6, 1e-6 }, f, (i, e) => { }, 25, "ADJ-1, ADJ-2"));
            TestContext.WriteLine(ex.Message);
            Assert.That(ex.Message, Does.Contain("ADJ-1, ADJ-2"));
        }
    }
}
