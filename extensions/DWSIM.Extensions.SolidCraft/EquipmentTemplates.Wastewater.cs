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

namespace DWSIM.Extensions.SolidCraft
{
    // The open-air structures of a treatment plant: aeration tanks with their zones, sequencing
    // batch reactors, flotation units, oil separators, sand filters, contact and UV channels,
    // ponds, UASB reactors and the inlet works. Each one is a concrete structure with what an
    // operator sees on it: the water with its surface (aerated, calm, with float or oil), the
    // walkways and handrails, the air pipes, the mixers, the skimmers and the buildings next to
    // it. Every length is in mm, the item stands on Z = 0 and the origin is the centre of the
    // main structure.
    public static partial class EquipmentTemplates
    {
        public const string MixedLiquor = "#7d6c47";
        public const string ClearWater = "#4b8db3";
        public const string PondWater = "#4f7f55";
        public const string AnaerobicWater = "#4d4a40";
        public const string FloatLayer = "#9a8160";
        public const string OilFilm = "#2f2a22";
        public const string Sand = "#cbb88f";
        public const string Earth = "#8f7d5c";
        public const string Grass = "#6f8f4a";
        public const string AirPipe = "#3f78b0";
        public const string GasPipe = "#d8b52b";
        public const string Roof = "#56636e";
        public const string Fibreglass = "#9fb3a5";
        public const string Container = "#3f7a4a";
        public const string UvGlow = "#8f6cff";

        /// <summary>What a zone of an aeration tank holds.</summary>
        public enum ZoneKind { Anoxic, Aerobic, Carriers, Mabr, Membranes }

        /// <summary>One zone of an aeration tank: its volume (m3) and what it holds.</summary>
        public struct Zone
        {
            public double Volume;
            public ZoneKind Kind;
            public Zone(double volume, ZoneKind kind) { Volume = volume; Kind = kind; }
        }

        /// <summary>A liquid surface: a thin slab whose top is the water level, painted by the 3D window.</summary>
        public static Primitive Surface(string name, double x, double y, double level, double sx, double sy, string color, string effect)
        {
            var p = Primitive.Box(name, new Vec3(x, y, level - 40), sx, sy, 80, color);
            p.NoClash = true;
            p.Material = null;
            p.Effect = effect;
            return p;
        }

        static Primitive ConcreteBox(string name, double x, double y, double z, double sx, double sy, double sz)
        {
            var p = Primitive.Box(name, new Vec3(x, y, z), sx, sy, sz, Concrete);
            p.Material = null;
            return p;
        }

        /// <summary>A handrail from a to b (horizontal, along X or Y) on a deck at height z: posts, a top rail and a knee rail.</summary>
        public static void Handrail(EquipmentItem item, string name, double xa, double ya, double xb, double yb, double z)
        {
            var len = Math.Sqrt((xb - xa) * (xb - xa) + (yb - ya) * (yb - ya));
            if (len < 300) return;
            var alongX = Math.Abs(xb - xa) >= Math.Abs(yb - ya);
            double cx = (xa + xb) / 2, cy = (ya + yb) / 2;
            foreach (var h in new[] { 1100.0, 550.0 })
            {
                var r = alongX ? Primitive.Box(name + " rail", new Vec3(cx, cy, z + h), len, 45, 45, SafetyYellow)
                               : Primitive.Box(name + " rail", new Vec3(cx, cy, z + h), 45, len, 45, SafetyYellow);
                r.NoClash = true;
                item.Parts.Add(r);
            }
            var posts = (int)Math.Min(30, Math.Max(2, Math.Ceiling(len / 2500) + 1));
            for (var i = 0; i < posts; i++)
            {
                var f = i / (double)(posts - 1);
                var p = Primitive.Box(name + " post", new Vec3(xa + f * (xb - xa), ya + f * (yb - ya), z + 550), 50, 50, 1100, SafetyYellow);
                p.NoClash = true;
                item.Parts.Add(p);
            }
        }

        /// <summary>A grating walkway from a to b at height z, of a width, with handrails on both sides.</summary>
        public static void Walkway(EquipmentItem item, string name, double xa, double ya, double xb, double yb, double z, double width)
        {
            var alongX = Math.Abs(xb - xa) >= Math.Abs(yb - ya);
            double cx = (xa + xb) / 2, cy = (ya + yb) / 2;
            var len = alongX ? Math.Abs(xb - xa) : Math.Abs(yb - ya);
            var g = alongX ? Primitive.Box(name, new Vec3(cx, cy, z + 25), len, width, 50, Grating)
                           : Primitive.Box(name, new Vec3(cx, cy, z + 25), width, len, 50, Grating);
            g.NoClash = true;
            item.Parts.Add(g);
            if (alongX)
            {
                Handrail(item, name + " A", xa, cy - width / 2, xb, cy - width / 2, z + 50);
                Handrail(item, name + " B", xa, cy + width / 2, xb, cy + width / 2, z + 50);
            }
            else
            {
                Handrail(item, name + " A", cx - width / 2, ya, cx - width / 2, yb, z + 50);
                Handrail(item, name + " B", cx + width / 2, ya, cx + width / 2, yb, z + 50);
            }
        }

        /// <summary>A small building: walls, a roof slab with an overhang, a door and a row of windows on the -Y side.</summary>
        public static EquipmentItem Building(double lx, double ly, double h, string color = null)
        {
            var item = new EquipmentItem();
            item.Parts.Add(ConcreteBox("slab", 0, 0, 75, lx + 600, ly + 600, 150));
            var body = Primitive.Box("walls", new Vec3(0, 0, 150 + h / 2), lx, ly, h, color ?? Shelter);
            body.Material = null;
            item.Parts.Add(body);
            var roof = Primitive.Box("roof", new Vec3(0, 0, 150 + h + 100), lx + 500, ly + 500, 200, Roof);
            roof.Material = null;
            item.Parts.Add(roof);
            item.Parts.Add(Primitive.Box("door", new Vec3(-lx / 4, -ly / 2 - 30, 150 + 1100), 1200, 60, 2200, Motor));
            var windows = (int)Math.Max(1, Math.Min(6, Math.Floor(lx / 3000)));
            for (var i = 0; i < windows; i++)
            {
                var x = lx / 2 - (i + 0.5) * (lx / 2) / windows;
                item.Parts.Add(Primitive.Box("window", new Vec3(x, -ly / 2 - 30, 150 + h * 0.6), 1200, 60, 900, "#6f8fa8"));
            }
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 150, ZTop = 150 + h + 200 };
            return item;
        }

        /// <summary>A blower house sized for an air flow scale k (1 for about 3000 m3 of aerated tank): the building with its air intake silencers.</summary>
        public static EquipmentItem BlowerHouse(double k)
        {
            var lx = 9000 * k;
            var ly = 6000 * Math.Sqrt(k);
            var item = Building(lx, ly, 4500);
            for (var i = 0; i < 3; i++)
                item.Parts.Add(Primitive.Cylinder("intake silencer " + (i + 1), new Vec3(-lx / 2 + (i + 1) * lx / 4, ly / 2 - 900, 150 + 4500 + 200), "Z", 700, 1600, Steel, true));
            return item;
        }

