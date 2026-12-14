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
using DWSIM.Extensions.SolidCraft.Viewer3D;
using DWSIM.Interfaces;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>
    /// An object of the site built in the 3D window, as the drawings, the clash check and the
    /// SolidCraft model take it: its kind, its place and its outline on the ground, in mm.
    /// </summary>
    public class SiteObject
    {
        public string Id, Kind, Name, Category;
        public SiteCatalog.Shape Shape;

        /// <summary>The place on the ground, mm, and the turn about Z, degrees.</summary>
        public double X, Y, Z;
        public int Rot;

        /// <summary>Width, depth and height, mm, at the object's scale (a line has no depth).</summary>
        public double W, D, H;

        /// <summary>The points of a line or the outline of an area, mm; null for a point object.</summary>
        public List<double[]> Points;

        /// <summary>The number at the end of the id (site:kind:n), to tell objects of a kind apart.</summary>
        public string Number
        {
            get
            {
                var colon = Id?.LastIndexOf(':') ?? -1;
                return colon >= 0 && colon < Id.Length - 1 ? Id.Substring(colon + 1) : "1";
            }
        }

        /// <summary>
        /// The outline on the ground, mm: the turned footprint of a point object, the band a line
        /// covers (its width about the line) or the outline of an area.
        /// </summary>
        public List<double[]> Outline()
        {
            switch (Shape)
            {
                case SiteCatalog.Shape.Line: return SitePlan.Band(Points, Math.Max(W, 50));
                case SiteCatalog.Shape.Area: return Points.Select(p => new[] { p[0], p[1] }).ToList();
                default:
                    {
                        double a = Rot * Math.PI / 180.0, c = Math.Cos(a), s = Math.Sin(a), hw = W / 2, hd = D / 2;
                        return new[] { new[] { -hw, -hd }, new[] { hw, -hd }, new[] { hw, hd }, new[] { -hw, hd } }
                            .Select(p => new[] { X + c * p[0] - s * p[1], Y + s * p[0] + c * p[1] }).ToList();
                    }
            }
        }

        /// <summary>The bounds of the outline in plan, mm: x0, y0, x1, y1.</summary>
        public double[] Bounds()
        {
            var o = Outline();
            return new[] { o.Min(p => p[0]), o.Min(p => p[1]), o.Max(p => p[0]), o.Max(p => p[1]) };
        }
    }

    /// <summary>
    /// The site round the plant (buildings, roads, paving, fences, trees and the rest) that the user
    /// built in the 3D window and that the window keeps with the flowsheet (<see cref="SiteLayout"/>),
    /// read for the plot plan, the clash check and the SolidCraft model, so that they show what the
    /// window shows. Vehicles and the loose things (cones, drums, crates, stones) are left out: they
    /// are not part of the layout.
    /// </summary>
    public static class SitePlan
    {
        static readonly HashSet<string> Loose = new HashSet<string>(StringComparer.Ordinal)
        {
            "cone", "barrel", "crate", "flowers", "stone", "rock", "tallrock", "parasol", "dumpster", "extinguisher", "bush"
        };

        /// <summary>The objects of the site that belong on a layout, in mm; an empty list when the flowsheet has none.</summary>
        public static List<SiteObject> Load(IFlowsheet fs) => fs == null ? new List<SiteObject>() : From(SiteLayout.Load(fs));

        /// <summary>The site objects of a list of buildings of the site (also the site that the 3D window draws until the user adopts it).</summary>
        public static List<SiteObject> From(IEnumerable<SiteLayout.Building> buildings)
        {
            var list = new List<SiteObject>();
            foreach (var b in buildings)
            {
                if (b?.Id == null || b.Kind == null || Loose.Contains(b.Kind)) continue;
                var e = SiteCatalog.Find(b.Kind);
                if (e == null || e.Category == SiteCatalog.Vehicles) continue;
                var k = 1000.0 * (b.Scale > 0 ? b.Scale : 1);
                var o = new SiteObject
                {
                    Id = b.Id, Kind = b.Kind, Name = e.Name, Category = e.Category, Shape = e.Shape,
                    X = b.X, Y = b.Y, Z = b.Z, Rot = b.Rot,
                    W = e.W * k, D = e.D * k, H = e.H * k,
                    Points = b.Points?.Where(p => p != null && p.Length >= 2).Select(p => new[] { p[0], p[1] }).ToList()
                };
                if (o.Shape == SiteCatalog.Shape.Line && (o.Points == null || o.Points.Count < 2)) continue;
                if (o.Shape == SiteCatalog.Shape.Area && (o.Points == null || o.Points.Count < 3)) continue;
                if (o.Shape == SiteCatalog.Shape.Point && !(o.W > 0 && o.D > 0)) continue;
                list.Add(o);
            }
            return list;
        }

        /// <summary>Whether the site was handed over to objects: the window then draws its fence and road from them only.</summary>
        public static bool Adopted(IFlowsheet fs) => fs != null && SiteLayout.LoadSite(fs).Adopted;

        /// <summary>A building or a large utility: a block on the ground that items and lines keep out of.</summary>
        public static bool IsBlock(SiteObject o)
            => o.Shape == SiteCatalog.Shape.Point && o.H > 0 && (o.Category == SiteCatalog.Buildings || o.Category == SiteCatalog.Utilities && o.W >= 2000 && o.D >= 2000);

        /// <summary>A wall: a solid line that items and lines keep out of.</summary>
        public static bool IsWall(SiteObject o) => o.Shape == SiteCatalog.Shape.Line && o.Kind == "wall";

        /// <summary>A road or a footpath, which items must keep off; lines cross it overhead.</summary>
        public static bool IsRoad(SiteObject o) => o.Shape == SiteCatalog.Shape.Line && o.Category == SiteCatalog.Roads;

        /// <summary>Paved ground (asphalt, concrete, gravel, a parking lot): a slab in the SolidCraft model.</summary>
        public static bool IsPaving(SiteObject o) => o.Shape == SiteCatalog.Shape.Area && o.Category == SiteCatalog.Roads;

        /// <summary>What goes into the SolidCraft model: the blocks, the walls, the roads and the paving.</summary>
        public static bool InModel(SiteObject o) => IsBlock(o) || IsWall(o) || IsRoad(o) || IsPaving(o);

        /// <summary>The name of the SolidCraft feature (and body) of an object in the model.</summary>
        public static string FeatureName(SiteObject o) => "Site " + o.Name + " " + o.Number;

        /// <summary>The subject of an object's commands in the SolidCraft script.</summary>
        public static string Subject(SiteObject o) => "site " + FeatureName(o);

        /// <summary>
        /// The outline of a band of width <paramref name="width"/> along a line, mm: the left side
        /// out and the right side back, joined with mitres (kept to twice the width at sharp turns).
        /// </summary>
        public static List<double[]> Band(List<double[]> line, double width)
        {
            var pts = new List<double[]>();
            foreach (var p in line)
                if (pts.Count == 0 || Math.Abs(p[0] - pts[pts.Count - 1][0]) > 1 || Math.Abs(p[1] - pts[pts.Count - 1][1]) > 1) pts.Add(p);
            if (pts.Count < 2) return new List<double[]>();
            var h = width / 2;
            var left = new List<double[]>();
            var right = new List<double[]>();
            for (var i = 0; i < pts.Count; i++)
            {
                double[] n;
                if (i == 0) n = Normal(pts[0], pts[1]);
                else if (i == pts.Count - 1) n = Normal(pts[i - 1], pts[i]);
                else
                {
                    var a = Normal(pts[i - 1], pts[i]);
                    var b = Normal(pts[i], pts[i + 1]);
                    var m = new[] { a[0] + b[0], a[1] + b[1] };
                    var len = Math.Sqrt(m[0] * m[0] + m[1] * m[1]);
                    if (len < 1e-6) n = a;
                    else
                    {
                        // the mitre: along the bisector, 1 / cos(half the turn) as long
                        m[0] /= len; m[1] /= len;
                        var cos = m[0] * a[0] + m[1] * a[1];
                        var f = Math.Min(4, 1 / Math.Max(cos, 0.25));
                        n = new[] { m[0] * f, m[1] * f };
                    }
                }
                left.Add(new[] { pts[i][0] + n[0] * h, pts[i][1] + n[1] * h });
                right.Add(new[] { pts[i][0] - n[0] * h, pts[i][1] - n[1] * h });
            }
            right.Reverse();
            left.AddRange(right);
            return left;
        }

        static double[] Normal(double[] a, double[] b)
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], l = Math.Sqrt(dx * dx + dy * dy);
            return l < 1e-9 ? new[] { 0.0, 1.0 } : new[] { -dy / l, dx / l };
        }

        /// <summary>Whether a point lies inside an outline (even-odd rule).</summary>
        public static bool Contains(List<double[]> poly, double x, double y) => SiteLayout.Contains(poly, x, y);

        /// <summary>Whether an outline and a rectangle (x0, y0, x1, y1) share any ground.</summary>
        public static bool Touches(List<double[]> poly, double x0, double y0, double x1, double y1)
        {
            if (poly.Count < 3) return false;
            if (poly.Any(p => p[0] >= x0 && p[0] <= x1 && p[1] >= y0 && p[1] <= y1)) return true;
            if (Contains(poly, (x0 + x1) / 2, (y0 + y1) / 2)) return true;
            var corners = new[] { new[] { x0, y0 }, new[] { x1, y0 }, new[] { x1, y1 }, new[] { x0, y1 } };
            for (var i = 0; i < poly.Count; i++)
            {
                var a = poly[i];
                var b = poly[(i + 1) % poly.Count];
                for (var k = 0; k < 4; k++)
                    if (Cross(a, b, corners[k], corners[(k + 1) % 4])) return true;
            }
            return false;
        }

        static double Side(double[] a, double[] b, double[] c) => (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]);

        static bool Cross(double[] a, double[] b, double[] c, double[] d)
        {
            double d1 = Side(c, d, a), d2 = Side(c, d, b), d3 = Side(a, b, c), d4 = Side(a, b, d);
            return (d1 > 0) != (d2 > 0) && (d3 > 0) != (d4 > 0);
        }

        /// <summary>The distance from a point to an outline's edge, mm (0 inside it).</summary>
        public static double Distance(List<double[]> poly, double x, double y)
        {
            if (Contains(poly, x, y)) return 0;
            var best = double.MaxValue;
            for (var i = 0; i < poly.Count; i++)
            {
                var a = poly[i];
                var b = poly[(i + 1) % poly.Count];
                double dx = b[0] - a[0], dy = b[1] - a[1], l2 = dx * dx + dy * dy;
                var t = l2 > 0 ? Math.Max(0, Math.Min(1, ((x - a[0]) * dx + (y - a[1]) * dy) / l2)) : 0;
                double px = a[0] + t * dx - x, py = a[1] + t * dy - y;
                best = Math.Min(best, Math.Sqrt(px * px + py * py));
            }
            return best;
        }

        /// <summary>
        /// The extents of the plant in plan, mm (x0, y0, x1, y1): the solids of its visible items and
        /// the pipe rack; null when it has none.
        /// </summary>
        public static double[] PlantExtents(PlantModel model)
        {
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (var kv in ClashCheck.Solids(model))
            {
                if (kv.Value.Count == 0) continue;
                var b = ClashCheck.Bounds(kv.Value);
                x0 = Math.Min(x0, b.Item1.X); y0 = Math.Min(y0, b.Item1.Y);
                x1 = Math.Max(x1, b.Item2.X); y1 = Math.Max(y1, b.Item2.Y);
            }
            if (model.Rack != null)
            {
                x0 = Math.Min(x0, model.Rack.X0); x1 = Math.Max(x1, model.Rack.X1);
                y0 = Math.Min(y0, model.Rack.Y0); y1 = Math.Max(y1, model.Rack.Y0 + model.Rack.Width);
            }
            return x0 > x1 ? null : new[] { x0, y0, x1, y1 };
        }

        /// <summary>
        /// The features of the site objects in the SolidCraft model that lie farther than
        /// <paramref name="margin"/> mm from the plant: the general arrangement leaves them out, so
        /// that a far road or building does not shrink the plant on the sheet.
        /// </summary>
        public static List<string> FarFromPlant(PlantModel model, double margin)
        {
            var far = new List<string>();
            if (model.Options?.Site == false) return far;
            var site = model.Site?.Where(InModel).ToList();
            if (site == null || site.Count == 0) return far;
            var plant = PlantExtents(model);
            foreach (var o in site)
            {
                var b = o.Bounds();
                var near = plant != null && b[0] >= plant[0] - margin && b[1] >= plant[1] - margin && b[2] <= plant[2] + margin && b[3] <= plant[3] + margin;
                if (!near) far.Add(FeatureName(o));
            }
            return far;
        }
    }
}
