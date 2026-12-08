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
using System.Linq;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums;
using DWSIM.Interfaces.Enums.GraphicObjects;
using DWSIM.Localization;
using DWSIM.SharedClasses.SystemsOfUnits;
using DWSIM.UnitOperations.SpecialOps;
using DWSIM.UnitOperations.SpecialOps.Helpers;
using DWSIM.UnitOperations.UnitOperations;

namespace DWSIM.Automation.DynamicRunner.Setup
{
    /// <summary>
    /// Builds the level and pressure loops of a separator or a tank: a PI controller that reads the vessel and moves the
    /// opening of a valve, tuned from the vessel and the valve.
    /// </summary>
    public static class ControlLoops
    {
        /// <summary>True when a controller already reads this property of this object.</summary>
        public static bool AlreadyControlled(IFlowsheet flowsheet, string objectId, string propertyId)
        {
            return flowsheet.SimulationObjects.Values.OfType<PIDController>().Any(pid =>
            {
                var pv = pid.ControlledObjectData;
                return pv != null &&
                       string.Equals(pv.ID, objectId, StringComparison.Ordinal) &&
                       string.Equals(pv.PropertyName, propertyId, StringComparison.Ordinal);
            });
        }

        /// <summary>
        /// Builds the level loop: the controller reads the vessel level and moves the valve opening, reverse acting (a
        /// level above the setpoint opens the drain), on a 0-100 % span around the opening the valve has now. The
        /// setpoint is in metres.
        /// </summary>
        public static PIDController CreateLevelController(IFlowsheet flowsheet, ISimulationObject vessel, ISimulationObject valve,
                                                          double setpoint, double stepSeconds)
        {
            // L10n: the tag of the level controller that the wizard creates; LIC is the ISA code of a level controller and {0} is the vessel's tag.
            var pid = CreateController(flowsheet, vessel, valve, "Liquid Level", L10n.T("LIC-{0}", FlowsheetTopology.Tag(vessel)), setpoint, 40, -60);
            if (pid == null) return null;
            double kp, ki;
            if (LevelLoopTuning(flowsheet, vessel, valve, setpoint, pid.Offset, stepSeconds, out kp, out ki)) Tune(pid, kp, ki);
            flowsheet.UpdateInterface();
            return pid;
        }

        /// <summary>
        /// Builds the interface loop of a vessel with a third outlet: the controller reads the height of the heavy liquid
        /// and moves the opening of the valve on that outlet, reverse acting (an interface above the setpoint opens the
        /// drain), with the same tuning as a level loop on the heavy liquid. The setpoint is in metres.
        /// </summary>
        public static PIDController CreateInterfaceController(IFlowsheet flowsheet, ISimulationObject vessel, ISimulationObject valve,
                                                              double setpoint, double stepSeconds)
        {
            // L10n: the tag of the interface level controller that the wizard creates; LIC is the ISA code of a level controller, IF stands for interface and {0} is the vessel's tag.
            var pid = CreateController(flowsheet, vessel, valve, "Interface Level", L10n.T("LIC-{0}-IF", FlowsheetTopology.Tag(vessel)), setpoint, 40, 60);
            if (pid == null) return null;
            double kp, ki;
            if (LevelLoopTuning(flowsheet, vessel, valve, setpoint, pid.Offset, stepSeconds, out kp, out ki)) Tune(pid, kp, ki);
            flowsheet.UpdateInterface();
            return pid;
        }

        /// <summary>
        /// Builds the pressure loop: the controller reads the operating pressure of the vessel and moves the opening of
        /// the valve on its gas outlet, reverse acting (a pressure above the setpoint opens the valve). The setpoint is
        /// in pascal.
        /// </summary>
        public static PIDController CreatePressureController(IFlowsheet flowsheet, ISimulationObject vessel, ISimulationObject valve,
                                                             double setpoint, double stepSeconds)
        {
            // L10n: the tag of the pressure controller that the wizard creates; PIC is the ISA code of a pressure controller and {0} is the vessel's tag.
            var pid = CreateController(flowsheet, vessel, valve, "Operating Pressure", L10n.T("PIC-{0}", FlowsheetTopology.Tag(vessel)), setpoint, 40, -120);
            if (pid == null) return null;
            double kp, ki;
            if (PressureLoopTuning(flowsheet, vessel, valve, setpoint, pid.Offset, stepSeconds, out kp, out ki)) Tune(pid, kp, ki);
            flowsheet.UpdateInterface();
            return pid;
        }

