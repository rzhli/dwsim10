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
using DWSIM.Interfaces;
using DWSIM.Localization;
using DWSIM.Thermodynamics.Streams;
using DWSIM.UnitOperations.SpecialOps;
using DWSIM.UnitOperations.UnitOperations;

namespace DWSIM.Automation.DynamicRunner.Setup
{
    public enum VesselOrientation { Vertical, Horizontal }

    /// <summary>Whether the wizard can build a control loop on a vessel.</summary>
    public enum LoopChoice
    {
        /// <summary>The wizard can build the loop.</summary>
        Create,
        /// <summary>A controller already reads the variable.</summary>
        Exists,
        /// <summary>The outlet doesn't go through a valve, or the vessel doesn't have that phase.</summary>
        NotPossible,
    }

    /// <summary>
    /// The design of one separator or tank for the dynamic run: its geometry, its normal liquid level and the control
    /// loops that hold its level and its pressure. Lengths are in m, volumes in m3, flows in kg/s and m3/s, densities in
    /// kg/m3 and times in s. The length of a vertical vessel is its height between the tangent lines.
    /// </summary>
    public sealed class SeparatorDesign
    {
        public ISimulationObject Holdup { get; internal set; }
        public string Tag { get; internal set; }
        public bool IsTank => Holdup is Tank;
        /// <summary>True when the vessel has a third outlet, for the heavy liquid.</summary>
        public bool IsThreePhase { get; internal set; }

        public double GasMassFlow { get; internal set; }
        public double LiquidMassFlow { get; internal set; }
        public double GasVolumeFlow { get; internal set; }
        public double LiquidVolumeFlow { get; internal set; }
        /// <summary>The volume flow of the heavy liquid, on the third outlet.</summary>
        public double HeavyVolumeFlow { get; internal set; }
        public double GasDensity { get; internal set; }
        public double LiquidDensity { get; internal set; }
        public double Pressure { get; internal set; }
        /// <summary>The liquid residence time the design aims at.</summary>
        public double TargetResidenceSeconds { get; internal set; }

        public VesselOrientation CurrentOrientation { get; internal set; }
        public double CurrentVolume { get; internal set; }
        public double CurrentHeight { get; internal set; }
        public double CurrentLevel { get; internal set; }
        public double CurrentResidenceSeconds { get; internal set; } = double.NaN;

        public VesselOrientation Orientation { get; set; }
        /// <summary>The inside diameter.</summary>
        public double Diameter { get; set; }
        /// <summary>The length between the tangent lines: the height of a vertical vessel or a tank.</summary>
        public double Length { get; set; }
        /// <summary>The normal liquid level, as a fraction of the height available to the liquid.</summary>
        public double LevelFraction { get; set; } = 0.5;

        /// <summary>The volume of the design, with 2:1 ellipsoidal heads on a vessel and a flat bottom on a tank.</summary>
        public double Volume => SeparatorDesigner.VolumeOf(IsTank, Diameter, Length);
        /// <summary>The height the dynamic model gives the liquid: the length of a vertical vessel or a tank, the diameter of a horizontal one.</summary>
        public double AvailableHeight => Orientation == VesselOrientation.Horizontal && !IsTank ? Diameter : Length;
        public double LevelSetpoint => LevelFraction * AvailableHeight;
        /// <summary>The time the liquid stays in the vessel at the normal level.</summary>
        public double LiquidResidenceSeconds => LiquidVolumeFlow > 0.0 ? LevelFraction * Volume / LiquidVolumeFlow : double.NaN;
        /// <summary>The gas velocity as a percentage of the Souders-Brown limit, or NaN for a vessel without gas.</summary>
        public double GasLoadPct => SeparatorDesigner.GasLoad(this);

