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
using System.Linq;
using System.Xml.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.GlobalSettings;
using DWSIM.Interfaces;
using DWSIM.Thermodynamics.Streams;
using NUnit.Framework;
using DynSpec = DWSIM.Interfaces.Enums.Dynamics.DynamicsSpecType;
using Valve = DWSIM.UnitOperations.UnitOperations.Valve;

namespace DWSIM.Engine.SmokeTests
{
    /// <summary>
    /// The valve in dynamic mode, Kv modes: with one stream holding its flow, the free pressure comes from the same flow
    /// equation (ISA forms, choked limits included) that the valve uses between two pressures.
    /// </summary>
    [TestFixture]
    public class ValveFlowSpecTests
    {
        [OneTimeSetUp]
        public void Setup()
        {
            Settings.AutomationMode = true;
            Settings.InspectorEnabled = false;
            Settings.CultureInfo = "en";
        }

        private sealed class Case
        {
            public IFlowsheet Flowsheet;
            public Valve Valve;
            public MaterialStream Inlet, Outlet;
            public double W, P1, P2, Kv;
        }

        /// <summary>A feed through a valve to a product, solved at steady state, and a Kv that passes the feed flow between P1 and P2.</summary>
        private static Case Build(string compound, string package, double tC, double p1Bar, double p2Bar, double wKgS)
        {
            var f = Flowsheet.Create("ValveFlowSpec").WithCompound(compound).WithPropertyPackage(package);
            var feed = f.AddMaterialStream("feed").At(tC.Celsius(), p1Bar.Bar()).WithMassFlow(wKgS.KgPerSecond());
            var product = f.AddMaterialStream("product");
            var v = f.AddValve("V").WithCalcMode(Valve.CalculationMode.DeltaP).ConnectFeed(feed, 0).ConnectProduct(product, 0);
            v.Object.DeltaP = (p1Bar - p2Bar) * 1e5;
            f.AutoLayout();
            f.Solve();
            var fs = f.Inner;
            fs.DynamicsManager.IntegratorList["int"] = new DWSIM.DynamicsManager.Integrator
            {
                ID = "int", Description = "int", IntegrationStep = TimeSpan.FromSeconds(1), Duration = TimeSpan.FromSeconds(10),
                ShouldCalculateEquilibrium = true, ShouldCalculatePressureFlow = true, ShouldCalculateControl = true
            };
            fs.DynamicsManager.ScheduleList["sch"] = new DWSIM.DynamicsManager.Schedule { ID = "sch", Description = "sch", CurrentIntegrator = "int", UseCurrentStateAsInitial = true };
            fs.DynamicsManager.CurrentSchedule = "sch";

            var c = new Case { Flowsheet = fs, Valve = v.Object };
            c.Inlet = (MaterialStream)fs.SimulationObjects.Values.OfType<MaterialStream>().First(s => s.GraphicObject.Tag == "feed");
            c.Outlet = (MaterialStream)fs.SimulationObjects.Values.OfType<MaterialStream>().First(s => s.GraphicObject.Tag == "product");
            c.W = c.Inlet.GetMassFlow();
            c.P1 = c.Inlet.GetPressure();
            c.P2 = p2Bar * 1e5;
            c.Valve.EnableOpeningKvRelationship = false;
            c.Valve.FlowCoefficient = Valve.FlowCoefficientType.Kv;
            c.Valve.CalcMode = Valve.CalculationMode.Kv_General;
            c.Kv = c.W / c.Valve.DynamicMassFlow(c.Inlet, 1.0, c.P1, c.P2);
            c.Valve.Kv = c.Kv;
            return c;
        }

        /// <summary>The inlet pressure the dynamic model finds with the inlet in Flow and the outlet at P2.</summary>
        private static double InletPressure(Case c)
        {
            c.Inlet.DynamicsSpec = DynSpec.Flow;
            c.Outlet.DynamicsSpec = DynSpec.Pressure;
            c.Outlet.SetPressure(c.P2);
            c.Valve.RunDynamicModel();
            var p1 = c.Inlet.GetPressure();
            c.Inlet.SetPressure(c.P1);
            return p1;
        }

        /// <summary>The outlet pressure the dynamic model finds with the inlet at P1 and the outlet in Flow.</summary>
        private static double OutletPressure(Case c, double w)
        {
            c.Inlet.DynamicsSpec = DynSpec.Pressure;
            c.Outlet.DynamicsSpec = DynSpec.Flow;
            c.Inlet.SetPressure(c.P1);
            c.Outlet.SetMassFlow(w);
            c.Valve.RunDynamicModel();
            return c.Outlet.GetPressure();
        }

