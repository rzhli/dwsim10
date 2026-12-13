using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DWSIM.Interfaces;
using DWSIM.Localization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>
    /// The colour mode of the 3D window, saved with the flowsheet (key <see cref="Key"/>): the process variable that
    /// colours the lines (and, for temperature and pressure, the equipment), the compound whose fraction colours them,
    /// and the range of the colour scale in SI units (null for the range of the plant).
    /// </summary>
    public class ColourSettings
    {
        public const string Key = "Plant3DColour";

        /// <summary>The variables the lines can be coloured by; an empty variable turns the mode off.</summary>
        public static readonly string[] Variables = { "temperature", "pressure", "vaporFraction", "massFlow", "velocity", "density", "fraction" };

        [JsonProperty("v")] public int Version = 1;
        /// <summary>One of <see cref="Variables"/>, or "" when the lines keep their own colours.</summary>
        [JsonProperty("variable")] public string Variable = "";
        /// <summary>The compound whose fraction colours the lines (variable "fraction").</summary>
        [JsonProperty("compound", NullValueHandling = NullValueHandling.Ignore)] public string Compound;
        /// <summary>"mole" or "mass".</summary>
        [JsonProperty("basis")] public string Basis = "mole";
        /// <summary>The ends of the scale in SI units (K, Pa, kg/s, m/s, kg/m³ or a fraction); null for the range of the plant.</summary>
        [JsonProperty("min", NullValueHandling = NullValueHandling.Ignore)] public double? Min;
        [JsonProperty("max", NullValueHandling = NullValueHandling.Ignore)] public double? Max;
        /// <summary>A logarithmic scale (for flows, which span decades).</summary>
        [JsonProperty("log", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Log;

        [JsonIgnore] public bool On => !string.IsNullOrEmpty(Variable);

        /// <summary>The compound the window needs fractions of, or null when the mode doesn't colour by a fraction.</summary>
        [JsonIgnore] public string FractionOf => Variable == "fraction" && !string.IsNullOrEmpty(Compound) ? Compound : null;

        static IDictionary<string, object> Props(IFlowsheet fs) => fs?.ExtraProperties as IDictionary<string, object>;

        public static ColourSettings Load(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return new ColourSettings();
            try
            {
                var s = JsonConvert.DeserializeObject<ColourSettings>(value.ToString()) ?? new ColourSettings();
                if (!Variables.Contains(s.Variable)) s.Variable = "";
                if (s.Basis != "mass") s.Basis = "mole";
                return s;
            }
            catch (Exception) { return new ColourSettings(); }
        }

        public static void Save(IFlowsheet fs, ColourSettings s)
        {
            var props = Props(fs);
            if (props == null) return;
            if (s == null || !s.On && s.Compound == null && s.Min == null && s.Max == null && !s.Log) props.Remove(Key);
            else props[Key] = JsonConvert.SerializeObject(s);
        }

        /// <summary>
        /// Applies a change from the window or the FluentAPI: {op: "variable" (value: a variable or "" to turn it off),
        /// "compound" (value), "basis" (value: mole | mass), "range" (min, max: SI numbers or null), "log" (value: bool)}.
        /// Returns what is wrong with the change, or null.
        /// </summary>
        public string Apply(JObject m, IFlowsheet fs)
        {
            var op = (string)m["op"] ?? "";
            switch (op)
            {
                case "variable":
                    {
                        var v = (string)m["value"] ?? "";
                        if (v != "" && !Variables.Contains(v)) return L10n.T("The lines can't be coloured by {0}.", v);
                        if (v != Variable) { Min = null; Max = null; Log = v == "massFlow"; }
                        Variable = v;
                        if (v == "fraction" && string.IsNullOrEmpty(Compound)) Compound = fs?.SelectedCompounds?.Keys.FirstOrDefault();
                        return null;
                    }
                case "compound":
                    {
                        var c = (string)m["value"] ?? "";
                        if (fs?.SelectedCompounds != null && !fs.SelectedCompounds.ContainsKey(c)) return L10n.T("The simulation doesn't have the compound {0}.", c);
                        if (c != Compound) { Min = null; Max = null; }
                        Compound = c;
                        return null;
                    }
                case "basis":
                    {
                        var b = (string)m["value"] ?? "";
                        if (b != "mole" && b != "mass") return L10n.T("The basis of a fraction is mole or mass, not {0}.", b);
                        Basis = b;
                        return null;
                    }
                case "range":
                    {
                        var min = Number(m["min"]);
                        var max = Number(m["max"]);
                        if (min.HasValue && max.HasValue && !(max > min)) return L10n.T("The top of the scale must be above its bottom.");
                        Min = min;
                        Max = max;
                        return null;
                    }
                case "log":
                    Log = (bool?)m["value"] ?? false;
                    return null;
                default:
                    return L10n.T("The colour mode doesn't have a change called {0}.", op);
            }
        }

        static double? Number(JToken t)
        {
            if (t == null || t.Type == JTokenType.Null) return null;
            if (t.Type == JTokenType.Float || t.Type == JTokenType.Integer)
            {
                var v = (double)t;
                return double.IsNaN(v) || double.IsInfinity(v) ? (double?)null : v;
            }
            double d;
            return double.TryParse((string)t, NumberStyles.Float, CultureInfo.InvariantCulture, out d) ? d : (double?)null;
        }

        public JObject ToJson() => JObject.FromObject(this);

        /// <summary>
        /// The units of the flowsheet for each variable, as {unit, a, b} so that the shown value is a · SI + b
        /// (temperature has an offset; the others are plain factors).
        /// </summary>
        public static JObject Units(IFlowsheet fs)
        {
            var su = fs?.FlowsheetOptions?.SelectedUnitSystem;
            var units = new JObject
            {
                ["temperature"] = Unit(su?.temperature, "C", 1, -273.15),
                ["pressure"] = Unit(su?.pressure, "bar", 1e-5, 0),
                ["massFlow"] = Unit(su?.massflow, "kg/h", 3600, 0),
                ["velocity"] = Unit(su?.velocity, "m/s", 1, 0),
                ["density"] = Unit(su?.density, "kg/m3", 1, 0),
                ["vaporFraction"] = new JObject { ["unit"] = "", ["a"] = 1.0, ["b"] = 0.0 },
                ["fraction"] = new JObject { ["unit"] = "", ["a"] = 1.0, ["b"] = 0.0 }
            };
            return units;
        }

        static JObject Unit(string unit, string fallback, double a, double b)
        {
            if (!string.IsNullOrEmpty(unit))
            {
                try
                {
                    var y0 = SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(unit, 0.0);
                    var y1 = SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(unit, 1.0);
                    if (!double.IsNaN(y0) && !double.IsNaN(y1) && y1 != y0)
                        return new JObject { ["unit"] = unit, ["a"] = y1 - y0, ["b"] = y0 };
                }
                catch (Exception) { }
            }
            return new JObject { ["unit"] = fallback, ["a"] = a, ["b"] = b };
        }
    }
}
