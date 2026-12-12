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

namespace DWSIM.Extensions.SolidCraft.Viewer3D.ModelImport
{
    /// <summary>
    /// Finds the platforms, ladders and stairways of an imported plant model in the index of its islands (their boxes,
    /// shapes and the classes or names the file gives their parts), for the user to review. The access it finds is only
    /// data over the model's steel (<see cref="AccessLayout"/> items with source "model" and Drawn false):
    /// <list type="bullet">
    /// <item>A platform: thin horizontal plates (at most 0.12 m thick, at least 0.6 m² in plan, and a surface that a
    /// plate lying flat has, which leaves out the upright bands of a toe board) higher than 0.5 m above the ground; plates at one height that touch make one platform with an outline for each. A plate that is round in
    /// plan (a ring round a vessel) gets a round outline.</item>
    /// <item>Its guard: thin horizontal bars along its edges 0.9 to 1.25 m above it (the handrail) and 0.35 to 0.75 m
    /// above it (the knee rail), thin upright plates 0.07 to 0.25 m tall at its edges (the toe board), or a part of
    /// class IfcRailing beside it.</item>
    /// <item>A ladder: two thin upright bars at least 1.2 m tall, 0.3 to 0.65 m apart, with three rungs or more between
    /// them; it has a cage when pieces stand round its climber's side higher than 2 m.</item>
    /// <item>A stairway: two inclined bars (stringers, 20 to 50 degrees, at most 15 m long) side by side 0.5 to 1.3 m apart
    /// with three treads or more between them, or a part of class IfcStair or IfcStairFlight; its head is the end next to
    /// a platform at its top. A flight rises 0.5 to 8 m at a slope from 20 to 70 degrees.</item>
    /// </list>
    /// The names of the file's tree help where the shapes alone don't: a branch named ESCADA or STAIR is a stairway
    /// (from its box, the head beside a platform), MARINHEIRO or LADDER a ladder (GAIOLA or CAGE gives it a cage), and
    /// GCORPO, GUARDA, HANDRAIL or RAILING a guard, RODAPE or TOE a toe board. The islands of groups the segmentation or the user gave the role
    /// equipment or piping are left out.
    /// </summary>
    public static class AccessRecognition
    {
        const double PlateThick = 0.12, MinPlateArea = 0.6, MinDeckHeight = 0.5, Bar = 0.1;

        sealed class Piece
        {
            public Island Island;
            public double[] Min, Max;
            public string Role, Name;
            /// <summary>The path of its part in the file's tree, upper case ("" without a tree).</summary>
            public string Path = "";
            public string Group;
            public double Dx => Max[0] - Min[0];
            public double Dy => Max[1] - Min[1];
            public double Dz => Max[2] - Min[2];
            public double Cx => (Min[0] + Max[0]) / 2;
            public double Cy => (Min[1] + Max[1]) / 2;
            public double Cz => (Min[2] + Max[2]) / 2;
        }

        /// <summary>
        /// The access of an imported model: <paramref name="index"/> is its cache index (islands with shapes, part
        /// classes and names), <paramref name="groups"/> its groups (or null), <paramref name="ground"/> the height of the
        /// ground, m. Lengths of the result in mm, as <see cref="AccessLayout"/> keeps them.
        /// </summary>
        public static AccessLayout Recognize(ModelImportResult index, IList<ModelGroup> groups, double ground = 0,
            Func<IEnumerable<int>, IDictionary<int, List<double[]>>> vertices = null)
        {
            var found = new AccessLayout();
            if (index?.Islands == null) return found;
            var groupOf = new Dictionary<int, ModelGroup>();
            foreach (var g in groups ?? new List<ModelGroup>())
                foreach (var i in g.Islands ?? new List<int>())
                    groupOf[i] = g;
            var pieces = new List<Piece>();
            foreach (var isl in index.Islands)
            {
                if (isl?.Min == null || isl.Max == null) continue;
                ModelGroup g;
                groupOf.TryGetValue(isl.Index, out g);
                if (g != null && (g.Role == "equipment" || g.Role == "piping" || g.Role == "hidden")) continue;
                pieces.Add(new Piece
                {
                    Island = isl, Min = isl.Min, Max = isl.Max, Group = g?.Id,
                    Role = isl.Part >= 0 && isl.Part < index.PartRoles.Count ? (index.PartRoles[isl.Part] ?? "") : "",
                    Name = isl.Part >= 0 && isl.Part < index.PartNames.Count ? (index.PartNames[isl.Part] ?? "") : "",
                    Path = (isl.Part >= 0 && isl.Part < index.PartPaths.Count && index.PartPaths[isl.Part] != null
                        ? string.Join("/", index.PartPaths[isl.Part]) : (isl.Part >= 0 && isl.Part < index.PartNames.Count ? index.PartNames[isl.Part] ?? "" : "")).ToUpperInvariant()
                });
            }

            var decks = Decks(pieces, ground, found, vertices);
            Guards(pieces, decks);
            Ladders(pieces, decks, ground, found);
            Stairs(pieces, decks, ground, found);
            foreach (var d in decks) found.Decks.Add(d.Saved);
            return found;
        }

