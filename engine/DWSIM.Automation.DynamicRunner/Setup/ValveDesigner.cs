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
using DWSIM.Interfaces.Enums;
using DWSIM.Interfaces.Enums.GraphicObjects;
using DWSIM.Localization;
using DWSIM.Thermodynamics.Streams;
using DWSIM.UnitOperations.UnitOperations;

namespace DWSIM.Automation.DynamicRunner.Setup
{
    /// <summary>What a valve does in the process, deduced from what it is connected to.</summary>
    public enum ValveRole
    {
        /// <summary>It drains the liquid of a separator or a tank.</summary>
        LiquidDrain,
        /// <summary>It lets out the gas of a separator.</summary>
        GasOutlet,
        /// <summary>It takes a feed of the flowsheet in.</summary>
        Feed,
        /// <summary>It lets out a product of the flowsheet.</summary>
        Product,
        /// <summary>It sits between two units.</summary>
        Interior,
    }

    /// <summary>The phase a valve passes.</summary>
    public enum ValveFluid { Liquid, Gas, TwoPhase }

    /// <summary>Which pressure across a valve the design is free to move.</summary>
    public enum ValveFreeSide
    {
        /// <summary>The outlet goes to a product, so the product takes the pressure that the valve leaves.</summary>
        Outlet,
        /// <summary>The inlet comes from a feed, so the feed takes the pressure that the valve needs.</summary>
        Inlet,
        /// <summary>Units sit on both sides, so both pressures stay where the steady state has them.</summary>
        None,
    }

    /// <summary>
    /// The design of one valve for the dynamic run: the pressures across it at the converged flow, the flow coefficient
    /// that passes that flow at the design opening, and the opening characteristic. A design without a valve is one the
    /// wizard inserts on an outlet of a separator or a tank that goes straight to a product. Pressures are in Pa, flows
    /// in kg/s, flow coefficients on the Kv basis (m3/h at 1 bar) and openings in %.
    /// </summary>
    public sealed class ValveDesign
    {
        /// <summary>The valve, or null for a valve that the wizard inserts.</summary>
        public Valve Valve { get; internal set; }
        public bool IsNew => Valve == null;
        /// <summary>The tag of the valve, or the tag the wizard gives a new one.</summary>
        public string Tag { get; internal set; }
        /// <summary>The separator or tank the valve drains, or null.</summary>
        public ISimulationObject Holdup { get; internal set; }
        /// <summary>The outlet port of the separator or tank that leads to the valve, or -1.</summary>
        public int HoldupPort { get; internal set; } = -1;
        public MaterialStream Inlet { get; internal set; }
        /// <summary>The outlet stream, or null for a new valve (the wizard creates the product stream when it inserts the valve).</summary>
        public MaterialStream Outlet { get; internal set; }
        public ValveRole Role { get; internal set; }
        public ValveFluid Fluid { get; internal set; }
        public ValveFreeSide FreeSide { get; internal set; }
        /// <summary>The mass fraction of vapour of the inlet.</summary>
        public double VapourMassFraction { get; internal set; }
        public double MassFlow { get; internal set; }
        public double P1Converged { get; internal set; }
        public double P2Converged { get; internal set; }
        /// <summary>The inlet pressure of the design.</summary>
        public double P1 { get; set; }
        /// <summary>The outlet pressure of the design.</summary>
        public double P2 { get; set; }
        public double DeltaP => P1 - P2;
        /// <summary>The flow coefficient the valve has now, or NaN for a new valve.</summary>
        public double KvNow { get; internal set; } = double.NaN;
        /// <summary>The opening at which the present flow coefficient passes the flow at the design pressures: NaN when unknown, infinity when the valve can't pass it even wide open.</summary>
        public double OpeningNow { get; internal set; } = double.NaN;
        /// <summary>The flow coefficient that passes the flow at the design pressures, after the characteristic: what the valve must show at the design opening.</summary>
        public double RequiredKv { get; internal set; } = double.NaN;
        /// <summary>The rated flow coefficient of the design.</summary>
        public double Kv { get; set; } = double.NaN;
        /// <summary>The opening at which the valve passes the flow at the design pressures.</summary>
        public double Opening { get; set; }
        public Valve.OpeningKvRelationshipType Characteristic { get; set; }
        /// <summary>True when the valve has a characteristic of its own (an expression or a table), which the design keeps.</summary>
        public bool KeepsCharacteristic { get; internal set; }
        /// <summary>The rangeability of an equal-percentage characteristic.</summary>
        public double Rangeability { get; internal set; } = 50.0;
        /// <summary>The characteristic the valve has now, and whether the opening changes its flow coefficient at all.</summary>
        public Valve.OpeningKvRelationshipType CurrentCharacteristic { get; internal set; }
        public bool CurrentCharacteristicEnabled { get; internal set; }
        /// <summary>True when the valve needs a change before the dynamic run.</summary>
        public bool NeedsChange { get; internal set; }
        public DynamicsIssueSeverity Severity { get; internal set; } = DynamicsIssueSeverity.Info;
        /// <summary>Why the design changes the valve, or what the user should know, in sentences.</summary>
        public string Reason { get; internal set; } = "";
    }