        /// <summary>True when a valve on the gas outlet can hold the pressure, and whether the loop is there.</summary>
        public LoopChoice PressureControl { get; internal set; } = LoopChoice.NotPossible;
        public LoopChoice LevelControl { get; internal set; } = LoopChoice.NotPossible;
        /// <summary>
        /// True when a valve on the third outlet can hold the interface between the two liquids, and whether the loop
        /// is there. The wizard builds it together with the level loop.
        /// </summary>
        public LoopChoice InterfaceControl { get; internal set; } = LoopChoice.NotPossible;
        /// <summary>
        /// The interface level that goes with a liquid level, in m: the dynamic model maps the liquid volumes to heights
        /// in proportion, and the heavy liquid takes its share of the liquid that comes in.
        /// </summary>
        public double InterfaceFor(double level) => LiquidVolumeFlow > 0.0 ? level * HeavyVolumeFlow / LiquidVolumeFlow : double.NaN;
        public bool AddPressureControl { get; set; }
        public bool AddLevelControl { get; set; }

        /// <summary>True when the wizard changes the geometry or the level of the vessel.</summary>
        public bool ChangeGeometry { get; set; }
        public DynamicsIssueSeverity Severity { get; internal set; } = DynamicsIssueSeverity.Info;
        /// <summary>Why the design changes the vessel, or what the user should know, in sentences.</summary>
        public string Reason { get; internal set; } = "";
    }

    /// <summary>
    /// Sizes the separators and tanks for the dynamic run. The gas section follows the Souders-Brown limit, and the
    /// liquid section holds the liquid for the residence time at the normal level. A vessel goes horizontal when it
    /// separates two liquids, when its liquid volume is large next to its gas volume, or when it doesn't have gas.
    /// </summary>
    public static class SeparatorDesigner
    {
        /// <summary>The Souders-Brown coefficient of a vertical vessel with a mesh pad, in m/s; a horizontal vessel takes 1.25 times it.</summary>
        public const double SoudersBrownK = 0.0692;
        public const double MinimumDiameter = 0.3, MinimumLength = 1.0;
        public const double MinimumSlenderness = 2.5, MaximumSlenderness = 5.0, HorizontalSlenderness = 3.0, TankSlenderness = 1.5;
        /// <summary>The gas section runs at this fraction of the Souders-Brown limit, before the surge factor.</summary>
        public const double GasDesignFraction = 0.9;

        /// <summary>The separators and tanks of the flowsheet, each with a design. Nothing changes on the flowsheet.</summary>
        public static List<SeparatorDesign> Propose(IFlowsheet flowsheet, IEnumerable<ValveDesign> valves = null, DynamicsSetupOptions options = null)
        {
            if (options == null) options = new DynamicsSetupOptions();
            var valveList = valves?.ToList() ?? new List<ValveDesign>();
            var designs = new List<SeparatorDesign>();
            foreach (var holdup in flowsheet.SimulationObjects.Values.Where(FlowsheetTopology.IsHoldup).ToList())
            {
                if (holdup.GraphicObject == null || !holdup.GraphicObject.Active) continue;
                var d = new SeparatorDesign { Holdup = holdup, Tag = FlowsheetTopology.Tag(holdup), LevelFraction = options.InitialLevelFraction };
                if (!(d.LevelFraction > 0.05 && d.LevelFraction < 0.95)) d.LevelFraction = 0.5;
                ReadFlows(flowsheet, d);
                ReadGeometry(d);
                d.TargetResidenceSeconds = options.TargetResidenceTimeSeconds > 0.0 ? options.TargetResidenceTimeSeconds : 300.0;
                d.Orientation = ChooseOrientation(d);
                Size(d);
                Loops(flowsheet, d, valveList);
                Judge(d);
                designs.Add(d);
            }
            return designs.OrderBy(d => d.Tag, StringComparer.Ordinal).ToList();
        }

