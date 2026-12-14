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
using System.Linq;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums.GraphicObjects;
using DWSIM.Localization;
using Newtonsoft.Json;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>A space kept free for the maintenance of an item: a box on the plant, mm.</summary>
    public class MaintenanceEnvelope
    {
        /// <summary>"mnt-&lt;kind&gt;-&lt;item&gt;".</summary>
        public string Id;
        /// <summary>The flowsheet object name and the tag of the item it serves.</summary>
        public string Item, Tag;
        /// <summary>"bundle" (tube bundle pull-out), "tubes" (air cooler tube removal), "rotor" (rotor and motor removal),
        /// "drop" (drop zone at grade), "internals" (column internals), "catalyst" (reactor catalyst), "element" (filter
        /// elements) or "valve" (room to lift a large valve out).</summary>
        public string Kind;
        /// <summary>The box, mm: x0, y0, z0, x1, y1, z1.</summary>
        public double[] Box;
        /// <summary>The things inside the box: tags of items, lines and site objects.</summary>
        public List<string> Blockers = new List<string>();
        /// <summary>The user turned it to the other side.</summary>
        public bool Flipped;
        /// <summary>A heavy lift needs a crane for it (S4).</summary>
        public bool HeavyLift;
        public bool Clear => Blockers.Count == 0;
    }

    /// <summary>
    /// What the user changed in the maintenance of the plant, saved with the flowsheet (key <see cref="Key"/>): an envelope
    /// switched off or turned to the other side, the sizes of the drop zones, and the threshold of the valves that need room
    /// to be lifted out.
    /// </summary>
    public class MaintenanceSettings
    {
        public const string Key = "Plant3DMaintenance";

        public class EnvelopeSetting
        {
            [JsonProperty("off", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Off;
            [JsonProperty("flip", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Flip;
        }

        [JsonProperty("v")] public int Version = 1;
        /// <summary>The check runs and the window can show the envelopes.</summary>
        [JsonProperty("on")] public bool On = true;
        [JsonProperty("items")] public Dictionary<string, EnvelopeSetting> Items = new Dictionary<string, EnvelopeSetting>();
        /// <summary>The side of a drop zone and its height of free space, m.</summary>
        [JsonProperty("drop")] public double DropM = 3;
        [JsonProperty("dropHeight")] public double DropHeightM = 4;
        /// <summary>Valves from this size up need room to be lifted out, inches.</summary>
        [JsonProperty("valveIn")] public double ValveInches = 8;
        /// <summary>How far beyond its own length a tube bundle comes out, m.</summary>
        [JsonProperty("bundleExtraM")] public double BundleExtraM = 1;
        /// <summary>The side of a crane pad (the outriggers spread), the most working radius, and the room over the hook, m.</summary>
        [JsonProperty("padM")] public double PadM = 8;
        [JsonProperty("radiusM")] public double RadiusM = 20;
        [JsonProperty("hookM")] public double HookClearanceM = 3;
        /// <summary>The highest hook of the crane the plant counts on, m.</summary>
        [JsonProperty("maxHookM")] public double MaxHookM = 40;
        /// <summary>The crane pads the user moved, by id: the centre, mm.</summary>
        [JsonProperty("pads")] public Dictionary<string, double[]> Pads = new Dictionary<string, double[]>();
        /// <summary>The laydown areas the user placed, by id: x0, y0, x1, y1, mm.</summary>
        [JsonProperty("laydowns")] public Dictionary<string, double[]> Laydowns = new Dictionary<string, double[]>();

        public EnvelopeSetting Of(string id, bool create)
        {
            EnvelopeSetting s;
            if (!Items.TryGetValue(id, out s) && create) Items[id] = s = new EnvelopeSetting();
            return s;
        }

        static IDictionary<string, object> Props(IFlowsheet fs) => fs?.ExtraProperties as IDictionary<string, object>;

        public static MaintenanceSettings Load(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return new MaintenanceSettings();
            try
            {
                var s = JsonConvert.DeserializeObject<MaintenanceSettings>(value.ToString()) ?? new MaintenanceSettings();
                if (s.Items == null) s.Items = new Dictionary<string, EnvelopeSetting>();
                if (s.Laydowns == null) s.Laydowns = new Dictionary<string, double[]>();
                if (s.Pads == null) s.Pads = new Dictionary<string, double[]>();
                if (!(s.PadM > 0)) s.PadM = 8;
                if (!(s.RadiusM > 0)) s.RadiusM = 20;
                if (!(s.HookClearanceM >= 0)) s.HookClearanceM = 3;
                if (!(s.MaxHookM > 0)) s.MaxHookM = 40;
                if (!(s.DropM > 0)) s.DropM = 3;
                if (!(s.DropHeightM > 0)) s.DropHeightM = 4;
                if (!(s.ValveInches > 0)) s.ValveInches = 8;
                if (!(s.BundleExtraM >= 0)) s.BundleExtraM = 1;
                return s;
            }
            catch (Exception) { return new MaintenanceSettings(); }
        }

        public static void Save(IFlowsheet fs, MaintenanceSettings s)
        {
            var props = Props(fs);
            if (props == null) return;
            if (s == null) props.Remove(Key); else props[Key] = JsonConvert.SerializeObject(s);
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
    }

    /// <summary>
    /// The maintenance envelopes of the 3D plant model: the spaces kept free to pull out a tube bundle, take out a rotor and
    /// its motor, lower internals, catalyst or filter elements to a drop zone at grade, and lift a large valve out, each
    /// checked against the other items, the lines and the buildings of the site.
    /// </summary>
    public static class MaintenanceLayout
    {
        public static string KindName(string kind)
        {
            switch (kind)
            {
                case "bundle": return L10n.T("Tube bundle pull-out");
                case "tubes": return L10n.T("Tube removal");
                case "rotor": return L10n.T("Rotor and motor removal");
                case "drop": return L10n.T("Drop zone");
                case "internals": return L10n.T("Internals drop zone");
                case "catalyst": return L10n.T("Catalyst unloading");
                case "element": return L10n.T("Element withdrawal");
                case "valve": return L10n.T("Valve lift-out");
                default: return kind;
            }
        }

        /// <summary>The envelopes of the plant with their blockers.</summary>
        public static List<MaintenanceEnvelope> Find(PlantModel model, IFlowsheet fs, MaintenanceSettings settings = null, List<SiteObject> extraSite = null)
        {
            settings = settings ?? MaintenanceSettings.Load(fs);
            var result = new List<MaintenanceEnvelope>();
            if (model == null || !settings.On) return result;
            var solids = ClashCheck.Solids(model);
            var obstacles = Obstacles(model, fs, solids, extraSite);
            foreach (var kv in solids)
            {
                var item = kv.Key;
                if (item.Name == null || kv.Value.Count == 0) continue;
                IGraphicObject go = null;
                if (fs != null) fs.GraphicObjects.TryGetValue(item.Name, out go);
                if (go == null) continue;
                var box = Box(kv.Value);
                foreach (var e in Envelopes(item, go.ObjectType, kv.Value, box, model, settings, obstacles))
                {
                    var s = settings.Of(e.Id, false);
                    if (s != null && s.Off) continue;
                    e.Item = item.Name;
                    e.Tag = item.Tag ?? item.Name;
                    e.Blockers = Blockers(e.Box, obstacles, item.Name, item.Tag);
                    result.Add(e);
                }
            }
            return result;
        }

        /// <summary>The things an envelope must stay clear of: id, tag and box, mm.</summary>
        public class Obstacle
        {
            public string Id, Tag;
            public double[] Box;
            /// <summary>A line: the tags of the items at its ends.</summary>
            public string From, To;
        }

        static List<Obstacle> Obstacles(PlantModel model, IFlowsheet fs, Dictionary<EquipmentItem, List<Primitive>> solids, List<SiteObject> extraSite = null)
        {
            var list = new List<Obstacle>();
            foreach (var kv in solids)
                foreach (var p in kv.Value)
                {
                    var b = PartBox(p);
                    // thin parts (handrails, nozzles) don't stop a bundle or a crane hook
                    if (Math.Min(b[3] - b[0], Math.Min(b[4] - b[1], b[5] - b[2])) < 60) continue;
                    list.Add(new Obstacle { Id = kv.Key.Name, Tag = kv.Key.Tag ?? kv.Key.Name, Box = b });
                }
            foreach (var run in model.Pipes)
            {
                if (run.Path == null || run.Path.Count < 2) continue;
                var r = Math.Max(run.OuterDiameter, 50) / 2 + run.Insulation;
                for (var i = 0; i < run.Path.Count - 1; i++)
                {
                    var a = run.Path[i];
                    var b = run.Path[i + 1];
                    list.Add(new Obstacle
                    {
                        Id = run.Name ?? run.Tag, Tag = run.Tag, From = run.From, To = run.To,
                        Box = new[] { Math.Min(a.X, b.X) - r, Math.Min(a.Y, b.Y) - r, Math.Min(a.Z, b.Z) - r, Math.Max(a.X, b.X) + r, Math.Max(a.Y, b.Y) + r, Math.Max(a.Z, b.Z) + r }
                    });
                }
            }
            var site = fs != null ? SitePlan.Load(fs) : new List<SiteObject>();
            if (extraSite != null) site.AddRange(extraSite);
            foreach (var o in site.Where(SitePlan.IsBlock))
                {
                    var b = o.Bounds();
                    list.Add(new Obstacle { Id = o.Id, Tag = Viewer3D.SiteCatalog.NameOf(o.Kind) + " " + o.Number, Box = new[] { b[0], b[1], 0, b[2], b[3], Math.Max(o.H, 3000) } });
                }
            return list;
        }

        /// <summary>
        /// The things inside a box. The item's own parts and its own lines don't count: DWSIM routes the lines without
        /// knowing the pull-out space, and the piping designer leaves it free round the nozzles.
        /// </summary>
        static List<string> Blockers(double[] box, List<Obstacle> obstacles, string own, string ownTag = null)
        {
            var hit = new List<string>();
            foreach (var o in obstacles)
            {
                if (o.Id == own) continue;
                if (ownTag != null && (o.From == ownTag || o.To == ownTag)) continue;
                if (Overlap(box, o.Box) && !hit.Contains(o.Tag)) hit.Add(o.Tag);
            }
            return hit;
        }

        /// <summary>Whether two boxes overlap by more than 20 mm on every axis.</summary>
        public static bool Overlap(double[] a, double[] b) =>
            Math.Min(a[3], b[3]) - Math.Max(a[0], b[0]) > 20 && Math.Min(a[4], b[4]) - Math.Max(a[1], b[1]) > 20 && Math.Min(a[5], b[5]) - Math.Max(a[2], b[2]) > 20;

        static double[] PartBox(Primitive p)
        {
            var b = ClashCheck.Bounds(new List<Primitive> { p });
            return new[] { b.Item1.X, b.Item1.Y, b.Item1.Z, b.Item2.X, b.Item2.Y, b.Item2.Z };
        }

        static double[] Box(List<Primitive> parts)
        {
            var b = ClashCheck.Bounds(parts);
            return new[] { b.Item1.X, b.Item1.Y, b.Item1.Z, b.Item2.X, b.Item2.Y, b.Item2.Z };
        }

        static double[] Centre(List<Primitive> parts, string name)
        {
            var p = parts.Where(x => x.Name == name).ToList();
            if (p.Count == 0) return null;
            var b = Box(p);
            return new[] { (b[0] + b[3]) / 2, (b[1] + b[4]) / 2, (b[2] + b[5]) / 2 };
        }

        /// <summary>The direction on the plan from one part to another, snapped to the nearest axis: (dx, dy).</summary>
        static int[] Direction(double[] from, double[] to, int[] fallback)
        {
            if (from == null || to == null) return fallback;
            double dx = to[0] - from[0], dy = to[1] - from[1];
            if (Math.Abs(dx) < 1 && Math.Abs(dy) < 1) return fallback;
            return Math.Abs(dx) >= Math.Abs(dy) ? new[] { Math.Sign(dx), 0 } : new[] { 0, Math.Sign(dy) };
        }

        /// <summary>A box beside an item's box on the side d, mm: its length along d, its width across, its heights.</summary>
        static double[] Beside(double[] item, int[] d, double length, double width, double z0, double z1)
        {
            double cx = (item[0] + item[3]) / 2, cy = (item[1] + item[4]) / 2;
            if (d[0] != 0)
            {
                var x0 = d[0] > 0 ? item[3] : item[0] - length;
                return new[] { x0, cy - width / 2, z0, x0 + length, cy + width / 2, z1 };
            }
            var y0 = d[1] > 0 ? item[4] : item[1] - length;
            return new[] { cx - width / 2, y0, z0, cx + width / 2, y0 + length, z1 };
        }

        static IEnumerable<MaintenanceEnvelope> Envelopes(EquipmentItem item, ObjectType type, List<Primitive> parts, double[] box, PlantModel model, MaintenanceSettings s, List<Obstacle> obstacles)
        {
            var list = new List<MaintenanceEnvelope>();
            Func<string, string> id = kind => "mnt-" + kind + "-" + item.Name;
            Func<string, bool> flipped = kind => s.Of(id(kind), false)?.Flip ?? false;
            Func<int[], string, int[]> side = (d, kind) => flipped(kind) ? new[] { -d[0], -d[1] } : d;
            double sx = box[3] - box[0], sy = box[4] - box[1], height = box[5] - box[2];
            Func<int[], double> along = d => d[0] != 0 ? sx : sy;
            Func<int[], double> across = d => d[0] != 0 ? sy : sx;
            var drop = s.DropM * 1000;
            // a drop zone at grade on the freest of the four sides, the full height of the item above it
            Func<string, double, MaintenanceEnvelope> dropZone = (kind, top) =>
            {
                var best = new[] { 1, 0 };
                var fewest = int.MaxValue;
                foreach (var d in new[] { new[] { 1, 0 }, new[] { 0, 1 }, new[] { -1, 0 }, new[] { 0, -1 } })
                {
                    var b = Beside(box, d, drop, drop, 0, top);
                    var n = Blockers(b, obstacles, item.Name, item.Tag).Count;
                    if (n < fewest) { fewest = n; best = d; }
                }
                best = side(best, kind);
                return new MaintenanceEnvelope { Id = id(kind), Kind = kind, Box = Beside(box, best, drop, drop, 0, top), Flipped = flipped(kind), HeavyLift = kind != "drop" };
            };
            switch (type)
            {
                case ObjectType.HeatExchanger:
                    {
                        var shell = parts.FirstOrDefault(p => p.Name == "shell");
                        if (shell == null) break;
                        var d = side(Direction(Centre(parts, "shell"), Centre(parts, "channel"), new[] { -1, 0 }), "bundle");
                        var sb = Box(new List<Primitive> { shell });
                        var length = Math.Max(sb[3] - sb[0], sb[4] - sb[1]) + s.BundleExtraM * 1000;
                        var dia = Math.Min(sb[3] - sb[0], sb[4] - sb[1]);
                        list.Add(new MaintenanceEnvelope { Id = id("bundle"), Kind = "bundle", Box = Beside(box, d, length, dia + 300, sb[2] - 150, sb[5] + 150), Flipped = flipped("bundle"), HeavyLift = true });
                        break;
                    }
                case ObjectType.AirCooler2:
                    {
                        var bundle = parts.FirstOrDefault(p => p.Name == "bundle");
                        var bb = bundle != null ? Box(new List<Primitive> { bundle }) : box;
                        var d = side(sx >= sy ? new[] { 1, 0 } : new[] { 0, 1 }, "tubes");
                        list.Add(new MaintenanceEnvelope { Id = id("tubes"), Kind = "tubes", Box = Beside(box, d, along(d), across(d), bb[2], bb[5]), Flipped = flipped("tubes"), HeavyLift = false });
                        break;
                    }
                case ObjectType.Pump:
                case ObjectType.Compressor:
                case ObjectType.Expander:
                    {
                        // a pump's rotating element comes out on the motor side (back pull-out); a compressor's on the outboard end
                        var pump = type == ObjectType.Pump;
                        var d = pump ? Direction(Centre(parts, "casing"), Centre(parts, "motor"), new[] { 1, 0 })
                                     : Direction(Centre(parts, "driver") ?? Centre(parts, "generator"), Centre(parts, "casing"), new[] { -1, 0 });
                        d = side(d, "rotor");
                        var length = pump ? Math.Max(1000, 0.8 * along(d)) : Math.Max(2000, 0.6 * along(d));
                        list.Add(new MaintenanceEnvelope { Id = id("rotor"), Kind = "rotor", Box = Beside(box, d, length, across(d), box[2], box[5]), Flipped = flipped("rotor"), HeavyLift = !pump });
                        var dz = dropZone("drop", Math.Max(s.DropHeightM * 1000, height));
                        // the drop zone is a free square in front of the machine, not the end the rotor comes out of
                        list.Add(dz);
                        break;
                    }
                case ObjectType.DistillationColumn:
                case ObjectType.AbsorptionColumn:
                    list.Add(dropZone("internals", box[5]));
                    break;
                case ObjectType.RCT_Conversion:
                case ObjectType.RCT_Equilibrium:
                case ObjectType.RCT_Gibbs:
                case ObjectType.RCT_CSTR:
                case ObjectType.RCT_PFR:
                    list.Add(dropZone("catalyst", Math.Max(box[5], s.DropHeightM * 1000)));
                    break;
                case ObjectType.Filter:
                    list.Add(new MaintenanceEnvelope { Id = id("element"), Kind = "element", Box = new[] { box[0], box[1], box[5], box[3], box[4], box[5] + Math.Max(1000, height) }, HeavyLift = false });
                    break;
                case ObjectType.Valve:
                    {
                        // the room above a large valve to lift it out: the size of the line it sits in
                        var tag = item.Tag;
                        var od = model.Pipes.Where(r => r.From == tag || r.To == tag).Select(r => r.OuterDiameter).DefaultIfEmpty(0).Max();
                        if (od < s.ValveInches * 25.4 + 10) break;
                        list.Add(new MaintenanceEnvelope { Id = id("valve"), Kind = "valve", Box = new[] { box[0] - 300, box[1] - 300, box[5], box[3] + 300, box[4] + 300, box[5] + Math.Max(1500, 3 * od) }, HeavyLift = true });
                        break;
                    }
            }
            return list;
        }
    }
}