        private static PIDController CreateController(IFlowsheet flowsheet, ISimulationObject vessel, ISimulationObject valve,
                                                      string property, string wantedTag, double setpointSI, int dx, int dy)
        {
            var tag = FlowsheetTopology.UniqueTag(flowsheet, wantedTag);
            var x = vessel.GraphicObject != null ? (int)vessel.GraphicObject.X + dx : 100;
            var y = vessel.GraphicObject != null ? (int)vessel.GraphicObject.Y + dy : 100;
            var pid = flowsheet.AddObject(ObjectType.Controller_PID, x, y, tag) as PIDController;
            if (pid == null) return null;

            var opening = 50.0;
            try { opening = Convert.ToDouble(valve.GetPropertyValue("PROP_VA_5"), CultureInfo.InvariantCulture); }
            catch { }
            if (double.IsNaN(opening) || opening < 0.0 || opening > 100.0) opening = 50.0;

            var tau = 0.0;
            try { tau = DynamicsReadiness.DynamicValue(valve, "Actuator Time Constant"); }
            catch { }

            pid.ControlledObjectData = Describe(flowsheet, vessel, property);
            if (tau > 0.0)
            {
                // the actuator starts where the valve is; its setpoint defaults to 100 %
                try { (valve as Valve)?.SetDynamicProperty("Opening Setpoint", opening); } catch { }
                pid.ManipulatedObjectData = Describe(flowsheet, valve, "Opening Setpoint");
            }
            else
            {
                pid.ManipulatedObjectData = Describe(flowsheet, valve, "PROP_VA_5");
            }

            pid.ReverseActing = true;
            pid.ManipulatedVariableSpan = 100.0;
            pid.Offset = opening;

            // the controller compares the setpoint with the value it reads, in the units it reads it in
            var units = pid.ControlledObjectData.Units;
            var sp = setpointSI;
            if (!string.IsNullOrEmpty(units))
            {
                try { sp = Converter.ConvertFromSI(units, setpointSI); } catch { }
            }
            pid.SetPoint = sp;
            pid.OutputMin = 0.0;
            pid.OutputMax = 100.0;
            pid.Active = true;
            pid.ManualOverride = false;

            // proportional and reset, no derivative: a generic starting point when the data for the tuning is missing
            pid.Kp = 1.0;
            pid.Ki = 0.1;
            pid.Kd = 0.0;
            return pid;
        }

        private static void Tune(PIDController pid, double kp, double ki)
        {
            pid.Kp = kp;
            pid.Ki = ki;
            // the integral term must be able to carry the valve across its whole range
            pid.WindupGuard = Math.Max(pid.WindupGuard, 1.5 / ki);
        }

        /// <summary>
        /// Lambda tuning of a PI level loop. The level integrates the imbalance between feed and drain, so the process
        /// gain is the drain flow one point of opening moves, over the liquid mass one metre of level holds:
        /// kProc = (W0 / op0) / (rho A), in m/s per % (a linear valve around its present opening). With the closed-loop
        /// time constant lambda set to a quarter of the time the vessel takes to turn its liquid over at the setpoint
        /// (at least ten integration steps), Kc = 2 / (kProc lambda) in % per m and Ti = 2 lambda. The controller works
        /// on the error divided by the setpoint and on a 0-100 % span, so Kp = Kc SP / 100 and Ki = Kp / Ti. Returns
        /// false when the flow, the density or the geometry is missing.
        /// </summary>
        internal static bool LevelLoopTuning(IFlowsheet flowsheet, ISimulationObject vessel, ISimulationObject valve,
                                             double setpoint, double opening, double stepSeconds,
                                             out double kp, out double ki)
        {
            kp = 0.0; ki = 0.0;
            try
            {
                var inlet = FlowsheetTopology.InletStream(flowsheet, valve, 0);
                if (inlet == null || setpoint <= 0.0 || opening <= 0.0) return false;

                var w0 = inlet.GetMassFlow();
                double rho = 0.0;
                if (inlet.Phases.TryGetValue(1, out var liquid) && liquid != null)
                    rho = liquid.Properties.density.GetValueOrDefault();
                if (rho <= 0.0) rho = inlet.Phases[0].Properties.density.GetValueOrDefault();

                var height = HoldupHeight(vessel);
                var volume = HoldupVolume(vessel);
                if (!(w0 > 0.0) || !(rho > 0.0) || !(height > 0.0) || !(volume > 0.0)) return false;

                var area = volume / height;
                var kProc = (w0 / opening) / (rho * area);
                var turnover = rho * area * setpoint / w0;
                var lambda = Math.Max(0.25 * turnover, 10.0 * Math.Max(stepSeconds, 0.1));

                var kc = 2.0 / (kProc * lambda);
                var ti = 2.0 * lambda;

                kp = kc * setpoint / 100.0;
                ki = kp / ti;
                return !double.IsNaN(kp) && !double.IsInfinity(kp) && kp > 0.0 && ki > 0.0;
            }
            catch { return false; }
        }