    /// <summary>
    /// Sizes the valves for the dynamic run. In dynamic mode the pressures on the two sides of a valve set the flow
    /// through it, so each valve needs a pressure drop that gives it authority, a flow coefficient that passes the
    /// converged flow at a design opening that leaves room both ways, and an opening characteristic. The flow comes
    /// from the same equations that the dynamic model integrates (<see cref="Valve.DynamicMassFlow"/>), so the run
    /// starts at the converged flow.
    /// </summary>
    public static class ValveDesigner
    {
        private const double Atmosphere = 101325.0;

        /// <summary>A valve outside this band of openings at the converged flow is resized.</summary>
        public const double MinimumGoodOpening = 20.0, MaximumGoodOpening = 80.0;

        /// <summary>
        /// The design pressure drop across a valve, from its inlet pressure. A liquid valve takes 70 kPa or a quarter of
        /// the inlet gauge pressure, whichever is more; a gas valve takes 50 kPa or a tenth of the inlet pressure. The
        /// outlet stays at half the inlet pressure or more, so the valve doesn't choke, and a product isn't pushed below
        /// the atmosphere.
        /// </summary>
        public static double DesignPressureDrop(ValveFluid fluid, double vapourMassFraction, double p1)
        {
            if (!(p1 > 0.0)) return 0.0;
            var dp = UsesGasRule(fluid, vapourMassFraction)
                ? Math.Max(50000.0, 0.10 * p1)
                : Math.Max(70000.0, 0.25 * Math.Max(p1 - Atmosphere, 0.0));
            dp = Math.Min(dp, 0.5 * p1);
            if (p1 > Atmosphere) dp = Math.Min(dp, p1 - Atmosphere);
            return Math.Max(dp, 0.0);
        }

        /// <summary>The design pressure drop when the inlet is the side that moves: the same rule, with the inlet pressure the drop itself sets.</summary>
        public static double DesignPressureDropFromOutlet(ValveFluid fluid, double vapourMassFraction, double p2)
        {
            if (!(p2 > 0.0)) return 0.0;
            var dp = UsesGasRule(fluid, vapourMassFraction)
                ? Math.Max(50000.0, 0.10 * p2 / 0.9)
                : Math.Max(70000.0, 0.25 * Math.Max(p2 - Atmosphere, 0.0) / 0.75);
            // the outlet stays at half the inlet pressure or more
            return Math.Min(dp, p2);
        }

        private static bool UsesGasRule(ValveFluid fluid, double vapourMassFraction) =>
            fluid == ValveFluid.Gas || (fluid == ValveFluid.TwoPhase && vapourMassFraction >= 0.5);