        /// <summary>The flows and densities of the phases, read from the outlet streams.</summary>
        private static void ReadFlows(IFlowsheet flowsheet, SeparatorDesign d)
        {
            var holdup = d.Holdup;
            if (holdup is Vessel)
            {
                var gas = FlowsheetTopology.OutletStream(flowsheet, holdup, 0);
                var light = FlowsheetTopology.OutletStream(flowsheet, holdup, 1);
                var heavy = FlowsheetTopology.OutletStream(flowsheet, holdup, 2);
                d.IsThreePhase = heavy != null;
                AddPhase(gas, true, d);
                AddPhase(light, false, d);
                AddPhase(heavy, false, d);
                if (heavy != null)
                {
                    var w = FlowsheetTopology.Safe(heavy.GetMassFlow);
                    var rho = FlowsheetTopology.Safe(() => heavy.Phases[0].Properties.density.GetValueOrDefault());
                    if (w > 0.0 && rho > 0.0) d.HeavyVolumeFlow = w / rho;
                }
                // the outlets carry the steady-state pressure; the vessel's own value is the state of the last dynamic run
                d.Pressure = FlowsheetTopology.Safe(() => (gas ?? light ?? heavy)?.GetPressure() ?? 0.0);
                if (!(d.Pressure > 0.0)) d.Pressure = FlowsheetTopology.Safe(() => DynamicsReadiness.DynamicValue(holdup, "Operating Pressure"));
            }
            else
            {
                var outlet = FlowsheetTopology.OutletStream(flowsheet, holdup, 0);
                AddPhase(outlet, false, d);
                d.Pressure = FlowsheetTopology.Safe(() => outlet?.GetPressure() ?? 0.0);
            }
            d.GasDensity = d.GasVolumeFlow > 0.0 ? d.GasMassFlow / d.GasVolumeFlow : 0.0;
            d.LiquidDensity = d.LiquidVolumeFlow > 0.0 ? d.LiquidMassFlow / d.LiquidVolumeFlow : 0.0;
        }

        private static void AddPhase(MaterialStream stream, bool gas, SeparatorDesign d)
        {
            if (stream == null) return;
            var w = FlowsheetTopology.Safe(stream.GetMassFlow);
            var rho = FlowsheetTopology.Safe(() => stream.Phases[0].Properties.density.GetValueOrDefault());
            if (!(w > 0.0) || !(rho > 0.0)) return;
            if (gas)
            {
                d.GasMassFlow += w;
                d.GasVolumeFlow += w / rho;
            }
            else
            {
                d.LiquidMassFlow += w;
                d.LiquidVolumeFlow += w / rho;
            }
        }

        private static void ReadGeometry(SeparatorDesign d)
        {
            d.CurrentVolume = ControlLoops.HoldupVolume(d.Holdup);
            d.CurrentHeight = ControlLoops.HoldupHeight(d.Holdup);
            d.CurrentLevel = DynamicsReadiness.DynamicValue(d.Holdup, "Liquid Level");
            d.CurrentOrientation = d.Holdup is Vessel v && v.SelectedEquipmentType == "Horizontal" ? VesselOrientation.Horizontal : VesselOrientation.Vertical;
            if (d.LiquidVolumeFlow > 0.0 && d.CurrentVolume > 0.0 && d.CurrentHeight > 0.0)
            {
                var level = d.CurrentLevel > 0.0 ? Math.Min(1.0, d.CurrentLevel / d.CurrentHeight) : d.LevelFraction;
                d.CurrentResidenceSeconds = level * d.CurrentVolume / d.LiquidVolumeFlow;
            }
        }

        private static VesselOrientation ChooseOrientation(SeparatorDesign d)
        {
            if (d.IsTank) return VesselOrientation.Vertical;
            if (d.IsThreePhase || !(d.GasVolumeFlow > 0.0)) return VesselOrientation.Horizontal;
            // a large liquid load fits better lying down
            return d.LiquidVolumeFlow > 0.3 * d.GasVolumeFlow ? VesselOrientation.Horizontal : VesselOrientation.Vertical;
        }

