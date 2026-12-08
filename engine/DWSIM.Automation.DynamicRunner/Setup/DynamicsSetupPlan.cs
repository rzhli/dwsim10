using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DWSIM.DynamicsManager;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums;
using DWSIM.Interfaces.Enums.GraphicObjects;
using DWSIM.Localization;
using DWSIM.UnitOperations.SpecialOps;
using DWSIM.UnitOperations.SpecialOps.Helpers;
using DWSIM.UnitOperations.UnitOperations;
using DynEnums = DWSIM.Interfaces.Enums.Dynamics;

namespace DWSIM.Automation.DynamicRunner.Setup
{
    /// <summary>Choices a conversion makes on the user's behalf, all of them overridable.</summary>
    public sealed class DynamicsSetupOptions
    {
        /// <summary>Schedule to check against; the current or first one when null.</summary>
        public string ScheduleName { get; set; }

        /// <summary>How long a holdup vessel should take to turn over, when its volume has to be invented. Seconds.</summary>
        public double TargetResidenceTimeSeconds { get; set; }

        /// <summary>Residence time a heater, cooler, exchanger side or component separator carrying liquid is sized to when its holdup volume is checked.</summary>
        public double EquipmentResidenceTimeSeconds { get; set; }

        /// <summary>The same for a unit carrying gas, whose holdup is a few seconds at most.</summary>
        public double GasEquipmentResidenceTimeSeconds { get; set; }

        /// <summary>Internal loss of a pump, compressor or expander (suction, volute) as a fraction of its differential pressure; sizes the machine's flow conductance.</summary>
        public double MachineInternalLossFraction { get; set; }

        /// <summary>Residence time a pump, compressor or expander casing is sized to when its holdup volume is checked.</summary>
        public double MachineResidenceTimeSeconds { get; set; }

        /// <summary>Where a sized valve should sit at the design point, in percent. Half open leaves authority both ways.</summary>
        public double DesignValveOpeningPct { get; set; }

        /// <summary>Initial liquid level, as a fraction of the available height.</summary>
        public double InitialLevelFraction { get; set; }

        /// <summary>Integration step for a newly created integrator.</summary>
        public TimeSpan IntegrationStep { get; set; }

        /// <summary>Duration for a newly created integrator.</summary>
        public TimeSpan Duration { get; set; }

        /// <summary>Display name for a newly created integrator.</summary>
        public string IntegratorName { get; set; }

        /// <summary>Display name for a newly created schedule.</summary>
        public string ScheduleDisplayName { get; set; }

        /// <summary>The defaults: five minutes of holdup, a half-open valve, a five-second step over ten minutes.</summary>
        public DynamicsSetupOptions()
        {
            TargetResidenceTimeSeconds = 300.0;
            EquipmentResidenceTimeSeconds = 30.0;
            GasEquipmentResidenceTimeSeconds = 3.0;
            MachineInternalLossFraction = 0.03;
            MachineResidenceTimeSeconds = 2.0;
            DesignValveOpeningPct = 50.0;
            InitialLevelFraction = 0.5;
            IntegrationStep = TimeSpan.FromSeconds(5);
            Duration = TimeSpan.FromMinutes(10);
            IntegratorName = L10n.T("Dynamics Wizard");
            ScheduleDisplayName = L10n.T("Dynamics Wizard");
        }
    }

