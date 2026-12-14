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
    /// <summary>A laydown area beside a group of equipment, mm on the plan: x0, y0, x1, y1.</summary>
    public class Laydown
    {
        public string Id;
        public double[] Box;
        /// <summary>The tags of the items it serves.</summary>
        public List<string> Items = new List<string>();
        /// <summary>The user placed it.</summary>
        public bool User;
    }

    /// <summary>Whether a place of the maintenance (an envelope, a laydown, a crane pad) is reachable from a road.</summary>
    public class Reach
    {
        public string Id, Kind, Tag;
        public bool Reachable;
        /// <summary>The length of the path from the road, m (NaN when it isn't reachable).</summary>
        public double PathM = double.NaN;
    }

    /// <summary>
    /// The ground of the plant on a grid, for the paths of the trucks and cranes: the cells a vehicle can stand on (clear
    /// of the items and the buildings by half its width, and not on a fence or a wall unless a road crosses it) and the
    /// cells of the roads. Built once for the plant and used by
    /// the laydown areas, the access and the crane pads.
    /// </summary>
    public class GroundGrid
    {
        public double X0, Y0, Cell;
        public int Nx, Ny;
        /// <summary>A vehicle can stand there.</summary>
        public bool[] Free;
        /// <summary>A road of the site.</summary>
        public bool[] Road;
        /// <summary>The site has roads; without them the edge of the grid counts as the way in.</summary>
        public bool HasRoads;
        /// <summary>The boxes on the ground, mm {x0, y0, x1, y1}: items lower than 2.5 m off the ground and the buildings.</summary>
        public List<double[]> Boxes = new List<double[]>();
        /// <summary>The site the grid counts: the flowsheet's, and the one the 3D window draws until the user adopts it.</summary>
        public List<SiteObject> Site = new List<SiteObject>();

        public int Index(int i, int j) => j * Nx + i;
        public double Xc(int i) => X0 + (i + 0.5) * Cell;
        public double Yc(int j) => Y0 + (j + 0.5) * Cell;
        public int I(double x) => Math.Max(0, Math.Min(Nx - 1, (int)Math.Floor((x - X0) / Cell)));
        public int J(double y) => Math.Max(0, Math.Min(Ny - 1, (int)Math.Floor((y - Y0) / Cell)));

        /// <summary>
        /// The grid round the plant, 30 m beyond it, 1 m cells; a vehicle of the given width, m. The objects of
        /// <paramref name="extra"/> count as part of the site: the site the 3D window draws until the user adopts it.
        /// </summary>
        public static GroundGrid Build(PlantModel model, IFlowsheet fs, double vehicleWidthM = 3, List<SiteObject> extra = null)
        {
            var g = new GroundGrid { Cell = 1000 };
            var ext = SitePlan.PlantExtents(model);
            double x0 = ext[0] - 30000, y0 = ext[1] - 30000, x1 = ext[2] + 30000, y1 = ext[3] + 30000;
            var site = fs != null ? SitePlan.Load(fs) : new List<SiteObject>();
            if (extra != null) site.AddRange(extra);
            g.Site = site;
            foreach (var o in site.Where(SitePlan.IsRoad))
            {
                var b = o.Bounds();
                x0 = Math.Min(x0, b[0] - 5000); y0 = Math.Min(y0, b[1] - 5000);
                x1 = Math.Max(x1, b[2] + 5000); y1 = Math.Max(y1, b[3] + 5000);
            }
            // a site far bigger than the plant: keep the grid to 400 m a side
            if (x1 - x0 > 400000) { var c = (x0 + x1) / 2; x0 = c - 200000; x1 = c + 200000; }
            if (y1 - y0 > 400000) { var c = (y0 + y1) / 2; y0 = c - 200000; y1 = c + 200000; }
            g.X0 = x0; g.Y0 = y0;
            g.Nx = (int)Math.Ceiling((x1 - x0) / g.Cell);
            g.Ny = (int)Math.Ceiling((y1 - y0) / g.Cell);
            g.Free = Enumerable.Repeat(true, g.Nx * g.Ny).ToArray();
            g.Road = new bool[g.Nx * g.Ny];
            foreach (var kv in ClashCheck.Solids(model))
                foreach (var p in kv.Value)
                {
                    var b = ClashCheck.Bounds(new List<Primitive> { p });
                    if (b.Item1.Z > 2500) continue;
                    if (Math.Min(b.Item2.X - b.Item1.X, b.Item2.Y - b.Item1.Y) < 60) continue;
                    g.Boxes.Add(new[] { b.Item1.X, b.Item1.Y, b.Item2.X, b.Item2.Y });
                }
            foreach (var o in site.Where(SitePlan.IsBlock))
            {
                var b = o.Bounds();
                g.Boxes.Add(new[] { b[0], b[1], b[2], b[3] });
            }
            var half = vehicleWidthM * 1000 / 2;
            foreach (var b in g.Boxes)
                for (var j = g.J(b[1] - half); j <= g.J(b[3] + half); j++)
                    for (var i = g.I(b[0] - half); i <= g.I(b[2] + half); i++)
                        g.Free[g.Index(i, j)] = false;
            // a fence or a wall stops a vehicle too, except where a road crosses it (the gate)
            foreach (var o in site.Where(x => x.Shape == Viewer3D.SiteCatalog.Shape.Line && (x.Kind == "fence" || x.Kind == "wall")))
            {
                // 1.5 m wide, so that the band covers the centre of a cell all along it on a 1 m grid
                var band = SitePlan.Band(o.Points, 1500);
                var bb = o.Bounds();
                for (var j = g.J(bb[1] - 1500); j <= g.J(bb[3] + 1500); j++)
                    for (var i = g.I(bb[0] - 1500); i <= g.I(bb[2] + 1500); i++)
                        if (SitePlan.Contains(band, g.Xc(i), g.Yc(j))) g.Free[g.Index(i, j)] = false;
            }
            foreach (var o in site.Where(SitePlan.IsRoad))
            {
                g.HasRoads = true;
                var band = o.Outline();
                var bb = o.Bounds();
                for (var j = g.J(bb[1]); j <= g.J(bb[3]); j++)
                    for (var i = g.I(bb[0]); i <= g.I(bb[2]); i++)
                        if (SitePlan.Contains(band, g.Xc(i), g.Yc(j)))
                        {
                            g.Road[g.Index(i, j)] = true;
                            g.Free[g.Index(i, j)] = true;
                        }
            }
            return g;
        }

        /// <summary>The distance along free cells from the nearest road (or the edge of the grid), m; NaN where a vehicle doesn't get.</summary>
        public double[] DistanceFromRoad()
        {
            var d = Enumerable.Repeat(double.NaN, Nx * Ny).ToArray();
            var q = new Queue<int>();
            for (var j = 0; j < Ny; j++)
                for (var i = 0; i < Nx; i++)
                {
                    var k = Index(i, j);
                    var start = HasRoads ? Road[k] : (Free[k] && (i == 0 || j == 0 || i == Nx - 1 || j == Ny - 1));
                    if (start) { d[k] = 0; q.Enqueue(k); }
                }
            while (q.Count > 0)
            {
                var k = q.Dequeue();
                int i = k % Nx, j = k / Nx;
                foreach (var n in new[] { new[] { i + 1, j }, new[] { i - 1, j }, new[] { i, j + 1 }, new[] { i, j - 1 } })
                {
                    if (n[0] < 0 || n[1] < 0 || n[0] >= Nx || n[1] >= Ny) continue;
                    var m = Index(n[0], n[1]);
                    if (!Free[m] || !double.IsNaN(d[m])) continue;
                    d[m] = d[k] + Cell / 1000;
                    q.Enqueue(m);
                }
            }
            return d;
        }

        /// <summary>
        /// The shortest distance from the road to a place on the plan (x0, y0, x1, y1, mm): the nearest reached cell on its
        /// outline or round it within one cell, m; NaN when a vehicle doesn't get there.
        /// </summary>
        public double ReachOf(double[] distance, double[] box)
        {
            var best = double.NaN;
            for (var j = J(box[1]) - 2; j <= J(box[3]) + 2; j++)
                for (var i = I(box[0]) - 2; i <= I(box[2]) + 2; i++)
                {
                    if (i < 0 || j < 0 || i >= Nx || j >= Ny) continue;
                    var v = distance[Index(i, j)];
                    if (!double.IsNaN(v) && (double.IsNaN(best) || v < best)) best = v;
                }
            return best;
        }

        /// <summary>Whether a box of the plan (mm) stands only on free ground (a laydown, a crane pad).</summary>
        public bool Clear(double[] box)
        {
            foreach (var b in Boxes)
                if (Math.Min(box[2], b[2]) > Math.Max(box[0], b[0]) && Math.Min(box[3], b[3]) > Math.Max(box[1], b[1])) return false;
            return true;
        }
    }

    /// <summary>
    /// The laydown areas of the plant and the access of the vehicles: DWSIM proposes a laydown area beside each group of
    /// equipment, large enough for its largest piece to come out, and checks that each drop zone, bundle, laydown area and
    /// crane pad can be reached from a road of the site by a vehicle 3 m wide.
    /// </summary>
    public static class MaintenanceAccess
    {
        /// <summary>The groups of equipment: items closer than 15 m on the plan go together.</summary>
        public static List<List<EquipmentItem>> Groups(PlantModel model, IFlowsheet fs)
        {
            var solids = ClashCheck.Solids(model).Where(kv => SpacingCheck.ClassOf(kv.Key, fs) != null && kv.Value.Count > 0).ToList();
            var boxes = solids.Select(kv => ClashCheck.Bounds(kv.Value)).ToList();
            var parent = Enumerable.Range(0, solids.Count).ToArray();
            Func<int, int> root = null;
            root = k => parent[k] == k ? k : (parent[k] = root(parent[k]));
            for (var a = 0; a < solids.Count; a++)
                for (var b = a + 1; b < solids.Count; b++)
                {
                    double dx = Math.Max(0, Math.Max(boxes[b].Item1.X - boxes[a].Item2.X, boxes[a].Item1.X - boxes[b].Item2.X));
                    double dy = Math.Max(0, Math.Max(boxes[b].Item1.Y - boxes[a].Item2.Y, boxes[a].Item1.Y - boxes[b].Item2.Y));
                    if (Math.Sqrt(dx * dx + dy * dy) < 15000) parent[root(a)] = root(b);
                }
            return Enumerable.Range(0, solids.Count).GroupBy(root).Select(g => g.Select(k => solids[k].Key).ToList()).ToList();
        }

        /// <summary>
        /// The laydown areas: the user's, else one proposed beside each group, the size of its largest envelope plus 2 m
        /// (at least 6 x 6 m), on the first clear side of the group.
        /// </summary>
        public static List<Laydown> Laydowns(PlantModel model, IFlowsheet fs, List<MaintenanceEnvelope> envelopes, GroundGrid grid, MaintenanceSettings s)
        {
            var list = new List<Laydown>();
            var solids = ClashCheck.Solids(model);
            var n = 0;
            foreach (var group in Groups(model, fs))
            {
                n++;
                var id = "laydown-" + n;
                var set = s.Of(id, false);
                if (set != null && set.Off) continue;
                var tags = group.Select(e => e.Tag ?? e.Name).ToList();
                var parts = group.SelectMany(e => solids[e]).ToList();
                var gb = ClashCheck.Bounds(parts);
                double[] user;
                if (s.Laydowns.TryGetValue(id, out user) && user != null && user.Length == 4)
                {
                    list.Add(new Laydown { Id = id, Box = user, Items = tags, User = true });
                    continue;
                }
                var names = new HashSet<string>(group.Select(e => e.Name));
                var biggest = envelopes.Where(e => names.Contains(e.Item)).Select(e => Math.Max(e.Box[3] - e.Box[0], e.Box[4] - e.Box[1])).DefaultIfEmpty(0).Max();
                var length = Math.Max(6000, biggest + 2000);
                var width = 6000.0;
                double[] best = null;
                foreach (var d in new[] { new[] { 0, -1 }, new[] { 1, 0 }, new[] { 0, 1 }, new[] { -1, 0 } })
                {
                    double[] box;
                    double cx = (gb.Item1.X + gb.Item2.X) / 2, cy = (gb.Item1.Y + gb.Item2.Y) / 2;
                    const double gap = 3000;
                    if (d[1] != 0)
                    {
                        var y = d[1] < 0 ? gb.Item1.Y - gap - width : gb.Item2.Y + gap;
                        box = new[] { cx - length / 2, y, cx + length / 2, y + width };
                    }
                    else
                    {
                        var x = d[0] < 0 ? gb.Item1.X - gap - width : gb.Item2.X + gap;
                        box = new[] { x, cy - length / 2, x + width, cy + length / 2 };
                    }
                    if (grid.Clear(box)) { best = box; break; }
                }
                if (best != null) list.Add(new Laydown { Id = id, Box = best, Items = tags });
            }
            return list;
        }

        /// <summary>The access of each place of the maintenance that a vehicle has to reach: drop zones, bundles and laydown areas.</summary>
        public static List<Reach> Check(GroundGrid grid, List<MaintenanceEnvelope> envelopes, List<Laydown> laydowns)
        {
            var dist = grid.DistanceFromRoad();
            var list = new List<Reach>();
            foreach (var e in envelopes.Where(x => x.Kind == "drop" || x.Kind == "internals" || x.Kind == "catalyst" || x.Kind == "bundle"))
            {
                var m = grid.ReachOf(dist, new[] { e.Box[0], e.Box[1], e.Box[3], e.Box[4] });
                list.Add(new Reach { Id = e.Id, Kind = e.Kind, Tag = e.Tag, Reachable = !double.IsNaN(m), PathM = m });
            }
            foreach (var l in laydowns)
            {
                var m = grid.ReachOf(dist, l.Box);
                list.Add(new Reach { Id = l.Id, Kind = "laydown", Tag = string.Join(", ", l.Items), Reachable = !double.IsNaN(m), PathM = m });
            }
            return list;
        }
    }
}
