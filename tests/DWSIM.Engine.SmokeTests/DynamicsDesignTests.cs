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
using DWSIM.Automation.DynamicRunner.Setup;
using DWSIM.Automation.FluentAPI;
using DWSIM.GlobalSettings;
using DWSIM.Interfaces;
using DWSIM.Thermodynamics.Streams;
using DWSIM.UnitOperations.SpecialOps;
using NUnit.Framework;
using DynEnums = DWSIM.Interfaces.Enums.Dynamics;
using Orientation = DWSIM.Automation.DynamicRunner.Setup.VesselOrientation;
using Tank = DWSIM.UnitOperations.UnitOperations.Tank;
using Valve = DWSIM.UnitOperations.UnitOperations.Valve;
using Vessel = DWSIM.UnitOperations.UnitOperations.Vessel;

namespace DWSIM.Engine.SmokeTests
{
    /// <summary>The engineering part of the Dynamics wizard: valve sizing, stream specifications and separator sizing.</summary>
    [TestFixture]
    public class DynamicsDesignTests
    {
        [OneTimeSetUp]
        public void Setup()
        {
            Settings.AutomationMode = true;
            Settings.InspectorEnabled = false;
            Settings.CultureInfo = "en";
        }

        /// <summary>
        /// A two-phase separator at 30 bar: the gas goes straight to a product, and the liquid drains through a valve
        /// in outlet-pressure mode that drops only 0.5 bar.
        /// </summary>
        private static IFlowsheet TwoPhaseSeparator(bool thirdOutlet = false)
        {
            var fs = Flowsheet.Create("DynamicsDesignSeparator")
                .WithCompounds("Methane", "Propane", "N-pentane", "N-heptane")
                .WithPropertyPackage(PropertyPackages.PengRobinson);
            var feed = fs.AddMaterialStream("feed").At(20.Celsius(), 30.Bar())
                .SetCompoundMolarFlow("Methane", 50.0).SetCompoundMolarFlow("Propane", 15.0)
                .SetCompoundMolarFlow("N-pentane", 15.0).SetCompoundMolarFlow("N-heptane", 20.0);
            var gas = fs.AddMaterialStream("gas");
            var liquid = fs.AddMaterialStream("liquid");
            var drained = fs.AddMaterialStream("drained");
            var sep = fs.AddSeparator("V-01").ConnectFeed(feed, 0).ConnectProduct(gas, 0).ConnectProduct(liquid, 1);
            if (thirdOutlet)
            {
                var water = fs.AddMaterialStream("heavy");
                sep.ConnectProduct(water, 2);
            }
            var lv = fs.AddValve("LV-01").WithCalcMode(Valve.CalculationMode.DeltaP).ConnectFeed(liquid, 0).ConnectProduct(drained, 0);
            lv.Object.DeltaP = 0.5e5;
            fs.AutoLayout();
            fs.Solve();
            return fs.Inner;
        }