        /// <summary>
        /// The platforms of a point cloud whose plant was looked for (<see cref="PointCloud.CloudExtract"/>): its level
        /// planes higher than 0.5 m above its ground, put in the plant by the cloud's placement; level planes at one height
        /// that touch make one platform. A cloud doesn't show the guard of a platform, nor its ladders and stairways: the
        /// user ticks the guard and draws the ways up. The ids follow the cloud and the plane ("cloud-deck-id-n").
        /// </summary>
        public static AccessLayout FromCloud(PointCloud.CloudExtraction x, PointCloud.CloudReference cloud)
        {
            var found = new AccessLayout();
            if (x?.Planes == null || cloud == null) return found;
            var place = x.Placement(cloud.Place);
            Func<double[], double[]> plant = q => PointCloud.CloudScene.ToPlant(place, q[0], q[1], q[2]);
            var ground = x.Ground?.Point != null ? plant(x.Ground.Point)[2] : 0;
            var a = place.Rotation * Math.PI / 180;
            double ca = Math.Cos(a), sa = Math.Sin(a);
            var rects = new List<Tuple<int, double, List<double[]>, double[], double[]>>();
            for (var i = 0; i < x.Planes.Count; i++)
            {
                var pl = x.Planes[i];
                if (pl?.Kind != "platform" || pl.Point == null || pl.U == null || pl.Half == null) continue;
                var c = plant(pl.Point);
                if (c[2] - ground < MinDeckHeight) continue;
                // the long side turned with the cloud, and the short one across it
                double ux = ca * pl.U[0] - sa * pl.U[1], uy = sa * pl.U[0] + ca * pl.U[1];
                var n = Math.Sqrt(ux * ux + uy * uy);
                if (n < 1e-9) continue;
                ux /= n;
                uy /= n;
                double hl = pl.Half[0] * place.Scale, hw = pl.Half[1] * place.Scale;
                var poly = new List<double[]>();
                foreach (var k in new[] { new[] { -1, -1 }, new[] { 1, -1 }, new[] { 1, 1 }, new[] { -1, 1 } })
                    poly.Add(new[] { c[0] + k[0] * hl * ux - k[1] * hw * uy, c[1] + k[0] * hl * uy + k[1] * hw * ux });
                rects.Add(Tuple.Create(i, c[2], poly, new[] { poly.Min(q => q[0]), poly.Min(q => q[1]) }, new[] { poly.Max(q => q[0]), poly.Max(q => q[1]) }));
            }
            var parent = Enumerable.Range(0, rects.Count).ToArray();
            Func<int, int> root = null;
            root = k => parent[k] == k ? k : (parent[k] = root(parent[k]));
            for (var i = 0; i < rects.Count; i++)
                for (var j = i + 1; j < rects.Count; j++)
                {
                    var r1 = rects[i];
                    var r2 = rects[j];
                    if (Math.Abs(r1.Item2 - r2.Item2) > 0.08) continue;
                    var gx = Math.Max(r1.Item4[0], r2.Item4[0]) - Math.Min(r1.Item5[0], r2.Item5[0]);
                    var gy = Math.Max(r1.Item4[1], r2.Item4[1]) - Math.Min(r1.Item5[1], r2.Item5[1]);
                    if (gx <= 0.2 && gy <= 0.2) parent[root(i)] = root(j);
                }
            foreach (var g in Enumerable.Range(0, rects.Count).GroupBy(root))
            {
                var members = g.Select(k => rects[k]).OrderBy(r => r.Item1).ToList();
                found.Decks.Add(new AccessLayout.Deck
                {
                    Id = "cloud-deck-" + cloud.Id + "-" + members[0].Item1.ToString(CultureInfo.InvariantCulture), Source = PlantAccess.Cloud, Drawn = false,
                    Top = Math.Round(members.Max(r => r.Item2) * 1000), Poly = Mm(members[0].Item3),
                    More = members.Count > 1 ? members.Skip(1).Select(r => Mm(r.Item3)).ToList() : null,
                    Handrail = false, KneeRail = false, ToeBoard = false
                });
            }
            return found;
        }

        // --- platforms -----------------------------------------------------------------------------------