        /// <summary>
        /// An aeration tank: zones in series in lanes that fold back on themselves when the tank is
        /// long, walls 300 mm thick, 500 mm of freeboard, walkways on the long walls, the air
        /// header with the drop pipes of the aerated zones, mixers in the anoxic zones, carrier
        /// sieves, membrane modules and cassettes, and the blower house at the -X end when any
        /// zone is aerated.
        /// </summary>
        public static EquipmentItem AerationTank(IList<Zone> zones, double depth)
        {
            const double t = 300, freeboard = 500;
            depth = Clamp(depth, 2500, 10000);
            var top = depth + freeboard;
            var areas = zones.Select(z => Math.Max(z.Volume, 1) / (depth / 1000) * 1e6).ToArray();   // mm2
            var mean = areas.Average();
            var w = Clamp(Math.Sqrt(mean / 1.5), 4000, 25000);
            var lengths = areas.Select(a => Math.Max(3000, a / w)).ToArray();
            var total = lengths.Sum();
            var rows = (int)Math.Max(1, Math.Min(zones.Count, Math.Ceiling(Math.Sqrt(total / (3.0 * w)))));

            // zones go into the lanes in order, a lane taking zones until it holds its share of the length
            var lane = new int[zones.Count];
            {
                double share = total / rows, run = 0;
                var r = 0;
                for (var i = 0; i < zones.Count; i++)
                {
                    if (run > 0 && run + lengths[i] / 2 > share * (r + 1) && r < rows - 1) r++;
                    lane[i] = r;
                    run += lengths[i];
                }
                rows = lane.Max() + 1;
            }
            // each lane holds its zones and the walls between them; the shorter lanes stretch their
            // zones so that every lane runs the whole length of the tank
            var laneSum = new double[rows];
            var laneCount = new int[rows];
            for (var i = 0; i < zones.Count; i++) { laneSum[lane[i]] += lengths[i]; laneCount[lane[i]]++; }
            var inner = Enumerable.Range(0, rows).Max(r => laneSum[r] + (laneCount[r] - 1) * t);
            var lx = inner + 2 * t;
            var ly = rows * (w + t) + t;
            double x0 = -lx / 2, y0 = -ly / 2;

            var item = new EquipmentItem();
            item.Parts.Add(ConcreteBox("floor", 0, 0, t / 2, lx, ly, t));
            for (var r = 0; r <= rows; r++)
                item.Parts.Add(ConcreteBox("long wall " + (r + 1), 0, y0 + t / 2 + r * (w + t), top / 2, lx, t, top));
            item.Parts.Add(ConcreteBox("end wall A", x0 + t / 2, 0, top / 2, t, ly, top));
            item.Parts.Add(ConcreteBox("end wall B", x0 + lx - t / 2, 0, top / 2, t, ly, top));

            // each lane takes its air from a header on the long wall at its -Y side
            double WallY(int r) => y0 + t / 2 + r * (w + t);
            var airHeaderY = WallY(0);
            var airLanes = new bool[rows];
            var aerated = false;
            var cursor = new double[rows];
            var seen = new int[rows];
            var membraneCells = new List<(double X, double Y, double L)>();
            for (var i = 0; i < zones.Count; i++)
            {
                var r = lane[i];
                var forward = r % 2 == 0;
                var len = lengths[i] * (inner - (laneCount[r] - 1) * t) / laneSum[r];
                double xa = forward ? x0 + t + cursor[r] : x0 + lx - t - cursor[r] - len;
                cursor[r] += len + t;
                seen[r]++;
                var xc = xa + len / 2;
                var yc = y0 + t + r * (w + t) + w / 2;
                // the wall after the zone, unless the zone is the last of its lane
                if (seen[r] < laneCount[r])
                {
                    var xEnd = forward ? xa + len + t / 2 : xa - t / 2;
                    item.Parts.Add(ConcreteBox("cross wall " + (i + 1), xEnd, yc, top / 2, t, w, top));
                }

                var kind = zones[i].Kind;
                string effect, color = MixedLiquor;
                switch (kind)
                {
                    case ZoneKind.Anoxic: effect = "mixed"; break;
                    case ZoneKind.Carriers: effect = "carriers"; break;
                    case ZoneKind.Mabr: effect = "mixed"; break;
                    default: effect = "aerated"; break;
                }
                item.Parts.Add(Surface("zone " + (i + 1) + " water", xc, yc, depth, len, w, color, effect));

                if (kind == ZoneKind.Anoxic)
                {
                    // a submersible mixer on its guide mast, with the davit that lifts it
                    var mx = xc;
                    var my = yc - w / 2 + 600;
                    item.Parts.Add(Primitive.Box("zone " + (i + 1) + " mixer mast", new Vec3(mx, my, (top + 1600) / 2), 120, 120, top + 1600, Steel, true));
                    item.Parts.Add(Primitive.Box("zone " + (i + 1) + " mixer davit", new Vec3(mx, my + 500, top + 1550), 120, 1100, 120, Steel, true));
                    item.Parts.Add(Primitive.Cylinder("zone " + (i + 1) + " mixer", new Vec3(mx - 450, my + 400, depth * 0.45), "X", 650, 900, Motor));
                }
                else
                {
                    aerated = aerated || kind != ZoneKind.Mabr;
                    if (kind != ZoneKind.Mabr) airLanes[r] = true;
                    // drop pipes from the header on the walkway down to the diffuser grid
                    var drops = (int)Clamp(Math.Round(len / 6000), 1, 8);
                    for (var d = 0; d < drops; d++)
                    {
                        var dx = xa + (d + 0.5) * len / drops;
                        if (kind == ZoneKind.Mabr) break;
                        var dy = WallY(r) + t / 2 + 400;
                        item.Parts.Add(Primitive.Cylinder("zone " + (i + 1) + " air drop " + (d + 1), new Vec3(dx, dy, 400), "Z", 160, top + 800 - 400, AirPipe));
                        item.Parts.Add(Primitive.Cylinder("zone " + (i + 1) + " air branch " + (d + 1), new Vec3(dx, WallY(r), top + 800), "Y", 160, dy - WallY(r), AirPipe));
                    }
                    if (kind == ZoneKind.Carriers)
                    {
                        // the stainless sieve that keeps the carriers in the zone
                        var sx = forward ? xa + len - 250 : xa + 250;
                        item.Parts.Add(Primitive.Box("zone " + (i + 1) + " carrier sieve", new Vec3(sx, yc, depth / 2 + 300), 250, Math.Min(4000, w * 0.4), depth - 600, Stainless, true));
                    }
                    if (kind == ZoneKind.Mabr)
                    {
                        var nx = (int)Clamp(Math.Floor(len / 3500), 1, 10);
                        var ny = (int)Clamp(Math.Floor(w / 3500), 1, 6);
                        for (var a = 0; a < nx; a++)
                            for (var b = 0; b < ny; b++)
                            {
                                var mx = xa + (a + 0.5) * len / nx;
                                var my = yc - w / 2 + (b + 0.5) * w / ny;
                                item.Parts.Add(Primitive.Box("zone " + (i + 1) + " membrane module", new Vec3(mx, my, depth / 2 + 200), 2200, 2200, depth - 1200, Stainless, true));
                                item.Parts.Add(Primitive.Box("zone " + (i + 1) + " module manifold", new Vec3(mx, my, depth + 150), 2400, 300, 300, AirPipe));
                            }
                    }
                    if (kind == ZoneKind.Membranes) membraneCells.Add((xc, yc, len));
                }
            }

            foreach (var (mx0, my0, mlen) in membraneCells)
            {
                // the membrane cassettes in two rows with the permeate header over them
                var n = (int)Clamp(Math.Floor(mlen / 2600), 1, 12);
                foreach (var side in new[] { -1, 1 })
                    for (var k = 0; k < n; k++)
                    {
                        var cx = mx0 - mlen / 2 + (k + 0.5) * mlen / n;
                        var cy = my0 + side * Math.Min(1600, w / 4);
                        item.Parts.Add(Primitive.Box("membrane cassette", new Vec3(cx, cy, depth / 2 + 500), 1900, 1200, depth - 600, Stainless, true));
                    }
                item.Parts.Add(Primitive.Cylinder("permeate header", new Vec3(mx0 - mlen / 2 + 300, my0, depth + 700), "X", 250, mlen - 600, PumpCasing));
            }

            // walkways on every long wall, with handrails
            for (var r = 0; r <= rows; r++)
                Walkway(item, "walkway " + (r + 1), x0, y0 + t / 2 + r * (w + t), x0 + lx, y0 + t / 2 + r * (w + t), top, 1500);
            Handrail(item, "end rail A", x0 + t / 2, y0, x0 + t / 2, y0 + ly, top);
            Handrail(item, "end rail B", x0 + lx - t / 2, y0, x0 + lx - t / 2, y0 + ly, top);

            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            if (aerated)
            {
                var last = 0;
                for (var r = 0; r < rows; r++)
                {
                    if (!airLanes[r]) continue;
                    item.Parts.Add(Primitive.Cylinder("air header " + (r + 1), new Vec3(x0 - 1500, WallY(r), top + 800), "X", 450, lx + 1500, AirPipe));
                    last = r;
                }
                if (last > 0)
                    item.Parts.Add(Primitive.Cylinder("air manifold", new Vec3(x0 - 1500, WallY(0), top + 800), "Y", 450, WallY(last) - WallY(0), AirPipe));
                var vol = zones.Where(z => z.Kind != ZoneKind.Anoxic).Sum(z => z.Volume);
                var house = BlowerHouse(Clamp(Math.Pow(Math.Max(vol, 300) / 3000, 1.0 / 3), 0.45, 2.2));
                var hx = x0 - 3000 - house.Envelope.HalfX;
                Attach(item, house, new Vec3(hx, y0 + house.Envelope.HalfY, 0), "blower house");
                item.Parts.Add(Primitive.Cylinder("air main", new Vec3(hx + house.Envelope.HalfX, airHeaderY, 3000), "X", 450, x0 - 1500 - (hx + house.Envelope.HalfX), AirPipe));
                item.Parts.Add(Primitive.Cylinder("air riser", new Vec3(x0 - 1500, airHeaderY, 3000), "Z", 450, top + 800 - 3000, AirPipe));
            }
            item.Properties["Zones"] = zones.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return item;
        }