        /// <summary>
        /// Lambda tuning of a PI pressure loop. At a fixed temperature the pressure of the gas space is proportional to
        /// the gas mass m it holds, so m dP/dt = P (Win - Wout). The gas valve lets out more gas when the pressure rises,
        /// so the gas space settles by itself: with a = dWout/dP and b = dWout/dop, both taken from the valve's dynamic
        /// flow equation, the process is first order with gain K = b / a (Pa per %) and time constant tau = m / (P a).
        /// The closed-loop time constant lambda is twice the time the gas space takes to turn over (at least ten
        /// integration steps), and the SIMC rules give Kc = tau / (K lambda) and Ti = min(tau, 4 lambda), with tau taken
        /// as at least one integration step. When the valve can't give the two slopes, the gas space is taken as a pure
        /// integrator with kProc = (W0 / op0) P / m, Kc = 2 / (kProc lambda) and Ti = 2 lambda. The controller works on
        /// the error divided by the setpoint and on a 0-100 % span, so Kp = Kc SP / 100 and Ki = Kp / Ti. Returns false
        /// when the flow, the density or the geometry is missing.
        /// </summary>
        internal static bool PressureLoopTuning(IFlowsheet flowsheet, ISimulationObject vessel, ISimulationObject valve,
                                                double setpoint, double opening, double stepSeconds,
                                                out double kp, out double ki)
        {
            kp = 0.0; ki = 0.0;
            try
            {
                var inlet = FlowsheetTopology.InletStream(flowsheet, valve, 0);
                if (inlet == null || setpoint <= 0.0 || opening <= 0.0) return false;

                var w0 = inlet.GetMassFlow();
                var rho = inlet.Phases[0].Properties.density.GetValueOrDefault();
                var volume = HoldupVolume(vessel);
                var height = HoldupHeight(vessel);
                var level = DynamicsReadiness.DynamicValue(vessel, "Liquid Level");
                var gasFraction = height > 0.0 ? Math.Max(0.05, 1.0 - Math.Min(1.0, level / height)) : 0.5;
                var mass = rho * volume * gasFraction;
                if (!(w0 > 0.0) || !(rho > 0.0) || !(mass > 0.0)) return false;

                var turnover = mass / w0;
                var step = Math.Max(stepSeconds, 0.1);
                var lambda = Math.Max(2.0 * turnover, 10.0 * step);

                double kc, ti;
                if (ValveSlopes(flowsheet, valve, inlet, setpoint, opening, out var a, out var b))
                {
                    var gain = b / a;
                    var tau = Math.Max(mass / (setpoint * a), step);
                    kc = tau / (gain * lambda);
                    ti = Math.Min(tau, 4.0 * lambda);
                }
                else
                {
                    var kProc = (w0 / opening) * setpoint / mass;
                    kc = 2.0 / (kProc * lambda);
                    ti = 2.0 * lambda;
                }

                kp = kc * setpoint / 100.0;
                ki = kp / ti;
                return !double.IsNaN(kp) && !double.IsInfinity(kp) && kp > 0.0 && ki > 0.0;
            }
            catch { return false; }
        }