        sealed class Deck
        {
            public AccessLayout.Deck Saved;
            public List<List<double[]>> Polys = new List<List<double[]>>();
            public double Top;
        }

        static bool IsPlate(Piece p, double ground) =>
            p.Dz <= PlateThick && p.Max[2] - ground >= MinDeckHeight && Math.Min(p.Dx, p.Dy) >= 0.5 && Area(p) >= MinPlateArea
            && !p.Role.Contains("RAILING") && !p.Role.Contains("STAIR") && !Named(p, LadderWords) && !Named(p, GuardWords) && !Named(p, ToeWords)
            // a plate lying flat has its two faces: a surface of twice its area in plan, or near it
            && (p.Island.Area <= 0 || p.Island.Area >= 1.0 * Area(p));

        static readonly string[] StairWords = { "ESCADA", "STAIR" }, LadderWords = { "MARINHEIRO", "LADDER" },
            CageWords = { "GAIOLA", "CAGE" }, GuardWords = { "GCORPO", "GUARDA", "HANDRAIL", "RAILING" }, ToeWords = { "RODAPE", "TOE" };

        static bool Named(Piece p, string[] words) => words.Any(w => p.Path.Contains(w));

        /// <summary>The node of the path that carries one of the words (ESCADA_V-100), or null.</summary>
        static string Node(Piece p, string[] words)
        {
            foreach (var part in p.Path.Split('/'))
                if (words.Any(w => part.Contains(w))) return part;
            return null;
        }

        /// <summary>The area of a plate in plan, m², from its shape when it has one, else from its box.</summary>
        static double Area(Piece p)
        {
            var s = p.Island.Shape;
            if (s != null && s.Extents != null && s.Extents.Length >= 2 && Math.Abs(s.Axis[2]) < 0.5) return s.Extents[0] * s.Extents[1];
            return p.Dx * p.Dy;
        }

        /// <summary>
        /// The outline of a plate in plan, m: the convex hull of its top face when its vertices are known (an arc of
        /// grating round a vessel), else a rectangle along its own axes, or a circle when it is round.
        /// </summary>
        static List<double[]> Outline(Piece p, IDictionary<int, List<double[]>> verts)
        {
            List<double[]> vs;
            if (verts != null && verts.TryGetValue(p.Island.Index, out vs) && vs.Count >= 3)
            {
                var top = vs.Max(v => v[2]);
                var hull = Hull(vs.Where(v => v[2] >= top - 0.03).Select(v => new[] { v[0], v[1] }).ToList());
                if (hull.Count >= 3) return hull;
            }
            var s = p.Island.Shape;
            double cx = p.Cx, cy = p.Cy;
            double l = p.Dx, w = p.Dy, ux = 1, uy = 0;
            if (s != null && s.Extents != null && s.Extents.Length >= 2 && Math.Abs(s.Axis[2]) < 0.5)
            {
                var n = Math.Sqrt(s.Axis[0] * s.Axis[0] + s.Axis[1] * s.Axis[1]);
                if (n > 1e-6)
                {
                    ux = s.Axis[0] / n;
                    uy = s.Axis[1] / n;
                    l = s.Extents[0];
                    w = s.Extents[1];
                }
            }
            // a plate whose surface is less than its rectangle's is round (a ring round a vessel, a disk)
            var round = Math.Abs(l - w) < 0.12 * Math.Max(l, w) && p.Island.Area > 0 && p.Island.Area < 0.88 * 2 * l * w;
            var pts = new List<double[]>();
            if (round)
            {
                var r = Math.Max(l, w) / 2;
                for (var k = 0; k < 16; k++)
                {
                    var a = 2 * Math.PI * k / 16;
                    pts.Add(new[] { cx + r * Math.Cos(a), cy + r * Math.Sin(a) });
                }
                return pts;
            }
            double vx = -uy, vy = ux;
            foreach (var c in new[] { new[] { -1, -1 }, new[] { 1, -1 }, new[] { 1, 1 }, new[] { -1, 1 } })
                pts.Add(new[] { cx + c[0] * l / 2 * ux + c[1] * w / 2 * vx, cy + c[0] * l / 2 * uy + c[1] * w / 2 * vy });
            return pts;
        }