        /// <summary>The volume of a vessel with 2:1 ellipsoidal heads, or of a flat-bottomed tank.</summary>
        public static double VolumeOf(bool tank, double diameter, double length)
        {
            if (!(diameter > 0.0) || !(length > 0.0)) return 0.0;
            var shell = Math.PI * diameter * diameter * length / 4.0;
            return tank ? shell : shell + Math.PI * diameter * diameter * diameter / 12.0;
        }

        /// <summary>The Souders-Brown limit on the gas velocity, in m/s, or NaN without both phases.</summary>
        public static double MaximumGasVelocity(SeparatorDesign d)
        {
            if (!(d.GasDensity > 0.0) || !(d.LiquidDensity > d.GasDensity)) return double.NaN;
            var k = d.Orientation == VesselOrientation.Horizontal ? 1.25 * SoudersBrownK : SoudersBrownK;
            return k * Math.Sqrt((d.LiquidDensity - d.GasDensity) / d.GasDensity);
        }

        /// <summary>The gas velocity as a percentage of the Souders-Brown limit, on the area above the normal level of a horizontal vessel.</summary>
        public static double GasLoad(SeparatorDesign d)
        {
            var vmax = MaximumGasVelocity(d);
            if (d.IsTank || double.IsNaN(vmax) || !(d.GasVolumeFlow > 0.0) || !(d.Diameter > 0.0)) return double.NaN;
            var area = Math.PI * d.Diameter * d.Diameter / 4.0;
            if (d.Orientation == VesselOrientation.Horizontal) area *= 1.0 - d.LevelFraction;
            return area > 0.0 ? 100.0 * d.GasVolumeFlow / area / vmax : double.NaN;
        }

        /// <summary>Sizes the vessel for its orientation: the diameter and the length.</summary>
        public static void Size(SeparatorDesign d)
        {
            var f = d.LevelFraction;
            var liquidVolume = d.LiquidVolumeFlow > 0.0 ? d.LiquidVolumeFlow * d.TargetResidenceSeconds / f : 0.0;
            var surge = d.Holdup is Vessel v && v.SurgeFactor > 0.0 ? v.SurgeFactor : 1.2;
            var vmax = MaximumGasVelocity(d);
            var gasArea = !double.IsNaN(vmax) && d.GasVolumeFlow > 0.0 ? surge * d.GasVolumeFlow / (GasDesignFraction * vmax) : 0.0;
            double D, L;

            if (d.IsTank)
            {
                // flat-bottomed, H = 1.5 D
                D = liquidVolume > 0.0 ? Math.Pow(4.0 * liquidVolume / (Math.PI * TankSlenderness), 1.0 / 3.0) : MinimumDiameter;
                D = Math.Max(D, MinimumDiameter);
                L = Math.Max(TankSlenderness * D, MinimumLength);
            }
            else if (d.Orientation == VesselOrientation.Vertical)
            {
                D = gasArea > 0.0 ? Math.Sqrt(4.0 * gasArea / Math.PI) : MinimumDiameter;
                D = Math.Max(D, MinimumDiameter);
                L = LengthFor(liquidVolume, D);
                if (L > MaximumSlenderness * D)
                {
                    // too slender: widen it until the liquid fits at the largest slenderness
                    D = Math.Pow(liquidVolume / (Math.PI * (MaximumSlenderness / 4.0 + 1.0 / 12.0)), 1.0 / 3.0);
                    L = MaximumSlenderness * D;
                }
                L = Math.Max(Math.Max(L, MinimumSlenderness * D), MinimumLength);
            }
            else
            {
                // L = 3 D: the liquid fixes one diameter, the gas area above the normal level another
                var dLiquid = liquidVolume > 0.0 ? Math.Pow(liquidVolume / (Math.PI * (HorizontalSlenderness / 4.0 + 1.0 / 12.0)), 1.0 / 3.0) : 0.0;
                var dGas = gasArea > 0.0 ? Math.Sqrt(4.0 * gasArea / ((1.0 - f) * Math.PI)) : 0.0;
                D = Math.Max(Math.Max(dLiquid, dGas), MinimumDiameter);
                L = Math.Max(HorizontalSlenderness * D, MinimumLength);
            }

            d.Diameter = Math.Ceiling(D / 0.05 - 1e-9) * 0.05;
            d.Length = Math.Ceiling(L / 0.1 - 1e-9) * 0.1;
        }