        /// <summary>A water tank that drains through a valve to the atmosphere.</summary>
        private static IFlowsheet WaterTank()
        {
            var fs = Flowsheet.Create("DynamicsDesignTank")
                .WithCompound("Water")
                .WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("feed").At(25.Celsius(), 3.Atm()).WithMassFlow(10.0.KgPerSecond());
            var outlet = fs.AddMaterialStream("tank-outlet").At(25.Celsius(), 3.Atm());
            var product = fs.AddMaterialStream("product").At(25.Celsius(), 1.Atm());
            fs.AddTank("TK-01").ConnectFeed(feed, 0).ConnectProduct(outlet, 0);
            fs.AddValve("V-01").WithCalcMode(Valve.CalculationMode.OutletPressure).ConnectFeed(outlet, 0).ConnectProduct(product, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs.Inner;
        }

        private static T Object<T>(IFlowsheet fs, string tag) where T : class =>
            fs.SimulationObjects.Values.First(o => o.GraphicObject.Tag == tag) as T;

        [Test]
        public void DesignPressureDropFollowsThePhaseRule()
        {
            // liquid: max(70 kPa, 25 % of the gauge pressure)
            Assert.That(ValveDesigner.DesignPressureDrop(ValveFluid.Liquid, 0.0, 30e5), Is.EqualTo(0.25 * (30e5 - 101325.0)).Within(1.0));
            Assert.That(ValveDesigner.DesignPressureDrop(ValveFluid.Liquid, 0.0, 2e5), Is.EqualTo(70000.0).Within(1.0));
            // gas: max(50 kPa, 10 % of the pressure)
            Assert.That(ValveDesigner.DesignPressureDrop(ValveFluid.Gas, 1.0, 30e5), Is.EqualTo(3e5).Within(1.0));
            Assert.That(ValveDesigner.DesignPressureDrop(ValveFluid.Gas, 1.0, 3e5), Is.EqualTo(50000.0).Within(1.0));
            // the outlet stays at half the inlet or more, and a product isn't pushed below the atmosphere
            Assert.That(ValveDesigner.DesignPressureDrop(ValveFluid.Liquid, 0.0, 1.2e5), Is.EqualTo(1.2e5 - 101325.0).Within(1.0));
            Assert.That(ValveDesigner.DesignPressureDrop(ValveFluid.Gas, 1.0, 0.8e5), Is.EqualTo(0.4e5).Within(1.0));
        }

        [Test]
        public void ValvesAreSizedFromTheDynamicFlowEquation()
        {
            var fs = TwoPhaseSeparator();
            var designs = ValveDesigner.Propose(fs);

            var lv = designs.Single(d => d.Tag == "LV-01");
            Assert.That(lv.Role, Is.EqualTo(ValveRole.LiquidDrain));
            Assert.That(lv.Fluid, Is.EqualTo(ValveFluid.Liquid));
            Assert.That(lv.FreeSide, Is.EqualTo(ValveFreeSide.Outlet));
            Assert.That(lv.Characteristic, Is.EqualTo(Valve.OpeningKvRelationshipType.Linear), "a level drain with the default characteristic goes linear");
            Assert.That(lv.NeedsChange, Is.True, "a valve in DeltaP mode can't calculate its own flow");
            // 0.5 bar is less than half the rule, so the product falls to give the valve the design drop
            Assert.That(lv.DeltaP, Is.EqualTo(ValveDesigner.DesignPressureDrop(ValveFluid.Liquid, 0.0, lv.P1Converged)).Within(1.0));
            Assert.That(lv.Opening, Is.EqualTo(50.0));
            Assert.That(lv.Kv, Is.GreaterThan(0.0));

            // the rated coefficient times the characteristic at the design opening passes the converged flow
            var check = new Valve { CalcMode = Valve.CalculationMode.Kv_General };
            var flow = check.DynamicMassFlow(lv.Inlet, lv.Kv * ValveDesigner.Factor(lv, lv.Opening), lv.P1, lv.P2);
            Assert.That(flow, Is.EqualTo(lv.MassFlow).Within(1e-6 * lv.MassFlow));

            var pv = designs.Single(d => d.IsNew);
            Assert.That(pv.Role, Is.EqualTo(ValveRole.GasOutlet));
            Assert.That(pv.Tag, Is.EqualTo("PV-V-01"));
            Assert.That(pv.Characteristic, Is.EqualTo(Valve.OpeningKvRelationshipType.EqualPercentage));
            Assert.That(pv.DeltaP, Is.EqualTo(ValveDesigner.DesignPressureDrop(ValveFluid.Gas, 1.0, pv.P1Converged)).Within(1.0));
            Assert.That(pv.Kv, Is.GreaterThan(0.0));
            Assert.That(fs.SimulationObjects.Values.OfType<Valve>().Count(), Is.EqualTo(1), "Propose doesn't change the flowsheet");
        }

        [Test]
        public void TypingAFlowCoefficientMovesTheOpening()
        {
            var fs = TwoPhaseSeparator();
            var lv = ValveDesigner.Propose(fs).Single(d => d.Tag == "LV-01");
            var kv = lv.Kv;
            lv.Kv = 2.0 * kv;
            ValveDesigner.UpdateOpening(lv);
            Assert.That(lv.Opening, Is.EqualTo(25.0).Within(1e-6), "a linear valve twice as large passes the flow at half the opening");
        }

        [Test]
        public void AppliedValvesKeepTheConvergedFlowAndGiveTheProductTheDesignPressure()
        {
            var fs = TwoPhaseSeparator();
            var designs = ValveDesigner.Propose(fs);
            foreach (var d in designs) ValveDesigner.Apply(fs, d);
            var errors = fs.RequestCalculationAndWait();
            Assert.That(errors, Is.Empty, string.Join("; ", errors.Select(e => e.Message)));

            Assert.That(fs.SimulationObjects.Values.OfType<Valve>().Count(), Is.EqualTo(2));
            foreach (var d in designs)
            {
                var valve = d.Valve;
                Assert.That(valve.CalcMode, Is.EqualTo(Valve.CalculationMode.Kv_General), d.Tag);
                Assert.That(valve.EnableOpeningKvRelationship, Is.True, d.Tag);
                var outlet = (MaterialStream)FlowsheetTopologyProbe.Outlet(fs, valve);
                Assert.That(outlet.GetPressure(), Is.EqualTo(d.P2).Within(0.01 * d.DeltaP), d.Tag + ": the product leaves at the design pressure");
                Assert.That(outlet.GetMassFlow(), Is.EqualTo(d.MassFlow).Within(1e-6 * d.MassFlow), d.Tag);
            }

            // the inserted valve sits between the separator and a new product
            var pv = Object<Valve>(fs, "PV-V-01");
            Assert.That(pv, Is.Not.Null);
            var gas = Object<MaterialStream>(fs, "gas");
            Assert.That(FlowsheetTopologyProbe.Sink(fs, gas), Is.SameAs(pv));
        }

        [Test]
        public void StreamsHoldFlowAtTheFeedsAndPressureElsewhere()
        {
            var fs = TwoPhaseSeparator();
            var liquid = Object<MaterialStream>(fs, "liquid");
            liquid.DynamicsSpec = DynEnums.DynamicsSpecType.Flow;
            var designs = BoundaryStreams.Propose(fs);

            var feed = designs.Single(d => d.Tag == "feed");
            Assert.That(feed.Role, Is.EqualTo(StreamRole.Feed));
            Assert.That(feed.Spec, Is.EqualTo(DynEnums.DynamicsSpecType.Flow));
            Assert.That(feed.SetBy, Is.EqualTo("V-01"));
            Assert.That(feed.NeedsChange, Is.True, "a new stream holds its pressure");

            var drained = designs.Single(d => d.Tag == "drained");
            Assert.That(drained.Role, Is.EqualTo(StreamRole.Product));
            Assert.That(drained.Spec, Is.EqualTo(DynEnums.DynamicsSpecType.Pressure));
            Assert.That(drained.NeedsChange, Is.False);

            var interior = designs.Single(d => d.Tag == "liquid");
            Assert.That(interior.Role, Is.EqualTo(StreamRole.Interior));
            Assert.That(interior.Spec, Is.EqualTo(DynEnums.DynamicsSpecType.Pressure));
            Assert.That(interior.NeedsChange, Is.True);

            var valves = ValveDesigner.Propose(fs);
            BoundaryStreams.TakePressuresFromValves(designs, valves);
            Assert.That(drained.Pressure, Is.EqualTo(valves.Single(v => v.Tag == "LV-01").P2).Within(1.0));

            foreach (var d in designs) BoundaryStreams.Apply(d);
            Assert.That(Object<MaterialStream>(fs, "feed").DynamicsSpec, Is.EqualTo(DynEnums.DynamicsSpecType.Flow));
            Assert.That(liquid.DynamicsSpec, Is.EqualTo(DynEnums.DynamicsSpecType.Pressure));
        }

        [Test]
        public void GasSeparatorStandsUpAndHoldsTheLiquidForTheResidenceTime()
        {
            var fs = TwoPhaseSeparator();
            var valves = ValveDesigner.Propose(fs);
            var d = SeparatorDesigner.Propose(fs, valves).Single();

            Assert.That(d.IsThreePhase, Is.False);
            Assert.That(d.Orientation, Is.EqualTo(Orientation.Vertical));
            var feedFlow = Object<MaterialStream>(fs, "feed").GetMassFlow();
            Assert.That(d.GasMassFlow + d.LiquidMassFlow, Is.EqualTo(feedFlow).Within(1e-4 * feedFlow), "the flash closes the balance to its tolerance");
            Assert.That(d.GasDensity, Is.GreaterThan(0.0));
            Assert.That(d.LiquidDensity, Is.GreaterThan(d.GasDensity));
            Assert.That(d.TargetResidenceSeconds, Is.EqualTo(300.0), "the residence time of the options, 5 min by default");
            Assert.That(d.LiquidResidenceSeconds, Is.GreaterThanOrEqualTo(d.TargetResidenceSeconds * 0.999));
            Assert.That(d.GasLoadPct, Is.LessThanOrEqualTo(100.0 * SeparatorDesigner.GasDesignFraction / 1.2 + 1e-6));
            Assert.That(d.Length / d.Diameter, Is.InRange(SeparatorDesigner.MinimumSlenderness - 0.2, SeparatorDesigner.MaximumSlenderness + 0.2));
            Assert.That(d.ChangeGeometry, Is.True, "the default vessel of 1 m3 starts empty");
            Assert.That(d.PressureControl, Is.EqualTo(LoopChoice.Create), "the valve the design inserts will hold the pressure");
            Assert.That(d.LevelControl, Is.EqualTo(LoopChoice.Create));

            SeparatorDesigner.ApplyGeometry(d);
            var vessel = (Vessel)d.Holdup;
            Assert.That(vessel.CalculateVolume(), Is.EqualTo(d.Volume).Within(1e-6 * d.Volume));
            Assert.That(Convert.ToDouble(vessel.GetDynamicProperty("Height")), Is.EqualTo(d.Length).Within(1e-9));
            Assert.That(Convert.ToDouble(vessel.GetDynamicProperty("Liquid Level")), Is.EqualTo(d.LevelSetpoint).Within(1e-9));
            Assert.That(Convert.ToBoolean(vessel.GetDynamicProperty("Initialize at Liquid Level")), Is.True);
        }

        [Test]
        public void ThirdOutletLaysTheSeparatorDown()
        {
            var fs = TwoPhaseSeparator(thirdOutlet: true);
            var d = SeparatorDesigner.Propose(fs, ValveDesigner.Propose(fs)).Single();
            Assert.That(d.IsThreePhase, Is.True);
            Assert.That(d.Orientation, Is.EqualTo(Orientation.Horizontal));
            Assert.That(d.Length / d.Diameter, Is.EqualTo(SeparatorDesigner.HorizontalSlenderness).Within(0.15));
            Assert.That(d.AvailableHeight, Is.EqualTo(d.Diameter), "the liquid of a horizontal vessel rises across the diameter");
            Assert.That(d.LiquidResidenceSeconds, Is.GreaterThanOrEqualTo(d.TargetResidenceSeconds * 0.999));

            SeparatorDesigner.ApplyGeometry(d);
            var vessel = (Vessel)d.Holdup;
            Assert.That(vessel.SelectedEquipmentType, Is.EqualTo("Horizontal"));
            Assert.That(ControlLoopsProbe.Height(vessel), Is.EqualTo(d.Diameter).Within(1e-9));
        }

        [Test]
        public void LoopsGoOnTheValvesAfterTheyAreInserted()
        {
            var fs = TwoPhaseSeparator();
            var valves = ValveDesigner.Propose(fs);
            var d = SeparatorDesigner.Propose(fs, valves).Single();
            SeparatorDesigner.ApplyGeometry(d);
            foreach (var v in valves) ValveDesigner.Apply(fs, v);
            var built = SeparatorDesigner.ApplyLoops(fs, d, 1.0);

            Assert.That(built.Count, Is.EqualTo(2));
            var pic = built.Single(p => p.ControlledObjectData.PropertyName == "Operating Pressure");
            var lic = built.Single(p => p.ControlledObjectData.PropertyName == "Liquid Level");
            Assert.That(pic.GraphicObject.Tag, Is.EqualTo("PIC-V-01"));
            Assert.That(pic.ManipulatedObjectData.ID, Is.EqualTo(Object<Valve>(fs, "PV-V-01").Name));
            Assert.That(lic.ManipulatedObjectData.ID, Is.EqualTo(Object<Valve>(fs, "LV-01").Name));
            Assert.That(pic.ReverseActing && lic.ReverseActing, Is.True);
            // the setpoints are in the units the controller reads
            var units = fs.FlowsheetOptions.SelectedUnitSystem;
            Assert.That(pic.SetPoint, Is.EqualTo(DWSIM.SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(units.pressure, d.Pressure)).Within(1e-6 * pic.SetPoint));
            Assert.That(lic.SetPoint, Is.EqualTo(DWSIM.SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(units.distance, d.LevelSetpoint)).Within(1e-9));
            Assert.That(pic.Kp, Is.GreaterThan(0.0));
            Assert.That(lic.Kp, Is.GreaterThan(0.0));

            // a second pass doesn't build them again
            var again = SeparatorDesigner.Propose(fs, ValveDesigner.Propose(fs)).Single();
            Assert.That(again.PressureControl, Is.EqualTo(LoopChoice.Exists));
            Assert.That(again.LevelControl, Is.EqualTo(LoopChoice.Exists));
        }

        [Test]
        public void AValveWithoutFlowGoesToAKvMode()
        {
            var fs = Flowsheet.Create("DynamicsDesignNoFlow")
                .WithCompound("Water")
                .WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("feed").At(25.Celsius(), 3.Atm()).WithMassFlow(0.0.KgPerSecond());
            var product = fs.AddMaterialStream("product");
            var lv = fs.AddValve("V-01").WithCalcMode(Valve.CalculationMode.DeltaP).ConnectFeed(feed, 0).ConnectProduct(product, 0);
            lv.Object.DeltaP = 0.5e5;
            fs.AutoLayout();
            fs.Solve();

            var d = ValveDesigner.Propose(fs.Inner).Single();
            Assert.That(d.NeedsChange, Is.True, d.Reason);
            Assert.That(d.Kv, Is.EqualTo(d.KvNow > 0.0 ? d.KvNow : 100.0));
            ValveDesigner.Apply(fs.Inner, d);
            Assert.That(Object<Valve>(fs.Inner, "V-01").CalcMode, Is.Not.EqualTo(Valve.CalculationMode.DeltaP));
        }

        [Test]
        public void TheSeparatorPressureComesFromItsOutlets()
        {
            var fs = TwoPhaseSeparator();
            var vessel = Object<Vessel>(fs, "V-01");
            // a state left by an earlier dynamic run
            vessel.SetDynamicProperty("Operating Pressure", 1.0e5);
            var d = SeparatorDesigner.Propose(fs, ValveDesigner.Propose(fs)).Single();
            Assert.That(d.Pressure, Is.EqualTo(30.0e5).Within(1.0));
        }

        [Test]
        public void AResizedVesselBuildsItsContentAgain()
        {
            var fs = TwoPhaseSeparator();
            var d = SeparatorDesigner.Propose(fs, ValveDesigner.Propose(fs)).Single();
            SeparatorDesigner.ApplyGeometry(d);
            Assert.That(Convert.ToBoolean(((Vessel)d.Holdup).GetDynamicProperty("Reset Content")), Is.True);
        }

        [Test]
        public void WaterTankIsSizedAndItsDrainValveResized()
        {
            var fs = WaterTank();
            var valves = ValveDesigner.Propose(fs);
            var v = valves.Single();
            Assert.That(v.Role, Is.EqualTo(ValveRole.LiquidDrain));
            Assert.That(v.Holdup, Is.InstanceOf<Tank>());
            Assert.That(v.NeedsChange, Is.True, "outlet-pressure mode");
            Assert.That(v.FreeSide, Is.EqualTo(ValveFreeSide.Outlet));
            // 3 atm to 1 atm already drops more than the rule, so the converged pressures stay
            Assert.That(v.P2, Is.EqualTo(v.P2Converged).Within(1.0));

            var d = SeparatorDesigner.Propose(fs, valves).Single();
            Assert.That(d.IsTank, Is.True);
            Assert.That(d.GasLoadPct, Is.NaN);
            Assert.That(d.Length / d.Diameter, Is.EqualTo(SeparatorDesigner.TankSlenderness).Within(0.1));
            Assert.That(d.LiquidResidenceSeconds, Is.GreaterThanOrEqualTo(d.TargetResidenceSeconds * 0.999));
            Assert.That(d.LevelControl, Is.EqualTo(LoopChoice.Create));
            Assert.That(d.PressureControl, Is.EqualTo(LoopChoice.NotPossible));

            SeparatorDesigner.ApplyGeometry(d);
            var tank = (Tank)d.Holdup;
            Assert.That(tank.Volume, Is.EqualTo(d.Volume).Within(1e-9));
            Assert.That(Convert.ToDouble(tank.GetDynamicProperty("Height")), Is.EqualTo(d.Length).Within(1e-9));
            ValveDesigner.Apply(fs, v);
            var built = SeparatorDesigner.ApplyLoops(fs, d, 1.0);
            Assert.That(built.Single().ControlledObjectData.PropertyName, Is.EqualTo("Liquid Level"));
        }
    }

    /// <summary>Reaches the internal helpers of the setup engine through the same calls the engine makes.</summary>
    internal static class FlowsheetTopologyProbe
    {
        public static ISimulationObject Outlet(IFlowsheet fs, ISimulationObject unit)
        {
            var c = unit.GraphicObject.OutputConnectors[0];
            return fs.SimulationObjects[c.AttachedConnector.AttachedTo.Name];
        }

        public static ISimulationObject Sink(IFlowsheet fs, ISimulationObject stream)
        {
            var c = stream.GraphicObject.OutputConnectors.First(x => x.IsAttached);
            return fs.SimulationObjects[c.AttachedConnector.AttachedTo.Name];
        }
    }

    internal static class ControlLoopsProbe
    {
        public static double Height(Vessel vessel) => Convert.ToDouble(vessel.GetDynamicProperty("Height"));
    }
}