        /// <summary>
        /// The valves of the flowsheet, and the valves the wizard proposes to insert on the outlets of separators and
        /// tanks that go straight to a product. Nothing changes on the flowsheet.
        /// </summary>
        public static List<ValveDesign> Propose(IFlowsheet flowsheet, DynamicsSetupOptions options = null)
        {
            if (options == null) options = new DynamicsSetupOptions();
            var designs = new List<ValveDesign>();

            foreach (var valve in flowsheet.SimulationObjects.Values.OfType<Valve>().ToList())
            {
                if (valve.GraphicObject == null || !valve.GraphicObject.Active) continue;
                var inlet = FlowsheetTopology.InletStream(flowsheet, valve, 0);
                var outlet = FlowsheetTopology.OutletStream(flowsheet, valve, 0);
                if (inlet == null || outlet == null) continue;
                var d = new ValveDesign { Valve = valve, Tag = FlowsheetTopology.Tag(valve), Inlet = inlet, Outlet = outlet };
                ReadInlet(d);
                d.P2Converged = FlowsheetTopology.Safe(outlet.GetPressure);
                d.Holdup = FlowsheetTopology.HoldupUpstream(flowsheet, inlet, out var port);
                d.HoldupPort = port;
                d.Role = RoleOf(d, FlowsheetTopology.IsFeed(inlet), FlowsheetTopology.IsProduct(outlet));
                d.FreeSide = FlowsheetTopology.IsProduct(outlet) ? ValveFreeSide.Outlet
                           : FlowsheetTopology.IsFeed(inlet) ? ValveFreeSide.Inlet : ValveFreeSide.None;
                d.KvNow = valve.GetBaseKv();
                d.Rangeability = valve.CharacteristicParameter > 1.0 ? valve.CharacteristicParameter : 50.0;
                d.CurrentCharacteristic = valve.DefinedOpeningKvRelationShipType;
                d.CurrentCharacteristicEnabled = valve.EnableOpeningKvRelationship;
                ChooseCharacteristic(d);
                DesignPressures(d);
                d.Opening = options.DesignValveOpeningPct;
                Size(d);
                Judge(d);
                designs.Add(d);
            }

            foreach (var holdup in flowsheet.SimulationObjects.Values.Where(FlowsheetTopology.IsHoldup).ToList())
            {
                if (holdup.GraphicObject == null || !holdup.GraphicObject.Active) continue;
                var ports = holdup is Vessel ? new[] { 0, 1, 2 } : new[] { 0 };
                foreach (var port in ports)
                {
                    var stream = FlowsheetTopology.OutletStream(flowsheet, holdup, port);
                    if (stream == null || !FlowsheetTopology.IsProduct(stream)) continue;
                    var d = new ValveDesign { Holdup = holdup, HoldupPort = port, Inlet = stream, FreeSide = ValveFreeSide.Outlet };
                    ReadInlet(d);
                    if (!(d.MassFlow > 0.0)) continue;
                    d.Role = holdup is Vessel && port == 0 ? ValveRole.GasOutlet : ValveRole.LiquidDrain;
                    var holdupTag = FlowsheetTopology.Tag(holdup);
                    // two inserted valves on one vessel need two tags before either of them exists
                    d.Tag = FlowsheetTopology.UniqueTag(flowsheet, designs.Select(x => x.Tag), d.Role == ValveRole.GasOutlet
                        // L10n: the tag of a pressure valve that the wizard inserts; PV is the ISA code of a pressure valve and {0} is the vessel's tag.
                        ? L10n.T("PV-{0}", holdupTag)
                        // L10n: the tag of a level valve that the wizard inserts; LV is the ISA code of a level valve and {0} is the vessel's tag.
                        : L10n.T("LV-{0}", holdupTag));
                    d.Characteristic = d.Role == ValveRole.LiquidDrain ? Valve.OpeningKvRelationshipType.Linear : Valve.OpeningKvRelationshipType.EqualPercentage;
                    d.P2Converged = d.P1Converged;
                    DesignPressures(d);
                    d.Opening = options.DesignValveOpeningPct;
                    Size(d);
                    d.NeedsChange = true;
                    d.Severity = DynamicsIssueSeverity.Warning;
                    d.Reason = L10n.T("{0} goes straight to a product, so its flow doesn't answer the level or the pressure of {1}. The wizard inserts a valve on it.",
                        FlowsheetTopology.Tag(stream), holdupTag);
                    designs.Add(d);
                }
            }

            return designs
                .OrderBy(d => d.Holdup == null ? 1 : 0)
                .ThenBy(d => FlowsheetTopology.Tag(d.Holdup), StringComparer.Ordinal)
                .ThenBy(d => (int)d.Role)
                .ThenBy(d => d.Tag, StringComparer.Ordinal)
                .ToList();
        }