        /// <summary>The length between the tangent lines that gives a volume at a diameter, with the heads.</summary>
        private static double LengthFor(double volume, double diameter)
        {
            if (!(volume > 0.0)) return 0.0;
            var heads = Math.PI * Math.Pow(diameter, 3) / 12.0;
            return Math.Max(0.0, (volume - heads) / (Math.PI * diameter * diameter / 4.0));
        }

        /// <summary>Which control loops the vessel can have: a valve must sit on the outlet, now or after the valve design inserts it.</summary>
        private static void Loops(IFlowsheet flowsheet, SeparatorDesign d, List<ValveDesign> valves)
        {
            var holdup = d.Holdup;
            bool HasValve(int port)
            {
                var stream = FlowsheetTopology.OutletStream(flowsheet, holdup, port);
                if (stream == null) return false;
                if (FlowsheetTopology.FirstValveDownstream(flowsheet, stream) != null) return true;
                return valves.Any(v => v.IsNew && v.Holdup == holdup && v.HoldupPort == port);
            }

            if (holdup is Vessel)
            {
                if (ControlLoops.AlreadyControlled(flowsheet, holdup.Name, "Operating Pressure")) d.PressureControl = LoopChoice.Exists;
                else if (d.GasMassFlow > 0.0 && HasValve(0)) d.PressureControl = LoopChoice.Create;
            }
            var liquidPort = holdup is Vessel ? 1 : 0;
            if (ControlLoops.AlreadyControlled(flowsheet, holdup.Name, "Liquid Level")) d.LevelControl = LoopChoice.Exists;
            else if (d.LiquidMassFlow > 0.0 && HasValve(liquidPort)) d.LevelControl = LoopChoice.Create;
            if (d.IsThreePhase)
            {
                if (ControlLoops.AlreadyControlled(flowsheet, holdup.Name, "Interface Level")) d.InterfaceControl = LoopChoice.Exists;
                else if (d.HeavyVolumeFlow > 0.0 && HasValve(2)) d.InterfaceControl = LoopChoice.Create;
            }
            d.AddPressureControl = d.PressureControl == LoopChoice.Create;
            d.AddLevelControl = d.LevelControl == LoopChoice.Create;
        }