        /// <summary>The convex hull of points in plan (Andrew's monotone chain), counter-clockwise.</summary>
        static List<double[]> Hull(List<double[]> pts)
        {
            var p = pts.OrderBy(q => q[0]).ThenBy(q => q[1]).ToList();
            if (p.Count < 3) return p;
            Func<double[], double[], double[], double> cross = (o, a, b) => (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]);
            var h = new List<double[]>();
            foreach (var q in p)
            {
                while (h.Count >= 2 && cross(h[h.Count - 2], h[h.Count - 1], q) <= 1e-9) h.RemoveAt(h.Count - 1);
                h.Add(q);
            }
            var lower = h.Count + 1;
            for (var i = p.Count - 2; i >= 0; i--)
            {
                while (h.Count >= lower && cross(h[h.Count - 2], h[h.Count - 1], p[i]) <= 1e-9) h.RemoveAt(h.Count - 1);
                h.Add(p[i]);
            }
            h.RemoveAt(h.Count - 1);
            return h;
        }

        /// <summary>
        /// Reads the vertices of some islands from the cache of a model (model.glb, one node "island_N" each, Y up), in the
        /// plant frame, m: what <see cref="Recognize"/> takes to outline the plates by their own shape.
        /// </summary>
        public static Func<IEnumerable<int>, IDictionary<int, List<double[]>>> FromCache(ModelReference r) => wanted =>
        {
            var result = new Dictionary<int, List<double[]>>();
            var set = new HashSet<int>(wanted);
            if (set.Count == 0) return result;
            try
            {
                var path = ModelImporter.IslandsPathOf(r);
                if (!System.IO.File.Exists(path)) return result;
                var m = ModelImporter.Read(path);
                foreach (var part in m.Parts)
                {
                    var name = part.Name ?? "";
                    var hash = name.IndexOf('#');
                    if (hash >= 0) name = name.Substring(0, hash);
                    int i;
                    if (!name.StartsWith("island_") || !int.TryParse(name.Substring(7), NumberStyles.Integer, CultureInfo.InvariantCulture, out i) || !set.Contains(i)) continue;
                    List<double[]> list;
                    if (!result.TryGetValue(i, out list)) result[i] = list = new List<double[]>();
                    for (var k = 0; k + 2 < part.Positions.Length; k += 3)
                        list.Add(new double[] { part.Positions[k], -part.Positions[k + 2], part.Positions[k + 1] });
                }
            }
            catch (Exception) { }
            return result;
        };

        static List<Deck> Decks(List<Piece> pieces, double ground, AccessLayout found, Func<IEnumerable<int>, IDictionary<int, List<double[]>>> vertices)
        {
            var plates = pieces.Where(p => IsPlate(p, ground)).ToList();
            var verts = vertices?.Invoke(plates.Select(p => p.Island.Index));
            // plates at one height that touch are one platform
            var parent = Enumerable.Range(0, plates.Count).ToArray();
            Func<int, int> root = null;
            root = i => parent[i] == i ? i : (parent[i] = root(parent[i]));
            for (var i = 0; i < plates.Count; i++)
                for (var j = i + 1; j < plates.Count; j++)
                {
                    var a = plates[i];
                    var b = plates[j];
                    if (Math.Abs(a.Max[2] - b.Max[2]) > 0.05) continue;
                    var gapX = Math.Max(a.Min[0], b.Min[0]) - Math.Min(a.Max[0], b.Max[0]);
                    var gapY = Math.Max(a.Min[1], b.Min[1]) - Math.Min(a.Max[1], b.Max[1]);
                    if (gapX <= 0.15 && gapY <= 0.15) parent[root(i)] = root(j);
                }
            var decks = new List<Deck>();
            var n = 0;
            foreach (var cluster in Enumerable.Range(0, plates.Count).GroupBy(root))
            {
                var members = cluster.Select(i => plates[i]).OrderByDescending(Area).ToList();
                var d = new Deck { Top = members.Max(p => p.Max[2]) };
                foreach (var p in members) d.Polys.Add(Outline(p, verts));
                n++;
                d.Saved = new AccessLayout.Deck
                {
                    // the id follows its largest plate, so that a review made again finds the same platform
                    Id = "model-deck-" + members[0].Island.Index.ToString(CultureInfo.InvariantCulture), Source = PlantAccess.Model, Drawn = false,
                    Top = Math.Round(d.Top * 1000), Group = members.Select(p => p.Group).FirstOrDefault(g => g != null),
                    Poly = Mm(d.Polys[0]), More = d.Polys.Count > 1 ? d.Polys.Skip(1).Select(Mm).ToList() : null,
                    Handrail = false, KneeRail = false, ToeBoard = false
                };
                decks.Add(d);
            }
            return decks;
        }

        static List<double[]> Mm(List<double[]> poly) => poly.Select(q => new[] { Math.Round(q[0] * 1000), Math.Round(q[1] * 1000) }).ToList();