        private static void ReadInlet(ValveDesign d)
        {
            var s = d.Inlet;
            d.MassFlow = FlowsheetTopology.Safe(s.GetMassFlow);
            d.P1Converged = FlowsheetTopology.Safe(s.GetPressure);
            var liquid = FlowsheetTopology.Safe(() => s.Phases[1].Properties.molarfraction.GetValueOrDefault());
            var vapour = FlowsheetTopology.VapourFraction(s);
            // the same thresholds as the dynamic model of the valve
            d.Fluid = liquid > 0.99 ? ValveFluid.Liquid : vapour > 0.99 ? ValveFluid.Gas : ValveFluid.TwoPhase;
            var w = FlowsheetTopology.Safe(() => s.Phases[0].Properties.massflow.GetValueOrDefault());
            var wv = FlowsheetTopology.Safe(() => s.Phases[2].Properties.massflow.GetValueOrDefault());
            d.VapourMassFraction = w > 0.0 ? Math.Max(0.0, Math.Min(1.0, wv / w)) : (d.Fluid == ValveFluid.Gas ? 1.0 : 0.0);
        }

        private static ValveRole RoleOf(ValveDesign d, bool inletIsFeed, bool outletIsProduct)
        {
            if (d.Holdup != null)
                return d.Holdup is Vessel && d.HoldupPort == 0 ? ValveRole.GasOutlet : ValveRole.LiquidDrain;
            if (inletIsFeed) return ValveRole.Feed;
            if (outletIsProduct) return ValveRole.Product;
            return ValveRole.Interior;
        }

        /// <summary>
        /// A valve keeps an expression or a table of its own. A valve with the default characteristic (the linear
        /// expression every new valve has, or none at all) gets a linear one on a level drain, where the flow follows
        /// the level, and an equal-percentage one elsewhere.
        /// </summary>
        private static void ChooseCharacteristic(ValveDesign d)
        {
            var v = d.Valve;
            var type = v.DefinedOpeningKvRelationShipType;
            var isDefault = !v.EnableOpeningKvRelationship ||
                            (type == Valve.OpeningKvRelationshipType.UserDefined && IsLinearExpression(v.PercentOpeningVersusPercentKvExpression));
            if (!isDefault && (type == Valve.OpeningKvRelationshipType.UserDefined || type == Valve.OpeningKvRelationshipType.DataTable))
            {
                d.Characteristic = type;
                d.KeepsCharacteristic = true;
                return;
            }
            if (!isDefault)
            {
                d.Characteristic = type;
                return;
            }
            d.Characteristic = d.Role == ValveRole.LiquidDrain ? Valve.OpeningKvRelationshipType.Linear : Valve.OpeningKvRelationshipType.EqualPercentage;
        }

        private static bool IsLinearExpression(string expression)
        {
            var e = (expression ?? "").Replace(" ", "").ToUpperInvariant();
            return e == "OP" || e == "1.0*OP" || e == "1*OP" || e == "OP*1.0" || e == "OP*1";
        }