        /// <summary>
        /// An oxidation ditch: a racetrack channel round a central island wall, with the surface
        /// rotors across the channel and the water moving round the loop.
        /// </summary>
        public static EquipmentItem OxidationDitch(double volume, double depth, double channel)
        {
            const double t = 300;
            depth = Clamp(depth, 2000, 6000);
            channel = Clamp(channel, 3000, 15000);
            var top = depth + 500;
            var length = Clamp(volume / (depth / 1000) * 1e6 / (2 * channel), 4 * channel, 400000);   // straight run of each channel
            var lx = length + 2 * channel + 2 * t;
            var ly = 2 * channel + 3 * t;
            var item = new EquipmentItem();
            item.Parts.Add(ConcreteBox("floor", 0, 0, t / 2, lx, ly, t));
            foreach (var s in new[] { -1, 1 })
            {
                item.Parts.Add(ConcreteBox("outer wall", 0, s * (ly - t) / 2, top / 2, lx, t, top));
                item.Parts.Add(ConcreteBox("end wall", s * (lx - t) / 2, 0, top / 2, t, ly, top));
            }
            item.Parts.Add(ConcreteBox("island wall", 0, 0, top / 2, length, t, top));
            var water = Surface("channel water", 0, 0, depth, lx - 2 * t, ly - 2 * t, MixedLiquor, "aerated");
            item.Parts.Add(water);
            foreach (var s in new[] { -1, 1 })
            {
                var y = s * (t / 2 + channel / 2);
                var x = s * length / 3;
                item.Parts.Add(Primitive.Cylinder("rotor", new Vec3(x, y - channel / 2, depth + 100), "Y", 1000, channel, Steel, true));
                item.Parts.Add(Primitive.Box("rotor drive", new Vec3(x, y - s * (channel / 2 + 900), top + 500), 1200, 1200, 1000, Motor));
                item.Parts.Add(Primitive.Box("rotor bridge", new Vec3(x, y, top + 50), 1500, channel + 600, 100, Grating));
            }
            Walkway(item, "walkway", -length / 2, 0, length / 2, 0, top, 1500);
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            return item;
        }