        /// <summary>How far a point in plan lies from the edges of a platform, m.</summary>
        static double EdgeDistance(Deck d, double x, double y)
        {
            var best = double.MaxValue;
            foreach (var poly in d.Polys)
                for (var i = 0; i < poly.Count; i++)
                    best = Math.Min(best, Segment(x, y, poly[i], poly[(i + 1) % poly.Count]));
            return best;
        }

        static bool InsideDeck(Deck d, double x, double y) =>
            d.Polys.Any(p => PlantAccess.Inside(p.Select(q => new Vec3(q[0], q[1], 0)).ToList(), x, y));

        static double Segment(double px, double py, double[] a, double[] b)
        {
            double vx = b[0] - a[0], vy = b[1] - a[1];
            var l2 = vx * vx + vy * vy;
            var t = l2 > 0 ? Math.Max(0, Math.Min(1, ((px - a[0]) * vx + (py - a[1]) * vy) / l2)) : 0;
            double ex = a[0] + t * vx - px, ey = a[1] + t * vy - py;
            return Math.Sqrt(ex * ex + ey * ey);
        }

        // --- guards --------------------------------------------------------------------------------------

        static bool HorizontalBar(Piece p) => p.Dz <= Bar && Math.Min(p.Dx, p.Dy) <= Bar && Math.Max(p.Dx, p.Dy) >= 0.4;

        static void Guards(List<Piece> pieces, List<Deck> decks)
        {
            foreach (var d in decks)
            {
                foreach (var p in pieces)
                {
                    var near = EdgeDistance(d, p.Cx, p.Cy) <= 0.3;
                    if (!near) continue;
                    var above = p.Cz - d.Top;
                    if ((p.Role.Contains("RAILING") || Named(p, GuardWords)) && above > 0.6 && above < 1.4) d.Saved.Handrail = true;
                    if (HorizontalBar(p))
                    {
                        if (above >= 0.9 && above <= 1.25) d.Saved.Handrail = true;
                        else if (above >= 0.35 && above <= 0.75) d.Saved.KneeRail = true;
                    }
                    if (Named(p, ToeWords) && p.Min[2] >= d.Top - 0.1 && p.Min[2] <= d.Top + 0.15) d.Saved.ToeBoard = true;
                    // a toe board: a thin upright plate at the edge, standing on the deck
                    if (p.Dz >= 0.07 && p.Dz <= 0.25 && Math.Min(p.Dx, p.Dy) <= 0.03 && Math.Max(p.Dx, p.Dy) >= 0.3 && Math.Abs(p.Min[2] - d.Top) <= 0.06)
                        d.Saved.ToeBoard = true;
                }
            }
        }

        // --- ladders -------------------------------------------------------------------------------------

        static bool UprightBar(Piece p) => p.Dx <= Bar && p.Dy <= Bar && p.Dz >= 1.2;