        /// <summary>
        /// The design pressures. When the converged drop is less than half the design drop of the rule, the free side
        /// moves to give the valve the design drop: the product falls, or the feed rises. Otherwise the converged
        /// pressures stay.
        /// </summary>
        private static void DesignPressures(ValveDesign d)
        {
            d.P1 = d.P1Converged;
            d.P2 = d.P2Converged;
            var drop = d.P1Converged - d.P2Converged;
            switch (d.FreeSide)
            {
                case ValveFreeSide.Outlet:
                {
                    var rule = DesignPressureDrop(d.Fluid, d.VapourMassFraction, d.P1Converged);
                    if (rule > 0.0 && drop < 0.5 * rule) d.P2 = d.P1Converged - rule;
                    break;
                }
                case ValveFreeSide.Inlet:
                {
                    var rule = DesignPressureDropFromOutlet(d.Fluid, d.VapourMassFraction, d.P2Converged);
                    if (rule > 0.0 && drop < 0.5 * rule) d.P1 = d.P2Converged + rule;
                    break;
                }
            }
        }

        /// <summary>
        /// Calculates, for the design pressures, the flow coefficient the valve must show (<see cref="ValveDesign.RequiredKv"/>),
        /// the rated flow coefficient that shows it at the design opening (<see cref="ValveDesign.Kv"/>) and the opening
        /// the present flow coefficient would need (<see cref="ValveDesign.OpeningNow"/>).
        /// </summary>
        public static void Size(ValveDesign d)
        {
            d.RequiredKv = RequiredKv(d);
            var f = Factor(d, d.Opening);
            d.Kv = d.RequiredKv > 0.0 && f > 0.0 ? d.RequiredKv / f : double.NaN;
            d.OpeningNow = double.NaN;
            if (d.KvNow > 0.0 && d.RequiredKv > 0.0)
            {
                if (d.CurrentCharacteristicEnabled)
                    d.OpeningNow = OpeningFor(d.CurrentCharacteristic, d.Rangeability, d.Valve, d.RequiredKv / d.KvNow);
                else if (d.RequiredKv > d.KvNow)
                    d.OpeningNow = double.PositiveInfinity;
            }
        }

        /// <summary>The opening at which the design flow coefficient passes the flow, after the user typed a flow coefficient.</summary>
        public static void UpdateOpening(ValveDesign d)
        {
            d.RequiredKv = RequiredKv(d);
            d.Opening = d.Kv > 0.0 && d.RequiredKv > 0.0 ? OpeningFor(d, d.RequiredKv / d.Kv) : double.NaN;
        }

        /// <summary>
        /// The flow coefficient that passes the converged flow at the design pressures, through the same equation the
        /// dynamic model integrates. The flow is proportional to the flow coefficient, so it is the flow over the flow
        /// at a coefficient of 1. The valves that the wizard designs solve a stream that holds its flow with that same
        /// equation, so the design holds whichever side is free. The gas densities of the inlet are scaled from its
        /// pressure now to the design inlet pressure.
        /// </summary>
        private static double RequiredKv(ValveDesign d)
        {
            if (!(d.MassFlow > 0.0) || !(d.P1 > d.P2) || !(d.P2 >= 0.0)) return double.NaN;
            var ms = d.Inlet;
            if (ms == null) return double.NaN;
            var valve = d.Valve ?? new Valve();
            var mode = valve.CalcMode;
            try
            {
                if (mode != Valve.CalculationMode.Kv_General && mode != Valve.CalculationMode.Kv_Gas &&
                    mode != Valve.CalculationMode.Kv_Liquid && mode != Valve.CalculationMode.Kv_Steam)
                    valve.CalcMode = Valve.CalculationMode.Kv_General;
                var unit = valve.DynamicMassFlow(ms, 1.0, d.P1, d.P2, ms.GetPressure());
                return unit > 0.0 && !double.IsNaN(unit) && !double.IsInfinity(unit) ? d.MassFlow / unit : double.NaN;
            }
            catch { return double.NaN; }
            finally { valve.CalcMode = mode; }
        }