        /// <summary>
        /// Sequencing batch reactors side by side, each with its floating decanter on two arms, the
        /// air drop pipes and the cycle shown on the water (aerated, settling); the blower house goes at -X.
        /// </summary>
        public static EquipmentItem SequencingBatchReactors(int reactors, double volume, double depth)
        {
            const double t = 300;
            reactors = Math.Max(1, Math.Min(reactors, 8));
            depth = Clamp(depth, 3000, 8000);
            var top = depth + 800;
            var area = Math.Max(volume, 20) / (depth / 1000) * 1e6;
            var w = Clamp(Math.Sqrt(area / 1.4), 5000, 40000);
            var l = area / w;
            var lx = reactors * (l + t) + t;
            var ly = w + 2 * t;
            double x0 = -lx / 2;
            var item = new EquipmentItem();
            item.Parts.Add(ConcreteBox("floor", 0, 0, t / 2, lx, ly, t));
            foreach (var s in new[] { -1, 1 })
                item.Parts.Add(ConcreteBox("long wall", 0, s * (ly - t) / 2, top / 2, lx, t, top));
            for (var k = 0; k <= reactors; k++)
                item.Parts.Add(ConcreteBox("cross wall " + (k + 1), x0 + t / 2 + k * (l + t), 0, top / 2, t, w, top));
            for (var k = 0; k < reactors; k++)
            {
                var xc = x0 + t + k * (l + t) + l / 2;
                var settling = k % 2 == 1;
                item.Parts.Add(Surface("reactor " + (k + 1) + " water", xc, 0, settling ? depth - 600 : depth, l, w, settling ? "#6f6a50" : MixedLiquor, settling ? "calm" : "aerated"));
                // the decanter: a pipe across most of the width near the +X wall, hung on two arms from the wall top
                var dx = xc + l / 2 - 1500;
                var dz = (settling ? depth - 600 : depth) - 150;
                item.Parts.Add(Primitive.Cylinder("reactor " + (k + 1) + " decanter", new Vec3(dx, -w * 0.35, dz), "Y", 500, w * 0.7, Stainless, true));
                foreach (var s in new[] { -1, 1 })
                {
                    var arm = Primitive.Cylinder("reactor " + (k + 1) + " decanter arm", new Vec3(dx + 1200, s * w * 0.3, top - 300), "X", 250, 1, Stainless, true);
                    var from = new Vec3(dx + 1250, s * w * 0.3, top - 300);
                    var to = new Vec3(dx, s * w * 0.3, dz);
                    var d = to - from;
                    arm.Point = from;
                    arm.Height = d.Length;
                    arm.AxisVector = d.Normalized();
                    item.Parts.Add(arm);
                }
                var drops = (int)Clamp(Math.Round(l / 6000), 1, 6);
                for (var j = 0; j < drops; j++)
                    item.Parts.Add(Primitive.Cylinder("reactor " + (k + 1) + " air drop", new Vec3(x0 + t + k * (l + t) + (j + 0.5) * l / drops, -w / 2 + 500, 400), "Z", 160, top + 800 - 400, AirPipe));
            }
            foreach (var s in new[] { -1, 1 })
                Walkway(item, "walkway", x0, s * (ly / 2 - t / 2), x0 + lx, s * (ly / 2 - t / 2), top, 1500);
            item.Parts.Add(Primitive.Cylinder("air header", new Vec3(x0 - 1500, -w / 2 + 500, top + 800), "X", 400, lx + 1500, AirPipe));
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            var house = BlowerHouse(Clamp(Math.Pow(reactors * volume / 3000, 1.0 / 3), 0.45, 2.2));
            Attach(item, house, new Vec3(x0 - 3000 - house.Envelope.HalfX, -ly / 2 + house.Envelope.HalfY, 0), "blower house");
            return item;
        }

        /// <summary>
        /// A dissolved air flotation unit: the flocculation cell with its mixer, the flotation cell
        /// covered with float, the chain skimmer with its flights, the float beach and trough, and
        /// the saturator with the recycle pump beside the tank.
        /// </summary>
        public static EquipmentItem Flotation(double area)
        {
            const double t = 250, depth = 3000;
            var top = depth + 400;
            var w = Clamp(Math.Sqrt(Math.Max(area, 5) * 1e6 / 3.5), 2000, 9000);
            var l = Clamp(Math.Max(area, 5) * 1e6 / w, 4000, 40000);
            var floc = Clamp(0.25 * l, 2000, 6000);
            var lx = floc + l + 3 * t + 1500;
            var ly = w + 2 * t;
            double x0 = -lx / 2;
            var item = new EquipmentItem();
            item.Parts.Add(ConcreteBox("floor", 0, 0, t / 2, lx, ly, t));
            foreach (var s in new[] { -1, 1 })
                item.Parts.Add(Primitive.Box("side wall", new Vec3(0, s * (ly - t) / 2, top / 2), lx, t, top, Stainless, true));
            item.Parts.Add(Primitive.Box("end wall A", new Vec3(x0 + t / 2, 0, top / 2), t, w, top, Stainless, true));
            item.Parts.Add(Primitive.Box("baffle", new Vec3(x0 + t + floc + t / 2, 0, top / 2), t, w, top, Stainless, true));
            item.Parts.Add(Primitive.Box("end wall B", new Vec3(x0 + lx - t / 2, 0, top / 2), t, w, top, Stainless, true));
            item.Parts.Add(Surface("flocculation water", x0 + t + floc / 2, 0, depth, floc, w, "#6e7f80", "mixed"));
            item.Parts.Add(Primitive.Cylinder("flocculator drive", new Vec3(x0 + t + floc / 2, 0, top), "Z", 700, 900, Motor));
            var xf = x0 + 2 * t + floc;
            item.Parts.Add(Surface("float", xf + l / 2, 0, depth, l, w, FloatLayer, "float"));
            // the skimmer: two chains along the walls and flights across
            foreach (var s in new[] { -1, 1 })
                item.Parts.Add(Primitive.Box("skimmer chain", new Vec3(xf + l / 2, s * (w / 2 - 150), depth + 250), l, 120, 120, Skid, true));
            var flights = (int)Clamp(Math.Floor(l / 1500), 2, 24);
            for (var k = 0; k < flights; k++)
                item.Parts.Add(Primitive.Box("skimmer flight", new Vec3(xf + (k + 0.5) * l / flights, 0, depth + 150), 120, w - 300, 250, "#2d3640"));
            item.Parts.Add(Primitive.Box("float beach", new Vec3(x0 + lx - t - 750, 0, depth + 100), 1500, w, 200, Stainless, true));
            item.Parts.Add(Primitive.Box("float trough", new Vec3(x0 + lx - t - 300, 0, depth - 200), 500, w, 500, Stainless, true));
            item.Parts.Add(Primitive.Box("skimmer drive", new Vec3(x0 + lx - 600, -w / 2 - 400, top + 300), 800, 600, 600, Motor));
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            Handrail(item, "rail A", x0, -ly / 2, x0 + lx, -ly / 2, top);
            Handrail(item, "rail B", x0, ly / 2, x0 + lx, ly / 2, top);
            // the saturator and its recycle pump on the +Y side
            var sat = VerticalVessel(1200, 3000, 600, Steel, 0.5);
            var pump = Pump(0.8);
            var sx = x0 + floc;
            Attach(item, sat, new Vec3(sx, ly / 2 + 1500, 0), "saturator");
            Attach(item, pump, new Vec3(sx + 2200, ly / 2 + 1500, 0), "recycle pump");
            return item;
        }