        /// <summary>Decides whether the vessel needs the new geometry, and says why.</summary>
        private static void Judge(SeparatorDesign d)
        {
            var reasons = new List<string>();
            var fmt = (Func<double, string>)FlowsheetTopology.Round;
            if (!(d.LiquidMassFlow > 0.0))
            {
                d.ChangeGeometry = false;
                d.Reason = L10n.T("Liquid doesn't leave {0} at steady state, so the wizard can't size it.", d.Tag);
                return;
            }

            var target = d.TargetResidenceSeconds;
            var current = d.CurrentResidenceSeconds;
            var minutes = target / 60.0;
            if (double.IsNaN(current))
                reasons.Add(L10n.T("The wizard can't tell how long the liquid stays in the vessel now."));
            else if (current < 0.5 * target)
                reasons.Add(L10n.T("The liquid stays only {0} min in the vessel at the normal level, while the design aims at {1} min, so the level would swing hard with every change in the flows.",
                    fmt(current / 60.0), fmt(minutes)));
            else if (current > 4.0 * target)
                reasons.Add(L10n.T("The liquid stays {0} min in the vessel at the normal level, while the design aims at {1} min, so the level would take a long time to settle.",
                    fmt(current / 60.0), fmt(minutes)));
            if (!(d.CurrentLevel > 0.0))
                reasons.Add(L10n.T("The liquid level is zero, so the run would start with an empty vessel."));

            var load = d.GasLoadPct;
            if (!d.IsTank && !double.IsNaN(load) && d.CurrentVolume > 0.0)
            {
                // the gas load at the present diameter, when the dimensions are known
                var vessel = d.Holdup as Vessel;
                var dNow = vessel != null && vessel.Dimensions != null && vessel.Dimensions.Count > 0 ? vessel.Dimensions[0].Value / 1000.0 : 0.0;
                if (dNow > 0.0)
                {
                    var keep = d.Diameter;
                    d.Diameter = dNow;
                    var loadNow = d.GasLoadPct;
                    d.Diameter = keep;
                    if (loadNow > 100.0)
                        reasons.Add(L10n.T("The gas runs at {0} % of the Souders-Brown limit at the present diameter, so it would carry liquid over.", fmt(loadNow)));
                }
            }

            d.ChangeGeometry = reasons.Count > 0;
            if (d.ChangeGeometry)
                d.Severity = DynamicsIssueSeverity.Warning;
            else
                reasons.Add(L10n.T("The liquid stays {0} min in the vessel at the normal level, so its size is fine for the dynamic run.", fmt(current / 60.0)));
            d.Reason = string.Join(" ", reasons);
        }

        /// <summary>
        /// Gives the vessel the geometry and the normal level of the design. The volume comes from the dimensions, and the
        /// height available to the liquid is set on its own, because the length of a horizontal vessel isn't its height.
        /// </summary>
        public static void ApplyGeometry(SeparatorDesign d)
        {
            if (!(d.Diameter > 0.0) || !(d.Length > 0.0)) throw new InvalidOperationException(L10n.T("The vessel doesn't have dimensions to apply."));
            var height = d.AvailableHeight;
            if (d.Holdup is Tank tank)
            {
                tank.Volume = d.Volume;
                tank.SetDynamicProperty("Height", height);
                tank.SetDynamicProperty("Liquid Level", d.LevelSetpoint);
                tank.SetDynamicProperty("Initialize using Inlet Stream", true);
                tank.SetDynamicProperty("Initialize at Liquid Level", true);
                // the content of an earlier run doesn't fit the new size, so the first step builds it again
                tank.SetDynamicProperty("Reset Content", true);
                return;
            }
            var vessel = (Vessel)d.Holdup;
            var horizontal = d.Orientation == VesselOrientation.Horizontal;
            vessel.SelectedEquipmentType = horizontal ? "Horizontal" : "Vertical";
            if (vessel.Dimensions == null || vessel.Dimensions.Count < 2) vessel.CreateDimensionsList();
            vessel.Dimensions[0].Value = 1000.0 * d.Diameter;
            vessel.Dimensions[0].IsUserDefined = true;
            vessel.Dimensions[1].Value = d.Length;
            vessel.Dimensions[1].IsUserDefined = true;
            vessel.HeadType = "Ellipsoidal (2:1)";
            vessel.SetDynamicProperty("Vessel Orientation", horizontal ? 1.0 : 0.0);
            vessel.SetDynamicProperty("Get Volume from Dimensions", true);
            vessel.SetDynamicProperty("Get Height from Dimensions", false);
            vessel.SetDynamicProperty("Volume", d.Volume);
            vessel.SetDynamicProperty("Height", height);
            vessel.SetDynamicProperty("Liquid Level", d.LevelSetpoint);
            vessel.SetDynamicProperty("Initialize using Inlet Stream", true);
            vessel.SetDynamicProperty("Initialize at Liquid Level", true);
            // the content of an earlier run doesn't fit the new size, so the first step builds it again
            vessel.SetDynamicProperty("Reset Content", true);
        }