        static void Ladders(List<Piece> pieces, List<Deck> decks, double ground, AccessLayout found)
        {
            var used = new HashSet<Piece>();
            var n = 0;
            // the branches of the tree named as a ladder, those within a ladder's width of each other taken together: one ladder each, from its box
            var named = pieces.Where(p => Named(p, LadderWords) && !Named(p, StairWords)).GroupBy(p => Node(p, LadderWords)).Select(g => g.ToList()).ToList();
            var joined = true;
            while (joined)
            {
                joined = false;
                for (var i = 0; i < named.Count && !joined; i++)
                    for (var j = i + 1; j < named.Count && !joined; j++)
                    {
                        var a = named[i];
                        var b = named[j];
                        var gx = Math.Max(a.Min(p => p.Min[0]), b.Min(p => p.Min[0])) - Math.Min(a.Max(p => p.Max[0]), b.Max(p => p.Max[0]));
                        var gy = Math.Max(a.Min(p => p.Min[1]), b.Min(p => p.Min[1])) - Math.Min(a.Max(p => p.Max[1]), b.Max(p => p.Max[1]));
                        var gz = Math.Max(a.Min(p => p.Min[2]), b.Min(p => p.Min[2])) - Math.Min(a.Max(p => p.Max[2]), b.Max(p => p.Max[2]));
                        if (gx <= 0.7 && gy <= 0.7 && gz <= 0.3)
                        {
                            a.AddRange(b);
                            named.RemoveAt(j);
                            joined = true;
                        }
                    }
            }
            foreach (var ps in named)
            {
                double x0 = ps.Min(p => p.Min[0]), x1 = ps.Max(p => p.Max[0]), y0 = ps.Min(p => p.Min[1]), y1 = ps.Max(p => p.Max[1]);
                double lo = ps.Min(p => p.Min[2]), hi = ps.Max(p => p.Max[2]);
                if (hi - lo < 1.0) continue;
                foreach (var p in ps) used.Add(p);
                double mx = (x0 + x1) / 2, my = (y0 + y1) / 2;
                var landing = decks.Where(d => d.Top > lo + 0.3 && d.Top <= hi + 0.1 && EdgeDistance(d, mx, my) <= 1.0).OrderByDescending(d => d.Top).FirstOrDefault();
                // the climber's side: away from the platform, else along the thinner side of the box
                double ox, oy;
                if (landing != null)
                {
                    var c = landing.Polys[0];
                    double cx = c.Average(q => q[0]), cy = c.Average(q => q[1]);
                    if (Math.Abs(mx - cx) * (y1 - y0) > Math.Abs(my - cy) * (x1 - x0)) { ox = Math.Sign(mx - cx); oy = 0; }
                    else { ox = 0; oy = Math.Sign(my - cy); }
                    if (ox == 0 && oy == 0) oy = -1;
                }
                else if (x1 - x0 < y1 - y0) { ox = 1; oy = 0; }
                else { ox = 0; oy = 1; }
                n++;
                found.Ladders.Add(new AccessLayout.Ladder
                {
                    Id = "model-ladder-" + ps.Min(p => p.Island.Index).ToString(CultureInfo.InvariantCulture), Source = PlantAccess.Model, Drawn = false,
                    Foot = new[] { Math.Round(mx * 1000), Math.Round(my * 1000), Math.Round(Math.Max(lo, ground) * 1000) },
                    Top = Math.Round((landing != null ? landing.Top : hi) * 1000), Out = new[] { ox, oy },
                    Cage = ps.Any(p => Named(p, CageWords)) || Math.Min(x1 - x0, y1 - y0) > 0.5 || CageRound(pieces, ps, mx, my, ox, oy, lo, hi), Group = ps[0].Group
                });
            }
            var rails = pieces.Where(p => UprightBar(p) && !used.Contains(p)).ToList();
            for (var i = 0; i < rails.Count; i++)
            {
                if (used.Contains(rails[i])) continue;
                for (var j = i + 1; j < rails.Count; j++)
                {
                    var a = rails[i];
                    var b = rails[j];
                    if (used.Contains(b)) continue;
                    var gap = Math.Sqrt((a.Cx - b.Cx) * (a.Cx - b.Cx) + (a.Cy - b.Cy) * (a.Cy - b.Cy));
                    if (gap < 0.3 || gap > 0.65) continue;
                    var overlap = Math.Min(a.Max[2], b.Max[2]) - Math.Max(a.Min[2], b.Min[2]);
                    if (overlap < 0.7 * Math.Min(a.Dz, b.Dz)) continue;
                    // the rungs: short horizontal bars between the rails
                    double mx = (a.Cx + b.Cx) / 2, my = (a.Cy + b.Cy) / 2;
                    var rungs = pieces.Count(p => p != a && p != b && p.Dz <= 0.06 && Math.Min(p.Dx, p.Dy) <= 0.06
                        && Math.Max(p.Dx, p.Dy) >= gap - 0.15 && Math.Max(p.Dx, p.Dy) <= gap + 0.15
                        && Math.Sqrt((p.Cx - mx) * (p.Cx - mx) + (p.Cy - my) * (p.Cy - my)) <= 0.1
                        && p.Cz > Math.Max(a.Min[2], b.Min[2]) && p.Cz < Math.Min(a.Max[2], b.Max[2]));
                    if (rungs < 3) continue;
                    used.Add(a);
                    used.Add(b);
                    var foot = Math.Min(a.Min[2], b.Min[2]);
                    var high = Math.Max(a.Max[2], b.Max[2]);
                    // the across of the rails, and the climber's side: away from the platform it climbs to
                    double ax = (b.Cx - a.Cx) / gap, ay = (b.Cy - a.Cy) / gap;
                    double ox = -ay, oy = ax;
                    var landing = decks.Where(d => d.Top > foot + 0.3 && d.Top <= high + 0.1 && EdgeDistance(d, mx, my) <= 0.6).OrderByDescending(d => d.Top).FirstOrDefault();
                    if (landing != null)
                    {
                        // a step to the climber's side leaves the platform
                        if (InsideDeck(landing, mx - ox * 0.3, my - oy * 0.3) == false && InsideDeck(landing, mx + ox * 0.3, my + oy * 0.3)) { ox = -ox; oy = -oy; }
                    }
                    else
                    {
                        // without a platform, the climber stands on the side with less beside it
                        var near1 = pieces.Count(p => Math.Abs(p.Cx - (mx + ox * 0.5)) < 0.4 && Math.Abs(p.Cy - (my + oy * 0.5)) < 0.4);
                        var near2 = pieces.Count(p => Math.Abs(p.Cx - (mx - ox * 0.5)) < 0.4 && Math.Abs(p.Cy - (my - oy * 0.5)) < 0.4);
                        if (near1 > near2) { ox = -ox; oy = -oy; }
                    }
                    var top = landing != null ? landing.Top : high;
                    var cage = CageRound(pieces, new[] { a, b }, mx, my, ox, oy, foot, high);
                    n++;
                    found.Ladders.Add(new AccessLayout.Ladder
                    {
                        Id = "model-ladder-" + Math.Min(a.Island.Index, b.Island.Index).ToString(CultureInfo.InvariantCulture), Source = PlantAccess.Model, Drawn = false,
                        Foot = new[] { Math.Round(mx * 1000), Math.Round(my * 1000), Math.Round(Math.Max(foot, ground) * 1000) },
                        Top = Math.Round(top * 1000), Out = new[] { Math.Round(ox, 3), Math.Round(oy, 3) }, Cage = cage, Group = a.Group ?? b.Group
                    });
                    break;
                }
            }
        }