        /// <summary>
        /// An API oil separator: bays side by side with the oil film near the outlet, the rotating
        /// slotted-pipe skimmers, the flight scraper and, when covered, the cover panels with the
        /// skimmer end left open; the oil sump stands at the outlet end.
        /// </summary>
        public static EquipmentItem OilSeparator(int bays, double width, double depth, double length, bool covered)
        {
            const double t = 300;
            bays = Math.Max(1, Math.Min(bays, 6));
            width = Clamp(width, 1500, 8000);
            depth = Clamp(depth, 900, 3000);
            length = Clamp(length, 6000, 80000);
            var top = depth + 500;
            var lx = length + 2 * t + 3000;       // the inlet forebay
            var ly = bays * (width + t) + t;
            double x0 = -lx / 2, y0 = -ly / 2;
            var item = new EquipmentItem();
            item.Parts.Add(ConcreteBox("floor", 0, 0, t / 2, lx, ly, t));
            for (var k = 0; k <= bays; k++)
                item.Parts.Add(ConcreteBox("bay wall " + (k + 1), 0, y0 + t / 2 + k * (width + t), top / 2, lx, t, top));
            item.Parts.Add(ConcreteBox("end wall A", x0 + t / 2, 0, top / 2, t, ly, top));
            item.Parts.Add(ConcreteBox("end wall B", x0 + lx - t / 2, 0, top / 2, t, ly, top));
            item.Parts.Add(ConcreteBox("forebay wall", x0 + t + 3000, 0, top / 2 - 400, t, ly - 2 * t, top - 800));
            for (var k = 0; k < bays; k++)
            {
                var yc = y0 + t + k * (width + t) + width / 2;
                var xs = x0 + 2 * t + 3000;
                item.Parts.Add(Surface("bay " + (k + 1) + " water", xs + length * 0.35, yc, depth, length * 0.7, width, "#556b63", "calm"));
                item.Parts.Add(Surface("bay " + (k + 1) + " oil", xs + length * 0.85, yc, depth, length * 0.3, width, OilFilm, "oil"));
                item.Parts.Add(Primitive.Cylinder("bay " + (k + 1) + " skimmer pipe", new Vec3(xs + length * 0.9, yc - width / 2, depth), "Y", 300, width, Steel, true));
                var flights = (int)Clamp(Math.Floor(length / 4000), 2, 16);
                for (var j = 0; j < flights; j++)
                    item.Parts.Add(Primitive.Box("bay " + (k + 1) + " flight", new Vec3(xs + (j + 0.5) * length / flights, yc, depth + 80), 120, width - 200, 160, "#2d3640"));
                if (covered)
                {
                    var panels = (int)Clamp(Math.Floor(length * 0.75 / 2500), 1, 30);
                    for (var j = 0; j < panels; j++)
                        item.Parts.Add(Primitive.Box("bay " + (k + 1) + " cover", new Vec3(xs + (j + 0.5) * 2500, yc, top + 40), 2420, width + t, 80, Fibreglass));
                }
            }
            Handrail(item, "rail A", x0, y0, x0 + lx, y0, top);
            Handrail(item, "rail B", x0, y0 + ly, x0 + lx, y0 + ly, top);
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            var sump = VerticalVessel(2000, 2500, 300, Steel, 0);
            Attach(item, sump, new Vec3(lx / 2 + 2000, 0, 0), "oil sump");
            Attach(item, Pump(0.7), new Vec3(lx / 2 + 2000, ly / 2 + 1500, 0), "oil pump");
            return item;
        }

        /// <summary>
        /// Gravity sand filters: cells in two rows on either side of the pipe gallery, each with the
        /// sand bed under clear water and the backwash troughs across it.
        /// </summary>
        public static EquipmentItem SandFilters(int cells, double cellArea)
        {
            const double t = 300, depth = 4500;
            cells = Math.Max(2, Math.Min(cells, 24));
            var top = depth + 500;
            var a = Clamp(cellArea, 5, 150) * 1e6;
            var cw = Math.Sqrt(a / 1.5);
            var cl = a / cw;
            var perRow = (int)Math.Ceiling(cells / 2.0);
            var gallery = 4000.0;
            var lx = perRow * (cw + t) + t;
            var ly = 2 * (cl + 2 * t) + gallery;
            double x0 = -lx / 2;
            var item = new EquipmentItem();
            var g = Building(lx, gallery, 3500);
            foreach (var p in g.Parts) if (p.Name != "slab" && p.Name != "door" && p.Name != "window") item.Parts.Add(p);
            foreach (var side in new[] { -1, 1 })
            {
                var yc = side * (gallery / 2 + t + cl / 2);
                item.Parts.Add(ConcreteBox("filter floor", 0, yc, t / 2, lx, cl + 2 * t, t));
                item.Parts.Add(ConcreteBox("filter wall", 0, yc + side * (cl / 2 + t / 2), top / 2, lx, t, top));
                item.Parts.Add(ConcreteBox("filter wall", 0, yc - side * (cl / 2 + t / 2), top / 2, lx, t, top));
                for (var k = 0; k <= perRow; k++)
                    item.Parts.Add(ConcreteBox("cell wall", x0 + t / 2 + k * (cw + t), yc, top / 2, t, cl, top));
                for (var k = 0; k < perRow; k++)
                {
                    if (side > 0 && k + perRow >= cells) break;
                    var xc = x0 + t + k * (cw + t) + cw / 2;
                    item.Parts.Add(Primitive.Box("sand", new Vec3(xc, yc, depth - 1800), cw, cl, 600, Sand));
                    item.Parts.Add(Surface("filter water", xc, yc, depth - 400, cw, cl, ClearWater, "clear"));
                    for (var j = 1; j <= 2; j++)
                        item.Parts.Add(ConcreteBox("backwash trough", xc - cw / 2 + j * cw / 3, yc, depth - 250, 400, cl, 500));
                }
                Handrail(item, "rail", x0, yc + side * (cl / 2 + t), x0 + lx, yc + side * (cl / 2 + t), top);
            }
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            return item;
        }

        /// <summary>A chlorine contact tank: a serpentine channel round baffle walls, with the dosing tank and pump beside it.</summary>
        public static EquipmentItem ContactChannel(double volume)
        {
            const double t = 300, depth = 3000;
            var top = depth + 500;
            var area = Clamp(volume, 10, 20000) / (depth / 1000) * 1e6;
            var passes = (int)Clamp(Math.Round(Math.Sqrt(area / 1e6) / 4), 3, 9);
            var lane = Clamp(Math.Sqrt(area / (passes * 6.0)), 1200, 8000);
            var l = area / (passes * lane);
            var lx = l + 2 * t;
            var ly = passes * (lane + t) + t;
            double y0 = -ly / 2;
            var item = new EquipmentItem();
            item.Parts.Add(ConcreteBox("floor", 0, 0, t / 2, lx, ly, t));
            item.Parts.Add(ConcreteBox("end wall A", -(lx - t) / 2, 0, top / 2, t, ly, top));
            item.Parts.Add(ConcreteBox("end wall B", (lx - t) / 2, 0, top / 2, t, ly, top));
            for (var k = 0; k <= passes; k++)
            {
                var y = y0 + t / 2 + k * (lane + t);
                if (k == 0 || k == passes)
                {
                    item.Parts.Add(ConcreteBox("side wall", 0, y, top / 2, lx, t, top));
                    continue;
                }
                // a baffle open at alternate ends
                var gap = Math.Max(lane, 1500);
                var bx = (k % 2 == 0 ? 1 : -1) * gap / 2;
                item.Parts.Add(ConcreteBox("baffle " + k, bx, y, top / 2, lx - 2 * t - gap, t, top));
            }
            item.Parts.Add(Surface("water", 0, 0, depth, lx - 2 * t, ly - 2 * t, ClearWater, "clear"));
            Handrail(item, "rail A", -lx / 2, y0, lx / 2, y0, top);
            Handrail(item, "rail B", -lx / 2, -y0, lx / 2, -y0, top);
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            var tank = StorageTank(2400, 2800);
            Attach(item, tank, new Vec3(-lx / 2 - 2500, y0 + 1500, 0), "hypochlorite tank");
            Attach(item, Pump(0.6), new Vec3(-lx / 2 - 2500, y0 + 4200, 0), "dosing pump");
            return item;
        }