        /// <summary>The fraction of the rated flow coefficient that the characteristic of the design gives at an opening.</summary>
        public static double Factor(ValveDesign d, double opening) => Factor(d.Characteristic, d.Rangeability, d.Valve, opening);

        /// <summary>The opening at which the characteristic of the design gives this fraction of the rated flow coefficient: infinity when it needs more than the valve wide open.</summary>
        public static double OpeningFor(ValveDesign d, double fraction) => OpeningFor(d.Characteristic, d.Rangeability, d.Valve, fraction);

        private static double Factor(Valve.OpeningKvRelationshipType type, double rangeability, Valve valve, double opening)
        {
            if (double.IsNaN(opening)) return double.NaN;
            var x = Math.Max(0.0, Math.Min(100.0, opening)) / 100.0;
            switch (type)
            {
                case Valve.OpeningKvRelationshipType.Linear: return x;
                case Valve.OpeningKvRelationshipType.EqualPercentage: return Math.Pow(rangeability, x - 1.0);
                case Valve.OpeningKvRelationshipType.QuickOpening: return Math.Sqrt(x);
                default: return valve == null ? x : ValveFactor(valve, opening);
            }
        }

        private static double OpeningFor(Valve.OpeningKvRelationshipType type, double rangeability, Valve valve, double fraction)
        {
            if (!(fraction > 0.0)) return double.NaN;
            var full = Factor(type, rangeability, valve, 100.0);
            if (fraction > full * (1.0 + 1e-9)) return double.PositiveInfinity;
            switch (type)
            {
                case Valve.OpeningKvRelationshipType.Linear: return 100.0 * fraction;
                case Valve.OpeningKvRelationshipType.EqualPercentage: return Math.Max(0.0, 100.0 * (1.0 + Math.Log(fraction) / Math.Log(rangeability)));
                case Valve.OpeningKvRelationshipType.QuickOpening: return 100.0 * fraction * fraction;
            }
            if (valve == null) return 100.0 * fraction;
            // an expression or a table: bisection on the opening
            double lo = 0.0, hi = 100.0;
            for (int i = 0; i < 60; i++)
            {
                var mid = 0.5 * (lo + hi);
                if (Factor(type, rangeability, valve, mid) < fraction) lo = mid; else hi = mid;
            }
            return 0.5 * (lo + hi);
        }

        /// <summary>The fraction of the rated flow coefficient the valve's own characteristic gives at an opening. The valve is put back as it was.</summary>
        private static double ValveFactor(Valve valve, double opening)
        {
            var kv = valve.Kv;
            var op = valve.OpeningPct;
            var enable = valve.EnableOpeningKvRelationship;
            try
            {
                valve.Kv = valve.FlowCoefficient == Valve.FlowCoefficientType.Cv ? 1.16 : 1.0;
                valve.OpeningPct = opening;
                valve.EnableOpeningKvRelationship = true;
                return valve.GetEffectiveKv();
            }
            catch { return double.NaN; }
            finally
            {
                valve.Kv = kv;
                valve.OpeningPct = op;
                valve.EnableOpeningKvRelationship = enable;
            }
        }