        /// <summary>
        /// The slopes of the gas flow through a valve at the given inlet pressure (Pa) and opening (%), from the valve's
        /// dynamic flow equation: a = dW/dP1 in kg/s per Pa and b = dW/dop in kg/s per %. The equation takes the gas
        /// density of the inlet stream as it is, so a also gets the term W / (2 P1) for a density that follows the
        /// pressure. Returns false when the valve isn't a valve in a Kv mode, or when a slope isn't positive.
        /// </summary>
        private static bool ValveSlopes(IFlowsheet flowsheet, ISimulationObject unit, DWSIM.Thermodynamics.Streams.MaterialStream inlet, double p1,
                                        double opening, out double a, out double b)
        {
            a = 0.0; b = 0.0;
            if (!(unit is Valve valve)) return false;
            if (valve.CalcMode != Valve.CalculationMode.Kv_General && valve.CalcMode != Valve.CalculationMode.Kv_Gas)
                return false;
            var outlet = FlowsheetTopology.OutletStream(flowsheet, valve, 0);
            if (outlet == null) return false;
            var p2 = outlet.GetPressure();
            if (!(p1 > p2) || !(p2 > 0.0)) return false;

            var present = valve.OpeningPct;
            try
            {
                valve.OpeningPct = opening;
                var kv0 = valve.GetEffectiveKv();
                var w0 = valve.DynamicMassFlow(inlet, kv0, p1, p2);
                var dp = 0.001 * p1;
                var w1 = valve.DynamicMassFlow(inlet, kv0, p1 + dp, p2);
                var dop = opening < 99.0 ? 1.0 : -1.0;
                valve.OpeningPct = opening + dop;
                var w2 = valve.DynamicMassFlow(inlet, valve.GetEffectiveKv(), p1, p2);
                a = (w1 - w0) / dp + 0.5 * w0 / p1;
                b = (w2 - w0) / dop;
                return w0 > 0.0 && a > 0.0 && b > 0.0 && !double.IsNaN(a) && !double.IsNaN(b);
            }
            catch { return false; }
            finally { valve.OpeningPct = present; }
        }

        /// <summary>The volume of a separator or a tank, in m3, as the dynamic model takes it.</summary>
        internal static double HoldupVolume(ISimulationObject holdup)
        {
            if (holdup is Tank tank) return tank.Volume;
            if (holdup is Vessel vessel)
            {
                try { return vessel.CalculateVolume(); } catch { }
            }
            return DynamicsReadiness.DynamicValue(holdup, "Volume");
        }

        /// <summary>The height available to the liquid of a separator or a tank, in m, as the dynamic model takes it.</summary>
        internal static double HoldupHeight(ISimulationObject holdup)
        {
            if (holdup is Vessel vessel)
            {
                try
                {
                    if (Convert.ToBoolean(vessel.GetDynamicProperty("Get Height from Dimensions")))
                        return vessel.Dimensions[1].Value;
                }
                catch { }
            }
            return DynamicsReadiness.DynamicValue(holdup, "Height");
        }

        /// <summary>
        /// Describes an object-property pair the way the controller expects it, resolving the display units from
        /// whichever catalogue the property belongs to.
        /// </summary>
        internal static SpecialOpObjectInfo Describe(IFlowsheet flowsheet, ISimulationObject obj, string propertyId)
        {
            var su = flowsheet.FlowsheetOptions.SelectedUnitSystem;

            var isDynamic = false;
            try { isDynamic = obj.IsDynamicProperty(propertyId); }
            catch { }

            var units = "";
            var unitsType = UnitOfMeasure.none;

            try
            {
                if (isDynamic)
                {
                    unitsType = obj.GetDynamicPropertyUnitType(propertyId);
                    units = su.GetCurrentUnits(unitsType);
                }
                else
                {
                    units = obj.GetPropertyUnit(propertyId, su);
                }
            }
            catch { }

            return new SpecialOpObjectInfo
            {
                ID = obj.Name,
                Name = FlowsheetTopology.Tag(obj),
                PropertyName = propertyId,
                ObjectType = DynamicsReadiness.SafeType(obj),
                Units = units ?? "",
                UnitsType = unitsType
            };
        }
    }
}