        /// <summary>
        /// UV disinfection channels: concrete channels with two lamp banks each (module frames over
        /// the water, the glow of the lamps under it), the level gate at the end and the power cabinets.
        /// </summary>
        public static EquipmentItem UvChannels(int channels, double width)
        {
            const double t = 300, depth = 1500, l = 14000;
            channels = Math.Max(1, Math.Min(channels, 6));
            width = Clamp(width, 600, 3000);
            var top = depth + 500;
            var lx = l + 2 * t;
            var ly = channels * (width + t) + t;
            double y0 = -ly / 2;
            var item = new EquipmentItem();
            item.Parts.Add(ConcreteBox("floor", 0, 0, t / 2, lx, ly, t));
            for (var k = 0; k <= channels; k++)
                item.Parts.Add(ConcreteBox("channel wall", 0, y0 + t / 2 + k * (width + t), top / 2, lx, t, top));
            item.Parts.Add(ConcreteBox("end wall A", -(lx - t) / 2, 0, top / 2, t, ly, top));
            item.Parts.Add(ConcreteBox("end wall B", (lx - t) / 2, 0, top / 2, t, ly, top));
            for (var k = 0; k < channels; k++)
            {
                var yc = y0 + t + k * (width + t) + width / 2;
                item.Parts.Add(Surface("channel " + (k + 1) + " water", 0, yc, depth, l, width, ClearWater, "clear"));
                foreach (var bank in new[] { -2500.0, 1500.0 })
                {
                    item.Parts.Add(Primitive.Box("lamp bank frame", new Vec3(bank, yc, depth + 300), 1800, width + 200, 400, Stainless, true));
                    item.Parts.Add(Primitive.Box("lamp bank wiring", new Vec3(bank, yc, depth + 650), 1800, 300, 300, Motor));
                    var glow = Primitive.Box("lamp glow", new Vec3(bank, yc, depth / 2 + 100), 1700, width - 100, depth - 400, UvGlow);
                    glow.NoClash = true;
                    glow.Material = null;
                    glow.Effect = "uvlamp";
                    item.Parts.Add(glow);
                }
                item.Parts.Add(Primitive.Box("level gate", new Vec3(l / 2 - 600, yc, depth / 2 + 300), 200, width, depth, Steel, true));
            }
            for (var k = 0; k < Math.Max(2, channels); k++)
                item.Parts.Add(Primitive.Box("power cabinet", new Vec3(-l / 2 + 1500 + k * 1200, -ly / 2 - 900, 1100), 1000, 600, 2000, "#c9ced4"));
            Handrail(item, "rail A", -lx / 2, y0, lx / 2, y0, top);
            Handrail(item, "rail B", -lx / 2, -y0, lx / 2, -y0, top);
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            item.FootprintY = ly / 2 + 1500;
            return item;
        }

