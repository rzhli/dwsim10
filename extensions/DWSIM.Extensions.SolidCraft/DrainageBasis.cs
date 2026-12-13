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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>What the user changed in one drain point.</summary>
    public class DrainItem
    {
        [JsonProperty("id")] public string Id;
        /// <summary>The point doesn't get a drain valve.</summary>
        [JsonProperty("off", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Off;
        /// <summary>"closed" or "open", or null for DWSIM's choice by the fluid.</summary>
        [JsonProperty("route", NullValueHandling = NullValueHandling.Ignore)] public string Route;
    }

    /// <summary>
    /// The settings of the drainage of the plant, saved with the flowsheet (key <see cref="Key"/>): the design rain and the
    /// runoff coefficient of the paved process area, the pressure above which a hydrocarbon drain gets two valves, the
    /// places of the oil-water separator and the slop tank, and what the user changed in each drain point.
    /// </summary>
    public class DrainageSettings
    {
        public const string Key = "Plant3DDrainage";

        [JsonProperty("v")] public int Version = 1;
        /// <summary>The design rain, mm/h (a short storm of 10 years; the user types the value of the local IDF curve).</summary>
        [JsonProperty("rain")] public double RainMmH = 120;
        /// <summary>The runoff coefficient of the paved process area (rational method).</summary>
        [JsonProperty("runoff")] public double Runoff = 0.9;
        /// <summary>A hydrocarbon or toxic drain above this pressure gets two valves in series, barg.</summary>
        [JsonProperty("doubleBlock")] public double DoubleBlockBarg = 10;
        /// <summary>The places the user moved the oil-water separator and the slop tank to (x, y mm), or null for DWSIM's.</summary>
        [JsonProperty("separator", NullValueHandling = NullValueHandling.Ignore)] public double[] SeparatorAt;
        [JsonProperty("slop", NullValueHandling = NullValueHandling.Ignore)] public double[] SlopAt;
        [JsonProperty("items")] public List<DrainItem> Items = new List<DrainItem>();
        /// <summary>The user generated the drainage: the plant model draws it.</summary>
        [JsonProperty("generated", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Generated;

        static IDictionary<string, object> Props(IFlowsheet fs) => fs?.ExtraProperties as IDictionary<string, object>;

        public static DrainageSettings Load(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return new DrainageSettings();
            try
            {
                var s = JsonConvert.DeserializeObject<DrainageSettings>(value.ToString()) ?? new DrainageSettings();
                if (s.Items == null) s.Items = new List<DrainItem>();
                s.Items.RemoveAll(i => i?.Id == null);
                return s;
            }
            catch (Exception) { return new DrainageSettings(); }
        }

        public static void Save(IFlowsheet fs, DrainageSettings s)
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

        public DrainItem ItemOf(string id, bool create)
        {
            var it = Items.FirstOrDefault(i => i.Id == id);
            if (it == null && create) Items.Add(it = new DrainItem { Id = id });
            return it;
        }

        /// <summary>
        /// Applies an edit of the window ("drainage.edit"): {op: "generate", on}, {op: "off", id, off}, {op: "route", id,
        /// route ("closed", "open" or null for DWSIM's)}, {op: "rain", mmh}, {op: "runoff", c}, {op: "doubleBlock", barg},
        /// {op: "separator" or "slop", at: [x, y] mm or null}. Gives what is wrong, or null.
        /// </summary>
        public string Apply(JObject m)
        {
            var op = (string)m?["op"] ?? "";
            switch (op)
            {
                case "generate":
                    Generated = (bool?)m["on"] ?? true;
                    return null;
                case "off":
                case "route":
                    {
                        var id = (string)m["id"];
                        if (string.IsNullOrEmpty(id)) return L10n.T("the drain point needs an id");
                        var it = ItemOf(id, true);
                        if (op == "off") it.Off = (bool?)m["off"] ?? true;
                        else
                        {
                            var r = (string)m["route"];
                            if (r != null && r != "closed" && r != "open") return L10n.T("a drain goes to the \"closed\" or to the \"open\" drain");
                            it.Route = r;
                        }
                        return null;
                    }
                case "rain":
                    {
                        var v = (double?)m["mmh"] ?? double.NaN;
                        if (double.IsNaN(v) || v <= 0 || v > 500) return L10n.T("the design rain must be between 0 and 500 mm/h");
                        RainMmH = v;
                        return null;
                    }
                case "runoff":
                    {
                        var v = (double?)m["c"] ?? double.NaN;
                        if (double.IsNaN(v) || v <= 0 || v > 1) return L10n.T("the runoff coefficient must be between 0 and 1");
                        Runoff = v;
                        return null;
                    }
                case "doubleBlock":
                    {
                        var v = (double?)m["barg"] ?? double.NaN;
                        if (double.IsNaN(v) || v < 0 || v > 1000) return L10n.T("the pressure of the double block must be between 0 and 1000 barg");
                        DoubleBlockBarg = v;
                        return null;
                    }
                case "separator":
                case "slop":
                    {
                        var at = m["at"] as JArray;
                        double[] p = null;
                        if (at != null)
                        {
                            if (at.Count < 2) return L10n.T("a place must be two numbers: x, y");
                            p = new[] { (double)at[0], (double)at[1] };
                        }
                        if (op == "separator") SeparatorAt = p;
                        else SlopAt = p;
                        return null;
                    }
            }
            return L10n.T("the drainage doesn't have an edit '{0}'", op);
        }
    }

    /// <summary>A drain point: where a manual drain valve empties equipment or a line for maintenance.</summary>
    public class DrainPoint
    {
        /// <summary>"drain-" and the object (a vessel or a pump), or "drain-" and the stream and "-low" for a low point of a line.</summary>
        public string Id, Object, Tag;
        /// <summary>"vessel", "column", "tank", "pump" or "line".</summary>
        public string Kind;
        /// <summary>The point doesn't get a drain valve: the user took it out, or it can't be drained (see <see cref="Reason"/>).</summary>
        public bool Off;
        public string Reason = "";
        /// <summary>The fluid drained burns or poisons (else water or an inert fluid), at its temperature (°C) and pressure (barg).</summary>
        public bool Hazardous;
        public double TemperatureC, PressureBarg;
        /// <summary>"closed" (the closed drain drum) or "open" (a funnel to the oily water drain and the separator).</summary>
        public string Route = "closed";
        public bool TypedRoute;
        /// <summary>Two valves in series (a hydrocarbon or toxic drain above the pressure of the settings).</summary>
        public bool DoubleBlock;
        /// <summary>The drain valve, NPS (inches), and where it stands, mm (Z up).</summary>
        public double ValveNps;
        public Vec3 At;
        /// <summary>The liquid the point drains for maintenance, m³ (the hold-up of a vessel, the casing of a pump).</summary>
        public double LiquidM3;
        public List<string> Warnings = new List<string>();
    }

    /// <summary>The drainage of the plant: the drain points, the closed drain, the oily water and the storm water.</summary>
    public class DrainageBasis
    {
        public List<DrainPoint> Points = new List<DrainPoint>();
        /// <summary>The closed drain drum (horizontal): volume (m³), diameter and length (mm); its pump, m³/h.</summary>
        public double DrumM3, DrumDiameterMm, DrumLengthMm, PumpM3h;
        /// <summary>The paved process area with its curb: corners in plan (mm) and area (m²).</summary>
        public double AreaX0, AreaY0, AreaX1, AreaY1, AreaM2;
        /// <summary>The storm water of the process area (Q = C i A), m³/h, its catch basins, and the pipe to the separator, DN (mm).</summary>
        public double StormM3h;
        public int CatchBasins;
        public double StormPipeDn;
        /// <summary>The oil-water separator (API 421): design flow (m³/h), horizontal area (m²), width and length (mm).</summary>
        public double SeparatorM3h, SeparatorM2, SeparatorWidthMm, SeparatorLengthMm;
        public List<string> Warnings = new List<string>();
    }

    /// <summary>
    /// The drainage of the plant, open in DWSIM. A manual drain valve goes at the bottom of each vessel, drum, column and
    /// tank, on the casing of each pump, and at the low points of the liquid lines (a dip deeper than 200 mm below both of
    /// its ends). A drain of a fluid that burns or poisons goes to the closed drain (a buried header to the closed drain
    /// drum, whose pump sends to the slop tank); one of water or an inert fluid goes to a funnel of the oily water drain,
    /// which runs to the oil-water separator. A hazardous drain above the pressure of the settings (10 barg) gets two valves
    /// in series. The closed drain drum holds the largest hold-up drained to it with 20 % more (5 m³ at least), and its pump
    /// empties it in an hour. The paved process area, 3 m round the equipment, has a curb: its rain (rational method,
    /// Q = C i A) runs through a catch basin for every 400 m² to the separator, in a concrete pipe sized by Manning (n
    /// 0.013, slope 0.5 %, full). The separator follows API 421: the oil droplets of 150 µm rise at
    /// Vt = g (ρw - ρo) d² / (18 µ) (oil of 850 kg/m³ in water at 20 °C), its horizontal area is 1.6 Q / Vt, and its length
    /// is five times its width. The separator sends its oil to the slop tank and its water to the effluent treatment.
    /// </summary>
    public static class DrainageCalc
    {
        const double Atm = 101325;
        static readonly CultureInfo ci = CultureInfo.InvariantCulture;

        static readonly string[] Vessels = { "Vessel", "TPVessel", "Tank", "DistillationColumn", "AbsorptionColumn", "ReboiledAbsorber", "RefluxedAbsorber", "ShortcutColumn" };

        /// <summary>Concrete pipes for the storm water, DN (mm).</summary>
        static readonly double[] StormDn = { 150, 200, 250, 300, 400, 500, 600, 800, 1000, 1200, 1500 };

        /// <summary>The rise velocity of an oil droplet of 150 µm (850 kg/m³) in water at 20 °C, m/s (Stokes).</summary>
        public static double RiseVelocity => 9.81 * (998 - 850) * Math.Pow(150e-6, 2) / (18 * 1.0e-3);

        /// <summary>The flow of a full concrete pipe of a diameter (mm) at a slope, m³/h (Manning, n 0.013).</summary>
        public static double FullPipeM3h(double dnMm, double slope = 0.005)
        {
            var d = dnMm / 1000;
            var a = Math.PI * d * d / 4;
            return a / 0.013 * Math.Pow(d / 4, 2.0 / 3) * Math.Sqrt(slope) * 3600;
        }

        public static DrainageBasis Compute(IFlowsheet fs, PlantModel model = null, DrainageSettings settings = null)
        {
            var basis = new DrainageBasis();
            if (fs == null) return basis;
            settings = settings ?? DrainageSettings.Load(fs);
            if (model == null)
                try { model = PlantModelBuilder.Build(fs, "drainage", PlantLayout.Load(fs)); }
                catch (Exception ex) { basis.Warnings.Add(L10n.T("The 3D plant model failed to build: {0}", ex.Message)); }

            // the vessels and the pumps
            foreach (var obj in fs.SimulationObjects.Values)
            {
                var type = obj?.GraphicObject?.ObjectType.ToString() ?? "";
                if (Vessels.Contains(type)) basis.Points.Add(VesselPoint(fs, obj, type, model, settings));
                else if (type == "Pump") basis.Points.Add(PumpPoint(fs, obj, model, settings));
            }
            // the low points of the liquid lines
            if (model != null)
                foreach (var run in model.Pipes.Where(r => r.Name != null && r.Phase == "Liquid" && r.Path.Count >= 3))
                {
                    var low = run.Path.OrderBy(v => v.Z).First();
                    var ends = Math.Min(run.Path[0].Z, run.Path[run.Path.Count - 1].Z);
                    if (ends - low.Z < 200) continue;
                    ISimulationObject so;
                    if (!fs.SimulationObjects.TryGetValue(run.Name, out so) || !(so is IMaterialStream ms)) continue;
                    var p = new DrainPoint { Id = "drain-" + run.Name + "-low", Object = run.Name, Tag = run.Tag, Kind = "line", ValveNps = 0.75, At = low };
                    Fluid(fs, p, ms, settings);
                    // the liquid of the dip: the line's bore over the length below its lower end
                    var bore = Math.Max(run.OuterDiameter - 2 * run.Wall, 10) / 1000;
                    p.LiquidM3 = Math.PI * bore * bore / 4 * Math.Max(1, (ends - low.Z) / 1000 * 2);
                    User(p, settings);
                    basis.Points.Add(p);
                }

            // the closed drain drum and its pump
            var closed = basis.Points.Where(p => !p.Off && p.Route == "closed").ToList();
            var largest = closed.Count > 0 ? closed.Max(p => p.LiquidM3) : 0;
            basis.DrumM3 = Math.Max(5, 1.2 * largest);
            var d = Math.Pow(4 * basis.DrumM3 / (3 * Math.PI), 1.0 / 3);
            basis.DrumDiameterMm = Math.Ceiling(d * 10) * 100;
            basis.DrumLengthMm = 3 * basis.DrumDiameterMm;
            basis.PumpM3h = Math.Max(5, Math.Ceiling(basis.DrumM3));

            // the paved process area and its storm water
            var placed = model?.Equipment.Where(e => e != null && e.Visible && !(e.Name ?? "").StartsWith(ReliefLayout.Prefix) && !(e.Name ?? "").StartsWith("access-")).ToList() ?? new List<EquipmentItem>();
            if (placed.Count > 0)
            {
                basis.AreaX0 = placed.Min(e => e.Origin.X - e.FootprintX) - 3000;
                basis.AreaX1 = placed.Max(e => e.Origin.X + e.FootprintX) + 3000;
                basis.AreaY0 = placed.Min(e => e.Origin.Y - e.FootprintY) - 3000;
                basis.AreaY1 = placed.Max(e => e.Origin.Y + e.FootprintY) + 3000;
                basis.AreaM2 = (basis.AreaX1 - basis.AreaX0) * (basis.AreaY1 - basis.AreaY0) / 1e6;
            }
            basis.StormM3h = settings.Runoff * settings.RainMmH / 1000 * basis.AreaM2;
            basis.CatchBasins = basis.AreaM2 > 0 ? Math.Max(2, (int)Math.Ceiling(basis.AreaM2 / 400)) : 0;
            basis.StormPipeDn = StormDn.FirstOrDefault(dn => FullPipeM3h(dn) >= basis.StormM3h);
            if (basis.StormPipeDn == 0) basis.StormPipeDn = StormDn[StormDn.Length - 1];

            // the oil-water separator: the storm water of the process area (the open drains are small beside it)
            basis.SeparatorM3h = Math.Max(basis.StormM3h, 5);
            basis.SeparatorM2 = 1.6 * basis.SeparatorM3h / 3600 / RiseVelocity;
            var w = Math.Sqrt(basis.SeparatorM2 / 5);
            basis.SeparatorWidthMm = Math.Max(1500, Math.Ceiling(w * 10) * 100);
            basis.SeparatorLengthMm = Math.Max(7500, Math.Ceiling(basis.SeparatorM2 / (basis.SeparatorWidthMm / 1000) * 10) * 100);
            if (basis.Points.Count == 0) basis.Warnings.Add(L10n.T("The flowsheet doesn't have a vessel, a column, a tank or a pump to drain."));
            return basis;
        }

        static EquipmentItem ItemOf(PlantModel model, string obj) => model?.Equipment.FirstOrDefault(e => e != null && e.Name == obj);

        static DrainPoint VesselPoint(IFlowsheet fs, ISimulationObject obj, string type, PlantModel model, DrainageSettings s)
        {
            var kind = type == "Tank" ? "tank" : type.Contains("Column") || type.Contains("Absorber") ? "column" : "vessel";
            var p = new DrainPoint { Id = "drain-" + obj.Name, Object = obj.Name, Tag = obj.GraphicObject?.Tag ?? obj.Name, Kind = kind };
            // the liquid it holds: its liquid outlet, else its feed
            var outs = ReliefCalc.Streams(fs, obj, false).ToList();
            var ins = ReliefCalc.Streams(fs, obj, true).ToList();
            var liquid = outs.Where(m => m.Phases[0].Properties.pressure.HasValue && m.Phases[2].Properties.molarfraction.GetValueOrDefault() < 0.5)
                .OrderBy(m => m.Phases[2].Properties.molarfraction.GetValueOrDefault()).FirstOrDefault()
                ?? ins.Where(m => m.Phases[0].Properties.pressure.HasValue).OrderByDescending(m => m.Phases[0].Properties.massflow.GetValueOrDefault()).FirstOrDefault();
            var item = ItemOf(model, obj.Name);
            var env = item?.Envelope;
            if (env != null)
            {
                var diameter = 2 * Math.Max(env.HalfX, env.HalfY) / 1000;
                var height = (env.ZTop - env.ZBottom) / 1000;
                p.ValveNps = diameter <= 1 ? 1 : diameter <= 2.5 ? 1.5 : 2;
                // the hold-up drained: half full, or the sump of a column (1.5 m)
                var section = Math.PI * Math.Pow(Math.Min(env.HalfX, env.HalfY) * 2 / 1000, 2) / 4;
                if (env.Kind == EnvelopeKind.HorizontalCylinder)
                    p.LiquidM3 = Math.PI * Math.Pow(2 * env.HalfY / 1000, 2) / 4 * (2 * env.HalfX / 1000) * 0.5;
                else
                    p.LiquidM3 = section * (kind == "column" ? Math.Min(1.5, height) : height * 0.5);
                // the valve below the bottom, beside the support, at least 450 mm above grade
                var x = env.Kind == EnvelopeKind.HorizontalCylinder ? env.HalfX * 0.6 : 0;
                p.At = item.Origin + new Vec3(x, -(Math.Min(env.HalfX, env.HalfY) + 400), Math.Max(450, env.ZBottom - 300));
            }
            else
            {
                p.ValveNps = 1;
                p.Warnings.Add(L10n.T("The 3D plant model doesn't place it, so its drain doesn't have a place."));
            }
            if (liquid == null)
            {
                p.Off = true;
                p.Reason = L10n.T("It doesn't have a stream with a pressure: solve the flowsheet first.");
                return p;
            }
            Fluid(fs, p, liquid, s);
            User(p, s);
            return p;
        }

        static DrainPoint PumpPoint(IFlowsheet fs, ISimulationObject obj, PlantModel model, DrainageSettings s)
        {
            var p = new DrainPoint { Id = "drain-" + obj.Name, Object = obj.Name, Tag = obj.GraphicObject?.Tag ?? obj.Name, Kind = "pump", ValveNps = 0.75, LiquidM3 = 0.05 };
            var item = ItemOf(model, obj.Name);
            if (item != null) p.At = item.Origin + new Vec3(0, -(item.FootprintY + 300), 300);
            var feed = ReliefCalc.Streams(fs, obj, true).Concat(ReliefCalc.Streams(fs, obj, false)).FirstOrDefault(m => m.Phases[0].Properties.pressure.HasValue);
            if (feed == null)
            {
                p.Off = true;
                p.Reason = L10n.T("It doesn't have a stream with a pressure: solve the flowsheet first.");
                return p;
            }
            Fluid(fs, p, feed, s);
            // the casing holds the discharge pressure
            var outs = ReliefCalc.Streams(fs, obj, false).Where(m => m.Phases[0].Properties.pressure.HasValue).ToList();
            if (outs.Count > 0) p.PressureBarg = Math.Max(p.PressureBarg, (outs.Max(m => m.Phases[0].Properties.pressure.GetValueOrDefault()) - Atm) / 1e5);
            p.DoubleBlock = p.Hazardous && p.PressureBarg > s.DoubleBlockBarg;
            User(p, s);
            return p;
        }

        /// <summary>The fluid of a drain: hazardous or not, its temperature and pressure, the route by the fluid, and the double block.</summary>
        static void Fluid(IFlowsheet fs, DrainPoint p, IMaterialStream m, DrainageSettings s)
        {
            p.Hazardous = ReliefCalc.Flammable(fs, m);
            p.TemperatureC = m.Phases[0].Properties.temperature.GetValueOrDefault(298.15) - 273.15;
            p.PressureBarg = (m.Phases[0].Properties.pressure.GetValueOrDefault(Atm) - Atm) / 1e5;
            p.Route = p.Hazardous ? "closed" : "open";
            p.DoubleBlock = p.Hazardous && p.PressureBarg > s.DoubleBlockBarg;
        }

        /// <summary>What the user changed in a point, and the warnings of where it goes and how cold it is.</summary>
        static void User(DrainPoint p, DrainageSettings s)
        {
            var it = s.ItemOf(p.Id, false);
            if (it != null && it.Off)
            {
                p.Off = true;
                p.Reason = L10n.T("Left out by the user.");
            }
            if (it?.Route != null && it.Route != p.Route)
            {
                p.Route = it.Route;
                p.TypedRoute = true;
            }
            if (p.Hazardous && p.Route == "open")
                p.Warnings.Add(L10n.T("It drains a fluid that burns or poisons to an open funnel."));
            if (p.TemperatureC < BrittleC)
                p.Warnings.Add(L10n.T("It drains a fluid at {0} °C; below -29 °C the carbon steel of the drain system turns brittle (ASME B31.3), so it needs a cold drain drum or a vaporizer, or the vessel warms up before it is drained.",
                    p.TemperatureC.ToString("0", System.Globalization.CultureInfo.InvariantCulture)));
        }

        /// <summary>Below this the carbon steel of an ordinary drain system turns brittle, °C (the limit of ASME B31.3 for carbon steel without impact tests).</summary>
        public const double BrittleC = -29;
    }
}
