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

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>A crane pad for a heavy lift: where the crane stands, how far it reaches, and what is in the way.</summary>
    public class CranePad
    {
        /// <summary>"pad-&lt;envelope id&gt;".</summary>
        public string Id;
        /// <summary>The envelope of the lift and the tag of its item.</summary>
        public string Lift, Tag, Kind;
        /// <summary>DWSIM found a place for the pad (or the user placed it).</summary>
        public bool Found;
        public bool User;
        /// <summary>The centre of the pad and the pad on the plan, mm.</summary>
        public double[] Centre, Box;
        /// <summary>The horizontal distance from the centre of the pad to the lift, m, and the height the hook swings at, m: over the tallest thing between the pad and the lift, with the room over the hook.</summary>
        public double RadiusM, HookM;
        /// <summary>A vehicle reaches the pad from a road.</summary>
        public bool Reachable;
        /// <summary>What stops the lift: things over the lift itself, a swing higher than the crane's hook, a pad beyond the working radius.</summary>
        public List<string> PathBlockers = new List<string>();
        public bool Clear => Found && Reachable && PathBlockers.Count == 0;
    }

    /// <summary>
    /// The crane pads of the heavy lifts of the plant (tube bundles, compressor rotors, column internals, reactor catalyst,
    /// large valves). For each lift DWSIM looks for a pad of the set size on free, level ground within the working radius,
    /// reachable from a road, nearest to the lift; then it checks the hook's way: the load goes straight up from the lift,
    /// so nothing may stand over it (the item's own lines aside), and it swings to the pad over the tallest thing between
    /// them with the room over the hook, which must stay within the crane's highest hook. The crane's capacity isn't
    /// checked, because the weights of the equipment aren't known.
    /// </summary>
    public static class CraneLift
    {
        public static List<CranePad> Pads(PlantModel model, IFlowsheet fs, List<MaintenanceEnvelope> envelopes, GroundGrid grid, MaintenanceSettings s)
        {
            var list = new List<CranePad>();
            var dist = grid.DistanceFromRoad();
            var tall = TallThings(model, fs, grid.Site);
            var pad = s.PadM * 1000;
            var radius = s.RadiusM * 1000;
            foreach (var e in envelopes.Where(x => x.HeavyLift))
            {
                double lx = (e.Box[0] + e.Box[3]) / 2, ly = (e.Box[1] + e.Box[4]) / 2;
                var p = new CranePad { Id = "pad-" + e.Id, Lift = e.Id, Tag = e.Tag, Kind = e.Kind };
                double[] centre;
                if (s.Pads.TryGetValue(p.Id, out centre) && centre != null && centre.Length >= 2)
                {
                    p.User = true;
                    p.Found = true;
                    p.Centre = new[] { centre[0], centre[1] };
                }
                else
                {
                    // the nearest place on a 1 m grid round the lift where the pad stands clear and a vehicle gets
                    var best = double.MaxValue;
                    for (var r = pad / 2 + 2000; r <= radius && p.Centre == null; r += 1000)
                    {
                        var steps = Math.Max(16, (int)(2 * Math.PI * r / 1000));
                        for (var k = 0; k < steps; k++)
                        {
                            var a = 2 * Math.PI * k / steps;
                            double cx = lx + r * Math.Cos(a), cy = ly + r * Math.Sin(a);
                            var box = new[] { cx - pad / 2, cy - pad / 2, cx + pad / 2, cy + pad / 2 };
                            if (!grid.Clear(box) || !AllFree(grid, box)) continue;
                            if (double.IsNaN(grid.ReachOf(dist, box))) continue;
                            if (r < best) { best = r; p.Centre = new[] { cx, cy }; }
                        }
                    }
                    p.Found = p.Centre != null;
                }
                if (p.Found)
                {
                    p.Box = new[] { p.Centre[0] - pad / 2, p.Centre[1] - pad / 2, p.Centre[0] + pad / 2, p.Centre[1] + pad / 2 };
                    p.RadiusM = Math.Round(Math.Sqrt((p.Centre[0] - lx) * (p.Centre[0] - lx) + (p.Centre[1] - ly) * (p.Centre[1] - ly)) / 1000, 1);
                    p.Reachable = !double.IsNaN(grid.ReachOf(dist, p.Box));
                    // the load goes straight up from the lift: nothing may stand over it, the item's own lines aside
                    foreach (var t in tall)
                    {
                        if (t.Id == e.Item || t.From == e.Tag || t.To == e.Tag || p.PathBlockers.Contains(t.Tag)) continue;
                        if (t.Box[5] > e.Box[5] + 100 && t.Box[2] >= e.Box[5] - 100 && t.Box[0] < e.Box[3] && t.Box[3] > e.Box[0] && t.Box[1] < e.Box[4] && t.Box[4] > e.Box[1])
                            p.PathBlockers.Add(t.Tag);
                    }
                    // then it swings over the tallest thing between the lift and the pad
                    var top = e.Box[5];
                    foreach (var t in tall)
                        if (t.Id != e.Item && Crosses(t.Box, p.Centre[0], p.Centre[1], lx, ly)) top = Math.Max(top, t.Box[5]);
                    p.HookM = Math.Round((top + s.HookClearanceM * 1000) / 1000, 1);
                    if (p.HookM > s.MaxHookM + 1e-6) p.PathBlockers.Add(Localization.L10n.T("a swing higher than the crane's hook"));
                    if (p.RadiusM > s.RadiusM + 1e-6) p.PathBlockers.Add(Localization.L10n.T("beyond the working radius"));
                }
                list.Add(p);
            }
            return list;
        }

        static bool AllFree(GroundGrid g, double[] box)
        {
            for (var j = g.J(box[1]); j <= g.J(box[3]); j++)
                for (var i = g.I(box[0]); i <= g.I(box[2]); i++)
                    if (!g.Free[g.Index(i, j)]) return false;
            return true;
        }

        /// <summary>The things the hook has to pass: parts of the items, the lines and the site buildings, with their boxes, mm.</summary>
        static List<MaintenanceLayout.Obstacle> TallThings(PlantModel model, IFlowsheet fs, List<SiteObject> site)
        {
            var list = new List<MaintenanceLayout.Obstacle>();
            foreach (var kv in ClashCheck.Solids(model))
                foreach (var p in kv.Value)
                {
                    var b = ClashCheck.Bounds(new List<Primitive> { p });
                    list.Add(new MaintenanceLayout.Obstacle { Id = kv.Key.Name, Tag = kv.Key.Tag ?? kv.Key.Name, Box = new[] { b.Item1.X, b.Item1.Y, b.Item1.Z, b.Item2.X, b.Item2.Y, b.Item2.Z } });
                }
            foreach (var run in model.Pipes)
            {
                if (run.Path == null) continue;
                var r = Math.Max(run.OuterDiameter, 50) / 2;
                for (var i = 0; i < run.Path.Count - 1; i++)
                {
                    var a = run.Path[i];
                    var b = run.Path[i + 1];
                    list.Add(new MaintenanceLayout.Obstacle { Id = run.Name ?? run.Tag, Tag = run.Tag, From = run.From, To = run.To, Box = new[] { Math.Min(a.X, b.X) - r, Math.Min(a.Y, b.Y) - r, Math.Min(a.Z, b.Z) - r, Math.Max(a.X, b.X) + r, Math.Max(a.Y, b.Y) + r, Math.Max(a.Z, b.Z) + r } });
                }
            }
            foreach (var o in (site ?? (fs != null ? SitePlan.Load(fs) : new List<SiteObject>())).Where(SitePlan.IsBlock))
                {
                    var b = o.Bounds();
                    list.Add(new MaintenanceLayout.Obstacle { Id = o.Id, Tag = Viewer3D.SiteCatalog.NameOf(o.Kind) + " " + o.Number, Box = new[] { b[0], b[1], 0, b[2], b[3], Math.Max(o.H, 3000) } });
                }
            return list;
        }

        /// <summary>Whether the segment on the plan from a to b passes over a box (mm).</summary>
        static bool Crosses(double[] box, double ax, double ay, double bx, double by)
        {
            double t0 = 0, t1 = 1, dx = bx - ax, dy = by - ay;
            var a = new[] { ax, ay };
            var d = new[] { dx, dy };
            for (var k = 0; k < 2; k++)
            {
                var lo = box[k];
                var hi = box[k + 3];
                if (Math.Abs(d[k]) < 1e-9)
                {
                    if (a[k] < lo || a[k] > hi) return false;
                    continue;
                }
                var u0 = (lo - a[k]) / d[k];
                var u1 = (hi - a[k]) / d[k];
                if (u0 > u1) { var w = u0; u0 = u1; u1 = w; }
                t0 = Math.Max(t0, u0);
                t1 = Math.Min(t1, u1);
                if (t0 > t1) return false;
            }
            return true;
        }
    }
}