        /// <summary>Whether pieces stand round a ladder's climber higher than 2 m: four or more on its side within 0.95 m.</summary>
        static bool CageRound(List<Piece> pieces, ICollection<Piece> own, double mx, double my, double ox, double oy, double foot, double high) =>
            pieces.Count(p => !own.Contains(p) && p.Cz > foot + 2.0 && p.Cz < high + 0.2
                && (p.Cx - mx) * ox + (p.Cy - my) * oy > 0.2 && Math.Sqrt((p.Cx - mx) * (p.Cx - mx) + (p.Cy - my) * (p.Cy - my)) < 0.95) >= 4;

        // --- stairways -----------------------------------------------------------------------------------

        static double[] AxisOf(Piece p) => p.Island.Shape?.Axis;

        static bool Stringer(Piece p)
        {
            var ax = AxisOf(p);
            if (ax == null || p.Island.Shape.Length < 1.0 || p.Island.Shape.Length > 15) return false;
            var h = Math.Sqrt(ax[0] * ax[0] + ax[1] * ax[1]);
            var deg = Math.Atan2(Math.Abs(ax[2]), h) * 180 / Math.PI;
            return deg >= 20 && deg <= 50 && (p.Island.Shape.Extents == null || p.Island.Shape.Extents.Length < 2 || p.Island.Shape.Extents[1] <= 0.4);
        }