        /// <summary>
        /// Builds the loops of the design, after the valve design has inserted its valves: the pressure loop on the valve
        /// of the gas outlet, with the setpoint at the converged pressure, and the level loop on the valve of the liquid
        /// outlet, with the setpoint at the normal level. On a vessel with a third outlet, the level loop comes with an
        /// interface loop on the valve of that outlet. Returns the controllers it built.
        /// </summary>
        public static List<PIDController> ApplyLoops(IFlowsheet flowsheet, SeparatorDesign d, double stepSeconds)
        {
            var built = new List<PIDController>();
            var holdup = d.Holdup;
            if (d.AddPressureControl && holdup is Vessel && !ControlLoops.AlreadyControlled(flowsheet, holdup.Name, "Operating Pressure"))
            {
                var valve = FlowsheetTopology.FirstValveDownstream(flowsheet, FlowsheetTopology.OutletStream(flowsheet, holdup, 0));
                if (valve != null && d.Pressure > 0.0)
                {
                    var pid = ControlLoops.CreatePressureController(flowsheet, holdup, valve, d.Pressure, stepSeconds);
                    if (pid != null) built.Add(pid);
                }
            }
            var level = d.ChangeGeometry ? d.LevelSetpoint : (d.CurrentLevel > 0.0 ? d.CurrentLevel : d.LevelFraction * d.CurrentHeight);
            if (d.AddLevelControl && !ControlLoops.AlreadyControlled(flowsheet, holdup.Name, "Liquid Level"))
            {
                var port = holdup is Vessel ? 1 : 0;
                var valve = FlowsheetTopology.FirstValveDownstream(flowsheet, FlowsheetTopology.OutletStream(flowsheet, holdup, port));
                var setpoint = level;
                if (valve != null && setpoint > 0.0)
                {
                    var pid = ControlLoops.CreateLevelController(flowsheet, holdup, valve, setpoint, stepSeconds);
                    if (pid != null)
                    {
                        built.Add(pid);
                        // if the vessel keeps its size but doesn't have a level, it starts at the level the loop holds
                        if (!d.ChangeGeometry && !(d.CurrentLevel > 0.0)) StartAtLevel(holdup, setpoint);
                    }
                }
            }
            if (d.AddLevelControl && d.InterfaceControl == LoopChoice.Create && holdup is Vessel &&
                !ControlLoops.AlreadyControlled(flowsheet, holdup.Name, "Interface Level"))
            {
                var valve = FlowsheetTopology.FirstValveDownstream(flowsheet, FlowsheetTopology.OutletStream(flowsheet, holdup, 2));
                var setpoint = d.InterfaceFor(level);
                if (valve != null && setpoint > 0.0)
                {
                    var pid = ControlLoops.CreateInterfaceController(flowsheet, holdup, valve, setpoint, stepSeconds);
                    if (pid != null) built.Add(pid);
                }
            }
            return built;
        }

        /// <summary>
        /// Makes a separator or a tank start the next run with its content built again from the inlet stream, at the
        /// given level in m.
        /// </summary>
        private static void StartAtLevel(ISimulationObject holdup, double level)
        {
            try
            {
                if (holdup is Tank tank)
                {
                    tank.SetDynamicProperty("Liquid Level", level);
                    tank.SetDynamicProperty("Initialize using Inlet Stream", true);
                    tank.SetDynamicProperty("Initialize at Liquid Level", true);
                    tank.SetDynamicProperty("Reset Content", true);
                }
                else if (holdup is Vessel vessel)
                {
                    vessel.SetDynamicProperty("Liquid Level", level);
                    vessel.SetDynamicProperty("Initialize using Inlet Stream", true);
                    vessel.SetDynamicProperty("Initialize at Liquid Level", true);
                    vessel.SetDynamicProperty("Reset Content", true);
                }
            }
            catch { }
        }
    }
}