        [TestCase("Methane", PropertyPackages.PengRobinson, 25.0, 30.0, 20.0, 1.0, false, TestName = "Gas, not choked")]
        [TestCase("Methane", PropertyPackages.PengRobinson, 25.0, 30.0, 8.0, 1.0, true, TestName = "Gas, choked")]
        [TestCase("Water", PropertyPackages.SteamTables, 25.0, 3.0, 1.0, 5.0, false, TestName = "Subcooled water")]
        [TestCase("Water", PropertyPackages.SteamTables, 130.0, 3.0, 1.0, 5.0, true, TestName = "Water near its vapour pressure, choked")]
        public void TheFreePressureComesFromTheValveEquation(string compound, string package, double tC, double p1, double p2, double w, bool choked)
        {
            var c = Build(compound, package, tC, p1, p2, w);
            Assert.That(c.Valve.SolveFlowSpecWithValveEquation, Is.True, "a new valve turns the option on");

            Assert.That(InletPressure(c), Is.EqualTo(c.P1).Within(1e-5 * c.P1), "inlet in Flow");

            var p2Found = OutletPressure(c, c.W);
            if (choked)
            {
                // the flow doesn't depend on P2 below the choke: the outlet takes the pressure at which the flow chokes
                Assert.That(p2Found, Is.GreaterThan(c.P2 + 0.1e5));
                Assert.That(c.Valve.DynamicMassFlow(c.Inlet, c.Kv, c.P1, p2Found), Is.EqualTo(c.W).Within(1e-5 * c.W));
                Assert.That(c.Valve.DynamicMassFlow(c.Inlet, c.Kv, c.P1, 0.5 * (p2Found + c.P2)), Is.EqualTo(c.W).Within(1e-5 * c.W));
            }
            else
            {
                Assert.That(p2Found, Is.EqualTo(c.P2).Within(1e-5 * c.P1), "outlet in Flow");
            }
        }

        [Test]
        public void AnOutletFlowAboveTheChokedCapacityIsReported()
        {
            var c = Build("Methane", PropertyPackages.PengRobinson, 25.0, 30.0, 8.0, 1.0);
            var ex = Assert.Catch<Exception>(() => OutletPressure(c, 1.5 * c.W));
            Assert.That(ex.Message, Does.Contain("can't pass the flow"));
        }

        [Test]
        public void TheSteadyStateAtTheChokedCapacityGivesThePressureWhereTheFlowChokes()
        {
            var c = Build("Water", PropertyPackages.SteamTables, 130.0, 3.0, 1.0, 5.0);
            c.Valve.Calculate();
            var p2 = c.Valve.OutletPressure.GetValueOrDefault();
            Assert.That(p2, Is.GreaterThan(c.P2 + 0.1e5), "the steady state can't see the pressure downstream of a choked valve");
            Assert.That(OutletPressure(c, c.W), Is.EqualTo(p2).Within(1e-4 * c.P1), "the steady state and the dynamic model agree on it");
        }

        [Test]
        public void FilesSavedBeforeTheOptionKeepTheSimplifiedForms()
        {
            Assert.That(new Valve("V", "").SolveFlowSpecWithValveEquation, Is.True);
            Assert.That(new Valve().SolveFlowSpecWithValveEquation, Is.False);

            var saved = new Valve("V", "").SaveData();
            Assert.That(saved.Any(e => e.Name.LocalName == "SolveFlowSpecWithValveEquation"), Is.True);

            var again = new Valve();
            again.LoadData(saved);
            Assert.That(again.SolveFlowSpecWithValveEquation, Is.True, "a saved valve keeps the option");

            var old = new Valve();
            old.LoadData(saved.Where(e => e.Name.LocalName != "SolveFlowSpecWithValveEquation").ToList());
            Assert.That(old.SolveFlowSpecWithValveEquation, Is.False, "a valve from an older file loads with the option off");

            // with the option off, the inlet pressure comes from the simplified gas form, as in earlier versions
            var c = Build("Methane", PropertyPackages.PengRobinson, 25.0, 30.0, 20.0, 1.0);
            c.Valve.SolveFlowSpecWithValveEquation = false;
            Assert.That(InletPressure(c), Is.Not.EqualTo(c.P1).Within(0.01 * c.P1));
        }
    }
}
