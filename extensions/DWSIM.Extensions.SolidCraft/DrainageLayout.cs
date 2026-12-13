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
    /// The drainage the user generated, drawn in the plant model (see <see cref="DrainageCalc"/>):
    /// <list type="bullet">
    /// <item>a manual drain valve at each drain point (two in series where it needs a double block), with its handwheel, so the
    /// access and the ergonomics of the plant find it; under it a funnel of the oily water drain, or the hub where the closed
    /// drain goes underground;</item>
    /// <item>the buried lines: the closed drain header to the closed drain drum, and the oily water sewer that takes the funnels and
    /// the catch basins to the oil-water separator, with manholes at its ends and bends;</item>
    /// <item>the curb round the paved process area and its catch basins;</item>
    /// <item>beside the plant: the closed drain drum in its pit with the pump on top, the slop tank in its bund, the separator, the
    /// effluent treatment building and the line to the outfall.</item>
    /// </list>
    /// </summary>
    public static class DrainageLayout
    {
        public const string Prefix = "drainage-";
        const string Style = "drainage";
        const double Atm = 101325;
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        const string Grate = "#3b3f44", Water = "#4f7f8f", Funnel = "#2f3337", Sewer = "#8c6f4e";

        /// <summary>Where the pieces of the drainage stand, mm (Z up).</summary>
        public class Result
        {
            public DrainageBasis Basis;
            public Vec3 Drum, Pump, Slop, Separator, Treatment, Outfall;
            /// <summary>The routes of the buried closed drain header and of the oily water sewer, mm.</summary>
            public List<Vec3> ClosedHeader = new List<Vec3>(), Sewer = new List<Vec3>();
            /// <summary>The user moved the separator or the slop tank.</summary>
            public bool MovedSeparator, MovedSlop;
        }

        static EquipmentItem Item(string name, string tag, Vec3 origin, string description) =>
            new EquipmentItem { Name = Prefix + name, Tag = tag, Origin = origin, Envelope = new Envelope(), Style = Style, Description = description };

        /// <summary>Adds the drainage to a plant model whose equipment is placed. Returns where its pieces stand, or null when it isn't generated.</summary>
        public static Result Add(PlantModel model, IFlowsheet fs, DrainageSettings s = null)
        {
            s = s ?? DrainageSettings.Load(fs);
            if (!s.Generated || model == null) return null;
            var b = DrainageCalc.Compute(fs, model, s);
            var res = new Result { Basis = b };
            if (b.AreaM2 <= 0) return res;
            double x0 = b.AreaX0, x1 = b.AreaX1, y0 = b.AreaY0, y1 = b.AreaY1;

            // the side the drainage stands on: away from the flare, else east
            var side = model.Relief != null && model.Relief.Flare.X > (x0 + x1) / 2 ? -1 : 1;
            var edge = side > 0 ? x1 : x0;

            var points = b.Points.Where(p => !p.Off && (p.At.X != 0 || p.At.Y != 0 || p.At.Z != 0)).ToList();
            var closedIn = new List<Vec3>();
            var openIn = new List<Vec3>();
            foreach (var p in points)
            {
                var ground = AddValve(model, p);
                (p.Route == "closed" ? closedIn : openIn).Add(ground);
            }

            // the curb and the catch basins of the paved process area
            AddCurb(model, x0, y0, x1, y1);
            var basins = AddBasins(model, b, x0, y0, x1, y1);
            openIn.AddRange(basins);

            // the drum pit, the pump and the slop tank, by the near corner of the plant; the separator and the treatment past them
            var pitL = b.DrumLengthMm + 1600;
            var pitW = b.DrumDiameterMm + 1600;
            res.Drum = new Vec3(edge + side * (3000 + pitL / 2), y0 + pitW / 2 + 1000, -b.DrumDiameterMm / 2 - 400);
            AddPit(model, res, b, pitL, pitW);
            res.Slop = new Vec3(edge + side * (3000 + pitL + 7000), y0 + 3500, 0);
            if (s.SlopAt != null) { res.Slop = new Vec3(s.SlopAt[0], s.SlopAt[1], 0); res.MovedSlop = true; }
            AddSlop(model, res.Slop);
            res.Separator = new Vec3(edge + side * (3000 + b.SeparatorWidthMm / 2), y0 + pitW + 3000 + b.SeparatorLengthMm / 2, 0);
            if (s.SeparatorAt != null) { res.Separator = new Vec3(s.SeparatorAt[0], s.SeparatorAt[1], 0); res.MovedSeparator = true; }
            AddSeparator(model, b, res.Separator);
            res.Treatment = new Vec3(res.Separator.X + side * (b.SeparatorWidthMm / 2 + 8000), res.Separator.Y, 0);
            AddTreatment(model, res.Treatment);
            res.Outfall = new Vec3(res.Treatment.X + side * 25000, res.Treatment.Y, 0);

            // the buried lines: the closed drain header to the drum, the oily water sewer to the separator
            var drumInlet = new Vec3(res.Drum.X - side * (b.DrumLengthMm / 2 - 300), res.Drum.Y, -400);
            res.ClosedHeader = Header(closedIn, y0 + 600, -1500, drumInlet, edge, side);
            if (res.ClosedHeader.Count >= 2)
                model.Equipment.Add(ReliefLayout.Line(Prefix + "closed-header", "CD-HDR", res.ClosedHeader, ReliefLayout.Od(3), L10n.T("Closed drain header to the closed drain drum"), Style));
            foreach (var g in closedIn) model.Equipment.Add(ReliefLayout.Line(Prefix + "closed-branch-" + closedIn.IndexOf(g).ToString(Inv), "CD", new[] { g, g + new Vec3(0, 0, -1300), new Vec3(g.X, y0 + 600, -1500) }, ReliefLayout.Od(1.5), L10n.T("Closed drain branch"), Style));
            var sepInlet = new Vec3(res.Separator.X, res.Separator.Y - b.SeparatorLengthMm / 2 + 300, -800);
            res.Sewer = Header(openIn, y0 + 1200, -1200, sepInlet, edge, side);
            var sewerOd = b.StormPipeDn + 2 * Math.Max(25, 0.1 * b.StormPipeDn);
            if (res.Sewer.Count >= 2)
            {
                model.Equipment.Add(ReliefLayout.Line(Prefix + "oily-sewer", "OWS-HDR", res.Sewer, sewerOd, L10n.T("Oily water sewer to the oil-water separator"), Style, Sewer));
                foreach (var m in Manholes(res.Sewer)) AddManhole(model, m, res.Sewer.IndexOf(m));
            }
            var n = 0;
            foreach (var g in openIn) model.Equipment.Add(ReliefLayout.Line(Prefix + "sewer-branch-" + (n++).ToString(Inv), "OWS", new[] { g, g + new Vec3(0, 0, -1000), new Vec3(g.X, y0 + 1200, -1200) }, 160, L10n.T("Oily water drain branch"), Style, Sewer));

            // above grade: the pump to the slop tank, the separator's oil to the slop tank and its water to the treatment; the outfall
            model.Equipment.Add(ReliefLayout.Line(Prefix + "slop-line", "CD-PUMP", Route(res.Pump + new Vec3(0, 0, 1700), res.Slop + new Vec3(0, -2200, 4500), 1500), ReliefLayout.Od(2), L10n.T("Line from the closed drain pump to the slop tank"), Style));
            var oilOut = res.Separator + new Vec3(0, b.SeparatorLengthMm / 2 - 800, 1450);
            model.Equipment.Add(ReliefLayout.Line(Prefix + "oil-line", "OWS-OIL", Route(oilOut, res.Slop + new Vec3(0, -2200, 600), 600), ReliefLayout.Od(2), L10n.T("Oil from the oil-water separator to the slop tank"), Style));
            var waterOut = res.Separator + new Vec3(0, b.SeparatorLengthMm / 2, 300);
            model.Equipment.Add(ReliefLayout.Line(Prefix + "water-line", "OWS-WTR", new[] { waterOut, new Vec3(waterOut.X, waterOut.Y + 1000, -300), new Vec3(res.Treatment.X - side * 4000, waterOut.Y + 1000, -300) }, sewerOd, L10n.T("Water from the oil-water separator to the effluent treatment"), Style, Sewer));
            var outfall = new[] { res.Treatment + new Vec3(side * 4000, 0, -500), res.Outfall + new Vec3(0, 0, -500) };
            model.Equipment.Add(ReliefLayout.Line(Prefix + "outfall-line", "OUTFALL", outfall, sewerOd, L10n.T("Treated water to the outfall"), Style, Sewer));
            var head = Item("outfall", "OUTFALL", res.Outfall, L10n.T("Outfall of the treated water"));
            head.Parts.Add(Primitive.Box("outfall headwall", new Vec3(0, 0, 0), 600, 2400, 1400, EquipmentTemplates.Concrete));
            model.Equipment.Add(head);
            return res;
        }

        /// <summary>A route above grade between two points at a height: up, across in X, across in Y, and down.</summary>
        static Vec3[] Route(Vec3 a, Vec3 b, double z) =>
            new[] { a, new Vec3(a.X, a.Y, Math.Max(z, a.Z)), new Vec3(b.X, a.Y, Math.Max(z, a.Z)), new Vec3(b.X, b.Y, Math.Max(z, a.Z)), b };

        /// <summary>
        /// A buried header that takes branches at points of grade: along a line of constant Y inside the area, from the far end
        /// to the near edge of the plant, then out to the inlet. Empty when it doesn't have any branch.
        /// </summary>
        static List<Vec3> Header(List<Vec3> inlets, double y, double z, Vec3 to, double edge, int side)
        {
            if (inlets.Count == 0) return new List<Vec3>();
            var far = side > 0 ? inlets.Min(p => p.X) : inlets.Max(p => p.X);
            var pts = new List<Vec3> { new Vec3(far, y, z), new Vec3(edge + side * 1500, y, z), new Vec3(edge + side * 1500, to.Y, z) };
            pts.Add(new Vec3(to.X, to.Y, z));
            if (Math.Abs(to.Z - z) > 1) pts.Add(to);
            return pts;
        }

        /// <summary>The manholes of a sewer: at its ends and bends.</summary>
        static IEnumerable<Vec3> Manholes(List<Vec3> route)
        {
            for (var i = 0; i < route.Count; i++)
            {
                if (i > 0 && i < route.Count - 1 && Math.Abs(route[i].Z - route[i - 1].Z) > 1) continue;
                yield return route[i];
            }
        }

        static void AddManhole(PlantModel model, Vec3 at, int i)
        {
            var m = Item("manhole-" + i.ToString(Inv), "MH", new Vec3(at.X, at.Y, 0), L10n.T("Manhole of the oily water sewer"));
            m.Parts.Add(Primitive.Cylinder("manhole cover", new Vec3(0, 0, -20), "Z", 800, 60, Grate, true));
            model.Equipment.Add(m);
        }

        /// <summary>
        /// The drain valve of a point, with a stub to its equipment, and under it a funnel (open) or the hub where the closed drain
        /// goes into the ground. Returns the point of grade the drain goes down at.
        /// </summary>
        static Vec3 AddValve(PlantModel model, DrainPoint p)
        {
            var od = ReliefLayout.Od(p.ValveNps);
            var body = Math.Max(160, 3 * od);
            // a line's drain hangs under its low point; the drain of a piece of equipment stands beside it
            var line = p.Kind == "line";
            var o = line ? p.At + new Vec3(0, 0, -400) : p.At;
            var item = Item("valve-" + ReliefLayout.Safe(p.Id), "DR-" + p.Tag, o,
                p.Route == "closed" ? L10n.T("Drain of {0} to the closed drain", p.Tag) : L10n.T("Drain of {0} to the oily water drain", p.Tag));
            item.Routed = true;
            item.Properties["Drain point"] = p.Id;
            item.Properties["Drain to"] = p.Route;
            item.Properties["Double block"] = p.DoubleBlock ? "yes" : "no";
            item.Properties["Fluid temperature (°C)"] = p.TemperatureC.ToString("0", Inv);
            item.Properties["Pressure (barg)"] = p.PressureBarg.ToString("0.#", Inv);
            item.InternalPipes.Add(new PipeRun { Tag = "drain", OuterDiameter = od, Pressure = p.PressureBarg * 1e5 + Atm, Temperature = p.TemperatureC + 273.15 });
            // the stub up to the line, or toward +Y to the equipment
            if (line) ReliefLayout.Pipe(item, "drain stub", new Vec3(0, 0, 400), new Vec3(0, 0, body / 2), od);
            else ReliefLayout.Pipe(item, "drain stub", new Vec3(0, 400, 0), new Vec3(0, body / 2, 0), od);
            var valves = p.DoubleBlock ? 2 : 1;
            var y = 0.0;
            for (var k = 1; k <= valves; k++)
            {
                var name = "drain valve " + k.ToString(Inv);
                item.Parts.Add(Primitive.Box(name + " body", new Vec3(0, y, 0), body, body, body, EquipmentTemplates.Valve, true));
                item.Parts.Add(Primitive.Cylinder(name + " stem", new Vec3(0, y, body / 2), "Z", 25, 150, EquipmentTemplates.Steel, true));
                item.Parts.Add(Primitive.Torus(name + " handwheel", new Vec3(0, y, body / 2 + 150), 90, 10, EquipmentTemplates.Valve));
                if (k < valves) ReliefLayout.Pipe(item, "drain spool", new Vec3(0, y - body / 2, 0), new Vec3(0, y - body - 150 + body / 2, 0), od);
                y -= body + 150;
            }
            var outlet = new Vec3(0, y + body + 150 - body / 2 - 150, 0);
            ReliefLayout.Pipe(item, "drain outlet", new Vec3(0, y + body + 150 - body / 2, 0), outlet, od);
            if (p.Route == "open")
            {
                // the drain falls free into the funnel, with the gap that shows the flow
                ReliefLayout.Pipe(item, "drain outlet", outlet, new Vec3(outlet.X, outlet.Y, -o.Z + 500), od);
                item.Parts.Add(Primitive.Cylinder("drain funnel", new Vec3(outlet.X, outlet.Y, -o.Z), "Z", 300, 350, Funnel, true));
            }
            else
            {
                ReliefLayout.Pipe(item, "drain outlet", outlet, new Vec3(outlet.X, outlet.Y, -o.Z), od);
                item.Parts.Add(Primitive.Cylinder("closed drain hub", new Vec3(outlet.X, outlet.Y, -o.Z), "Z", 2.5 * od, 150, EquipmentTemplates.Steel, true));
            }
            item.FootprintX = body;
            item.FootprintY = -y / 2 + body;
            model.Equipment.Add(item);
            return new Vec3(o.X + outlet.X, o.Y + outlet.Y, 0);
        }

        static void AddCurb(PlantModel model, double x0, double y0, double x1, double y1)
        {
            var c = Item("curb", "CURB", new Vec3((x0 + x1) / 2, (y0 + y1) / 2, 0), L10n.T("Curb of the paved process area"));
            double w = x1 - x0, h = y1 - y0, t = 200, z = 75;
            c.Parts.Add(Primitive.Box("curb", new Vec3(0, -h / 2, z), w + t, t, 150, EquipmentTemplates.Concrete));
            c.Parts.Add(Primitive.Box("curb", new Vec3(0, h / 2, z), w + t, t, 150, EquipmentTemplates.Concrete));
            c.Parts.Add(Primitive.Box("curb", new Vec3(-w / 2, 0, z), t, h, 150, EquipmentTemplates.Concrete));
            c.Parts.Add(Primitive.Box("curb", new Vec3(w / 2, 0, z), t, h, 150, EquipmentTemplates.Concrete));
            model.Equipment.Add(c);
        }

        /// <summary>The catch basins of the paved area, on a grid; returns the points they drain down at.</summary>
        static List<Vec3> AddBasins(PlantModel model, DrainageBasis b, double x0, double y0, double x1, double y1)
        {
            var at = new List<Vec3>();
            var n = Math.Max(1, b.CatchBasins);
            double w = x1 - x0, h = y1 - y0;
            var nx = Math.Max(1, (int)Math.Round(Math.Sqrt(n * w / Math.Max(h, 1))));
            var ny = (int)Math.Ceiling(n / (double)nx);
            var placed = model.Equipment.Where(e => e != null && e.Visible && !(e.Name ?? "").StartsWith(Prefix)).ToList();
            var k = 0;
            for (var j = 0; j < ny && k < n; j++)
                for (var i = 0; i < nx && k < n; i++, k++)
                {
                    var p = new Vec3(x0 + (i + 0.5) * w / nx, y0 + (j + 0.5) * h / ny, 0);
                    // off the foundations: a step away from equipment it would sit under
                    var hit = placed.FirstOrDefault(e => Math.Abs(e.Origin.X - p.X) < e.FootprintX + 500 && Math.Abs(e.Origin.Y - p.Y) < e.FootprintY + 500);
                    if (hit != null) p = new Vec3(p.X, hit.Origin.Y - hit.FootprintY - 900, 0);
                    var basin = Item("basin-" + k.ToString(Inv), "CB-" + (k + 1).ToString(Inv), p, L10n.T("Catch basin of the process area"));
                    basin.Parts.Add(Primitive.Box("catch basin grate", new Vec3(0, 0, 10), 600, 600, 40, Grate, true));
                    model.Equipment.Add(basin);
                    at.Add(p);
                }
            return at;
        }

        static void AddPit(PlantModel model, Result res, DrainageBasis b, double pitL, double pitW)
        {
            var depth = b.DrumDiameterMm + 1200;
            var pit = Item("pit", "CD-PIT", new Vec3(res.Drum.X, res.Drum.Y, 0), L10n.T("Pit of the closed drain drum"));
            const double t = 250;
            pit.Parts.Add(Primitive.Box("pit wall", new Vec3(0, -pitW / 2, (300 - depth) / 2), pitL, t, depth + 300, EquipmentTemplates.Concrete));
            pit.Parts.Add(Primitive.Box("pit wall", new Vec3(0, pitW / 2, (300 - depth) / 2), pitL, t, depth + 300, EquipmentTemplates.Concrete));
            pit.Parts.Add(Primitive.Box("pit wall", new Vec3(-pitL / 2, 0, (300 - depth) / 2), t, pitW, depth + 300, EquipmentTemplates.Concrete));
            pit.Parts.Add(Primitive.Box("pit wall", new Vec3(pitL / 2, 0, (300 - depth) / 2), t, pitW, depth + 300, EquipmentTemplates.Concrete));
            pit.Parts.Add(Primitive.Box("pit floor", new Vec3(0, 0, -depth), pitL, pitW, 250, EquipmentTemplates.Concrete));
            // the grating over the opening, at the top of the walls
            pit.Parts.Add(Primitive.Box("pit grating", new Vec3(0, 0, 300), pitL - t, pitW - t, 40, EquipmentTemplates.Grating, true));
            // a railing round the opening
            foreach (var sy in new[] { -1, 1 })
                pit.Parts.Add(Primitive.Box("pit railing", new Vec3(0, sy * (pitW / 2 + 150), 1100), pitL, 50, 50, EquipmentTemplates.SafetyYellow, true));
            foreach (var sx in new[] { -1, 1 })
                pit.Parts.Add(Primitive.Box("pit railing", new Vec3(sx * (pitL / 2 + 150), 0, 1100), 50, pitW, 50, EquipmentTemplates.SafetyYellow, true));
            foreach (var sx in new[] { -1, 1 })
                foreach (var sy in new[] { -1, 1 })
                    pit.Parts.Add(Primitive.Box("pit railing post", new Vec3(sx * (pitL / 2 + 150), sy * (pitW / 2 + 150), 600), 50, 50, 1100, EquipmentTemplates.SafetyYellow, true));
            pit.FootprintX = pitL / 2 + 300;
            pit.FootprintY = pitW / 2 + 300;
            model.Equipment.Add(pit);

            var drum = EquipmentTemplates.HorizontalVessel(b.DrumDiameterMm, b.DrumLengthMm, 0, EquipmentTemplates.Steel);
            drum.Name = Prefix + "drum";
            drum.Tag = "V-CD";
            drum.Style = Style;
            drum.Description = L10n.T("Closed drain drum: {0} m³", b.DrumM3.ToString("0.#", Inv));
            drum.Origin = new Vec3(res.Drum.X, res.Drum.Y, res.Drum.Z - b.DrumDiameterMm / 2);
            model.Equipment.Add(drum);

            // the vertical pump on a plate over the end of the pit, its column down into the drum
            res.Pump = new Vec3(res.Drum.X + b.DrumLengthMm / 2 - 600, res.Drum.Y, 0);
            var pump = Item("pump", "P-CD", res.Pump, L10n.T("Closed drain pump: {0} m³/h to the slop tank", b.PumpM3h.ToString("0", Inv)));
            pump.Parts.Add(Primitive.Box("pump plate", new Vec3(0, 0, 320), 1200, 1200, 40, EquipmentTemplates.Grating, true));
            pump.Parts.Add(Primitive.Cylinder("pump column", new Vec3(0, 0, res.Drum.Z + b.DrumDiameterMm / 2 - 100), "Z", 150, -res.Drum.Z - b.DrumDiameterMm / 2 + 450, EquipmentTemplates.Steel, true));
            pump.Parts.Add(Primitive.Cylinder("pump casing", new Vec3(0, 0, 340), "Z", 350, 500, EquipmentTemplates.PumpCasing, true));
            pump.Parts.Add(Primitive.Cylinder("pump motor", new Vec3(0, 0, 840), "Z", 420, 700, EquipmentTemplates.Motor, true));
            pump.FootprintX = pump.FootprintY = 600;
            model.Equipment.Add(pump);
        }

        static void AddSlop(PlantModel model, Vec3 at)
        {
            var tank = Item("slop", "TK-SLOP", at, L10n.T("Slop tank"));
            tank.Parts.Add(Primitive.Cylinder("slop tank shell", new Vec3(0, 0, 0), "Z", 4000, 5000, EquipmentTemplates.Tank, true));
            // the bund: low walls 2 m round the tank
            const double r = 4000, hb = 1000, t = 200;
            tank.Parts.Add(Primitive.Box("bund wall", new Vec3(0, -r, hb / 2), 2 * r, t, hb, EquipmentTemplates.Concrete));
            tank.Parts.Add(Primitive.Box("bund wall", new Vec3(0, r, hb / 2), 2 * r, t, hb, EquipmentTemplates.Concrete));
            tank.Parts.Add(Primitive.Box("bund wall", new Vec3(-r, 0, hb / 2), t, 2 * r, hb, EquipmentTemplates.Concrete));
            tank.Parts.Add(Primitive.Box("bund wall", new Vec3(r, 0, hb / 2), t, 2 * r, hb, EquipmentTemplates.Concrete));
            tank.Envelope = new Envelope { Kind = EnvelopeKind.VerticalCylinder, HalfX = 2000, HalfY = 2000, ZBottom = 0, ZTop = 5000 };
            tank.FootprintX = tank.FootprintY = r + 300;
            model.Equipment.Add(tank);
        }

        static void AddSeparator(PlantModel model, DrainageBasis b, Vec3 at)
        {
            // a concrete basin standing on grade, its water 400 mm under the top of the walls
            double w = b.SeparatorWidthMm, l = b.SeparatorLengthMm, wall = 1800, t = 300;
            var sep = Item("separator", "OWS", at, L10n.T("Oil-water separator (API 421): {0} m³/h", b.SeparatorM3h.ToString("0", Inv)));
            sep.Parts.Add(Primitive.Box("separator wall", new Vec3(-w / 2, 0, wall / 2), t, l + t, wall, EquipmentTemplates.Concrete));
            sep.Parts.Add(Primitive.Box("separator wall", new Vec3(w / 2, 0, wall / 2), t, l + t, wall, EquipmentTemplates.Concrete));
            sep.Parts.Add(Primitive.Box("separator wall", new Vec3(0, -l / 2, wall / 2), w + t, t, wall, EquipmentTemplates.Concrete));
            sep.Parts.Add(Primitive.Box("separator wall", new Vec3(0, l / 2, wall / 2), w + t, t, wall, EquipmentTemplates.Concrete));
            sep.Parts.Add(Primitive.Box("separator floor", new Vec3(0, 0, 100), w, l, 200, EquipmentTemplates.Concrete));
            sep.Parts.Add(Primitive.Box("separator water", new Vec3(0, 0, wall - 450), w, l, 100, Water));
            // the oil skimmer near the outlet end, and the baffle near the inlet
            sep.Parts.Add(Primitive.Cylinder("oil skimmer", new Vec3(-w / 2, l / 2 - 800, wall - 350), "X", 200, w, EquipmentTemplates.Steel, true));
            sep.Parts.Add(Primitive.Box("separator baffle", new Vec3(0, -l / 2 + 1000, wall - 700), w, 100, 900, EquipmentTemplates.Concrete));
            sep.FootprintX = w / 2 + t;
            sep.FootprintY = l / 2 + t;
            model.Equipment.Add(sep);
        }

        static void AddTreatment(PlantModel model, Vec3 at)
        {
            var et = Item("treatment", "ETP", at, L10n.T("Effluent treatment"));
            et.Parts.Add(Primitive.Box("treatment building", new Vec3(0, 0, 2000), 8000, 6000, 4000, "#c8c2b4"));
            et.Parts.Add(Primitive.Box("treatment roof", new Vec3(0, 0, 4100), 8400, 6400, 200, "#6b6f73"));
            et.FootprintX = 4300;
            et.FootprintY = 3300;
            model.Equipment.Add(et);
        }
    }
}