        /// <summary>Decides whether the valve needs a change, and says why.</summary>
        private static void Judge(ValveDesign d)
        {
            var v = d.Valve;
            var reasons = new List<string>();
            d.NeedsChange = false;
            d.Severity = DynamicsIssueSeverity.Info;

            if (!(d.MassFlow > 0.0))
            {
                if (v != null && (v.CalcMode == Valve.CalculationMode.DeltaP || v.CalcMode == Valve.CalculationMode.OutletPressure))
                {
                    // a valve in a pressure mode can't run between two streams that hold their pressures, so it
                    // goes to a Kv mode with the flow coefficient and the opening it has
                    d.Kv = d.KvNow > 0.0 ? d.KvNow : 100.0;
                    d.Opening = v.OpeningPct > 0.0 ? v.OpeningPct : 50.0;
                    d.KeepsCharacteristic = true;
                    d.NeedsChange = true;
                    d.Severity = DynamicsIssueSeverity.Warning;
                    // L10n: {0} is the name of the valve's calculation mode, such as DeltaP or OutletPressure, and {1} is its flow coefficient.
                    d.Reason = L10n.T("The valve doesn't carry any flow at steady state, so the wizard can't size it. It is in {0} mode, so the wizard switches it to a Kv mode and keeps its flow coefficient of {1}.",
                        v.CalcMode, FlowsheetTopology.Round(d.Kv));
                    return;
                }
                d.Reason = L10n.T("The valve doesn't carry any flow at steady state, so the wizard can't size it.");
                return;
            }
            if (!(d.RequiredKv > 0.0))
            {
                d.Severity = DynamicsIssueSeverity.Blocker;
                d.Reason = d.P1 > d.P2
                    ? L10n.T("The wizard couldn't calculate the flow coefficient from the inlet stream.")
                    : L10n.T("The pressure doesn't drop across the valve, so it can't pass any flow in dynamic mode. Raise the pressure upstream or lower the one downstream.");
                return;
            }

            var converged = d.P1Converged - d.P2Converged;
            var fs = (d.Inlet ?? d.Outlet)?.GetFlowsheet();
            string drop(double pa) => FlowsheetTopology.Show(fs, UnitOfMeasure.deltaP, pa);
            string pressure(double pa) => FlowsheetTopology.Show(fs, UnitOfMeasure.pressure, pa);
            // L10n: {0}, {1} and {2} are values with their units, such as "0.5 bar".
            if (d.FreeSide == ValveFreeSide.Outlet && d.P2 < d.P2Converged - 1.0)
                reasons.Add(L10n.T("The pressure drops by only {0} across the valve, which gives it little authority over the flow. The design drop is {1}, so the product leaves at {2}.",
                    drop(converged), drop(d.DeltaP), pressure(d.P2)));
            // L10n: {0}, {1} and {2} are values with their units, such as "0.5 bar".
            else if (d.FreeSide == ValveFreeSide.Inlet && d.P1 > d.P1Converged + 1.0)
                reasons.Add(L10n.T("The pressure drops by only {0} across the valve, which gives it little authority over the flow. The design drop is {1}, so the feed comes in at {2}.",
                    drop(converged), drop(d.DeltaP), pressure(d.P1)));
            // L10n: {0} is a value with its unit, such as "0.5 bar".
            else if (d.FreeSide == ValveFreeSide.None && converged < 0.5 * DesignPressureDrop(d.Fluid, d.VapourMassFraction, d.P1Converged))
                reasons.Add(L10n.T("The pressure drops by only {0} across the valve, and units sit on both sides, so the wizard can't change it. The valve will have little authority over the flow.",
                    drop(converged)));

            if (v.CalcMode == Valve.CalculationMode.DeltaP || v.CalcMode == Valve.CalculationMode.OutletPressure)
            {
                // L10n: {0} is the name of the valve's calculation mode, such as DeltaP or OutletPressure.
                reasons.Add(L10n.T("The valve is in {0} mode, so it can't calculate its own flow. The wizard switches it to a Kv mode.", v.CalcMode));
            }
            if (!v.EnableOpeningKvRelationship)
                reasons.Add(L10n.T("The opening doesn't change the flow coefficient, so a controller can't move the flow. The wizard turns the characteristic on."));
            if (double.IsPositiveInfinity(d.OpeningNow))
                reasons.Add(L10n.T("The flow coefficient of {0} can't pass the flow even with the valve wide open.", FlowsheetTopology.Round(d.KvNow)));
            else if (d.OpeningNow < MinimumGoodOpening || d.OpeningNow > MaximumGoodOpening)
                reasons.Add(L10n.T("The flow coefficient of {0} passes the flow at {1} % open, outside the band of {2} to {3} % where a valve controls well.",
                    FlowsheetTopology.Round(d.KvNow), FlowsheetTopology.Round(d.OpeningNow), FlowsheetTopology.Round(MinimumGoodOpening), FlowsheetTopology.Round(MaximumGoodOpening)));

            if (reasons.Count > 0)
            {
                d.NeedsChange = true;
                d.Severity = DynamicsIssueSeverity.Warning;
                d.Reason = string.Join(" ", reasons);
            }
            else
            {
                // L10n: {1} is a value with its unit, such as "0.5 bar".
                d.Reason = L10n.T("The valve passes the flow at {0} % open with a drop of {1}, so it is ready.",
                    FlowsheetTopology.Round(d.OpeningNow), drop(converged));
            }
        }