    /// <summary>
    /// Turns a solved steady-state flowsheet into one that can be integrated: works out the values
    /// the dynamic models need but the steady state never had to supply, and offers them as issues
    /// the caller can apply one by one.
    /// </summary>
    /// <remarks>
    /// <see cref="DynamicsReadiness"/> says what is wrong. This says what to do about it, in numbers
    /// taken from the converged operating point: the Kv a valve needs to pass the flow it is already
    /// passing, the volume that gives a vessel a sensible residence time, the level loop that keeps
    /// it from running dry.
    ///
    /// Every <see cref="DynamicsIssue.Apply"/> here is idempotent. Running the whole plan twice over
    /// the same flowsheet leaves it exactly as the first pass did.
    /// </remarks>
    public static class DynamicsSetupPlan
    {
        /// <summary>
        /// Everything standing between this flowsheet and a dynamic run, with a suggested value
        /// wherever one can be computed.
        /// </summary>
        /// <remarks>
        /// Calls <see cref="EnsureDynamicProperties"/> first: volumes and levels live in the dynamic
        /// property bag, and it cannot be read before it exists. That is additive and is what the
        /// engine itself does when it loads an object, so it is not treated as a change.
        /// </remarks>
        public static IReadOnlyList<DynamicsIssue> Propose(IFlowsheet flowsheet, DynamicsSetupOptions options = null)
        {
            if (flowsheet == null) throw new ArgumentNullException("flowsheet");
            if (options == null) options = new DynamicsSetupOptions();

            EnsureDynamicProperties(flowsheet);

            var issues = DynamicsReadiness.Check(flowsheet, options.ScheduleName).ToList();

            EnrichValveSizing(flowsheet, issues, options);
            EnrichHoldup(flowsheet, issues, options);
            AddEquipmentHoldup(flowsheet, issues, options);
            AddFlowConductance(flowsheet, issues, options);
            AddStreamSpecs(flowsheet, issues);
            AddControlLoops(flowsheet, issues, options);
            AddIntegratorAndSchedule(flowsheet, issues, options);

            return issues
                .OrderByDescending(i => (int)i.Severity)
                .ThenBy(i => i.Code, StringComparer.Ordinal)
                .ThenBy(i => i.ObjectTag, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// Creates the dynamic property bag on every object that has one and has not filled it yet.
        /// Objects that have no dynamic properties are left alone.
        /// </summary>
        public static void EnsureDynamicProperties(IFlowsheet flowsheet)
        {
            foreach (var obj in flowsheet.SimulationObjects.Values)
            {
                if (!obj.HasPropertiesForDynamicMode) continue;

                var values = (IDictionary<string, object>)obj.ExtraProperties;
                if (values.Count > 0) continue;

                try { obj.CreateDynamicProperties(); }
                catch { /* an object that cannot describe itself simply stays empty */ }
            }
        }

        /// <summary>Applies one issue with the value the user confirmed, or its suggestion when none was given.</summary>
        public static bool Apply(DynamicsIssue issue, object value = null)
        {
            if (issue == null || issue.Apply == null) return false;
            issue.Apply(value ?? issue.SuggestedValue);
            return true;
        }

        // ------------------------------------------------------------- Hydraulics

        /// <summary>
        /// Fills in the Kv a valve with none would need. Sizing runs against the converged operating
        /// point, so it only works once the flowsheet has been solved and the valve has a pressure
        /// drop across it.
        /// </summary>
        private static void EnrichValveSizing(IFlowsheet flowsheet, List<DynamicsIssue> issues, DynamicsSetupOptions options)
        {
            foreach (var valve in flowsheet.SimulationObjects.Values.OfType<Valve>())
            {
                var issue = issues.FirstOrDefault(i => i.Code == "VALVE_NO_KV" && i.ObjectId == valve.Name);
                if (issue == null) continue;

                double sized;
                if (!TrySizeValve(valve, options.DesignValveOpeningPct, out sized)) continue;

                var target = valve;
                var opening = options.DesignValveOpeningPct;

                issue.CanAutoFix = true;
                issue.ValueLabel = "Kv";
                issue.SuggestedValue = sized;
                issue.Fix = L10n.T("Size it at {0}, which passes the current flow with the valve {1} % open, leaving room to open further or close down.",
                                   DynamicsReadiness.Fmt(sized), DynamicsReadiness.Fmt(opening));
                issue.Apply = v =>
                {
                    if (target.CalcMode == Valve.CalculationMode.DeltaP ||
                        target.CalcMode == Valve.CalculationMode.OutletPressure)
                    {
                        target.CalcMode = Valve.CalculationMode.Kv_General;
                    }
                    target.EnableOpeningKvRelationship = true;
                    target.OpeningPct = opening;
                    target.Kv = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                };
            }
        }

        /// <summary>
        /// Asks the valve to size itself against its own streams, then puts it back exactly as it
        /// was. CalculateKv writes straight to the valve, so the state has to be saved and restored
        /// around it — proposing a value must not change anything.
        /// </summary>
        private static bool TrySizeValve(Valve valve, double designOpeningPct, out double sized)
        {
            sized = 0.0;

            var oldKv = valve.Kv;
            var oldOpening = valve.OpeningPct;
            var oldEnable = valve.EnableOpeningKvRelationship;
            var oldMode = valve.CalcMode;

            try
            {
                if (valve.CalcMode == Valve.CalculationMode.DeltaP ||
                    valve.CalcMode == Valve.CalculationMode.OutletPressure)
                {
                    valve.CalcMode = Valve.CalculationMode.Kv_General;
                }

                // CalculateKv divides the required Kv by the characteristic at the current opening,
                // so setting the design opening first is what makes the result the rated Kv.
                valve.OpeningPct = designOpeningPct;
                valve.EnableOpeningKvRelationship = true;

                valve.CalculateKv();

                sized = valve.Kv;
            }
            catch
            {
                sized = 0.0;
            }
            finally
            {
                valve.Kv = oldKv;
                valve.OpeningPct = oldOpening;
                valve.EnableOpeningKvRelationship = oldEnable;
                valve.CalcMode = oldMode;
            }

            return sized > 0.0 && !double.IsNaN(sized) && !double.IsInfinity(sized);
        }

        // ------------------------------------------------------------- Holdup

        /// <summary>
        /// Gives a vessel or tank a volume, from the throughput it already carries. A unit with no
        /// volume integrates nothing, so this is what turns a steady-state block into a dynamic one.
        /// </summary>
        private static void EnrichHoldup(IFlowsheet flowsheet, List<DynamicsIssue> issues, DynamicsSetupOptions options)
        {
            foreach (var issue in issues.Where(i => i.Code == "VESSEL_NO_VOLUME").ToList())
            {
                ISimulationObject obj;
                if (!flowsheet.SimulationObjects.TryGetValue(issue.ObjectId, out obj)) continue;

                var throughput = InletVolumetricFlow(flowsheet, obj);
                if (throughput <= 0.0 || double.IsNaN(throughput) || double.IsInfinity(throughput)) continue;

                var volume = throughput * options.TargetResidenceTimeSeconds;
                if (volume <= 0.0) continue;

                // A vertical vessel roughly three diameters tall is the usual starting shape, so
                // height follows from the volume rather than being invented separately.
                var height = Math.Pow(12.0 * volume / Math.PI, 1.0 / 3.0);
                var level = height * options.InitialLevelFraction;

                var tank = obj as Tank;
                var target = obj;

                issue.CanAutoFix = true;
                issue.ValueLabel = L10n.T("Volume");
                issue.SuggestedValue = volume;
                issue.UnitType = UnitOfMeasure.volume;
                issue.Fix = L10n.T("Give it {0} m³, which is {1} minutes of the flow it carries now.",
                                   DynamicsReadiness.Fmt(volume),
                                   DynamicsReadiness.Fmt(options.TargetResidenceTimeSeconds / 60.0));
                issue.Apply = v =>
                {
                    var chosen = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                    var h = Math.Pow(12.0 * chosen / Math.PI, 1.0 / 3.0);

                    if (tank != null)
                    {
                        tank.Volume = chosen;
                    }
                    else
                    {
                        target.AddDynamicProperty("Volume", chosen);
                        target.AddDynamicProperty("Get Volume from Dimensions", false);
                        target.AddDynamicProperty("Get Height from Dimensions", false);
                    }

                    target.AddDynamicProperty("Height", h);
                    target.AddDynamicProperty("Liquid Level", h * options.InitialLevelFraction);
                };
            }
        }

        // ------------------------------------------------------------- Equipment holdup

        /// <summary>
        /// Every unit with a dynamic holdup carries a volume the steady state never asked for, and
        /// the default it ships with (1 m³ for a heater, 10 L for a pump casing) is a placeholder,
        /// not a size. The volume sets the lag the unit shows, so each one is checked against the
        /// flow it carries now: a residence time far from what the class of equipment has is
        /// reported with a volume that gives the target residence time. Reactors and column drums
        /// take the vessel residence time; heaters, coolers, exchanger sides and component
        /// separators a shorter one; machine casings a couple of seconds.
        /// </summary>
        private static void AddEquipmentHoldup(IFlowsheet flowsheet, List<DynamicsIssue> issues, DynamicsSetupOptions options)
        {
            foreach (var obj in flowsheet.SimulationObjects.Values.ToList())
            {
                var graphic = obj.GraphicObject;
                if (graphic == null || !graphic.Active || !obj.HasPropertiesForDynamicMode) continue;

                var specs = HoldupSpecs(flowsheet, obj, options);
                if (specs == null) continue;

                var tag = graphic.Tag;
                foreach (var spec in specs)
                {
                    if (spec.Throughput <= 0.0 || double.IsNaN(spec.Throughput) || double.IsInfinity(spec.Throughput)) continue;

                    var current = DynamicsReadiness.DynamicValue(obj, spec.Property);
                    var suggested = spec.Throughput * spec.TargetSeconds;
                    if (suggested <= 0.0) continue;

                    var tau = current > 0.0 ? current / spec.Throughput : 0.0;
                    var inBand = current > 0.0 && tau >= spec.TargetSeconds / 10.0 && tau <= spec.TargetSeconds * 10.0;
                    if (inBand) continue;

                    var target = obj;
                    var property = spec.Property;
                    var setsHeight = spec.SetsHeight;
                    string what;
                    if (current <= 0.0)
                        // L10n: {0} is the name of a holdup volume, such as "holdup volume" or "casing volume".
                        what = L10n.T("The {0} is zero, so material doesn't accumulate and the unit doesn't show any lag.", spec.Label);
                    else if (tau < spec.TargetSeconds)
                        // L10n: {0} is the name of a holdup volume, such as "holdup volume"; {2} and {3} are times with their units.
                        what = L10n.T("The {0} of {1} m³ holds the flow for {2}, which is much shorter than the {3} this kind of equipment usually has.",
                                      spec.Label, DynamicsReadiness.Fmt(current), DescribeTime(tau), DescribeTime(spec.TargetSeconds));
                    else
                        // L10n: {0} is the name of a holdup volume, such as "holdup volume"; {2} and {3} are times with their units.
                        what = L10n.T("The {0} of {1} m³ holds the flow for {2}, which is much longer than the {3} this kind of equipment usually has.",
                                      spec.Label, DynamicsReadiness.Fmt(current), DescribeTime(tau), DescribeTime(spec.TargetSeconds));

                    issues.Add(new DynamicsIssue
                    {
                        Code = "HOLDUP_VOLUME_CHECK",
                        Severity = current > 0.0 ? DynamicsIssueSeverity.Warning : DynamicsIssueSeverity.Blocker,
                        Category = DynamicsIssueCategory.Holdup,
                        ObjectId = obj.Name,
                        ObjectTag = tag,
                        Message = what,
                        // L10n: {1} is a time with its unit, such as "30 s" or "5 min".
                        Fix = L10n.T("Give it {0} m³, which is {1} of the flow it carries now. Keep your own value if the real volume is known.",
                                     DynamicsReadiness.Fmt(suggested), DescribeTime(spec.TargetSeconds)),
                        CanAutoFix = true,
                        ValueLabel = spec.Label,
                        SuggestedValue = suggested,
                        UnitType = UnitOfMeasure.volume,
                        Apply = v =>
                        {
                            var chosen = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                            target.AddDynamicProperty(property, chosen);
                            if (setsHeight)
                            {
                                // a vertical drum about three diameters tall, as for the vessels
                                var h = Math.Pow(12.0 * chosen / Math.PI, 1.0 / 3.0);
                                target.AddDynamicProperty("Height", h);
                            }
                        }
                    });
                }

                // The metal of a heater or exchanger is a heat capacity the outlet temperature has to
                // drag along; at zero the outlet follows the duty at once. Reported, not sized: the
                // mass of the metal is not something the flowsheet can guess.
                var type = graphic.ObjectType;
                if (type == ObjectType.Heater || type == ObjectType.Cooler || type == ObjectType.HeatExchanger)
                {
                    if (DynamicsReadiness.DynamicValue(obj, "Wall Thermal Mass") <= 0.0)
                    {
                        issues.Add(new DynamicsIssue
                        {
                            Code = "WALL_MASS_ZERO",
                            Severity = DynamicsIssueSeverity.Info,
                            Category = DynamicsIssueCategory.Holdup,
                            ObjectId = obj.Name,
                            ObjectTag = tag,
                            Message = L10n.T("The wall doesn't have thermal mass, so the outlet temperature answers a change in duty or flow without any lag from the metal."),
                            Fix = L10n.T("Enter the metal's mass times its specific heat (Wall Thermal Mass, kJ/K) if that lag matters to the study."),
                            CanAutoFix = false
                        });
                    }
                }
            }
        }

        private sealed class HoldupSpec
        {
            public string Property;
            public string Label;
            public double Throughput;    // m3/s of the flow that fills this volume
            public double TargetSeconds;
            public bool SetsHeight;
        }

        /// <summary>The holdup volumes a unit carries and the flow each one sees, or null for a unit with none.</summary>
        private static List<HoldupSpec> HoldupSpecs(IFlowsheet flowsheet, ISimulationObject obj, DynamicsSetupOptions options)
        {
            var type = obj.GraphicObject.ObjectType;
            var total = InletVolumetricFlow(flowsheet, obj);

            switch (type)
            {
                case ObjectType.Heater:
                case ObjectType.Cooler:
                case ObjectType.ComponentSeparator:
                    return new List<HoldupSpec> { new HoldupSpec { Property = "Volume", Label = L10n.T("holdup volume"), Throughput = total, TargetSeconds = EquipmentTarget(ConnectedStream(flowsheet, obj, 0, true), options) } };

                case ObjectType.Pump:
                case ObjectType.Compressor:
                case ObjectType.Expander:
                    return new List<HoldupSpec> { new HoldupSpec { Property = "Volume", Label = L10n.T("casing volume"), Throughput = total, TargetSeconds = options.MachineResidenceTimeSeconds } };

                case ObjectType.RCT_Conversion:
                case ObjectType.RCT_Equilibrium:
                case ObjectType.RCT_Gibbs:
                    return new List<HoldupSpec> { new HoldupSpec { Property = "Volume", Label = L10n.T("reactor volume"), Throughput = total, TargetSeconds = options.TargetResidenceTimeSeconds, SetsHeight = true } };

                case ObjectType.ShortcutColumn:
                    return new List<HoldupSpec>
                    {
                        new HoldupSpec { Property = "Condenser Volume", Label = L10n.T("condenser drum volume"), Throughput = total, TargetSeconds = options.TargetResidenceTimeSeconds },
                        new HoldupSpec { Property = "Reboiler Volume", Label = L10n.T("reboiler volume"), Throughput = total, TargetSeconds = options.TargetResidenceTimeSeconds }
                    };

                case ObjectType.HeatExchanger:
                {
                    // the exchanger tells its sides apart by inlet temperature: the hotter inlet is the hot side
                    IMaterialStream hotIn, coldIn;
                    ExchangerSides(flowsheet, obj, out hotIn, out coldIn);
                    if (hotIn == null || coldIn == null) return null;
                    return new List<HoldupSpec>
                    {
                        new HoldupSpec { Property = "Volume for Hot Fluid", Label = L10n.T("hot-side volume"), Throughput = SafeVolumetricFlow(hotIn), TargetSeconds = EquipmentTarget(hotIn, options) },
                        new HoldupSpec { Property = "Volume for Cold Fluid", Label = L10n.T("cold-side volume"), Throughput = SafeVolumetricFlow(coldIn), TargetSeconds = EquipmentTarget(coldIn, options) }
                    };
                }
            }
            return null;
        }

        /// <summary>The hot and the cold inlet of an exchanger (the hotter inlet is the hot side, as the exchanger itself decides).</summary>
        private static void ExchangerSides(IFlowsheet flowsheet, ISimulationObject obj, out IMaterialStream hotIn, out IMaterialStream coldIn)
        {
            hotIn = null; coldIn = null;
            var in0 = ConnectedStream(flowsheet, obj, 0, true);
            var in1 = ConnectedStream(flowsheet, obj, 1, true);
            if (in0 == null || in1 == null) return;
            if (in0.GetTemperature() < in1.GetTemperature()) { coldIn = in0; hotIn = in1; } else { coldIn = in1; hotIn = in0; }
        }

        /// <summary>Residence-time target of a heater, cooler, exchanger side or component separator: a few seconds for gas, tens of seconds for liquid.</summary>
        private static double EquipmentTarget(IMaterialStream inlet, DynamicsSetupOptions options)
        {
            return IsGas(inlet) ? options.GasEquipmentResidenceTimeSeconds : options.EquipmentResidenceTimeSeconds;
        }

        /// <summary>True when the stream is mostly vapour by mass.</summary>
        private static bool IsGas(IMaterialStream stream)
        {
            if (stream == null) return false;
            try
            {
                IPhase vapour;
                if (!stream.Phases.TryGetValue(2, out vapour) || vapour == null) return false;
                var wv = vapour.Properties.massfraction;
                return wv.HasValue && wv.Value >= 0.5;
            }
            catch { return false; }
        }

        private static double SafeVolumetricFlow(IMaterialStream stream)
        {
            try
            {
                var q = stream.GetVolumetricFlow();
                return double.IsNaN(q) || double.IsInfinity(q) || q < 0.0 ? 0.0 : q;
            }
            catch { return 0.0; }
        }

        /// <summary>The material stream attached to an inlet or outlet connector, or null.</summary>
        private static IMaterialStream ConnectedStream(IFlowsheet flowsheet, ISimulationObject obj, int index, bool inlet)
        {
            var graphic = obj.GraphicObject;
            var connectors = inlet ? graphic.InputConnectors : graphic.OutputConnectors;
            if (index < 0 || index >= connectors.Count) return null;
            var c = connectors[index];
            if (!c.IsAttached || c.AttachedConnector == null) return null;
            var other = inlet ? c.AttachedConnector.AttachedFrom : c.AttachedConnector.AttachedTo;
            if (other == null) return null;
            ISimulationObject so;
            if (!flowsheet.SimulationObjects.TryGetValue(other.Name, out so)) return null;
            return so as IMaterialStream;
        }

        private static string DescribeTime(double seconds)
        {
            if (seconds >= 3600.0) return DynamicsReadiness.Fmt(seconds / 3600.0) + " h";
            if (seconds >= 120.0) return DynamicsReadiness.Fmt(seconds / 60.0) + " min";
            return DynamicsReadiness.Fmt(seconds) + " s";
        }

        // ------------------------------------------------------------- Flow conductance

        /// <summary>
        /// Heaters, coolers and exchangers resolve their pressure drop in dynamic mode from a flow
        /// conductance K, dP = (W / K)², and ship with K = 1, which is no size at all: at 10 kg/s it
        /// gives 100 Pa, at 100 kg/s 10 kPa, whatever the steady state said. K is sized so the unit
        /// reproduces its converged pressure drop at its converged flow; a unit with no pressure
        /// drop gets a token 1 kPa so the pressure-flow network stays well posed. For a pump,
        /// compressor or expander the conductance is an internal loss (suction, volute) the steady
        /// state has no counterpart for; it is sized to a few percent of the machine's differential
        /// pressure, which is where such losses sit.
        /// </summary>
        private static void AddFlowConductance(IFlowsheet flowsheet, List<DynamicsIssue> issues, DynamicsSetupOptions options)
        {
            const double tokenDrop = 1000.0; // Pa

            foreach (var obj in flowsheet.SimulationObjects.Values.ToList())
            {
                var graphic = obj.GraphicObject;
                if (graphic == null || !graphic.Active) continue;
                var type = graphic.ObjectType;

                var isMachine = type == ObjectType.Pump || type == ObjectType.Compressor || type == ObjectType.Expander;
                var sides = new List<Tuple<string, int>>();
                if (type == ObjectType.Heater || type == ObjectType.Cooler || isMachine) sides.Add(Tuple.Create("Flow Conductance", 0));
                else if (type == ObjectType.HeatExchanger)
                {
                    var in0 = ConnectedStream(flowsheet, obj, 0, true);
                    var in1 = ConnectedStream(flowsheet, obj, 1, true);
                    if (in0 == null || in1 == null) continue;
                    var hotIndex = in0.GetTemperature() < in1.GetTemperature() ? 1 : 0;
                    sides.Add(Tuple.Create("Hot Fluid Flow Conductance", hotIndex));
                    sides.Add(Tuple.Create("Cold Fluid Flow Conductance", 1 - hotIndex));
                }
                else continue;

                foreach (var side in sides)
                {
                    var inlet = ConnectedStream(flowsheet, obj, side.Item2, true);
                    var outlet = ConnectedStream(flowsheet, obj, side.Item2, false);
                    if (inlet == null || outlet == null) continue;

                    double w, pin, pout;
                    try { w = inlet.GetMassFlow(); pin = inlet.GetPressure(); pout = outlet.GetPressure(); }
                    catch { continue; }
                    if (w <= 0.0 || pin <= 0.0 || pout <= 0.0 || double.IsNaN(w + pin + pout)) continue;

                    // a machine's loss is a share of its own differential; a unit's is its converged drop
                    var dropSteady = isMachine ? Math.Abs(pout - pin) * options.MachineInternalLossFraction : Math.Max(pin - pout, 0.0);
                    if (isMachine && dropSteady <= 0.0) continue;
                    var dropSize = Math.Max(dropSteady, tokenDrop);
                    var kNeeded = w / Math.Sqrt(dropSize);

                    var kNow = DynamicsReadiness.DynamicValue(obj, side.Item1);
                    var dropNow = kNow > 0.0 ? Math.Pow(w / kNow, 2.0) : double.PositiveInfinity;
                    if (Math.Abs(dropNow - dropSize) <= Math.Max(0.2 * dropSize, 0.5 * tokenDrop)) continue;

                    var target = obj;
                    var property = side.Item1;

                    string message;
                    if (isMachine)
                        // L10n: {1} is the name of a flow conductance, such as "flow conductance" or "hot fluid flow conductance".
                        message = L10n.T("At its converged flow of {0} kg/s the {1} of {2} gives an internal pressure drop of {3} kPa in dynamic mode; a machine's suction and volute losses run to {4} % of its differential, {5} kPa here.",
                                         DynamicsReadiness.Fmt(w), ConductanceName(property), DynamicsReadiness.Fmt(kNow),
                                         DynamicsReadiness.Fmt(dropNow / 1000.0), DynamicsReadiness.Fmt(options.MachineInternalLossFraction * 100.0),
                                         DynamicsReadiness.Fmt(dropSteady / 1000.0));
                    else
                        // L10n: {1} is the name of a flow conductance, such as "flow conductance" or "hot fluid flow conductance".
                        message = L10n.T("At its converged flow of {0} kg/s the {1} of {2} gives an internal pressure drop of {3} kPa in dynamic mode; the steady state has {4} kPa.",
                                         DynamicsReadiness.Fmt(w), ConductanceName(property), DynamicsReadiness.Fmt(kNow),
                                         DynamicsReadiness.Fmt(dropNow / 1000.0), DynamicsReadiness.Fmt(dropSteady / 1000.0));

                    string fix;
                    if (isMachine && dropSteady < tokenDrop)
                        fix = L10n.T("Set it to {0} (flow over the square root of the pressure drop, with a token 1 kPa drop since the steady state doesn't have one), so the machine carries a realistic internal loss.",
                                     DynamicsReadiness.Fmt(kNeeded));
                    else if (isMachine)
                        fix = L10n.T("Set it to {0} (flow over the square root of the pressure drop), so the machine carries a realistic internal loss.",
                                     DynamicsReadiness.Fmt(kNeeded));
                    else if (dropSteady < tokenDrop)
                        fix = L10n.T("Set it to {0} (flow over the square root of the pressure drop, with a token 1 kPa drop since the steady state doesn't have one), so the unit reproduces its steady-state pressure drop.",
                                     DynamicsReadiness.Fmt(kNeeded));
                    else
                        fix = L10n.T("Set it to {0} (flow over the square root of the pressure drop), so the unit reproduces its steady-state pressure drop.",
                                     DynamicsReadiness.Fmt(kNeeded));

                    issues.Add(new DynamicsIssue
                    {
                        Code = "FLOW_CONDUCTANCE_CHECK",
                        Severity = DynamicsIssueSeverity.Warning,
                        Category = DynamicsIssueCategory.Hydraulics,
                        ObjectId = obj.Name,
                        ObjectTag = graphic.Tag,
                        Message = message,
                        Fix = fix,
                        CanAutoFix = true,
                        ValueLabel = ConductanceLabel(property),
                        SuggestedValue = kNeeded,
                        UnitType = UnitOfMeasure.none,
                        Apply = v => { target.AddDynamicProperty(property, Convert.ToDouble(v, CultureInfo.InvariantCulture)); }
                    });
                }
            }
        }

        /// <summary>The label of a flow conductance property, for the value the user confirms.</summary>
        private static string ConductanceLabel(string property)
        {
            switch (property)
            {
                case "Hot Fluid Flow Conductance": return L10n.T("Hot Fluid Flow Conductance");
                case "Cold Fluid Flow Conductance": return L10n.T("Cold Fluid Flow Conductance");
                default: return L10n.T("Flow Conductance");
            }
        }

        /// <summary>The name of a flow conductance property inside a sentence.</summary>
        private static string ConductanceName(string property)
        {
            switch (property)
            {
                case "Hot Fluid Flow Conductance": return L10n.T("hot fluid flow conductance");
                case "Cold Fluid Flow Conductance": return L10n.T("cold fluid flow conductance");
                default: return L10n.T("flow conductance");
            }
        }

        // ------------------------------------------------------------- Boundary specs

        /// <summary>
        /// Marks the edges of the pressure-flow network. A stream with nothing upstream is a feed and
        /// holds its flow; a stream with nothing downstream is a product and holds its pressure. The
        /// interior is left alone: those streams are whatever the network resolves them to.
        /// </summary>
        private static void AddStreamSpecs(IFlowsheet flowsheet, List<DynamicsIssue> issues)
        {
            foreach (var obj in flowsheet.SimulationObjects.Values)
            {
                if (!(obj is IMaterialStream)) continue;
                var graphic = obj.GraphicObject;
                if (graphic == null || !graphic.Active) continue;

                var hasSource = graphic.InputConnectors.Any(c => c.IsAttached);
                var hasSink = graphic.OutputConnectors.Any(c => c.IsAttached);

                // An orphan stream is not a boundary, it is an oversight; and an interior stream is
                // not ours to specify.
                if (hasSource == hasSink) continue;

                var wanted = hasSource
                    ? DynEnums.DynamicsSpecType.Pressure
                    : DynEnums.DynamicsSpecType.Flow;

                if (obj.DynamicsSpec == wanted) continue;

                var target = obj;

                // DynamicsSpecType has only Pressure and Flow, so a product stream that isn't held by
                // pressure is held by flow, and a feed that isn't held by flow is held by pressure.
                var message = hasSource
                    ? L10n.T("This is a product stream, but it is specified by flow.")
                    : L10n.T("This is a feed stream, but it is specified by pressure.");
                var fix = hasSource
                    ? L10n.T("Specify it by pressure; its flow is then whatever the network resolves to.")
                    : L10n.T("Specify it by mass flow; its pressure is then whatever the network resolves to.");

                issues.Add(new DynamicsIssue
                {
                    Code = "STREAM_BOUNDARY_SPEC",
                    Severity = DynamicsIssueSeverity.Warning,
                    ObjectId = obj.Name,
                    ObjectTag = graphic.Tag,
                    Category = DynamicsIssueCategory.BoundarySpecs,
                    Message = message,
                    Fix = fix,
                    CanAutoFix = true,
                    ValueLabel = L10n.T("Specification"),
                    SuggestedValue = wanted,
                    Apply = v => { target.DynamicsSpec = (DynEnums.DynamicsSpecType)v; }
                });
            }
        }

        // ------------------------------------------------------------- Control

        /// <summary>
        /// Offers a level loop wherever a holdup unit drains through a valve. Without one, a vessel
        /// either fills until it floods or empties until it runs dry — which is the usual reason a
        /// first dynamic run ends in an exception.
        /// </summary>
        private static void AddControlLoops(IFlowsheet flowsheet, List<DynamicsIssue> issues, DynamicsSetupOptions options)
        {
            foreach (var obj in flowsheet.SimulationObjects.Values.ToList())
            {
                var isVessel = obj is Vessel;
                var isTank = obj is Tank;
                if (!isVessel && !isTank) continue;

                var graphic = obj.GraphicObject;
                if (graphic == null || !graphic.Active) continue;

                // Outlet 0 of a separator is the vapour draw; the liquid leaves through outlet 1.
                var liquidOutlet = isVessel ? 1 : 0;
                var valve = DownstreamValve(flowsheet, obj, liquidOutlet);
                if (valve == null) continue;

                if (ControlLoops.AlreadyControlled(flowsheet, obj.Name, "Liquid Level")) continue;

                var level = DynamicsReadiness.DynamicValue(obj, "Liquid Level");
                var height = DynamicsReadiness.DynamicValue(obj, "Height");

                // The level the wizard would set up if the holdup fix is applied too, so the
                // proposal still makes sense on a vessel that has no geometry yet.
                if (level <= 0.0) level = height > 0.0 ? height * options.InitialLevelFraction : 1.0;

                var vessel = obj;
                var finalElement = valve;
                var setpoint = level;
                var tag = graphic.Tag;

                issues.Add(new DynamicsIssue
                {
                    Code = "NO_LEVEL_CONTROL",
                    Severity = DynamicsIssueSeverity.Warning,
                    ObjectId = obj.Name,
                    ObjectTag = tag,
                    Category = DynamicsIssueCategory.Control,
                    Message = L10n.T("The level in {0} isn't controlled, and it drains through {1}. It will fill or empty without limit.",
                                     tag, finalElement.GraphicObject.Tag),
                    Fix = L10n.T("Add a level controller holding {0} m by moving the opening of {1}.",
                                 DynamicsReadiness.Fmt(setpoint), finalElement.GraphicObject.Tag),
                    CanAutoFix = true,
                    ValueLabel = L10n.T("Level setpoint"),
                    SuggestedValue = setpoint,
                    UnitType = UnitOfMeasure.distance,
                    Apply = v => ControlLoops.CreateLevelController(flowsheet, vessel, finalElement,
                                                       Convert.ToDouble(v, CultureInfo.InvariantCulture),
                                                       options.IntegrationStep.TotalSeconds)
                });
            }
        }

        // ------------------------------------------------------------- Integrator and schedule

        /// <summary>
        /// Creates the integrator and schedule when the flowsheet has none, and gives the integrator
        /// something to record — an integrator that monitors nothing runs perfectly and reports
        /// nothing at all.
        /// </summary>
        private static void AddIntegratorAndSchedule(IFlowsheet flowsheet, List<DynamicsIssue> issues, DynamicsSetupOptions options)
        {
            var manager = flowsheet.DynamicsManager;

            var missing = issues.FirstOrDefault(i => i.Code == "NO_SCHEDULE" || i.Code == "NO_INTEGRATOR");
            if (missing != null)
            {
                missing.CanAutoFix = true;
                missing.ValueLabel = L10n.T("Integration step (s)");
                missing.SuggestedValue = options.IntegrationStep.TotalSeconds;
                missing.Fix = L10n.T("Create an integrator stepping every {0} s over {1} minutes, and a schedule to run it.",
                                     DynamicsReadiness.Fmt(options.IntegrationStep.TotalSeconds),
                                     DynamicsReadiness.Fmt(options.Duration.TotalMinutes));
                missing.Apply = v =>
                {
                    var step = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                    EnsureIntegratorAndSchedule(flowsheet, options, step);
                };
                return;
            }

            var monitors = issues.FirstOrDefault(i => i.Code == "NO_MONITORED_VARS");
            if (monitors == null) return;

            IDynamicsSchedule schedule;
            try { schedule = IntegratorRunner.ResolveSchedule(flowsheet, options.ScheduleName); }
            catch { return; }

            if (!manager.IntegratorList.ContainsKey(schedule.CurrentIntegrator)) return;
            var integrator = manager.IntegratorList[schedule.CurrentIntegrator];

            var candidates = InterestingVariables(flowsheet);
            if (candidates.Count == 0) return;

            monitors.CanAutoFix = true;
            // L10n: the verb, not the noun
            monitors.ValueLabel = L10n.T("Record");
            monitors.SuggestedValue = candidates.Count;
            monitors.Fix = L10n.N("Record the {0} variable that shows how the run behaved: vessel levels, valve openings and controller outputs.",
                                  "Record the {0} variables that show how the run behaved: vessel levels, valve openings and controller outputs.",
                                  candidates.Count, candidates.Count.ToString(CultureInfo.InvariantCulture));
            monitors.Apply = v => AddMonitoredVariables(flowsheet, integrator, candidates);
        }

        /// <summary>
        /// Creates an integrator and a schedule bound to it, and makes that schedule current. Does
        /// nothing beyond filling gaps: an existing integrator or schedule is reused as it stands.
        /// </summary>
        public static IDynamicsIntegrator EnsureIntegratorAndSchedule(IFlowsheet flowsheet,
                                                                     DynamicsSetupOptions options = null,
                                                                     double integrationStepSeconds = 0.0)
        {
            if (options == null) options = new DynamicsSetupOptions();
            var manager = flowsheet.DynamicsManager;

            var step = integrationStepSeconds > 0.0
                ? TimeSpan.FromSeconds(integrationStepSeconds)
                : options.IntegrationStep;

            Integrator integrator = null;

            if (manager.IntegratorList.Count == 0)
            {
                integrator = new Integrator
                {
                    ID = Guid.NewGuid().ToString(),
                    Description = options.IntegratorName,
                    IntegrationStep = step,
                    Duration = options.Duration,
                    ShouldCalculatePressureFlow = true,
                    ShouldCalculateControl = true,
                    ShouldCalculateEquilibrium = true
                };
                manager.IntegratorList.Add(integrator.ID, integrator);
            }

            var integratorId = integrator != null
                ? integrator.ID
                : manager.IntegratorList.Keys.First();

            IDynamicsSchedule schedule;

            if (manager.ScheduleList.Count == 0)
            {
                var created = new Schedule
                {
                    ID = Guid.NewGuid().ToString(),
                    Description = options.ScheduleDisplayName,
                    CurrentIntegrator = integratorId,
                    UseCurrentStateAsInitial = true
                };
                manager.ScheduleList.Add(created.ID, created);
                schedule = created;
            }
            else
            {
                schedule = manager.ScheduleList[manager.ScheduleList.Keys.First()];
                if (string.IsNullOrEmpty(schedule.CurrentIntegrator) ||
                    !manager.IntegratorList.ContainsKey(schedule.CurrentIntegrator))
                {
                    schedule.CurrentIntegrator = integratorId;
                }
            }

            if (string.IsNullOrEmpty(manager.CurrentSchedule) ||
                !manager.ScheduleList.ContainsKey(manager.CurrentSchedule))
            {
                manager.CurrentSchedule = schedule.ID;
            }

            // Ramps and transitions read past states out of the historian, so a schedule that may
            // carry events needs it switched on.
            manager.EnableHistorian = true;

            return manager.IntegratorList[schedule.CurrentIntegrator];
        }

        /// <summary>
        /// The variables worth recording by default: what a holdup unit is doing, what the final
        /// control elements are doing, and what the controllers are asking for.
        /// </summary>
        private static List<KeyValuePair<ISimulationObject, string>> InterestingVariables(IFlowsheet flowsheet)
        {
            var wanted = new List<KeyValuePair<ISimulationObject, string>>();

            foreach (var obj in flowsheet.SimulationObjects.Values)
            {
                if (obj is Vessel || obj is Tank)
                {
                    wanted.Add(new KeyValuePair<ISimulationObject, string>(obj, "Liquid Level"));
                    wanted.Add(new KeyValuePair<ISimulationObject, string>(obj, "Operating Pressure"));
                }
                else if (obj is Valve)
                {
                    wanted.Add(new KeyValuePair<ISimulationObject, string>(obj, "PROP_VA_5"));
                }
                else if (obj is PIDController)
                {
                    wanted.Add(new KeyValuePair<ISimulationObject, string>(obj, "OutputAbs"));
                }
            }

            return wanted;
        }

        private static void AddMonitoredVariables(IFlowsheet flowsheet, IDynamicsIntegrator integrator,
                                                  List<KeyValuePair<ISimulationObject, string>> variables)
        {
            var su = flowsheet.FlowsheetOptions.SelectedUnitSystem;

            foreach (var pair in variables)
            {
                var obj = pair.Key;
                var propertyId = pair.Value;

                var already = integrator.MonitoredVariables.Any(
                    v => string.Equals(v.ObjectID, obj.Name, StringComparison.Ordinal) &&
                         string.Equals(v.PropertyID, propertyId, StringComparison.Ordinal));

                if (already) continue;

                var units = "";
                try
                {
                    units = obj.IsDynamicProperty(propertyId)
                        ? su.GetCurrentUnits(obj.GetDynamicPropertyUnitType(propertyId))
                        : obj.GetPropertyUnit(propertyId, su);
                }
                catch { }

                var tag = obj.GraphicObject != null ? obj.GraphicObject.Tag : obj.Name;

                integrator.MonitoredVariables.Add(new MonitoredVariable
                {
                    ID = Guid.NewGuid().ToString(),
                    Description = tag + " - " + propertyId,
                    ObjectID = obj.Name,
                    PropertyID = propertyId,
                    PropertyUnits = units ?? ""
                });
            }
        }

        // ------------------------------------------------------------- Topology helpers

        /// <summary>The valve, if any, that the given outlet of this object eventually feeds.</summary>
        private static ISimulationObject DownstreamValve(IFlowsheet flowsheet, ISimulationObject obj, int outletIndex)
        {
            var stream = OutletStream(flowsheet, obj, outletIndex);
            if (stream == null || stream.GraphicObject == null) return null;

            var sink = stream.GraphicObject.OutputConnectors.FirstOrDefault(c => c.IsAttached);
            if (sink == null || sink.AttachedConnector == null || sink.AttachedConnector.AttachedTo == null) return null;

            ISimulationObject downstream;
            if (!flowsheet.SimulationObjects.TryGetValue(sink.AttachedConnector.AttachedTo.Name, out downstream)) return null;

            return downstream is Valve ? downstream : null;
        }

        private static ISimulationObject OutletStream(IFlowsheet flowsheet, ISimulationObject obj, int index)
        {
            var graphic = obj.GraphicObject;
            if (graphic == null || index >= graphic.OutputConnectors.Count) return null;

            var connector = graphic.OutputConnectors[index];
            if (!connector.IsAttached || connector.AttachedConnector == null ||
                connector.AttachedConnector.AttachedTo == null) return null;

            ISimulationObject stream;
            return flowsheet.SimulationObjects.TryGetValue(connector.AttachedConnector.AttachedTo.Name, out stream)
                ? stream
                : null;
        }

        /// <summary>Total volumetric flow entering an object, in m³/s.</summary>
        private static double InletVolumetricFlow(IFlowsheet flowsheet, ISimulationObject obj)
        {
            var graphic = obj.GraphicObject;
            if (graphic == null) return 0.0;

            var total = 0.0;

            foreach (var connector in graphic.InputConnectors)
            {
                if (!connector.IsAttached || connector.AttachedConnector == null ||
                    connector.AttachedConnector.AttachedFrom == null) continue;

                ISimulationObject upstream;
                if (!flowsheet.SimulationObjects.TryGetValue(connector.AttachedConnector.AttachedFrom.Name, out upstream)) continue;

                var stream = upstream as IMaterialStream;
                if (stream == null) continue;

                try
                {
                    var flow = stream.GetVolumetricFlow();
                    if (!double.IsNaN(flow) && !double.IsInfinity(flow) && flow > 0.0) total += flow;
                }
                catch { }
            }

            return total;
        }
    }
}