        /// <summary>
        /// A stabilization pond: the water between earth embankments with grassed slopes and a
        /// crest road, and the concrete inlet and outlet structures.
        /// </summary>
        public static EquipmentItem Pond(double area, double ratio, bool maturation)
        {
            area = Clamp(area, 100, 500000) * 1e6;
            ratio = Clamp(ratio, 1, 8);
            var w = Math.Sqrt(area / ratio);
            var l = ratio * w;
            const double level = 900, crest = 1400, bank = 6000;
            var item = new EquipmentItem();
            item.Parts.Add(Surface("pond water", 0, 0, level, l, w, maturation ? "#4d7f86" : PondWater, "pond"));
            item.Parts.Add(Primitive.Box("pond bed", new Vec3(0, 0, level / 2 - 100), l, w, level - 200, Earth));
            // the embankments in three steps each side, earth inside and grass on the crest
            for (var step = 0; step < 3; step++)
            {
                var h = crest * (step + 1) / 3.0;
                var inset = bank * (2 - step) / 3.0;
                var color = step == 2 ? Grass : Earth;
                var lxs = l + 2 * bank - 2 * inset;
                var lys = w + 2 * bank - 2 * inset;
                var band = bank / 3;
                item.Parts.Add(Primitive.Box("bank", new Vec3(0, -(lys - band) / 2, h / 2), lxs, band, h, color));
                item.Parts.Add(Primitive.Box("bank", new Vec3(0, (lys - band) / 2, h / 2), lxs, band, h, color));
                item.Parts.Add(Primitive.Box("bank", new Vec3(-(lxs - band) / 2, 0, h / 2), band, lys - 2 * band, h, color));
                item.Parts.Add(Primitive.Box("bank", new Vec3((lxs - band) / 2, 0, h / 2), band, lys - 2 * band, h, color));
            }
            item.Parts.Add(ConcreteBox("inlet structure", -l / 2 - bank / 2, 0, crest / 2 + 300, 2500, 2500, crest + 600));
            item.Parts.Add(ConcreteBox("outlet structure", l / 2 + bank / 2, 0, crest / 2 + 300, 2500, 2500, crest + 600));
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = l / 2 + bank, HalfY = w / 2 + bank, ZBottom = 0, ZTop = crest };
            return item;
        }

        /// <summary>
        /// A UASB reactor: concrete modules side by side, the gas-liquid-solid separator hoods in rows
        /// over the dark water with the effluent gutters between them, the gas pipes to the gas
        /// header, the feed distribution boxes on the wall and the walkways and stair on top.
        /// </summary>
        public static EquipmentItem Uasb(double volume, double height)
        {
            const double t = 350;
            height = Clamp(height, 3500, 9000);
            var top = height + 300;
            var area = Clamp(volume, 20, 50000) / (height / 1000) * 1e6;
            var modules = (int)Clamp(Math.Ceiling(area / 400e6), 1, 12);
            var a = area / modules;
            var w = Math.Sqrt(a);
            var lx = modules * (w + t) + t;
            var ly = w + 2 * t;
            double x0 = -lx / 2;
            var item = new EquipmentItem();
            item.Parts.Add(ConcreteBox("floor", 0, 0, t / 2, lx, ly, t));
            foreach (var s in new[] { -1, 1 })
                item.Parts.Add(ConcreteBox("long wall", 0, s * (ly - t) / 2, top / 2, lx, t, top));
            for (var k = 0; k <= modules; k++)
                item.Parts.Add(ConcreteBox("module wall " + (k + 1), x0 + t / 2 + k * (w + t), 0, top / 2, t, w, top));
            var hoodRows = (int)Clamp(Math.Floor(w / 2800), 2, 12);
            for (var k = 0; k < modules; k++)
            {
                var xc = x0 + t + k * (w + t) + w / 2;
                item.Parts.Add(Surface("module " + (k + 1) + " water", xc, 0, height - 200, w, w, AnaerobicWater, "anaerobic"));
                for (var j = 0; j < hoodRows; j++)
                {
                    var y = -w / 2 + (j + 0.5) * w / hoodRows;
                    item.Parts.Add(Primitive.Box("gas hood", new Vec3(xc, y, height - 100), w - 200, 1300, 700, Fibreglass));
                    item.Parts.Add(Primitive.Box("gas hood ridge", new Vec3(xc, y, height + 330), w - 200, 500, 160, Fibreglass));
                    item.Parts.Add(Primitive.Cylinder("gas pipe", new Vec3(xc - w / 2 + 100, y, height + 520), "X", 200, w - 200, GasPipe));
                    if (j > 0)
                        item.Parts.Add(ConcreteBox("effluent gutter", xc, y - w / hoodRows / 2, height - 100, w - 200, 350, 450));
                }
                // feed boxes on the -Y wall with their drop pipes
                for (var j = 0; j < 3; j++)
                {
                    var fx = xc - w / 3 + j * w / 3;
                    item.Parts.Add(Primitive.Box("feed box", new Vec3(fx, -ly / 2 + 700, top + 500), 1000, 1000, 1000, Fibreglass));
                }
            }
            item.Parts.Add(Primitive.Cylinder("gas header", new Vec3(x0, ly / 2 + 600, top + 600), "X", 350, lx, GasPipe));
            foreach (var s in new[] { -1, 1 })
                Walkway(item, "walkway", x0, s * (ly / 2 - t / 2), x0 + lx, s * (ly / 2 - t / 2), top, 1200);
            // a stair tower at the -X end
            var stairs = Primitive.Box("stair tower", new Vec3(x0 - 1800, -ly / 2 + 1800, top / 2), 3000, 3000, top, Grating);
            stairs.NoClash = true;
            item.Parts.Add(stairs);
            Handrail(item, "stair rail", x0 - 3300, -ly / 2 + 300, x0 - 3300, -ly / 2 + 3300, top);
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            item.FootprintX = lx / 2 + 3500;
            item.Properties["Modules"] = modules.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return item;
        }

        /// <summary>
        /// The inlet works: the inlet channel splitting into two screen channels with their mechanical
        /// bar screens, the screenings conveyor and skip, the aerated grit chamber with its grit
        /// classifier and skip, the Parshall flume and the control building.
        /// </summary>
        public static EquipmentItem Headworks(double flow)
        {
            const double t = 300;
            var q = Clamp(flow, 0.01, 20);                            // m3/s
            var cw = Clamp(q / (0.8 * 1.0) * 1000, 800, 4000);         // each screen channel takes half at 0.8 m/s, 1 m deep... with margin
            var top = 2500.0;
            var screenL = 8000.0;
            var gritW = Clamp(Math.Sqrt(q * 180 / 3.0) * 1000, 2500, 8000);   // 3 min in a 3 m deep chamber, length 3 x width
            var gritL = 3 * gritW;
            var lx = screenL + gritL + 6000 + 3 * t;
            var ly = Math.Max(2 * cw + 3 * t, gritW + 2 * t);
            double x0 = -lx / 2;
            var item = new EquipmentItem();
            // screen channels
            var xs = x0 + screenL / 2;
            item.Parts.Add(ConcreteBox("screen floor", xs, 0, t / 2, screenL, 2 * cw + 3 * t, t));
            for (var k = 0; k <= 2; k++)
                item.Parts.Add(ConcreteBox("screen channel wall", xs, -cw - 1.5 * t + t / 2 + k * (cw + t), top / 2, screenL, t, top));
            for (var k = 0; k < 2; k++)
            {
                var yc = -cw / 2 - t / 2 + k * (cw + t);
                item.Parts.Add(Surface("screen channel water", xs, yc, 1300, screenL, cw, "#6b6650", "calm"));
                // the bar screen: a frame rising out of the channel with its rake drive on top
                var frame = Primitive.Cylinder("bar screen", new Vec3(xs - 1200, yc, 200), "Z", 1, 1, Steel, true);
                var from = new Vec3(xs - 1500, yc, 200);
                var to = new Vec3(xs + 800, yc, top + 2500);
                var d = to - from;
                frame.Point = from; frame.Height = d.Length; frame.AxisVector = d.Normalized(); frame.Diameter = Math.Min(cw - 100, 900);
                item.Parts.Add(frame);
                item.Parts.Add(Primitive.Box("screen drive", new Vec3(xs + 800, yc, top + 2800), 1000, Math.Min(cw, 1200), 700, Motor));
            }
            var conveyor = Primitive.Cylinder("screenings conveyor", new Vec3(xs + 800, -cw - 1000, top + 2000), "Y", 500, 2 * cw + 2000, "#5f7d4a");
            item.Parts.Add(conveyor);
            item.Parts.Add(Primitive.Box("screenings skip", new Vec3(xs + 800, cw + 2200, 750), 2000, 1600, 1500, Container));
            Walkway(item, "screen walkway", xs - 1000, -cw - t, xs - 1000, cw + t, top, 1200);
            // grit chamber
            var xg = x0 + screenL + 3000 + gritL / 2;
            item.Parts.Add(ConcreteBox("grit floor", xg, 0, t / 2, gritL + 2 * t, gritW + 2 * t, t));
            foreach (var s in new[] { -1, 1 })
            {
                item.Parts.Add(ConcreteBox("grit wall", xg, s * (gritW + t) / 2, (3500 + 500) / 2, gritL + 2 * t, t, 4000));
                item.Parts.Add(ConcreteBox("grit wall", xg + s * (gritL + t) / 2, 0, (3500 + 500) / 2, t, gritW, 4000));
            }
            item.Parts.Add(Surface("grit chamber water", xg, 0, 3500, gritL, gritW, "#6b6650", "aerated"));
            Walkway(item, "grit bridge", xg - gritL / 2, 0, xg + gritL / 2, 0, 4000, 1200);
            var classifier = Primitive.Cylinder("grit classifier", new Vec3(0, 0, 0), "Z", 600, 1, "#5f7d4a");
            var c0 = new Vec3(xg + gritL / 2 + 500, -gritW / 2 - 1500, 600);
            var c1 = new Vec3(xg + gritL / 2 + 3500, -gritW / 2 - 1500, 3200);
            classifier.Point = c0; classifier.Height = (c1 - c0).Length; classifier.AxisVector = (c1 - c0).Normalized();
            item.Parts.Add(classifier);
            item.Parts.Add(Primitive.Box("grit skip", new Vec3(xg + gritL / 2 + 4200, -gritW / 2 - 1500, 750), 1800, 1500, 1500, Container));
            // the Parshall flume between the two
            item.Parts.Add(ConcreteBox("flume", x0 + screenL + 1500, 0, 800, 3000, Math.Max(cw, 1200) + 2 * t, 1600));
            item.Parts.Add(Surface("flume water", x0 + screenL + 1500, 0, 1300, 3000, Math.Max(cw, 1200), "#6b6650", "calm"));
            item.Envelope = new Envelope { Kind = EnvelopeKind.Box, HalfX = lx / 2, HalfY = ly / 2, ZBottom = 0, ZTop = top };
            var building = Building(6000, 4000, 3500);
            Attach(item, building, new Vec3(xs, ly / 2 + 4500, 0), "control building");
            return item;
        }

        /// <summary>
        /// An anaerobic digester: the insulated tank with its shallow roof, the gas dome and the gas
        /// line down the side, the handrail round the roof, the stair tower at +X and the sludge
        /// heating loop (the heat exchanger and its recirculation pump) at -Y.
        /// </summary>
        public static EquipmentItem AnaerobicDigester(double d, double h)
        {
            d = Clamp(d, 4000, 40000);
            h = Clamp(h, 4000, 40000);
            var item = VerticalVessel(d, h, 300, Digester, 0.25);
            foreach (var p in item.Parts) p.Metallic = false;
            var roof = item.Envelope.ZTop;
            var dome = Math.Max(1500, 0.12 * d);
            item.Parts.Add(Primitive.Cylinder("gas dome", new Vec3(0, 0, roof - 300), "Z", dome, 900, Steel, true));
            item.Parts.Add(new Primitive { Kind = PrimitiveKind.Head, Name = "gas dome head", Point = new Vec3(0, 0, roof + 600), AxisVector = Vec3.PlusZ, Diameter = dome, Depth = dome / 4, Color = Steel, Metallic = true });
            // the gas line from the dome to the edge and down the -X side
            item.Parts.Add(Primitive.Cylinder("gas line", new Vec3(-d / 2 - 500, 0, roof + 400), "X", 250, d / 2 + 500 - dome / 2, GasPipe));
            item.Parts.Add(Primitive.Cylinder("gas riser", new Vec3(-d / 2 - 500, 0, 500), "Z", 250, roof - 100, GasPipe));
            // the rail round the roof edge, where the operators walk
            item.Parts.Add(Primitive.Torus("roof rail", new Vec3(0, 0, 300 + h + 1100), d / 2 - 400, 30, SafetyYellow));
            item.Parts.Add(Primitive.Torus("roof rail knee", new Vec3(0, 0, 300 + h + 550), d / 2 - 400, 30, SafetyYellow));
            // the stair tower at +X up to the roof, with a bridge to it
            var tower = Primitive.Box("stair tower", new Vec3(d / 2 + 2000, 0, (300 + h) / 2), 3000, 3000, 300 + h, Grating);
            tower.NoClash = true;
            item.Parts.Add(tower);
            for (var z = 3000.0; z < h; z += 3000)
                item.Parts.Add(Primitive.Box("stair landing", new Vec3(d / 2 + 2000, 0, z), 3200, 3200, 80, SafetyYellow));
            var bridge = Primitive.Box("roof bridge", new Vec3(d / 2 + 200, 0, 300 + h + 25), 1600, 1200, 50, Grating);
            bridge.NoClash = true;
            item.Parts.Add(bridge);
            // the heating loop
            item.Parts.Add(Primitive.Cylinder("sludge heater", new Vec3(-1500, -d / 2 - 2000, 900), "X", 900, 3000, Steel, true));
            item.Parts.Add(Primitive.Box("heater saddle", new Vec3(-600, -d / 2 - 2000, 300), 300, 900, 600, Skid));
            item.Parts.Add(Primitive.Box("heater saddle", new Vec3(1200, -d / 2 - 2000, 300), 300, 900, 600, Skid));
            Attach(item, Pump(0.8), new Vec3(2500, -d / 2 - 2000, 0), "recirculation pump");
            item.FootprintX = Math.Max(item.FootprintX, d / 2 + 3500);
            item.FootprintY = Math.Max(item.FootprintY, d / 2 + 3000);
            return item;
        }

        /// <summary>
        /// A grate cooler: the housing on its pier, the row of cooling air fans along one side with
        /// their ducts, the clinker breaker at the discharge and the pan conveyor leaving it.
        /// </summary>
        public static EquipmentItem GrateCoolerUnit(double w)
        {
            var l = 6 * w;
            var item = BoxUnit(l, w + 2000, 4000, 0, Refractory);
            var fans = (int)Clamp(Math.Round(l / 4000), 3, 10);
            for (var k = 0; k < fans; k++)
            {
                var x = -l / 2 + (k + 0.5) * l / fans;
                item.Parts.Add(Primitive.Cylinder("cooling fan", new Vec3(x, -(w + 2000) / 2 - 2200, 0), "Z", 1800, 2200, MachineCasing));
                item.Parts.Add(Primitive.Box("fan motor", new Vec3(x + 1300, -(w + 2000) / 2 - 2200, 600), 900, 700, 700, Motor));
                item.Parts.Add(Primitive.Box("air duct", new Vec3(x, -(w + 2000) / 2 - 600, 1200), 900, 1400, 900, MachineCasing));
            }
            item.Parts.Add(Primitive.Box("clinker breaker", new Vec3(l / 2 + 1500, 0, 2000), 3000, w, 3000, Skid));
            item.Parts.Add(Primitive.Cylinder("breaker drive", new Vec3(l / 2 + 1500, w / 2, 2500), "Y", 900, 1200, Motor));
            var pan = Primitive.Cylinder("pan conveyor", new Vec3(0, 0, 0), "Z", 1200, 1, Skid);
            var p0 = new Vec3(l / 2 + 3000, 0, 600);
            var p1 = new Vec3(l / 2 + 15000, 0, 9000);
            pan.Point = p0; pan.Height = (p1 - p0).Length; pan.AxisVector = (p1 - p0).Normalized();
            item.Parts.Add(pan);
            item.Parts.Add(Primitive.Box("tertiary air duct", new Vec3(-l / 4, 0, 4000 + 1500), l / 2, 1500, 1500, Refractory));
            item.FootprintX = Math.Max(item.FootprintX, l / 2 + 15000);
            item.FootprintY = Math.Max(item.FootprintY, (w + 2000) / 2 + 3200);
            return item;
        }

        /// <summary>
        /// A percolation (loop) extractor: the housing on its steel structure, the feed hopper on top,
        /// the miscella tanks with their pumps along one side and the drag conveyor out of the discharge end.
        /// </summary>
        public static EquipmentItem PercolationExtractor(double w)
        {
            var l = 4 * w;
            var item = BoxUnit(l, w, w, 1500, Steel);
            item.Parts.Add(Primitive.Box("feed hopper", new Vec3(-l / 2 + w / 2, 0, 1500 + w + 1000), w * 0.8, w * 0.8, 2000, Steel, true));
            item.Parts.Add(Primitive.Cylinder("solvent header", new Vec3(-l / 2, -w / 2 - 300, 1500 + w + 300), "X", 250, l, PumpCasing));
            var stages = (int)Clamp(Math.Round(l / 3000), 4, 10);
            for (var k = 0; k < stages; k++)
            {
                var x = -l / 2 + (k + 0.5) * l / stages;
                item.Parts.Add(Primitive.Cylinder("miscella tank", new Vec3(x, w / 2 + 1500, 0), "Z", 1200, 1800, Tank));
                item.Parts.Add(Primitive.Box("miscella pump", new Vec3(x, w / 2 + 2700, 400), 700, 500, 600, PumpCasing));
                item.Parts.Add(Primitive.Cylinder("spray pipe", new Vec3(x, w / 2 + 1500, 1800), "Z", 120, 1500 + w - 1800 + 200, PumpCasing));
            }
            var drag = Primitive.Cylinder("drag conveyor", new Vec3(0, 0, 0), "Z", 900, 1, Skid);
            var d0 = new Vec3(l / 2, 0, 1200);
            var d1 = new Vec3(l / 2 + 10000, 0, 7000);
            drag.Point = d0; drag.Height = (d1 - d0).Length; drag.AxisVector = (d1 - d0).Normalized();
            item.Parts.Add(drag);
            item.FootprintX = Math.Max(item.FootprintX, l / 2 + 10000);
            item.FootprintY = Math.Max(item.FootprintY, w / 2 + 3200);
            return item;
        }
    }
}
