//    Copyright 2026 Daniel Wagner O. de Medeiros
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
using System.Globalization;
using System.Linq;
using DWSIM.Interfaces;
using DWSIM.Localization;
using PsvSizing = DWSIM.Thermodynamics.Utilities.PSV.Sizing;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>What the user changed in the relief of one piece of equipment.</summary>
    public class ReliefItem
    {
        [JsonProperty("object")] public string Object;
        /// <summary>The equipment doesn't get a relief valve.</summary>
        [JsonProperty("off", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Off;
        /// <summary>The design pressure, Pa absolute; NaN takes DWSIM's.</summary>
        [JsonProperty("design")] public double DesignPa = double.NaN;
        /// <summary>The liquid level, a fraction of the height (vertical) or of the diameter (horizontal); NaN takes DWSIM's.</summary>
        [JsonProperty("level")] public double Level = double.NaN;
    }

    /// <summary>
    /// The settings of the relief of the plant, saved with the flowsheet (key <see cref="Key"/>): the bands of the
    /// flare type, the fire case, the back pressure at the valves' outlets, the place of the flare, and what the user
    /// changed in each piece of equipment.
    /// </summary>
    public class ReliefSettings
    {
        public const string Key = "Plant3DRelief";

        [JsonProperty("v")] public int Version = 1;
        /// <summary>The largest peak relief of an enclosed ground flare, and of an elevated flare with its usual knock-out drum, kg/h.</summary>
        [JsonProperty("groundMax")] public double GroundMaxKgh = 50000;
        [JsonProperty("elevatedMax")] public double ElevatedMaxKgh = 500000;
        /// <summary>The plant has adequate drainage and fire fighting (API 521: 43 200 F A^0.82; else 70 900).</summary>
        [JsonProperty("drainage")] public bool Drainage = true;
        /// <summary>The height above grade a pool fire wets a vessel to (API 521: 7.6 m), m.</summary>
        [JsonProperty("fireHeight")] public double FireHeightM = 7.6;
        /// <summary>The back pressure at the outlet of a valve that goes to the flare, Pa absolute.</summary>
        [JsonProperty("back")] public double BackPressurePa = 150000;
        /// <summary>The place of the flare the user dragged it to (x, y mm), or null for DWSIM's.</summary>
        [JsonProperty("flare", NullValueHandling = NullValueHandling.Ignore)] public double[] FlareAt;
        [JsonProperty("items")] public List<ReliefItem> Items = new List<ReliefItem>();
        /// <summary>The user generated the relief system: the plant model draws it (see <see cref="ReliefLayout"/>).</summary>
        [JsonProperty("generated", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Generated;

        static IDictionary<string, object> Props(IFlowsheet fs) => fs?.ExtraProperties as IDictionary<string, object>;

        public static ReliefSettings Load(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return new ReliefSettings();
            try
            {
                var s = JsonConvert.DeserializeObject<ReliefSettings>(value.ToString()) ?? new ReliefSettings();
                if (s.Items == null) s.Items = new List<ReliefItem>();
                s.Items.RemoveAll(i => i?.Object == null);
                return s;
            }
            catch (Exception) { return new ReliefSettings(); }
        }

        public static void Save(IFlowsheet fs, ReliefSettings s)
        {
            var props = Props(fs);
            if (props == null) return;
            if (s == null) props.Remove(Key);
            else props[Key] = JsonConvert.SerializeObject(s);
        }

        public static string Text(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            return props != null && props.TryGetValue(Key, out value) && value != null ? value.ToString() : null;
        }

        public static void SetText(IFlowsheet fs, string text)
        {
            var props = Props(fs);
            if (props == null) return;
            if (text == null) props.Remove(Key);
            else props[Key] = text;
        }

        /// <summary>
        /// Applies an edit of the window ("relief.edit"): {op: "generate", on}, {op: "design", object, barg (null for
        /// DWSIM's)}, {op: "off", object, off}, {op: "bands", ground, elevated (kg/h)} or {op: "flare", at: [x, y] mm
        /// (null for DWSIM's place)}. Gives what is wrong, or null.
        /// </summary>
        public string Apply(JObject m, IFlowsheet fs)
        {
            var op = (string)m?["op"] ?? "";
            Func<string, string> known = o =>
                o != null && fs?.SimulationObjects != null && fs.SimulationObjects.ContainsKey(o) ? null : L10n.T("there is no object '{0}' in the flowsheet", o ?? "");
            switch (op)
            {
                case "generate":
                    Generated = (bool?)m["on"] ?? true;
                    return null;
                case "design":
                    {
                        var o = (string)m["object"];
                        var wrong = known(o);
                        if (wrong != null) return wrong;
                        var v = m["barg"];
                        if (v == null || v.Type == JTokenType.Null) { ItemOf(o, true).DesignPa = double.NaN; return null; }
                        var barg = (double)v;
                        if (double.IsNaN(barg) || barg <= 0 || barg > 1000) return L10n.T("the design pressure must be between 0 and 1000 barg");
                        ItemOf(o, true).DesignPa = barg * 1e5 + 101325;
                        return null;
                    }
                case "off":
                    {
                        var o = (string)m["object"];
                        var wrong = known(o);
                        if (wrong != null) return wrong;
                        ItemOf(o, true).Off = (bool?)m["off"] ?? true;
                        return null;
                    }
                case "bands":
                    {
                        var g = (double?)m["ground"] ?? GroundMaxKgh;
                        var e = (double?)m["elevated"] ?? ElevatedMaxKgh;
                        if (double.IsNaN(g) || double.IsNaN(e) || g < 0 || e <= g) return L10n.T("the band of the elevated flare must end above the band of the ground flare");
                        GroundMaxKgh = g;
                        ElevatedMaxKgh = e;
                        return null;
                    }
                case "flare":
                    {
                        var at = m["at"] as JArray;
                        if (at == null) { FlareAt = null; return null; }
                        if (at.Count < 2) return L10n.T("the place of the flare must be two numbers: x, y");
                        FlareAt = new[] { (double)at[0], (double)at[1] };
                        return null;
                    }
            }
            return L10n.T("the relief doesn't have an edit '{0}'", op);
        }

        public ReliefItem ItemOf(string obj, bool create)
        {
            var it = Items.FirstOrDefault(i => i.Object == obj);
            if (it == null && create) Items.Add(it = new ReliefItem { Object = obj });
            return it;
        }
    }

    /// <summary>The relief of one piece of equipment: its pressures, its loads, its valve and its lines.</summary>
    public class ReliefCase
    {
        public string Object, Tag;
        /// <summary>"vessel", "column" or "tank".</summary>
        public string Kind;
        /// <summary>It doesn't get a valve: the user took it out, or it doesn't need one (<see cref="Reason"/>).</summary>
        public bool Off;
        public string Reason = "";
        /// <summary>The highest pressure of its streams, its design pressure (the set pressure of its valve), Pa absolute.</summary>
        public double OperatingPa, DesignPa;
        public bool TypedDesign;
        /// <summary>The loads of the fire case and of the blocked outlet, kg/h, and the one that governs ("fire" or "blocked").</summary>
        public double FireKgh, BlockedKgh, RateKgh;
        public string Governing = "";
        /// <summary>The wetted area in the fire (or the exposed area of a vessel full of gas), m², and the heat of vaporization, kJ/kg.</summary>
        public double WettedM2, LatentKJkg;
        public bool GasFilled;
        /// <summary>The state at the relieving pressure: Pa absolute, K, and the phase relieved ("vapour", "liquid" or "two-phase").</summary>
        public double RelievingPa, RelievingK;
        public string Phase = "vapour";
        /// <summary>The vapour relieved: compressibility, molar mass (kg/kmol) and Cp/Cv.</summary>
        public double Z = 1, M, K = 1.3;
        /// <summary>The required effective area (mm²), the API 526 orifice (letter and area, mm²) and the valve's inlet and outlet (NPS, inches).</summary>
        public double AreaMm2, OrificeMm2;
        public string Orifice = "";
        public double InletNps, OutletNps;
        /// <summary>Where it relieves: "flare" (flammable or toxic) or "atmosphere"; and the line from the valve, NPS (inches).</summary>
        public string Destination = "flare";
        public double LateralNps;
        public List<string> Warnings = new List<string>();
    }

    /// <summary>The relief of the plant: a case for each piece of equipment, the flare and its header.</summary>
    public class ReliefBasis
    {
        public List<ReliefCase> Cases = new List<ReliefCase>();
        /// <summary>The largest load that goes to the flare, kg/h, and the flare type it takes: "ground", "elevated" or "elevated-large".</summary>
        public double PeakKgh;
        public string FlareType = "";
        /// <summary>The header to the flare, NPS (inches).</summary>
        public double HeaderNps;
        public List<string> Warnings = new List<string>();
    }

    /// <summary>
    /// The relief of the plant by a screening of API 520 and API 521, open in DWSIM: every vessel, drum, column and
    /// pressurized tank gets a pressure relief valve set at its design pressure (the larger of the operating pressure
    /// plus 10 % and plus 1.7 bar, both gauge, unless the user types one). Its load is the larger of
    /// <list type="bullet">
    /// <item>the fire: the heat a pool fire puts into the wetted area up to 7.6 m above grade, 43 200 F A^0.82 W with
    /// adequate drainage and fire fighting (70 900 F A^0.82 without), over the heat of vaporization of its liquid at the
    /// relieving pressure (21 % over the set pressure); a vessel full of gas takes the API 521 equation for an exposed
    /// vessel, W = 0.2772 (M P1)^0.5 A (Tw - T1)^1.25 / T1^1.1506 with a wall at 866 K. The heat of vaporization is that of
    /// the liquid at its bubble point, at least 115 kJ/kg;</item>
    /// <item>the blocked outlet of the vapour: the vapour of all that flows in, at 10 % over the set pressure; a feed without
    /// vapour overfills it, and the liquid is relieved.</item>
    /// </list>
    /// The orifice comes from API 520 (gas, or liquid for a liquid relief; a two-phase relief adds both, as a screening),
    /// rounded up to an API 526 letter. A flammable or toxic fluid goes to the flare; one that is all water, nitrogen,
    /// oxygen, argon, carbon dioxide, helium or air goes to the atmosphere. The line from a valve is sized for Mach 0.5
    /// and rho v² up to 200 000 Pa at its back pressure, the header to the flare for Mach 0.3 for the largest load. The
    /// flare type follows the bands of the settings. The Pipe Network of DWSIM Premium+ calculates the network with its
    /// back pressures.
    /// </summary>
    public static class ReliefCalc
    {
        const double Atm = 101325, R = 8314.462618;
        static readonly CultureInfo ci = CultureInfo.InvariantCulture;

        static readonly string[] Relieved = { "Vessel", "TPVessel", "Tank", "DistillationColumn", "AbsorptionColumn", "ReboiledAbsorber", "RefluxedAbsorber", "ShortcutColumn" };

        /// <summary>The compounds that neither burn nor poison: water, nitrogen, oxygen, argon, carbon dioxide, helium, neon, air (CAS).</summary>
        static readonly HashSet<string> Inert = new HashSet<string> { "7732-18-5", "7727-37-9", "7782-44-7", "7440-37-1", "124-38-9", "7440-59-7", "7440-01-9", "132259-10-0" };

        /// <summary>The API 526 inlet and outlet of each orifice letter (NPS, inches).</summary>
        static readonly Dictionary<string, double[]> ValveSizes = new Dictionary<string, double[]>
        {
            ["D"] = new[] { 1.0, 2 }, ["E"] = new[] { 1.0, 2 }, ["F"] = new[] { 1.5, 2 }, ["G"] = new[] { 1.5, 2.5 }, ["H"] = new[] { 2.0, 3 },
            ["J"] = new[] { 3.0, 4 }, ["K"] = new[] { 3.0, 4 }, ["L"] = new[] { 4.0, 6 }, ["M"] = new[] { 4.0, 6 }, ["N"] = new[] { 4.0, 6 },
            ["P"] = new[] { 4.0, 6 }, ["Q"] = new[] { 6.0, 8 }, ["R"] = new[] { 6.0, 8 }, ["T"] = new[] { 8.0, 10 }
        };

        /// <summary>Nominal pipe sizes (inches) and their inside diameters for the standard wall, mm.</summary>
        static readonly double[][] Pipes =
        {
            new[] { 1.0, 26.6 }, new[] { 1.5, 40.9 }, new[] { 2.0, 52.5 }, new[] { 2.5, 62.7 }, new[] { 3.0, 77.9 }, new[] { 4.0, 102.3 },
            new[] { 6.0, 154.1 }, new[] { 8.0, 202.7 }, new[] { 10.0, 254.5 }, new[] { 12.0, 304.8 }, new[] { 14.0, 336.6 }, new[] { 16.0, 387.4 },
            new[] { 18.0, 438.2 }, new[] { 20.0, 489.0 }, new[] { 24.0, 590.6 }, new[] { 30.0, 742.9 }, new[] { 36.0, 895.4 }, new[] { 42.0, 1047.8 },
            new[] { 48.0, 1200.2 }, new[] { 54.0, 1352.6 }, new[] { 60.0, 1505.0 }
        };

        /// <summary>The relief of the plant of a flowsheet, with the plant model for the sizes and heights of the equipment (null to build one).</summary>
        public static ReliefBasis Compute(IFlowsheet fs, PlantModel model = null, ReliefSettings settings = null)
        {
            var basis = new ReliefBasis();
            if (fs == null) return basis;
            settings = settings ?? ReliefSettings.Load(fs);
            if (model == null)
                try { model = PlantModelBuilder.Build(fs, "relief", PlantLayout.Load(fs)); }
                catch (Exception ex) { basis.Warnings.Add(L10n.T("The 3D plant model failed to build: {0}", ex.Message)); }
            foreach (var obj in fs.SimulationObjects.Values)
            {
                var type = obj?.GraphicObject?.ObjectType.ToString() ?? "";
                if (!Relieved.Contains(type)) continue;
                ReliefCase c;
                try { c = Case(fs, obj, type, model, settings); }
                catch (Exception ex)
                {
                    c = new ReliefCase { Object = obj.Name, Tag = obj.GraphicObject?.Tag ?? obj.Name, Kind = KindOf(type), Off = true };
                    c.Reason = L10n.T("The relief of it failed: {0}", ex.Message);
                }
                basis.Cases.Add(c);
            }
            var toFlare = basis.Cases.Where(c => !c.Off && c.Destination == "flare").ToList();
            basis.PeakKgh = toFlare.Count > 0 ? toFlare.Max(c => c.RateKgh) : 0;
            basis.FlareType = toFlare.Count == 0 ? "" : basis.PeakKgh <= settings.GroundMaxKgh ? "ground" : basis.PeakKgh <= settings.ElevatedMaxKgh ? "elevated" : "elevated-large";
            // the header carries the largest load to the flare at Mach 0.3, near the atmosphere at its end
            var worst = toFlare.OrderByDescending(c => c.RateKgh).FirstOrDefault();
            if (worst != null)
                basis.HeaderNps = Math.Max(toFlare.Max(c => c.LateralNps), Nps(worst, Atm + 20000, 0.3));
            return basis;
        }

        static string KindOf(string type) => type == "Tank" ? "tank" : type.Contains("Column") || type.Contains("Absorber") ? "column" : "vessel";

        internal static IEnumerable<IMaterialStream> Streams(IFlowsheet fs, ISimulationObject obj, bool inlets)
        {
            var go = obj.GraphicObject;
            if (go == null) yield break;
            var connectors = inlets ? go.InputConnectors : go.OutputConnectors;
            foreach (var cn in connectors)
            {
                if (cn == null || !cn.IsAttached || cn.AttachedConnector == null) continue;
                var other = inlets ? cn.AttachedConnector.AttachedFrom : cn.AttachedConnector.AttachedTo;
                ISimulationObject so;
                if (other != null && fs.SimulationObjects.TryGetValue(other.Name, out so) && so is IMaterialStream ms) yield return ms;
            }
        }

        static ReliefCase Case(IFlowsheet fs, ISimulationObject obj, string type, PlantModel model, ReliefSettings s)
        {
            var c = new ReliefCase { Object = obj.Name, Tag = obj.GraphicObject?.Tag ?? obj.Name, Kind = KindOf(type) };
            var item = s.ItemOf(obj.Name, false);
            var ins = Streams(fs, obj, true).ToList();
            var outs = Streams(fs, obj, false).ToList();
            var all = ins.Concat(outs).Where(m => m.Phases[0].Properties.pressure.HasValue).ToList();
            if (all.Count == 0)
            {
                c.Off = true;
                c.Reason = L10n.T("It doesn't have a stream with a pressure: solve the flowsheet first.");
                return c;
            }
            c.OperatingPa = all.Max(m => m.Phases[0].Properties.pressure.GetValueOrDefault());
            var gauge = c.OperatingPa - Atm;
            if (c.Kind == "tank" && gauge < 50000)
            {
                c.Off = true;
                c.Reason = L10n.T("An atmospheric tank breathes through pressure and vacuum valves (API 2000), not a relief valve.");
                return c;
            }
            if (item != null && item.Off)
            {
                c.Off = true;
                c.Reason = L10n.T("Left out by the user.");
            }
            c.DesignPa = Atm + Math.Max(1.1 * Math.Max(gauge, 0), Math.Max(gauge, 0) + 170000);
            if (item != null && !double.IsNaN(item.DesignPa) && item.DesignPa > c.OperatingPa)
            {
                c.DesignPa = item.DesignPa;
                c.TypedDesign = true;
            }

            // the fluid: the liquid the equipment holds (its liquid outlet, else its feed), and what flows in
            var feed = ins.OrderByDescending(m => m.Phases[0].Properties.massflow.GetValueOrDefault()).FirstOrDefault() ?? outs.First();
            var liquid = outs.Where(m => m.Phases[2].Properties.molarfraction.GetValueOrDefault() < 0.5)
                .OrderByDescending(m => m.Phases[0].Properties.massflow.GetValueOrDefault()).FirstOrDefault();
            c.GasFilled = liquid == null && feed.Phases[2].Properties.molarfraction.GetValueOrDefault() > 0.999;
            c.Destination = Flammable(fs, feed) ? "flare" : "atmosphere";

            // the fire
            var eq = model?.Equipment.FirstOrDefault(e => e != null && e.Name == obj.Name);
            double exposed;
            c.WettedM2 = Wetted(eq, item, c, s, out exposed);
            var fireP1 = PsvSizing.RelievingPressure(c.DesignPa, 21);
            if (c.GasFilled)
            {
                c.WettedM2 = exposed;
                var M = feed.Phases[2].Properties.molecularWeight.GetValueOrDefault(feed.Phases[0].Properties.molecularWeight.GetValueOrDefault());
                var T0 = feed.Phases[0].Properties.temperature.GetValueOrDefault(300);
                var T1 = T0 * fireP1 / Math.Max(c.OperatingPa, 1);
                const double wall = 866;
                c.FireKgh = exposed > 0 && T1 < wall ? 0.2772 * Math.Sqrt(M * fireP1 / 1000) * exposed * Math.Pow(wall - T1, 1.25) / Math.Pow(T1, 1.1506) : 0;
            }
            else if (c.WettedM2 > 0)
            {
                var hold = liquid ?? feed;
                var heat = (s.Drainage ? 43200 : 70900) * Math.Pow(c.WettedM2, 0.82);
                c.LatentKJkg = Latent(hold, fireP1);
                if (c.LatentKJkg < LeastLatentKJkg)
                {
                    c.Warnings.Add(L10n.T("The heat of vaporization of its liquid at the relieving pressure comes out below {0} kJ/kg (near its critical point, or not at all): the fire case takes {0} kJ/kg, as API 521 suggests.", LeastLatentKJkg.ToString("0", ci)));
                    c.LatentKJkg = LeastLatentKJkg;
                }
                c.FireKgh = heat / (c.LatentKJkg * 1000) * 3600;
            }

            // the blocked outlet of the vapour: the vapour of what flows in, at the relieving pressure; without vapour,
            // the liquid that overfills it
            var blockedP1 = PsvSizing.RelievingPressure(c.DesignPa, 10);
            var inflow = ins.Sum(m => m.Phases[0].Properties.massflow.GetValueOrDefault());
            var atBlock = Flash(feed, blockedP1, double.NaN, feed.Phases[0].Properties.temperature.GetValueOrDefault());
            var vapourShare = atBlock != null ? atBlock.Phases[2].Properties.massfraction.GetValueOrDefault() : feed.Phases[2].Properties.massfraction.GetValueOrDefault();
            c.BlockedKgh = (vapourShare > 0.01 ? inflow * vapourShare : inflow) * 3600;
            var blockedLiquid = vapourShare <= 0.01;
            c.Governing = c.FireKgh >= c.BlockedKgh ? "fire" : "blocked";
            c.RateKgh = Math.Max(c.FireKgh, c.BlockedKgh);
            c.RelievingPa = c.Governing == "fire" ? fireP1 : blockedP1;
            if (c.RateKgh <= 0)
            {
                c.Warnings.Add(L10n.T("The fire and a blocked outlet don't give it a load."));
                return c;
            }

            // the state at the relieving pressure and the orifice
            var back = c.Destination == "flare" ? s.BackPressurePa : Atm;
            var W = c.RateKgh / 3600;
            Relieve(c.Governing == "fire" ? (liquid ?? feed) : feed, c, back, W, blockedLiquid);
            var o = PsvSizing.StandardOrifice(c.AreaMm2 / 645.16);
            c.Orifice = o.Item1;
            c.OrificeMm2 = o.Item2 * 645.16;
            double[] size;
            if (c.Orifice != "" && ValveSizes.TryGetValue(c.Orifice, out size))
            {
                c.InletNps = size[0];
                c.OutletNps = size[1];
            }
            else c.Warnings.Add(L10n.T("It needs more than a T orifice: split the relief over several valves."));
            c.LateralNps = Math.Max(c.OutletNps, Nps(c, back, 0.5));
            var warn = PsvSizing.IdealGasWarning(c.Z, c.K);
            if (warn != null && c.Phase != "liquid") c.Warnings.Add(L10n.T("The relieved vapour is far from an ideal gas (Z = {0}, Cp/Cv = {1}): check the orifice by the direct integration of API 520 Annex B.", c.Z.ToString("0.00", ci), c.K.ToString("0.00", ci)));
            return c;
        }

        /// <summary>
        /// The wetted area of a piece of equipment in a pool fire up to the fire height above grade, m², from its size in
        /// the plant model and its liquid level; exposed gets its whole surface up to that height (a vessel full of gas).
        /// </summary>
        static double Wetted(EquipmentItem eq, ReliefItem item, ReliefCase c, ReliefSettings s, out double exposed)
        {
            exposed = 0;
            var env = eq?.Envelope;
            if (env == null || (env.Kind != EnvelopeKind.VerticalCylinder && env.Kind != EnvelopeKind.HorizontalCylinder))
            {
                c.Warnings.Add(L10n.T("The plant model doesn't give its shape: the fire case is left out."));
                return 0;
            }
            var fire = s.FireHeightM;
            var z0 = (eq.Origin.Z + env.ZBottom) / 1000;
            var z1 = (eq.Origin.Z + env.ZTop) / 1000;
            if (env.Kind == EnvelopeKind.VerticalCylinder)
            {
                var d = 2 * env.HalfX / 1000;
                var level = item != null && !double.IsNaN(item.Level) ? item.Level : c.Kind == "column" ? Math.Min(0.2, 2.0 / Math.Max(z1 - z0, 0.1)) : 0.5;
                var top = Math.Min(z0 + level * (z1 - z0), fire);
                var head = Math.PI * d * d / 4 * 1.09;
                exposed = z0 < fire ? Math.PI * d * (Math.Min(z1, fire) - z0) + head : 0;
                return top > z0 ? Math.PI * d * (top - z0) + head : 0;
            }
            else
            {
                var d = (z1 - z0);
                var length = 2 * env.HalfX / 1000;
                var level = item != null && !double.IsNaN(item.Level) ? item.Level : 0.5;
                var liquidTop = Math.Min(z0 + level * d, fire);
                exposed = z0 < fire ? Math.PI * d * length * Math.Min(1, (fire - z0) / d) : 0;
                if (liquidTop <= z0) return 0;
                // the share of the shell round the circle the liquid wets
                var h = Math.Min(d, liquidTop - z0);
                var share = Math.Acos(1 - 2 * h / d) / Math.PI;
                return share * Math.PI * d * length;
            }
        }

        /// <summary>A copy of a stream at another pressure and vapour fraction, or at another pressure and temperature (vf NaN); null when it doesn't flash.</summary>
        static IMaterialStream Flash(IMaterialStream m, double P, double vf, double T = double.NaN)
        {
            // through the interfaces: the classes of the property packages bring in CAPE-OPEN
            var pp = m.GetPropertyPackageObject() as IPropertyPackage;
            if (pp == null) return null;
            var previous = pp.CurrentMaterialStream;
            var clone = m.Clone();
            try
            {
                clone.SetPropertyPackageObject(pp);
                clone.AtEquilibrium = false;
                clone.Phases[0].Properties.pressure = P;
                if (double.IsNaN(vf))
                {
                    clone.SpecType = DWSIM.Interfaces.Enums.StreamSpec.Temperature_and_Pressure;
                    clone.Phases[0].Properties.temperature = T;
                }
                else
                {
                    clone.SpecType = DWSIM.Interfaces.Enums.StreamSpec.Pressure_and_VaporFraction;
                    clone.Phases[2].Properties.molarfraction = vf;
                }
                pp.CurrentMaterialStream = clone;
                ((ISimulationObject)clone).Calculate();
                return clone;
            }
            catch (Exception) { return null; }
            finally { pp.CurrentMaterialStream = previous; }
        }

        /// <summary>The least heat of vaporization API 521 takes for a mixture near its critical point, kJ/kg.</summary>
        public const double LeastLatentKJkg = 115;

        /// <summary>
        /// The heat of vaporization of a liquid at a pressure as it starts to boil, kJ/kg: the enthalpy of the vapour in
        /// equilibrium with it less its own, at its bubble point (a mixture boils off its light ends first).
        /// </summary>
        static double Latent(IMaterialStream liquid, double P)
        {
            var a = Flash(liquid, P, 0.01);
            if (a == null) return 0;
            var hv = a.Phases[2].Properties.enthalpy;
            var hl = a.Phases[1].Properties.enthalpy;
            if (!hv.HasValue || !hl.HasValue) return 0;
            return hv.Value - hl.Value;
        }

        /// <summary>The state of the relief at its relieving pressure and the area of the valve, mm².</summary>
        static void Relieve(IMaterialStream fluid, ReliefCase c, double back, double W, bool blockedLiquid)
        {
            IMaterialStream at;
            if (c.Governing == "fire")
            {
                // a pool fire boils the liquid: the vapour that leaves at the relieving pressure
                at = c.GasFilled ? Flash(fluid, c.RelievingPa, double.NaN, fluid.Phases[0].Properties.temperature.GetValueOrDefault() * c.RelievingPa / Math.Max(c.OperatingPa, 1))
                    : Flash(fluid, c.RelievingPa, 0.1);
                c.Phase = "vapour";
            }
            else
            {
                // the vapour of the feed (its gas outlet blocked), or its liquid when it doesn't have any
                at = Flash(fluid, c.RelievingPa, double.NaN, fluid.Phases[0].Properties.temperature.GetValueOrDefault());
                c.Phase = blockedLiquid ? "liquid" : "vapour";
            }
            if (at == null)
            {
                c.Warnings.Add(L10n.T("Its fluid doesn't flash at the relieving pressure; the orifice is a rough estimate from its present state."));
                at = fluid;
            }
            c.RelievingK = at.Phases[0].Properties.temperature.GetValueOrDefault();
            var vap = at.Phases[2].Properties;
            c.Z = vap.compressibilityFactor.GetValueOrDefault(1);
            if (!(c.Z > 0.05)) c.Z = 1;
            c.M = vap.molecularWeight.GetValueOrDefault(at.Phases[0].Properties.molecularWeight.GetValueOrDefault(28));
            var cp = vap.heatCapacityCp.GetValueOrDefault();
            var cv = vap.heatCapacityCv.GetValueOrDefault();
            c.K = cp > 0 && cv > 0 ? cp / cv : 1.3;
            double area = 0;
            var vapourShare = c.Phase == "vapour" ? 1 : c.Phase == "liquid" ? 0 : at.Phases[2].Properties.massfraction.GetValueOrDefault(0.5);
            if (vapourShare > 0)
                area += PsvSizing.GasArea(c.RelievingPa, back, c.RelievingK, W * vapourShare, c.Z, c.M, c.K, 0.975, 1, 1) * 645.16;
            if (vapourShare < 1)
            {
                var liq = at.Phases[1].Properties;
                var rho = liq.density.GetValueOrDefault(800);
                var mu = liq.viscosity.GetValueOrDefault();
                if (rho > 1 && c.RelievingPa > back)
                    area += PsvSizing.LiquidArea(W * (1 - vapourShare) / rho, c.RelievingPa, back, rho, mu, 0.65, 1, 1) * 645.16;
                if (c.Phase == "two-phase") c.Warnings.Add(L10n.T("A two-phase relief: the orifice adds the areas of its vapour and its liquid, a screening; check it by the omega method of API 520 Annex C."));
            }
            c.AreaMm2 = area;
        }

        /// <summary>
        /// The smallest pipe (NPS) that carries a case's load at a pressure with the vapour at most at a Mach number and
        /// rho v² at most 200 000 Pa (a liquid relief at 2 m/s).
        /// </summary>
        static double Nps(ReliefCase c, double P, double mach)
        {
            var W = c.RateKgh / 3600;
            if (W <= 0) return Pipes[0][0];
            double velocity, rho;
            if (c.Phase == "liquid")
            {
                rho = 800;
                velocity = 2;
            }
            else
            {
                var T = Math.Max(200, c.RelievingK);
                var M = Math.Max(2, c.M);
                rho = P * M / (c.Z * R * T);
                var sound = Math.Sqrt(c.K * c.Z * R * T / M);
                velocity = Math.Min(mach * sound, Math.Sqrt(200000 / rho));
            }
            var area = W / (rho * velocity);
            var id = Math.Sqrt(4 * area / Math.PI) * 1000;
            foreach (var p in Pipes)
                if (p[1] >= id) return p[0];
            return Pipes[Pipes.Length - 1][0];
        }

        /// <summary>A fluid burns or poisons unless it is all water, nitrogen, oxygen, argon, carbon dioxide, helium, neon or air (99 % or more of its moles).</summary>
        internal static bool Flammable(IFlowsheet fs, IMaterialStream m)
        {
            double inert = 0;
            foreach (var kv in m.Phases[0].Compounds)
            {
                var x = kv.Value.MoleFraction.GetValueOrDefault();
                if (x <= 0) continue;
                ICompoundConstantProperties props = null;
                try { props = fs.SelectedCompounds.ContainsKey(kv.Key) ? fs.SelectedCompounds[kv.Key] : kv.Value.ConstantProperties; }
                catch (Exception) { props = null; }
                var cas = props?.CAS_Number ?? "";
                if (Inert.Contains(cas.Trim())) inert += x;
            }
            return inert < 0.99;
        }
    }
}
