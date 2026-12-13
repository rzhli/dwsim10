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

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>
    /// The relief system in the plant model, from the relief of the plant (<see cref="ReliefCalc"/>), once the user
    /// generated it (<see cref="ReliefSettings.Generated"/>):
    /// <list type="bullet">
    /// <item>a relief valve on top of each piece of equipment that has one, on an inlet riser that puts its outlet above
    /// the header, with its lifting lever (the access of the plant reaches it for maintenance);</item>
    /// <item>to the flare: a lateral from each valve that falls 1 in 100 to the header and drops into it from above; the
    /// header on top of the pipe rack (or beside the plant without one), falling 1 in 500 to the knock-out drum; the
    /// knock-out drum 15 m before the flare, and the line from it to the flare;</item>
    /// <item>the flare, on the side of the plant away from the control room, as far from the nearest equipment as keeps
    /// the radiation there at 1.58 kW/m² (API 521, simple method: a fifth of the heat of the largest load, at 46 MJ/kg,
    /// radiated from a point at the top of the stack), at least 30 m from an elevated flare and 45 m from an enclosed
    /// ground flare; or where the user dragged it;</item>
    /// <item>to the atmosphere: a vent from the valve up 3 m above the highest platform within 15 m (API 521).</item>
    /// </list>
    /// The items are named "relief-...": the window draws them without foundations, and people walk under the lines.
    /// </summary>
    public static class ReliefLayout
    {
        public const string Prefix = "relief-";
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>The relief system as the plant model draws it: where its pieces stand, for the window and the studies.</summary>
        public class Result
        {
            public ReliefBasis Basis;
            /// <summary>The flare and the knock-out drum, mm (Z up), the height of the stack (an elevated flare), mm.</summary>
            public Vec3 Flare, KnockOut;
            public double StackMm;
            /// <summary>The flare stands where the user dragged it.</summary>
            public bool Dragged;
            /// <summary>The top of each valve's outlet (the point it relieves from to the atmosphere), by tag, mm.</summary>
            public Dictionary<string, Vec3> Vents = new Dictionary<string, Vec3>();
            /// <summary>The line from each valve that goes to the flare to the header, and where it ties in.</summary>
            public List<Lateral> Laterals = new List<Lateral>();
            /// <summary>The route of the header, from its far end to the knock-out drum's inlet, and of the line from the drum to the flare, mm.</summary>
            public List<Vec3> Header = new List<Vec3>(), FlareLine = new List<Vec3>();
            /// <summary>The knock-out drum (horizontal): diameter and length, mm.</summary>
            public double KnockOutDiameterMm, KnockOutLengthMm;
            /// <summary>The diameter of the stack of an elevated flare, or of the shell of a ground flare, and the height of that shell, mm.</summary>
            public double FlareDiameterMm, ShellMm;
            /// <summary>A seal drum stands at the foot of the stack (the largest loads).</summary>
            public bool Seal;
        }

        /// <summary>The line from a valve to the header: its route (mm) and the distance along the header's route, from its start, where it ties in (mm).</summary>
        public class Lateral
        {
            public ReliefCase Case;
            public List<Vec3> Route = new List<Vec3>();
            public double TieInMm;
        }

        /// <summary>The length of a route, mm.</summary>
        public static double Length(IList<Vec3> pts)
        {
            double l = 0;
            for (var i = 1; i < pts.Count; i++)
                l += Math.Sqrt(Math.Pow(pts[i].X - pts[i - 1].X, 2) + Math.Pow(pts[i].Y - pts[i - 1].Y, 2) + Math.Pow(pts[i].Z - pts[i - 1].Z, 2));
            return l;
        }

        static double Id(double nps)
        {
            // the inside diameter of the standard wall, mm (the same table the relief uses)
            var table = new[] { new[] { 1.0, 26.6 }, new[] { 1.5, 40.9 }, new[] { 2.0, 52.5 }, new[] { 2.5, 62.7 }, new[] { 3.0, 77.9 }, new[] { 4.0, 102.3 },
                new[] { 6.0, 154.1 }, new[] { 8.0, 202.7 }, new[] { 10.0, 254.5 }, new[] { 12.0, 304.8 }, new[] { 14.0, 336.6 }, new[] { 16.0, 387.4 },
                new[] { 18.0, 438.2 }, new[] { 20.0, 489.0 }, new[] { 24.0, 590.6 }, new[] { 30.0, 742.9 }, new[] { 36.0, 895.4 }, new[] { 42.0, 1047.8 },
                new[] { 48.0, 1200.2 }, new[] { 54.0, 1352.6 }, new[] { 60.0, 1505.0 } };
            foreach (var r in table) if (r[0] >= nps - 1e-9) return r[1];
            return nps * 25.4;
        }

        /// <summary>The outside diameter of a pipe of a nominal size, mm (the inside one with its wall, for the drawing).</summary>
        internal static double Od(double nps) => nps <= 0 ? 60 : Id(nps) + 2 * Math.Max(4, 0.03 * nps * 25.4);

        /// <summary>A straight piece of pipe between two points of an item (its own frame), mm.</summary>
        internal static void Pipe(EquipmentItem item, string name, Vec3 a, Vec3 b, double od, string color = EquipmentTemplates.Steel)
        {
            var d = b - a;
            var len = Math.Sqrt(d.X * d.X + d.Y * d.Y + d.Z * d.Z);
            if (len < 1) return;
            item.Parts.Add(new Primitive { Kind = PrimitiveKind.Cylinder, Name = name, Point = a, AxisVector = d * (1 / len), Diameter = od, Height = len, Color = color, Metallic = true });
        }

        /// <summary>A line along points of the plant (world mm) as a routed item, with a ball at each bend.</summary>
        internal static EquipmentItem Line(string name, string tag, IList<Vec3> pts, double od, string description, string style = "relief", string color = EquipmentTemplates.Steel)
        {
            var origin = pts[0];
            // a style of its own: the window lights a flame on what its description calls a flare
            var item = new EquipmentItem { Name = name, Tag = tag, Description = description, Origin = origin, Envelope = new Envelope(), Routed = true, Style = style };
            for (var i = 1; i < pts.Count; i++)
            {
                Pipe(item, "pipe", pts[i - 1] - origin, pts[i] - origin, od, color);
                if (i < pts.Count - 1) item.Parts.Add(Primitive.Sphere("bend", pts[i] - origin, od, color, color == EquipmentTemplates.Steel));
            }
            return item;
        }

        /// <summary>
        /// Adds the relief system to a plant model whose equipment is placed: valves, lines, the knock-out drum, the flare
        /// and the vents. Returns where its pieces stand, or null when the relief isn't generated.
        /// </summary>
        public static Result Add(PlantModel model, IFlowsheet fs, ReliefSettings s = null)
        {
            s = s ?? ReliefSettings.Load(fs);
            if (!s.Generated || model == null) return null;
            var basis = ReliefCalc.Compute(fs, model, s);
            var res = new Result { Basis = basis };
            var cases = basis.Cases.Where(c => !c.Off && c.RateKgh > 0).ToList();
            if (cases.Count == 0) return res;
            var plant = model.Equipment.Where(e => e != null && e.Visible && !(e.Name ?? "").StartsWith(Prefix) && !(e.Name ?? "").StartsWith("access-")).ToList();
            if (plant.Count == 0) return res;
            double x0 = plant.Min(e => e.Origin.X - Math.Max(e.FootprintX, 500)), x1 = plant.Max(e => e.Origin.X + Math.Max(e.FootprintX, 500));
            double y0 = plant.Min(e => e.Origin.Y - Math.Max(e.FootprintY, 500)), y1 = plant.Max(e => e.Origin.Y + Math.Max(e.FootprintY, 500));
            var centre = new Vec3((x0 + x1) / 2, (y0 + y1) / 2, 0);

            // the header: one tier on top of the rack, else 4 m up along the side of the plant toward the flare
            var rack = model.Rack;
            var headerZ = rack != null ? rack.Top + 1000 : 4000;
            var toFlare = cases.Where(c => c.Destination == "flare").ToList();
            var headerOd = Od(basis.HeaderNps);

            // the valves: on top of their equipment, outlets above the header
            var outlets = new Dictionary<ReliefCase, Vec3>();
            foreach (var c in cases)
            {
                var eq = model.Equipment.FirstOrDefault(e => e != null && e.Name == c.Object);
                if (eq?.Envelope == null) continue;
                var env = eq.Envelope;
                var top = eq.Origin + new Vec3(env.Kind == EnvelopeKind.HorizontalCylinder ? env.HalfX * 0.5 : 0, 0, env.ZTop);
                var riserTop = c.Destination == "flare" ? Math.Max(top.Z + 600, headerZ + 900) : top.Z + 600;
                res.Vents[c.Tag] = AddValve(model, c, top, riserTop);
                outlets[c] = res.Vents[c.Tag];
            }

            // the flare: away from the control room, at the distance of the radiation
            var room = ControlRoom(fs);
            var dir = room.HasValue ? new Vec3(centre.X - room.Value.X, centre.Y - room.Value.Y, 0) : new Vec3(0, 1, 0);
            var n = Math.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
            dir = n > 1 ? dir * (1 / n) : new Vec3(0, 1, 0);
            var elevated = basis.FlareType != "ground";
            var q = basis.PeakKgh / 3600 * 46000;
            var radius = Math.Sqrt(0.2 * q / (4 * Math.PI * 1.58));
            res.StackMm = elevated ? Math.Round(Math.Max(15, 0.6 * radius)) * 1000 : 0;
            var clear = elevated ? Math.Max(30, Math.Sqrt(Math.Max(0, radius * radius - Math.Pow(res.StackMm / 1000, 2)))) : 45;
            var reach = Math.Abs(dir.X) * (x1 - x0) / 2 + Math.Abs(dir.Y) * (y1 - y0) / 2;
            res.Flare = centre + dir * (reach + clear * 1000);
            if (s.FlareAt != null && s.FlareAt.Length >= 2)
            {
                res.Flare = new Vec3(s.FlareAt[0], s.FlareAt[1], 0);
                res.Dragged = true;
                var d = new Vec3(res.Flare.X - centre.X, res.Flare.Y - centre.Y, 0);
                var dn = Math.Sqrt(d.X * d.X + d.Y * d.Y);
                if (dn > 1) dir = d * (1 / dn);
            }
            if (toFlare.Count > 0)
            {
                res.KnockOut = res.Flare - dir * 15000;
                AddFlare(model, basis, res, dir, headerOd);
                AddHeader(model, toFlare, outlets, res, rack, headerZ, headerOd, centre);
            }

            // the vents to the atmosphere: 3 m above the highest platform within 15 m
            foreach (var c in cases.Where(c => c.Destination == "atmosphere"))
            {
                Vec3 o;
                if (!outlets.TryGetValue(c, out o)) continue;
                var high = model.Equipment.Where(e => e != null && e.Visible)
                    .SelectMany(e => e.Parts.Where(p => (p.Name ?? "").StartsWith("platform")).Select(p => new { e, p }))
                    .Where(x => Math.Sqrt(Math.Pow(x.e.Origin.X + x.p.Point.X - o.X, 2) + Math.Pow(x.e.Origin.Y + x.p.Point.Y - o.Y, 2)) <= 15000)
                    .Select(x => x.e.Origin.Z + x.p.Point.Z).DefaultIfEmpty(0).Max();
                var tip = Math.Max(o.Z + 3000, high + 3000);
                model.Equipment.Add(Line(Prefix + "vent-" + Safe(c.Object), "VENT-" + c.Tag, new[] { o, new Vec3(o.X + 300, o.Y, o.Z), new Vec3(o.X + 300, o.Y, tip) },
                    Od(c.LateralNps), L10n.T("Atmospheric vent of the relief valve of {0}", c.Tag)));
                res.Vents[c.Tag] = new Vec3(o.X + 300, o.Y, tip);
            }
            return res;
        }

        internal static string Safe(string s) => new string((s ?? "").Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());

        /// <summary>The place of the control room of the site, mm, or null.</summary>
        static Vec3? ControlRoom(IFlowsheet fs)
        {
            try
            {
                var b = Viewer3D.SiteLayout.LoadSite(fs).Items.FirstOrDefault(i => i.Kind == "controlroom");
                if (b != null) return new Vec3(b.X, b.Y, 0);
            }
            catch (Exception) { }
            return null;
        }

        /// <summary>A relief valve on top of its equipment: its inlet riser, body, bonnet, lifting lever and outlet. Returns the end of its outlet.</summary>
        static Vec3 AddValve(PlantModel model, ReliefCase c, Vec3 nozzle, double riserTop)
        {
            var inOd = Od(c.InletNps);
            var outOd = Od(c.OutletNps);
            var body = Math.Max(250, 2.2 * outOd);
            var item = new EquipmentItem
            {
                Name = Prefix + "psv-" + Safe(c.Object), Tag = "PSV-" + c.Tag, Origin = nozzle, Envelope = new Envelope(), Style = "relief",
                Description = L10n.T("Pressure relief valve of {0}: orifice {1}, {2} x {3} in, set at {4} barg", c.Tag, c.Orifice, c.InletNps.ToString("0.#", Inv), c.OutletNps.ToString("0.#", Inv), ((c.DesignPa - 101325) / 1e5).ToString("0.##", Inv))
            };
            item.Properties["Set pressure (barg)"] = ((c.DesignPa - 101325) / 1e5).ToString("0.##", Inv);
            item.Properties["Relief load (kg/h)"] = c.RateKgh.ToString("0", Inv);
            item.Properties["Orifice"] = c.Orifice;
            var bodyZ = riserTop - nozzle.Z;
            Pipe(item, "relief valve inlet", new Vec3(0, 0, 0), new Vec3(0, 0, bodyZ - body / 2), inOd);
            item.Parts.Add(Primitive.Box("relief valve body", new Vec3(0, 0, bodyZ), body, body, body, EquipmentTemplates.Valve, true));
            item.Parts.Add(Primitive.Cylinder("relief valve bonnet", new Vec3(0, 0, bodyZ + body / 2), "Z", 0.6 * body, 1.6 * body, EquipmentTemplates.Valve, true));
            item.Parts.Add(Primitive.Cylinder("relief valve lever", new Vec3(0, 0, bodyZ + body / 2 + 1.6 * body), "X", 40, 0.8 * body, EquipmentTemplates.Steel, true));
            var outEnd = new Vec3(0, 600 + body / 2, bodyZ);
            Pipe(item, "relief valve outlet", new Vec3(0, body / 2, bodyZ), outEnd, outOd);
            item.FootprintX = body;
            item.FootprintY = body;
            model.Equipment.Add(item);
            return nozzle + outEnd;
        }

        /// <summary>The knock-out drum and the flare, and the line between them.</summary>
        static void AddFlare(PlantModel model, ReliefBasis basis, Result res, Vec3 dir, double headerOd)
        {
            // the knock-out drum: three header diameters across (1.2 m at least), three diameters long; a larger
            // one for the largest loads
            var d = Math.Max(1200, 3 * headerOd);
            if (basis.FlareType == "elevated-large") d *= 1.3;
            var ko = EquipmentTemplates.HorizontalVessel(d, 3 * d, 600, EquipmentTemplates.Steel);
            ko.Name = Prefix + "knockout";
            ko.Tag = "V-KO";
            ko.Description = L10n.T("Flare knock-out drum");
            ko.Style = "relief";
            ko.Origin = res.KnockOut;
            res.KnockOutDiameterMm = d;
            res.KnockOutLengthMm = 3 * d;
            ko.FootprintX = 2.5 * d;
            ko.FootprintY = d / 2;
            Turn(ko, dir);
            model.Equipment.Add(ko);

            Vec3 inlet;
            if (basis.FlareType == "ground")
            {
                // an enclosed ground flare: a refractory-lined shell, wider for a larger load
                var gd = Math.Min(16000, 6000 + basis.PeakKgh / 50000 * 5000);
                // enclosed: the flame stays inside its shell
                var g = new EquipmentItem { Name = Prefix + "flare", Tag = "FL-1", Description = L10n.T("Enclosed ground flare"), Style = "relief", Origin = res.Flare, Envelope = new Envelope { Kind = EnvelopeKind.VerticalCylinder, HalfX = gd / 2, HalfY = gd / 2, ZBottom = 0, ZTop = 1.5 * gd } };
                g.Parts.Add(Primitive.Cylinder("flare shell", new Vec3(0, 0, 1500), "Z", gd, 1.5 * gd - 1500, "#8c8f93", true));
                g.Parts.Add(Primitive.Torus("flare shell rim", new Vec3(0, 0, 1.5 * gd), gd / 2, 120, "#5d6166"));
                // the legs and the open skirt the air comes in by
                for (var k = 0; k < 8; k++)
                {
                    var a = 2 * Math.PI * k / 8;
                    g.Parts.Add(Primitive.Box("flare leg", new Vec3(gd / 2 * 0.95 * Math.Cos(a), gd / 2 * 0.95 * Math.Sin(a), 750), 300, 300, 1500, "#5d6166"));
                }
                g.Parts.Add(Primitive.Cylinder("wind fence", new Vec3(0, 0, 0), "Z", gd + 4000, 400, EquipmentTemplates.Concrete));
                g.FootprintX = g.FootprintY = gd / 2 + 2000;
                res.FlareDiameterMm = gd;
                res.ShellMm = 1.5 * gd;
                model.Equipment.Add(g);
                inlet = res.Flare - dir * (gd / 2 + 2000) + new Vec3(0, 0, 1000);
            }
            else
            {
                // an elevated flare: the stack, its tip and pilots, a seal drum at the foot of the largest ones
                var sd = Math.Max(300, 1.2 * headerOd);
                var e = new EquipmentItem { Name = Prefix + "flare", Tag = "FL-1", Description = L10n.T("Elevated flare"), Style = "flare", Origin = res.Flare, Envelope = new Envelope { Kind = EnvelopeKind.VerticalCylinder, HalfX = sd, HalfY = sd, ZBottom = 0, ZTop = res.StackMm } };
                e.Parts.Add(Primitive.Box("flare base", new Vec3(0, 0, 250), 3 * sd + 1000, 3 * sd + 1000, 500, EquipmentTemplates.Concrete));
                e.Parts.Add(Primitive.Cylinder("flare stack", new Vec3(0, 0, 500), "Z", sd, res.StackMm - 2000, EquipmentTemplates.Steel, true));
                e.Parts.Add(Primitive.Cylinder("flare tip", new Vec3(0, 0, res.StackMm - 1500), "Z", 1.3 * sd, 1500, "#5d6166", true));
                for (var k = 0; k < 3; k++)
                {
                    var a = 2 * Math.PI * k / 3;
                    e.Parts.Add(Primitive.Cylinder("flare pilot", new Vec3(0.75 * sd * Math.Cos(a), 0.75 * sd * Math.Sin(a), res.StackMm - 1800), "Z", 60, 2000, EquipmentTemplates.Steel, true));
                }
                if (basis.FlareType == "elevated-large")
                {
                    e.Parts.Add(Primitive.Cylinder("seal drum", new Vec3(-2 * sd - 1000, 0, 500), "Z", 2 * sd, 4 * sd, EquipmentTemplates.Steel, true));
                }
                e.FootprintX = e.FootprintY = 1.5 * sd + 500;
                res.FlareDiameterMm = sd;
                res.Seal = basis.FlareType == "elevated-large";
                model.Equipment.Add(e);
                inlet = res.Flare - dir * (1.5 * sd + 500) + new Vec3(0, 0, 1500);
            }
            // from the drum's outlet end to the flare's inlet, on sleepers
            var outEnd = res.KnockOut + dir * (1.5 * d) + new Vec3(0, 0, 600 + d);
            var lowRun = new Vec3(outEnd.X, outEnd.Y, 1000);
            res.FlareLine = new List<Vec3> { outEnd, lowRun, new Vec3(inlet.X, inlet.Y, 1000), inlet };
            model.Equipment.Add(Line(Prefix + "flare-line", "FL-LINE", res.FlareLine, headerOd, L10n.T("Line from the knock-out drum to the flare")));
        }

        /// <summary>Turns a horizontal item laid along X to lie along a direction in plan.</summary>
        static void Turn(EquipmentItem item, Vec3 dir)
        {
            var a = Math.Atan2(dir.Y, dir.X);
            double c = Math.Cos(a), s = Math.Sin(a);
            for (var i = 0; i < item.Parts.Count; i++)
            {
                var p = item.Parts[i];
                p.Point = new Vec3(c * p.Point.X - s * p.Point.Y, s * p.Point.X + c * p.Point.Y, p.Point.Z);
                var ax = p.AxisVector ?? (p.Axis == "X" ? new Vec3(1, 0, 0) : p.Axis == "Y" ? new Vec3(0, 1, 0) : Vec3.PlusZ);
                if (p.Kind == PrimitiveKind.Cylinder || p.Kind == PrimitiveKind.Head)
                    p.AxisVector = new Vec3(c * ax.X - s * ax.Y, s * ax.X + c * ax.Y, ax.Z);
                if (p.Kind == PrimitiveKind.Box && Math.Abs(s) > 0.7)
                {
                    var t = p.SizeX;
                    p.SizeX = p.SizeY;
                    p.SizeY = t;
                }
                item.Parts[i] = p;
            }
        }

        /// <summary>
        /// The laterals and the header: each lateral leaves its valve, falls 1 in 100 across to the header's line and drops
        /// into it; the header runs from the first lateral to the end of the rack toward the flare, falling 1 in 500, and
        /// on to the knock-out drum.
        /// </summary>
        static void AddHeader(PlantModel model, List<ReliefCase> toFlare, Dictionary<ReliefCase, Vec3> outlets, Result res, PipeRack rack, double headerZ, double headerOd, Vec3 centre)
        {
            var dirKo = res.Flare - res.KnockOut;
            var dn = Math.Sqrt(dirKo.X * dirKo.X + dirKo.Y * dirKo.Y);
            var dir = dn > 1 ? dirKo * (1 / dn) : new Vec3(1, 0, 0);
            var d = Math.Max(1200, 3 * headerOd);
            var koInlet = res.KnockOut - dir * (1.5 * d) + new Vec3(0, 0, 600 + d);
            // the header's line: along the rack (X), else along the plant's side nearest the knock-out drum
            double lineY;
            bool alongX;
            if (rack != null)
            {
                lineY = rack.Y0 + rack.Width / 2;
                alongX = true;
            }
            else
            {
                alongX = Math.Abs(dir.X) >= Math.Abs(dir.Y);
                lineY = alongX ? centre.Y : centre.X;
            }
            var taps = new List<Vec3>();
            var laterals = new List<Lateral>();
            foreach (var c in toFlare)
            {
                Vec3 o;
                if (!outlets.TryGetValue(c, out o)) continue;
                // across to the header's line, falling 1 in 100, then down onto its top
                var across = alongX ? new Vec3(o.X, lineY, 0) : new Vec3(lineY, o.Y, 0);
                var run = Math.Abs(alongX ? o.Y - lineY : o.X - lineY);
                var above = new Vec3(across.X, across.Y, o.Z - run / 100);
                var tap = new Vec3(across.X, across.Y, headerZ + headerOd / 2);
                model.Equipment.Add(Line(Prefix + "lateral-" + Safe(c.Object), "RL-" + c.Tag, new[] { o, above, tap }, Od(c.LateralNps), L10n.T("Relief line from the valve of {0} to the flare header", c.Tag)));
                taps.Add(tap);
                laterals.Add(new Lateral { Case = c, Route = new List<Vec3> { o, above, tap } });
            }
            if (taps.Count == 0) return;
            // the header: from the far tap to the near end, falling 1 in 500, then to the drum
            var along = alongX ? taps.Select(t => t.X).ToList() : taps.Select(t => t.Y).ToList();
            var koAlong = alongX ? koInlet.X : koInlet.Y;
            var farFirst = Math.Abs(along.Max() - koAlong) > Math.Abs(along.Min() - koAlong);
            var start = farFirst ? along.Max() : along.Min();
            var endAlong = rack != null ? (koAlong >= start ? Math.Max(rack.X1, along.Max()) : Math.Min(rack.X0, along.Min())) : (farFirst ? along.Min() : along.Max());
            Func<double, double, Vec3> at = (u, z) => alongX ? new Vec3(u, lineY, z) : new Vec3(lineY, u, z);
            var pts = new List<Vec3>();
            var z0 = headerZ;
            var p0 = at(start, z0);
            pts.Add(p0);
            var len1 = Math.Abs(endAlong - start);
            var p1 = at(endAlong, z0 - len1 / 500);
            pts.Add(p1);
            // to the drum: across in plan at the header's height, then down to its inlet
            var p2 = alongX ? new Vec3(p1.X, koInlet.Y, p1.Z - Math.Abs(koInlet.Y - p1.Y) / 500) : new Vec3(koInlet.X, p1.Y, p1.Z - Math.Abs(koInlet.X - p1.X) / 500);
            pts.Add(p2);
            var p3 = new Vec3(koInlet.X, koInlet.Y, p2.Z - Math.Sqrt(Math.Pow(koInlet.X - p2.X, 2) + Math.Pow(koInlet.Y - p2.Y, 2)) / 500);
            pts.Add(p3);
            pts.Add(koInlet);
            model.Equipment.Add(Line(Prefix + "header", "FL-HDR", pts, headerOd, L10n.T("Flare header")));
            // each lateral ties into the header's first run, at its distance from the start
            foreach (var l in laterals)
            {
                var t = l.Route[l.Route.Count - 1];
                l.TieInMm = Math.Abs((alongX ? t.X : t.Y) - start);
            }
            res.Laterals = laterals.OrderBy(l => l.TieInMm).ToList();
            res.Header = pts;
        }
    }
}
