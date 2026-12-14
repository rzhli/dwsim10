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
using System.IO;
using System.Linq;
using System.Text;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums.GraphicObjects;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using DWSIM.Localization;
using Newtonsoft.Json;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>
    /// The minimum distances between classes of equipment and of the site, saved with the flowsheet (key <see cref="Key"/>):
    /// DWSIM's defaults, the distances the user changed and the class the user gave to an item. Distances in m, edge to
    /// edge on the plan. The defaults are typical values of public practice for a screening of the layout; the company's
    /// own table replaces them (<see cref="ImportCsv"/>).
    /// </summary>
    public class SpacingTable
    {
        public const string Key = "Plant3DSpacing";

        /// <summary>The classes, in the order of the table.</summary>
        public static readonly string[] Classes =
        {
            "heater", "compressor", "pump", "reactor", "column", "vessel", "exchanger", "aircooler", "tank", "pressure",
            "flare", "coolingtower", "occupied", "unoccupied", "road", "fence"
        };

        /// <summary>The names of the classes, for the panel and the messages.</summary>
        public static string ClassName(string c)
        {
            switch (c)
            {
                case "heater": return L10n.T("Fired heater");
                case "compressor": return L10n.T("Compressor");
                case "pump": return L10n.T("Pump");
                case "reactor": return L10n.T("Reactor");
                case "column": return L10n.T("Column");
                case "vessel": return L10n.T("Vessel or drum");
                case "exchanger": return L10n.T("Heat exchanger");
                case "aircooler": return L10n.T("Air cooler");
                case "tank": return L10n.T("Atmospheric tank");
                case "pressure": return L10n.T("Pressure storage");
                case "flare": return L10n.T("Flare");
                case "coolingtower": return L10n.T("Cooling tower");
                case "occupied": return L10n.T("Occupied building");
                case "unoccupied": return L10n.T("Unoccupied building");
                case "road": return L10n.T("Road");
                case "fence": return L10n.T("Fence");
                default: return c;
            }
        }

        [JsonProperty("v")] public int Version = 1;
        /// <summary>The distances the user changed, m, by the pair "a|b" (in the order of <see cref="Classes"/>).</summary>
        [JsonProperty("dist")] public Dictionary<string, double> Distances = new Dictionary<string, double>();
        /// <summary>The class the user gave to an item, by its flowsheet object name ("" leaves it out of the check).</summary>
        [JsonProperty("items")] public Dictionary<string, string> ItemClasses = new Dictionary<string, string>();
        /// <summary>The check runs (the user can turn it off).</summary>
        [JsonProperty("on")] public bool On = true;

        static string PairKey(string a, string b) => Array.IndexOf(Classes, a) <= Array.IndexOf(Classes, b) ? a + "|" + b : b + "|" + a;

        /// <summary>
        /// DWSIM's typical minimum distance between two classes, m; 0 when the pair doesn't have a rule. They follow the
        /// usual order of magnitude of the spacing tables of public practice (fired equipment and storage far from the
        /// rest, buildings and the fence away from the process, a walkway between pieces of process equipment).
        /// </summary>
        public static double Default(string a, string b)
        {
            var k = PairKey(a, b);
            double v;
            if (Defaults.TryGetValue(k, out v)) return v;
            var process = new[] { "compressor", "pump", "reactor", "column", "vessel", "exchanger", "aircooler" };
            if (process.Contains(a) && process.Contains(b)) return 3;
            return 0;
        }

        static readonly Dictionary<string, double> Defaults = Build();

        static Dictionary<string, double> Build()
        {
            var d = new Dictionary<string, double>();
            Action<string, string, double> set = (a, b, m) => d[PairKey(a, b)] = m;
            var process = new[] { "compressor", "pump", "reactor", "column", "vessel", "exchanger", "aircooler" };
            foreach (var p in process)
            {
                set("heater", p, 15);
                set("tank", p, 30);
                set("pressure", p, 30);
                set("flare", p, 60);
                set("coolingtower", p, 15);
                set("occupied", p, 30);
                set("unoccupied", p, 15);
                set("road", p, 5);
                set("fence", p, 15);
            }
            foreach (var p in new[] { "pump", "vessel", "column", "exchanger", "aircooler", "reactor" }) set("compressor", p, 9);
            set("compressor", "compressor", 3);
            set("heater", "heater", 7.5);
            set("heater", "tank", 30);
            set("heater", "pressure", 60);
            set("heater", "flare", 60);
            set("heater", "coolingtower", 30);
            set("heater", "occupied", 30);
            set("heater", "unoccupied", 15);
            set("heater", "road", 15);
            set("heater", "fence", 30);
            set("tank", "tank", 10);
            set("tank", "pressure", 30);
            set("tank", "flare", 60);
            set("tank", "occupied", 60);
            set("tank", "unoccupied", 30);
            set("tank", "road", 15);
            set("tank", "fence", 30);
            set("pressure", "pressure", 10);
            set("pressure", "flare", 90);
            set("pressure", "occupied", 60);
            set("pressure", "unoccupied", 30);
            set("pressure", "road", 15);
            set("pressure", "fence", 30);
            set("flare", "occupied", 90);
            set("flare", "unoccupied", 60);
            set("flare", "coolingtower", 60);
            set("flare", "road", 30);
            set("flare", "fence", 60);
            set("coolingtower", "occupied", 30);
            set("coolingtower", "unoccupied", 15);
            set("coolingtower", "fence", 15);
            return d;
        }

        /// <summary>The distance the check takes for a pair, m: the user's, else DWSIM's.</summary>
        public double Required(string a, string b)
        {
            double v;
            return Distances.TryGetValue(PairKey(a, b), out v) ? v : Default(a, b);
        }

        public bool Changed(string a, string b) => Distances.ContainsKey(PairKey(a, b));

        /// <summary>Sets the distance of a pair, m (null gives it back to DWSIM's default).</summary>
        public void Set(string a, string b, double? m)
        {
            if (!Classes.Contains(a) || !Classes.Contains(b)) throw new ArgumentException(L10n.T("The spacing table doesn't have the class {0}.", Classes.Contains(a) ? b : a));
            if (m.HasValue && (m < 0 || m > 1000 || double.IsNaN(m.Value))) throw new ArgumentException(L10n.T("A distance needs a number from 0 to 1000 m."));
            var k = PairKey(a, b);
            if (m.HasValue) Distances[k] = m.Value; else Distances.Remove(k);
        }

        static IDictionary<string, object> Props(IFlowsheet fs) => fs?.ExtraProperties as IDictionary<string, object>;

        public static SpacingTable Load(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return new SpacingTable();
            try
            {
                var t = JsonConvert.DeserializeObject<SpacingTable>(value.ToString()) ?? new SpacingTable();
                if (t.Distances == null) t.Distances = new Dictionary<string, double>();
                if (t.ItemClasses == null) t.ItemClasses = new Dictionary<string, string>();
                return t;
            }
            catch (Exception) { return new SpacingTable(); }
        }

        public static void Save(IFlowsheet fs, SpacingTable t)
        {
            var props = Props(fs);
            if (props == null) return;
            if (t == null || t.On && t.Distances.Count == 0 && t.ItemClasses.Count == 0) props.Remove(Key);
            else props[Key] = JsonConvert.SerializeObject(t);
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
            if (text == null) props.Remove(Key); else props[Key] = text;
        }

        /// <summary>The table as CSV: a header with the classes and a row for each class, distances in m (invariant culture).</summary>
        public string ExportCsv()
        {
            var ci = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            sb.Append("class");
            foreach (var c in Classes) sb.Append(',').Append(c);
            sb.Append('\n');
            foreach (var a in Classes)
            {
                sb.Append(a);
                foreach (var b in Classes) sb.Append(',').Append(Required(a, b).ToString("0.##", ci));
                sb.Append('\n');
            }
            return sb.ToString();
        }

        /// <summary>
        /// Takes a table in the CSV of <see cref="ExportCsv"/> (comma or semicolon, the classes by their key): each cell
        /// that differs from DWSIM's default becomes the user's distance. Returns what is wrong, or null.
        /// </summary>
        public string ImportCsv(string csv)
        {
            var lines = (csv ?? "").Replace("\r", "").Split('\n').Where(l => l.Trim().Length > 0).ToList();
            if (lines.Count < 2) return L10n.T("The table needs a header with the classes and a row for each class.");
            var sep = lines[0].Contains(';') ? ';' : ',';
            var head = lines[0].Split(sep).Select(s => s.Trim().ToLowerInvariant()).ToList();
            var cols = head.Skip(1).ToList();
            foreach (var c in cols) if (!Classes.Contains(c)) return L10n.T("The spacing table doesn't have the class {0}.", c);
            var next = new Dictionary<string, double>();
            foreach (var line in lines.Skip(1))
            {
                var cells = line.Split(sep).Select(s => s.Trim()).ToList();
                var a = cells[0].ToLowerInvariant();
                if (!Classes.Contains(a)) return L10n.T("The spacing table doesn't have the class {0}.", a);
                for (var i = 1; i < cells.Count && i <= cols.Count; i++)
                {
                    if (cells[i] == "") continue;
                    double m;
                    if (!double.TryParse(cells[i].Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out m) || m < 0 || m > 1000)
                        return L10n.T("A distance needs a number from 0 to 1000 m.");
                    var b = cols[i - 1];
                    if (Math.Abs(m - Default(a, b)) > 1e-9) next[PairKey(a, b)] = m;
                }
            }
            Distances = next;
            return null;
        }
    }

    /// <summary>Two things closer than the spacing table allows.</summary>
    public class SpacingViolation
    {
        /// <summary>The flowsheet object names of the items, or the site ids ("site:kind:n").</summary>
        public string A, B;
        public string TagA, TagB, ClassA, ClassB;
        /// <summary>The distance the table asks for and the one there is, m, edge to edge on the plan.</summary>
        public double Required, Actual;
        /// <summary>The closest points of the two outlines, mm.</summary>
        public double[] From, To;
    }

    /// <summary>
    /// The check of the minimum distances between the equipment of the 3D plant model and the buildings, roads and fence of
    /// the site (see <see cref="SpacingTable"/>). Each item has a class from its unit operation and its style (a fired
    /// heater, a flare, a cooling tower), unless the user gave it one; the distance is the shortest one between the
    /// outlines on the plan.
    /// </summary>
    public static class SpacingCheck
    {
        /// <summary>DWSIM's class of an item of the 3D plant model, or null for one without a rule (valves, mixers, the access).</summary>
        public static string ClassOf(EquipmentItem item, IFlowsheet fs)
        {
            if (item == null) return null;
            var style = (item.Style ?? "").ToLowerInvariant();
            var d = ((item.Description ?? "") + " " + (item.Tag ?? "")).ToLowerInvariant();
            if (style == "flare" || d.Contains("flare tip") || (item.Name ?? "") == "relief-flare") return "flare";
            if (style == "coolingtower" || d.Contains("cooling tower")) return "coolingtower";
            if (style == "fired") return "heater";
            if (item.Name == null || item.Name.StartsWith("relief-") || item.Name.StartsWith("drainage-") || item.Name.StartsWith("access-")) return null;
            IGraphicObject go = null;
            if (fs != null) fs.GraphicObjects.TryGetValue(item.Name, out go);
            if (go == null) return null;
            switch (go.ObjectType)
            {
                case ObjectType.Compressor:
                case ObjectType.Expander:
                case ObjectType.CompressorExpander:
                    return "compressor";
                case ObjectType.Pump:
                    return "pump";
                case ObjectType.RCT_Conversion:
                case ObjectType.RCT_Equilibrium:
                case ObjectType.RCT_Gibbs:
                case ObjectType.RCT_CSTR:
                case ObjectType.RCT_PFR:
                case ObjectType.RCT_GibbsReaktoro:
                    return "reactor";
                case ObjectType.DistillationColumn:
                case ObjectType.AbsorptionColumn:
                case ObjectType.ShortcutColumn:
                    return "column";
                case ObjectType.Vessel:
                case ObjectType.TPVessel:
                    return "vessel";
                case ObjectType.HeatExchanger:
                case ObjectType.Heater:
                case ObjectType.Cooler:
                case ObjectType.HeaterCooler:
                    return "exchanger";
                case ObjectType.AirCooler2:
                    return "aircooler";
                case ObjectType.Tank:
                    return "tank";
                default:
                    return null;
            }
        }

        /// <summary>The class of a site object, or null for one without a rule.</summary>
        public static string ClassOf(SiteObject o)
        {
            if (o == null) return null;
            switch (o.Kind)
            {
                case "controlroom":
                case "admin":
                case "office":
                case "canteen":
                case "plantoffice":
                case "workshop":
                case "factory":
                    return "occupied";
                case "substation":
                case "warehouse":
                case "storehouse":
                case "guardhouse":
                    return "unoccupied";
                case "road":
                    return "road";
                case "fence":
                case "wall":
                    return "fence";
                default:
                    return null;
            }
        }

        /// <summary>A thing the check measures: its id, tag, class and outline on the plan, mm.</summary>
        public class Thing
        {
            public string Id, Tag, Class;
            public List<double[]> Outline;
            public bool Site;
        }

        /// <summary>The items of the model and the objects of the site that have a class, with their outlines.</summary>
        public static List<Thing> Things(PlantModel model, IFlowsheet fs, SpacingTable table)
        {
            var list = new List<Thing>();
            if (model != null)
                foreach (var kv in ClashCheck.Solids(model))
                {
                    var item = kv.Key;
                    string cls;
                    if (item.Name == null || !table.ItemClasses.TryGetValue(item.Name, out cls)) cls = ClassOf(item, fs);
                    if (string.IsNullOrEmpty(cls) || kv.Value.Count == 0) continue;
                    var b = ClashCheck.Bounds(kv.Value);
                    list.Add(new Thing
                    {
                        Id = item.Name, Tag = item.Tag ?? item.Name, Class = cls,
                        Outline = new List<double[]> { new[] { b.Item1.X, b.Item1.Y }, new[] { b.Item2.X, b.Item1.Y }, new[] { b.Item2.X, b.Item2.Y }, new[] { b.Item1.X, b.Item2.Y } }
                    });
                }
            if (fs != null)
                foreach (var o in SitePlan.Load(fs))
                {
                    var cls = ClassOf(o);
                    if (cls == null) continue;
                    // a line (a road, a fence) is measured along its middle: its outline is the band of its width
                    list.Add(new Thing { Id = o.Id, Tag = SiteCatalog.NameOf(o.Kind) + " " + o.Number, Class = cls, Outline = o.Outline(), Site = true });
                }
            return list;
        }

        /// <summary>The pairs closer than the table allows (two objects of the site aren't checked against each other).</summary>
        public static List<SpacingViolation> Find(PlantModel model, IFlowsheet fs, SpacingTable table = null)
        {
            table = table ?? SpacingTable.Load(fs);
            var result = new List<SpacingViolation>();
            if (!table.On) return result;
            var things = Things(model, fs, table);
            for (var i = 0; i < things.Count; i++)
                for (var j = i + 1; j < things.Count; j++)
                {
                    var a = things[i];
                    var b = things[j];
                    if (a.Site && b.Site) continue;
                    var need = table.Required(a.Class, b.Class);
                    if (!(need > 0)) continue;
                    double[] pa, pb;
                    var dist = Distance(a.Outline, b.Outline, out pa, out pb) / 1000;
                    if (dist + 1e-6 >= need) continue;
                    result.Add(new SpacingViolation
                    {
                        A = a.Id, B = b.Id, TagA = a.Tag, TagB = b.Tag, ClassA = a.Class, ClassB = b.Class,
                        Required = need, Actual = Math.Round(dist, 2), From = pa, To = pb
                    });
                }
            return result.OrderBy(v => v.Actual / v.Required).ToList();
        }

        static bool _registered;

        /// <summary>The code of the Flowsheet Check finding (FlowsheetCodes.SpacingTooClose).</summary>
        public const string Code = "SPACING_TOO_CLOSE";

        /// <summary>Adds the spacing check to the Flowsheet Check (once), found by name so that this assembly doesn't depend on it.</summary>
        public static void Register()
        {
            if (_registered) return;
            _registered = true;
            try
            {
                var t = Type.GetType("DWSIM.Automation.FluentAPI.Diagnostics.FlowsheetDiagnostics, DWSIM.SharedClassesCSharp");
                var list = t?.GetField("ExtraChecks")?.GetValue(null) as System.Collections.IList;
                if (list == null) return;
                Func<IFlowsheet, IEnumerable<string[]>> check = Findings;
                lock (list) list.Add(check);
            }
            catch (Exception) { }
        }

        /// <summary>
        /// The findings of the Flowsheet Check: one for each pair too close. The check runs only on a flowsheet whose plant
        /// was arranged in the 3D window or that has a spacing table of its own, since an automatic layout isn't a plant.
        /// </summary>
        public static IEnumerable<string[]> Findings(IFlowsheet fs)
        {
            var props = fs?.ExtraProperties as IDictionary<string, object>;
            if (props == null || !(props.ContainsKey("SolidCraftLayout") || props.ContainsKey(SpacingTable.Key))) return Enumerable.Empty<string[]>();
            return Find(Viewer3D.SceneBuilder.Model(fs), fs).Select(v => new[] {
                Code, "Warning", v.TagA,
                L10n.T("{0} ({1}) stands {2} m from {3} ({4}); the spacing table asks for {5} m.", v.TagA, SpacingTable.ClassName(v.ClassA),
                    v.Actual.ToString("0.#", CultureInfo.InvariantCulture), v.TagB, SpacingTable.ClassName(v.ClassB), v.Required.ToString("0.#", CultureInfo.InvariantCulture)),
                L10n.T("Move one of the two in the 3D window, or change the distance of the pair in the spacing table when the company's standard allows less.") }).ToList();
        }

        /// <summary>The shortest distance between two outlines on the plan, mm (0 when they overlap), and its two ends.</summary>
        public static double Distance(List<double[]> a, List<double[]> b, out double[] pa, out double[] pb)
        {
            pa = a[0];
            pb = b[0];
            if (a.Any(p => SitePlan.Contains(b, p[0], p[1])) || b.Any(p => SitePlan.Contains(a, p[0], p[1])) || Crossing(a, b))
            {
                var inside = a.FirstOrDefault(p => SitePlan.Contains(b, p[0], p[1])) ?? b.FirstOrDefault(p => SitePlan.Contains(a, p[0], p[1])) ?? a[0];
                pa = pb = inside;
                return 0;
            }
            var best = double.MaxValue;
            foreach (var pair in new[] { Tuple.Create(a, b, false), Tuple.Create(b, a, true) })
                for (var i = 0; i < pair.Item1.Count; i++)
                {
                    var p = pair.Item1[i];
                    for (var k = 0; k < pair.Item2.Count; k++)
                    {
                        var s0 = pair.Item2[k];
                        var s1 = pair.Item2[(k + 1) % pair.Item2.Count];
                        double qx, qy;
                        var d = PointSegment(p[0], p[1], s0[0], s0[1], s1[0], s1[1], out qx, out qy);
                        if (d < best)
                        {
                            best = d;
                            if (pair.Item3) { pa = new[] { qx, qy }; pb = p; }
                            else { pa = p; pb = new[] { qx, qy }; }
                        }
                    }
                }
            return best;
        }

        static double PointSegment(double px, double py, double ax, double ay, double bx, double by, out double qx, out double qy)
        {
            double dx = bx - ax, dy = by - ay;
            var l2 = dx * dx + dy * dy;
            var t = l2 > 0 ? Math.Max(0, Math.Min(1, ((px - ax) * dx + (py - ay) * dy) / l2)) : 0;
            qx = ax + t * dx;
            qy = ay + t * dy;
            return Math.Sqrt((px - qx) * (px - qx) + (py - qy) * (py - qy));
        }

        static bool Crossing(List<double[]> a, List<double[]> b)
        {
            for (var i = 0; i < a.Count; i++)
                for (var k = 0; k < b.Count; k++)
                    if (Segments(a[i], a[(i + 1) % a.Count], b[k], b[(k + 1) % b.Count])) return true;
            return false;
        }

        static bool Segments(double[] p1, double[] p2, double[] p3, double[] p4)
        {
            Func<double[], double[], double[], double> cross = (o, x, y) => (x[0] - o[0]) * (y[1] - o[1]) - (x[1] - o[1]) * (y[0] - o[0]);
            var d1 = cross(p3, p4, p1);
            var d2 = cross(p3, p4, p2);
            var d3 = cross(p1, p2, p3);
            var d4 = cross(p1, p2, p4);
            return (d1 > 0) != (d2 > 0) && (d3 > 0) != (d4 > 0) && d1 != 0 && d2 != 0 && d3 != 0 && d4 != 0;
        }
    }
}