        static void Stairs(List<Piece> pieces, List<Deck> decks, double ground, AccessLayout found)
        {
            var flights = new List<Tuple<double[], double[], double, string, int>>();
            var stringers = pieces.Where(Stringer).ToList();
            var used = new HashSet<Piece>();
            for (var i = 0; i < stringers.Count; i++)
            {
                if (used.Contains(stringers[i])) continue;
                for (var j = i + 1; j < stringers.Count; j++)
                {
                    var a = stringers[i];
                    var b = stringers[j];
                    if (used.Contains(b)) continue;
                    var aa = AxisOf(a);
                    var bb = AxisOf(b);
                    if (Math.Abs(aa[0] * bb[0] + aa[1] * bb[1] + aa[2] * bb[2]) < 0.97) continue;
                    // their distance across the run, in plan
                    var h = Math.Sqrt(aa[0] * aa[0] + aa[1] * aa[1]);
                    double ux = aa[0] / h, uy = aa[1] / h;
                    var across = Math.Abs((b.Cx - a.Cx) * -uy + (b.Cy - a.Cy) * ux);
                    var along = Math.Abs((b.Cx - a.Cx) * ux + (b.Cy - a.Cy) * uy);
                    if (across < 0.5 || across > 1.3 || along > 0.5 || Math.Abs(a.Cz - b.Cz) > 0.3) continue;
                    double mx = (a.Cx + b.Cx) / 2, my = (a.Cy + b.Cy) / 2;
                    // the treads: flat pieces between the stringers, along the flight
                    var flatHalf = a.Island.Shape.Length * h / 2;
                    var treads = pieces.Count(p => p != a && p != b && p.Dz <= 0.1 && Math.Max(p.Dx, p.Dy) >= across - 0.3
                        && Math.Abs((p.Cx - mx) * -uy + (p.Cy - my) * ux) <= 0.2 && Math.Abs((p.Cx - mx) * ux + (p.Cy - my) * uy) <= flatHalf + 0.2
                        && p.Cz >= Math.Min(a.Min[2], b.Min[2]) - 0.1 && p.Cz <= Math.Max(a.Max[2], b.Max[2]) + 0.1);
                    if (treads < 3) continue;
                    used.Add(a);
                    used.Add(b);
                    double lo = Math.Min(a.Min[2], b.Min[2]), hi = Math.Max(a.Max[2], b.Max[2]);
                    var half = (Math.Max(a.Island.Shape.Length, b.Island.Shape.Length) * h) / 2;
                    // the low end lies where the axis goes down
                    var sgn = aa[2] >= 0 ? 1 : -1;
                    var low = new[] { mx - sgn * ux * half, my - sgn * uy * half, lo };
                    var top = new[] { mx + sgn * ux * half, my + sgn * uy * half, hi };
                    flights.Add(Tuple.Create(low, top, across, a.Group ?? b.Group, Math.Min(a.Island.Index, b.Island.Index)));
                    break;
                }
            }
            // a stair of the file's class or named as one in its tree: its box, its head at the end beside a platform at its top
            foreach (var part in pieces.Where(p => (p.Role.Contains("STAIR") || Named(p, StairWords)) && !Named(p, LadderWords) && !used.Contains(p))
                .GroupBy(p => p.Role.Contains("STAIR") ? "part " + p.Island.Part.ToString(CultureInfo.InvariantCulture) : Node(p, StairWords)))
            {
                var ps = part.ToList();
                double x0 = ps.Min(p => p.Min[0]), x1 = ps.Max(p => p.Max[0]), y0 = ps.Min(p => p.Min[1]), y1 = ps.Max(p => p.Max[1]);
                double lo = ps.Min(p => p.Min[2]), hi = ps.Max(p => p.Max[2]);
                var alongX = x1 - x0 >= y1 - y0;
                double cx = (x0 + x1) / 2, cy = (y0 + y1) / 2;
                var e1 = alongX ? new[] { x0, cy } : new[] { cx, y0 };
                var e2 = alongX ? new[] { x1, cy } : new[] { cx, y1 };
                var deck = decks.Where(d => Math.Abs(d.Top - hi) < 0.4).OrderBy(d => Math.Min(EdgeDistance(d, e1[0], e1[1]), EdgeDistance(d, e2[0], e2[1]))).FirstOrDefault();
                var headIsE2 = deck != null ? EdgeDistance(deck, e2[0], e2[1]) <= EdgeDistance(deck, e1[0], e1[1])
                    : ps.Where(p => alongX ? p.Cx > cx : p.Cy > cy).Select(p => p.Cz).DefaultIfEmpty(lo).Average() > ps.Where(p => alongX ? p.Cx <= cx : p.Cy <= cy).Select(p => p.Cz).DefaultIfEmpty(lo).Average();
                var head = headIsE2 ? e2 : e1;
                var foot = headIsE2 ? e1 : e2;
                var width = alongX ? y1 - y0 : x1 - x0;
                flights.Add(Tuple.Create(new[] { foot[0], foot[1], lo }, new[] { head[0], head[1], hi }, width, ps[0].Group, ps.Min(p => p.Island.Index)));
            }
            var n = 0;
            foreach (var f in flights)
            {
                var rise = f.Item2[2] - f.Item1[2];
                var run = Math.Sqrt((f.Item2[0] - f.Item1[0]) * (f.Item2[0] - f.Item1[0]) + (f.Item2[1] - f.Item1[1]) * (f.Item2[1] - f.Item1[1]));
                // a flight rises 0.5 to 8 m at a slope from 20 to 70 degrees
                if (rise < 0.5 || rise > 8 || run < rise / Math.Tan(70 * Math.PI / 180) || run > rise / Math.Tan(20 * Math.PI / 180)) continue;
                var deck = decks.Where(d => Math.Abs(d.Top - f.Item2[2]) < 0.4).OrderBy(d => EdgeDistance(d, f.Item2[0], f.Item2[1])).FirstOrDefault();
                if (deck != null && EdgeDistance(deck, f.Item2[0], f.Item2[1]) > 0.8) deck = null;
                var headZ = deck != null ? deck.Top : f.Item2[2];
                n++;
                found.Stairs.Add(new AccessLayout.Stair
                {
                    Id = "model-stair-" + f.Item5.ToString(CultureInfo.InvariantCulture), Source = PlantAccess.Model, Drawn = false, Deck = deck?.Saved.Id,
                    Foot = new[] { Math.Round(f.Item1[0] * 1000), Math.Round(f.Item1[1] * 1000), Math.Round(Math.Max(f.Item1[2], ground) * 1000) },
                    Head = new[] { Math.Round(f.Item2[0] * 1000), Math.Round(f.Item2[1] * 1000), Math.Round(headZ * 1000) },
                    Width = Math.Round(Math.Max(400, Math.Min(3000, f.Item3 * 1000))), Group = f.Item4
                });
            }
        }
    }
}