        /// <summary>
        /// Applies a design: inserts the valve when it is new, then sets the Kv mode, the flow coefficient, the opening
        /// and the characteristic. When the feed is the free side, the feed takes the design inlet pressure. The product
        /// takes its pressure from the valve when the flowsheet is solved again. Returns the valve.
        /// </summary>
        public static Valve Apply(IFlowsheet flowsheet, ValveDesign d)
        {
            if (!(d.Kv > 0.0) || double.IsNaN(d.Opening)) throw new InvalidOperationException(L10n.T("The valve doesn't have a flow coefficient to apply."));
            var valve = d.Valve ?? Insert(flowsheet, d);
            valve.CalcMode = Valve.CalculationMode.Kv_General;
            valve.EnableOpeningKvRelationship = true;
            valve.SolveFlowSpecWithValveEquation = true;
            if (!d.KeepsCharacteristic) valve.DefinedOpeningKvRelationShipType = d.Characteristic;
            if (d.Characteristic == Valve.OpeningKvRelationshipType.EqualPercentage) valve.CharacteristicParameter = d.Rangeability;
            valve.OpeningPct = Math.Max(0.0, Math.Min(100.0, d.Opening));
            valve.Kv = valve.FlowCoefficient == Valve.FlowCoefficientType.Cv ? 1.16 * d.Kv : d.Kv;
            valve.DeltaP = d.DeltaP;
            valve.OutletPressure = d.P2;
            if (DynamicsReadiness.DynamicValue(valve, "Actuator Time Constant") > 0.0)
            {
                try { valve.SetDynamicProperty("Opening Setpoint", valve.OpeningPct); } catch { }
            }
            if (d.FreeSide == ValveFreeSide.Inlet && FlowsheetTopology.IsFeed(d.Inlet)) d.Inlet.SetPressure(d.P1);
            return valve;
        }

        /// <summary>
        /// Inserts a valve on an outlet that goes straight to a product: the outlet stream now enters the valve, and a
        /// new stream, a copy of it, leaves the valve as the product.
        /// </summary>
        private static Valve Insert(IFlowsheet flowsheet, ValveDesign d)
        {
            var stream = d.Inlet;
            var g = stream.GraphicObject;
            var x = g != null ? (int)(g.X + g.Width + 40) : 100;
            var y = g != null ? (int)g.Y : 100;
            var valve = flowsheet.AddObject(ObjectType.Valve, x, y, FlowsheetTopology.UniqueTag(flowsheet, d.Tag)) as Valve;
            if (valve == null) throw new InvalidOperationException(L10n.T("The wizard couldn't add the valve."));
            var product = flowsheet.AddObject(ObjectType.MaterialStream, x + 80, y, FlowsheetTopology.UniqueTag(flowsheet, FlowsheetTopology.Tag(stream)));
            if (product is MaterialStream copy)
            {
                copy.Assign(stream);
                copy.AssignProps(stream);
                // the product leaves the new valve at the outlet pressure of the design
                if (d.P2 > 0.0) copy.SetPressure(d.P2);
            }
            if (d.Holdup != null && d.Holdup.PropertyPackage != null) valve.PropertyPackage = d.Holdup.PropertyPackage;
            valve.ConnectFeedMaterialStream(stream, 0);
            valve.ConnectProductMaterialStream(product, 0);
            d.Valve = valve;
            d.Outlet = product as MaterialStream;
            return valve;
        }
    }
}
