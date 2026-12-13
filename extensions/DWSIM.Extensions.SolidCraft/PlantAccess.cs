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
using DWSIM.Localization;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>A surface people walk on above grade: the ring round a vertical vessel, or a deck at a valve.</summary>
    public class AccessDeck
    {
        public string Id, Item;
        /// <summary>
        /// "ring" (between <see cref="Inner"/> and <see cref="Outer"/> round <see cref="Center"/>), "rect" (<see cref="SizeX"/>
        /// by <see cref="SizeY"/>) or "poly" (inside <see cref="Outline"/>).
        /// </summary>
        public string Kind;
        /// <summary>The corners of a "poly" deck in plan, world mm (Z unused), in order round it.</summary>
        public List<Vec3> Outline;
        /// <summary>More outlines of a "poly" deck at its height (panels of grating side by side), or null.</summary>
        public List<List<Vec3>> More;
        /// <summary>The group of an imported model it was recognised in, or null.</summary>
        public string Group;
        /// <summary>Where the deck comes from: <see cref="PlantAccess.Generator"/>, <see cref="PlantAccess.User"/>, <see cref="PlantAccess.Model"/> or <see cref="PlantAccess.Cloud"/>.</summary>
        public string Source = PlantAccess.Generator;
        /// <summary>The window draws it; else it is only data over the steel of an imported model (its outline shows when the user edits).</summary>
        public bool Drawn = true;
        /// <summary>It comes from what the user saved (<see cref="AccessLayout"/>): the window draws it, not the parts of an item.</summary>
        public bool Saved;
        /// <summary>The centre of the deck at its top, world mm (Z up).</summary>
        public Vec3 Center;
        public double Inner, Outer, SizeX, SizeY;
        public double Top => Center.Z;
        /// <summary>The tag of the item the deck belongs to (the vessel of a ring, "PF-n" of a valve platform).</summary>
        public string Tag;
        /// <summary>The guard of the deck's edges: a handrail at 1.1 m, a knee rail and a toe board (ISO 14122-3).</summary>
        public bool Handrail = true, KneeRail = true, ToeBoard = true;
    }

    /// <summary>A vertical ladder from its foot to its top, with the side the climber's back is on.</summary>
    public class AccessLadder
    {
        public string Id;
        /// <summary>The middle of the ladder at its foot, world mm.</summary>
        public Vec3 Foot;
        public double Top;
        /// <summary>Horizontal unit vector from the ladder to the climber.</summary>
        public Vec3 Out;
        /// <summary>A safety cage round the climber from <see cref="PlantAccess.CageFromMm"/> up.</summary>
        public bool Cage;
        /// <summary>The decks the ladder lands on, lowest first.</summary>
        public List<string> Decks = new List<string>();
        public string Source = PlantAccess.Generator;
        public bool Drawn = true;
        public bool Saved;
    }

    /// <summary>A stairway from its foot on grade to its head at a deck.</summary>
    public class AccessStair
    {
        public string Id, Deck;
        /// <summary>The middle of the first step at grade and of the landing edge at the deck, world mm.</summary>
        public Vec3 Foot, Head;
        public double Width;
        public string Source = PlantAccess.Generator;
        public bool Drawn = true;
        public bool Saved;
    }

    /// <summary>A deck the generator proposes for handwheels that no access reaches, with its way up; the user accepts it or not.</summary>
    public class AccessProposal
    {
        public AccessDeck Deck;
        public AccessLadder Ladder;
        public AccessStair Stair;
        /// <summary>The item that draws it, made only when it is accepted.</summary>
        public EquipmentItem Item;
        public List<AccessPoint> Points = new List<AccessPoint>();
    }

    /// <summary>Something an operator works by hand above grade (a valve's handwheel or lever) and where it is reached from.</summary>
    public class AccessPoint
    {
        public string Id, Item, Name, Kind;
        public Vec3 At;
        /// <summary>Worked often (a globe or angle valve: throttling), else now and then (isolation, maintenance).</summary>
        public bool Frequent;
        /// <summary>The deck it is reached from; null when it is reached from grade.</summary>
        public string Deck;
    }

    /// <summary>
    /// The access of the plant model: the platforms, the ladders and the stairways that let the operators
    /// reach what they work by hand above grade. The rings of the vertical vessels come from their
    /// templates; a manual valve whose handwheel stands higher than an operator reaches from grade
    /// (<see cref="OverheadMm"/>, ABS Guide for Ergonomic Notations 4/10) and that no deck reaches gets a
    /// deck of its own, with a stairway when it is worked often (ISO 14122-3) and a ladder otherwise,
    /// caged from <see cref="CageFromMm"/> when it climbs higher than <see cref="CageAboveMm"/> (ISO 14122-4).
    /// </summary>
    public class PlantAccess
    {
        /// <summary>A handwheel higher than this above where the operator stands is out of reach (6 ft), mm.</summary>
        public const double OverheadMm = 1830;
        /// <summary>The handwheel of a vertical stem stands this high above a deck made for it, mm (ABS category 1: 838 to 1067).</summary>
        public const double WheelAboveDeckMm = 1000;
        /// <summary>The handwheel of a horizontal stem stands this high above a deck made for it, mm (ABS category 1: 1067 to 1753).</summary>
        public const double SideWheelAboveDeckMm = 1350;
        /// <summary>How far past the edge of a deck an operator reaches, mm.</summary>
        public const double ReachMm = 600;
        /// <summary>A ladder that climbs higher than this has a cage, mm.</summary>
        public const double CageAboveMm = 3000;
        /// <summary>The cage starts this high above the foot of the ladder, mm.</summary>
        public const double CageFromMm = 2200;
        /// <summary>The deck at a valve, mm, and the height of its handrail.</summary>
        public const double DeckMm = 1500, RailMm = 1100;
        /// <summary>The stairway: its width, the rise of a step and its slope.</summary>
        public const double StairWidthMm = 800, RiseMm = 200;
        /// <summary>How far inside the far edge of a valve deck its handwheels stand, mm.</summary>
        public const double InsideMm = 300;
        /// <summary>Half the opening of a handrail where a line crosses it, mm.</summary>
        public const double LineGapMm = 250;
        public static readonly double StairSlope = 42 * Math.PI / 180;

        public List<AccessDeck> Decks = new List<AccessDeck>();
        public List<AccessLadder> Ladders = new List<AccessLadder>();
        public List<AccessStair> Stairs = new List<AccessStair>();
        public List<AccessPoint> Points = new List<AccessPoint>();
        /// <summary>The decks the generator proposes instead of adding them (see <see cref="Build(PlantModel, AccessLayout, ICollection{string}, bool)"/>).</summary>
        public List<AccessProposal> Proposals = new List<AccessProposal>();

        /// <summary>The sources of the access: DWSIM's templates and generator, the user, an imported model, a point cloud.</summary>
        public const string Generator = "generator", User = "user", Model = "model", Cloud = "cloud";

        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>
        /// Reads the rings and the ladders of the items and adds a deck, with a stairway or a ladder, for each
        /// group of handwheels that is out of reach. The new decks become items of the model (named "access-n").
        /// </summary>
        public static PlantAccess Build(PlantModel model) => Build(model, null, null, false);

        /// <summary>
        /// The access of the plant model with what the user saved (<paramref name="saved"/>): the rings of the items that
        /// an imported model does not stand for (<paramref name="modelled"/>), the decks, ladders and stairways the user
        /// drew or accepted, without the ones the user took away. For each group of handwheels that is out of reach, the
        /// generator adds a deck, or only proposes it when <paramref name="propose"/> (a plant with an imported model or
        /// with access of the user's).
        /// </summary>
        public static PlantAccess Build(PlantModel model, AccessLayout saved, ICollection<string> modelled, bool propose)
        {
            var a = new PlantAccess();
            if (model == null) return a;
            var removed = new HashSet<string>(saved?.Removed ?? new List<string>());
            foreach (var item in model.Equipment.ToList())
                if (item != null && item.Visible && (modelled == null || !modelled.Contains(item.Name ?? ""))) a.ReadItem(item);
            a.Decks.RemoveAll(d => removed.Contains(d.Id));
            a.Ladders.RemoveAll(l => removed.Contains(l.Id));
            foreach (var l in a.Ladders) l.Decks.RemoveAll(id => removed.Contains(id));
            if (saved != null) a.AddSaved(saved);
            var high = a.Handwheels(model);
            a.Points.AddRange(high);
            var orphans = new List<AccessPoint>();
            foreach (var p in high)
            {
                if (p.At.Z <= OverheadMm) continue;
                var deck = a.DeckReaching(p.At);
                if (deck != null) p.Deck = deck.Id;
                else orphans.Add(p);
            }
            var n = 0;
            foreach (var group in Cluster(orphans))
            {
                var prop = a.ValveDeck(model, group, n + 1);
                if (removed.Contains(prop.Deck.Id)) continue;
                n++;
                if (propose)
                {
                    a.Proposals.Add(prop);
                    continue;
                }
                a.Decks.Add(prop.Deck);
                if (prop.Ladder != null) a.Ladders.Add(prop.Ladder);
                if (prop.Stair != null) a.Stairs.Add(prop.Stair);
                foreach (var p in group) p.Deck = prop.Deck.Id;
                model.Equipment.Add(prop.Item);
            }
            return a;
        }

        /// <summary>The decks, ladders and stairways the user saved; a ladder lands on the decks its line passes within 400 mm of.</summary>
        void AddSaved(AccessLayout saved)
        {
            foreach (var s in saved.Decks)
            {
                if (s?.Id == null || s.Poly == null || s.Poly.Count < 3) continue;
                var outline = s.Poly.Select(q => new Vec3(q[0], q[1], 0)).ToList();
                var more = s.More?.Where(p => p != null && p.Count >= 3).Select(p => p.Select(q => new Vec3(q[0], q[1], 0)).ToList()).ToList();
                var all = outline.Concat(more?.SelectMany(p => p) ?? Enumerable.Empty<Vec3>()).ToList();
                double cx = outline.Average(q => q.X), cy = outline.Average(q => q.Y);
                Decks.Add(new AccessDeck
                {
                    Id = s.Id, Item = s.Id, Kind = "poly", Outline = outline, Center = new Vec3(cx, cy, s.Top),
                    Tag = string.IsNullOrWhiteSpace(s.Tag) ? s.Id : s.Tag, Source = s.Source ?? User, Drawn = s.Drawn, Saved = true,
                    Handrail = s.Handrail, KneeRail = s.KneeRail, ToeBoard = s.ToeBoard, More = more != null && more.Count > 0 ? more : null, Group = s.Group,
                    SizeX = all.Max(q => q.X) - all.Min(q => q.X), SizeY = all.Max(q => q.Y) - all.Min(q => q.Y)
                });
            }
            foreach (var s in saved.Stairs)
            {
                if (s?.Id == null || s.Foot == null || s.Head == null) continue;
                Stairs.Add(new AccessStair
                {
                    Id = s.Id, Deck = s.Deck, Foot = new Vec3(s.Foot[0], s.Foot[1], s.Foot[2]), Head = new Vec3(s.Head[0], s.Head[1], s.Head[2]),
                    Width = s.Width > 0 ? s.Width : StairWidthMm, Source = s.Source ?? User, Drawn = s.Drawn, Saved = true
                });
            }
            foreach (var s in saved.Ladders)
            {
                if (s?.Id == null || s.Foot == null) continue;
                var foot = new Vec3(s.Foot[0], s.Foot[1], s.Foot[2]);
                var outv = s.Out != null && s.Out.Length >= 2 ? new Vec3(s.Out[0], s.Out[1], 0).Normalized() : new Vec3(0, -1, 0);
                var l = new AccessLadder
                {
                    Id = s.Id, Foot = foot, Top = s.Top, Out = outv, Cage = s.Cage, Source = s.Source ?? User, Drawn = s.Drawn, Saved = true
                };
                foreach (var d in Decks.Where(d => d.Top > foot.Z + 300 && d.Top <= s.Top + 50 && Outside(d, foot) <= 400).OrderBy(d => d.Top))
                    l.Decks.Add(d.Id);
                Ladders.Add(l);
            }
        }

        /// <summary>The rings ("platform k") and the ladder ("ladder rail A/B") an item's template drew.</summary>
        void ReadItem(EquipmentItem item)
        {
            var rings = new List<AccessDeck>();
            foreach (var p in item.Parts)
            {
                if (p.Kind != PrimitiveKind.Cylinder || !(p.Name ?? "").StartsWith("platform ")) continue;
                var c = item.Origin + p.Point;
                var d = new AccessDeck
                {
                    Id = item.Name + "/" + p.Name.Replace(' ', '-'),
                    Item = item.Name,
                    Kind = "ring",
                    Center = new Vec3(c.X, c.Y, c.Z + p.Height),
                    Outer = p.Diameter / 2,
                    Inner = Math.Max(0, p.Diameter / 2 - 1000),
                    Tag = item.Tag ?? item.Name
                };
                var k = p.Name.Substring("platform ".Length);
                d.Handrail = item.Parts.Any(x => x.Name == "handrail " + k);
                d.KneeRail = item.Parts.Any(x => x.Name == "knee rail " + k);
                d.ToeBoard = item.Parts.Any(x => x.Name == "toe board " + k);
                rings.Add(d);
            }
            Decks.AddRange(rings);
            var railA = item.Parts.FirstOrDefault(p => p.Name == "ladder rail A");
            var railB = item.Parts.FirstOrDefault(p => p.Name == "ladder rail B");
            if (railA == null || railB == null) return;
            var mid = item.Origin + (railA.Point + railB.Point) * 0.5;
            var top = item.Origin.Z + Math.Max(railA.Point.Z + railA.SizeZ / 2, railB.Point.Z + railB.SizeZ / 2);
            var centre = item.Origin;
            var outward = new Vec3(mid.X - centre.X, mid.Y - centre.Y, 0).Normalized();
            var ladder = new AccessLadder
            {
                Id = item.Name + "/ladder",
                Foot = new Vec3(mid.X, mid.Y, item.Origin.Z),
                Top = top,
                Out = outward,
                Cage = top - item.Origin.Z > CageAboveMm
            };
            ladder.Decks.AddRange(rings.OrderBy(r => r.Top).Select(r => r.Id));
            Ladders.Add(ladder);
        }

        /// <summary>The handwheels and levers of the manual valves of the model, world mm.</summary>
        List<AccessPoint> Handwheels(PlantModel model)
        {
            var list = new List<AccessPoint>();
            foreach (var e in model.Equipment)
            {
                if (e == null || !e.Visible || (e.Name ?? "").StartsWith("access-")) continue;
                var k = 0;
                foreach (var p in e.Parts)
                {
                    var name = p.Name ?? "";
                    var wheel = name == "handwheel" || name.EndsWith(" handwheel");
                    var lever = name.EndsWith(" lever");
                    if (!wheel && !lever) continue;
                    k++;
                    var fitting = name.Contains(' ') ? name.Substring(0, name.LastIndexOf(' ')) : (e.Tag ?? e.Name);
                    var kind = fitting.ToLowerInvariant();
                    list.Add(new AccessPoint
                    {
                        Id = e.Name + "#" + k.ToString(Inv),
                        Item = e.Name,
                        Name = (e.Tag ?? e.Name) + (fitting == (e.Tag ?? e.Name) ? "" : " " + fitting),
                        Kind = lever ? "lever" : (p.Kind == PrimitiveKind.Torus ? "handwheel" : "sidewheel"),
                        At = e.Origin + Centre(p),
                        // a globe or an angle valve throttles: the operators work it often
                        Frequent = kind.Contains("globe") || kind.Contains("angle")
                    });
                }
            }
            return list;
        }

        static Vec3 Centre(Primitive p)
        {
            switch (p.Kind)
            {
                case PrimitiveKind.Cylinder:
                    var axis = p.AxisVector ?? (p.Axis == "X" ? Vec3.PlusX : p.Axis == "Y" ? new Vec3(0, 1, 0) : Vec3.PlusZ);
                    return p.Point + axis * (p.Height / 2);
                default:
                    return p.Point;
            }
        }

        /// <summary>The highest deck below a point from which an operator reaches it, or null.</summary>
        public AccessDeck DeckReaching(Vec3 at)
        {
            AccessDeck best = null;
            foreach (var d in Decks)
            {
                var above = at.Z - d.Top;
                if (above < 300 || above > OverheadMm) continue;
                if (Outside(d, at) > ReachMm) continue;
                if (best == null || d.Top > best.Top) best = d;
            }
            return best;
        }

        /// <summary>How far a point is outside a deck, horizontally, mm (0 when it is over it).</summary>
        public static double Outside(AccessDeck d, Vec3 at)
        {
            var dx = at.X - d.Center.X;
            var dy = at.Y - d.Center.Y;
            if (d.Kind == "ring")
            {
                var r = Math.Sqrt(dx * dx + dy * dy);
                return Math.Max(0, r - d.Outer);
            }
            if (d.Kind == "poly" && d.Outline != null && d.Outline.Count >= 3)
            {
                var best = double.MaxValue;
                foreach (var poly in new[] { d.Outline }.Concat(d.More ?? new List<List<Vec3>>()))
                {
                    if (poly == null || poly.Count < 3) continue;
                    if (Inside(poly, at.X, at.Y)) return 0;
                    for (var i = 0; i < poly.Count; i++)
                    {
                        var p = poly[i];
                        var q = poly[(i + 1) % poly.Count];
                        double vx = q.X - p.X, vy = q.Y - p.Y;
                        var l2 = vx * vx + vy * vy;
                        var t = l2 > 0 ? Math.Max(0, Math.Min(1, ((at.X - p.X) * vx + (at.Y - p.Y) * vy) / l2)) : 0;
                        double ex = p.X + t * vx - at.X, ey = p.Y + t * vy - at.Y;
                        best = Math.Min(best, Math.Sqrt(ex * ex + ey * ey));
                    }
                }
                return best;
            }
            var ox = Math.Max(0, Math.Abs(dx) - d.SizeX / 2);
            var oy = Math.Max(0, Math.Abs(dy) - d.SizeY / 2);
            return Math.Sqrt(ox * ox + oy * oy);
        }

        /// <summary>Whether a point in plan lies inside a polygon (even-odd rule).</summary>
        public static bool Inside(List<Vec3> poly, double x, double y)
        {
            var inside = false;
            for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            {
                var a = poly[i];
                var b = poly[j];
                if ((a.Y > y) != (b.Y > y) && x < (b.X - a.X) * (y - a.Y) / (b.Y - a.Y) + a.X) inside = !inside;
            }
            return inside;
        }

        /// <summary>The handwheels that share a deck: within a deck's width and half a metre of height of each other.</summary>
        static List<List<AccessPoint>> Cluster(List<AccessPoint> points)
        {
            var groups = new List<List<AccessPoint>>();
            foreach (var p in points.OrderBy(q => q.At.Z))
            {
                var g = groups.FirstOrDefault(gr => gr.All(q => Math.Abs(q.At.X - p.At.X) < DeckMm && Math.Abs(q.At.Y - p.At.Y) < DeckMm && Math.Abs(q.At.Z - p.At.Z) < 500));
                if (g == null) groups.Add(g = new List<AccessPoint>());
                g.Add(p);
            }
            return groups;
        }

        /// <summary>
        /// A deck at a group of handwheels, on the side of the line that clashes least, at the height that puts the
        /// handwheels in ABS category 1. The handwheels stand 300 mm inside its far edge, so the operator works them
        /// inside the handrail (ABS 4/10.5.6); the handrail is open where the line crosses it and where its stairway
        /// or ladder arrives.
        /// </summary>
        AccessProposal ValveDeck(PlantModel model, List<AccessPoint> group, int n)
        {
            var prop = new AccessProposal();
            prop.Points.AddRange(group);
            var cx = group.Average(p => p.At.X);
            var cy = group.Average(p => p.At.Y);
            var low = group.Min(p => p.At.Z - (p.Kind == "sidewheel" ? SideWheelAboveDeckMm : WheelAboveDeckMm));
            var top = Math.Max(500, low);
            var frequent = group.Any(p => p.Frequent);
            // the deck beside the valves (the operator stands next to the line, not on it), on the freest side
            var sides = new[] { new Vec3(1, 0, 0), new Vec3(-1, 0, 0), new Vec3(0, 1, 0), new Vec3(0, -1, 0) };
            var offset = 0.5 * DeckMm + 200;
            Vec3 bestSide = sides[0];
            var bestClash = double.MaxValue;
            foreach (var s in sides)
            {
                var c = new Vec3(cx, cy, top) + s * offset;
                var clash = Clash(model, c, DeckMm, DeckMm, top - 300, top + 2000);
                if (clash < bestClash) { bestClash = clash; bestSide = s; }
            }
            // the deck reaches under the handwheels, 300 mm past them
            offset = 0.5 * DeckMm - InsideMm;
            // the id follows the first handwheel, so that the user can take the deck away for good
            var id = "access-" + new string((group[0].Id ?? "").Select(ch => char.IsLetterOrDigit(ch) ? ch : '-').ToArray());
            var deck = new AccessDeck
            {
                Id = id,
                Item = id,
                Kind = "rect",
                Tag = "PF-" + n.ToString(Inv),
                Center = new Vec3(cx, cy, top) + bestSide * offset,
                SizeX = DeckMm,
                SizeY = DeckMm
            };
            prop.Deck = deck;

            // a deck over the head of a vessel with rings rests on the vessel and reaches out over its highest ring
            // under it, where a short ladder starts (a ladder from grade would climb more than 10 m in one flight)
            var ring = Decks.Where(d => d.Kind == "ring" && d.Top < top - 500 && Plan(d.Center, new Vec3(cx, cy, 0)) < d.Inner)
                .OrderByDescending(d => d.Top).FirstOrDefault();
            if (ring != null && OverVessel(model, ring, deck, group, top, out var vessel, out var u))
            {
                var item0 = new EquipmentItem
                {
                    Name = deck.Id,
                    Tag = deck.Tag,
                    Description = L10n.T("Valve access platform on top of a vessel, with a ladder from its ring"),
                    Origin = new Vec3(deck.Center.X, deck.Center.Y, 0),
                    Envelope = new Envelope()
                };
                item0.Properties["Height of the deck (m)"] = (top / 1000).ToString("0.0#", Inv);
                item0.Properties["Valves"] = string.Join(", ", group.Select(p => p.Name));
                var footAt0 = deck.Center + u * (Half(deck, u) + 150);
                var ladder0 = new AccessLadder
                {
                    Id = deck.Id + "/ladder",
                    Foot = new Vec3(footAt0.X, footAt0.Y, ring.Top),
                    Top = top,
                    Out = u,
                    Cage = top - ring.Top > CageAboveMm
                };
                ladder0.Decks.Add(deck.Id);
                prop.Ladder = ladder0;
                AddLadderParts(item0, ladder0.Foot - item0.Origin, u, top + RailMm, ladder0.Cage);
                AddDeckParts(item0, deck, top, u, Gaps(group, deck, bestSide), vessel, ring.Top);
                item0.FootprintX = deck.SizeX / 2;
                item0.FootprintY = deck.SizeY / 2;
                prop.Item = item0;
                return prop;
            }

            // the way up leaves the deck on the side away from the valves, or on the freest of the other two
            var away = bestSide;
            var run = top / Math.Tan(StairSlope);
            var item = new EquipmentItem
            {
                Name = deck.Id,
                Tag = "PF-" + n.ToString(Inv),
                Description = frequent ? L10n.T("Valve access platform with a stairway") : L10n.T("Valve access platform with a ladder"),
                Origin = new Vec3(deck.Center.X, deck.Center.Y, 0),
                Envelope = new Envelope()
            };
            item.Properties["Height of the deck (m)"] = (top / 1000).ToString("0.0#", Inv);
            item.Properties["Valves"] = string.Join(", ", group.Select(p => p.Name));
            var openSide = away;
            if (frequent && top > RiseMm)
            {
                var candidates = new[] { away, new Vec3(-away.Y, away.X, 0), new Vec3(away.Y, -away.X, 0) };
                var best = candidates[0];
                var less = double.MaxValue;
                foreach (var s in candidates)
                {
                    var mid = deck.Center + s * (DeckMm / 2 + run / 2);
                    var clash = Clash(model, new Vec3(mid.X, mid.Y, top / 2), Math.Abs(s.X) > 0.5 ? run : StairWidthMm, Math.Abs(s.X) > 0.5 ? StairWidthMm : run, 0, top);
                    if (clash < less) { less = clash; best = s; }
                }
                openSide = best;
                var head = deck.Center + best * (DeckMm / 2);
                var foot = new Vec3(head.X, head.Y, 0) + best * run;
                prop.Stair = new AccessStair { Id = deck.Id + "/stair", Deck = deck.Id, Foot = foot, Head = new Vec3(head.X, head.Y, top), Width = StairWidthMm };
                AddStairParts(item, head - item.Origin, best, top, run);
            }
            else
            {
                var footAt = deck.Center + away * (DeckMm / 2 + 150);
                var ladder = new AccessLadder
                {
                    Id = deck.Id + "/ladder",
                    Foot = new Vec3(footAt.X, footAt.Y, 0),
                    Top = top,
                    Out = away,
                    Cage = top > CageAboveMm
                };
                ladder.Decks.Add(deck.Id);
                prop.Ladder = ladder;
                AddLadderParts(item, ladder.Foot - item.Origin, away, top + RailMm, ladder.Cage);
            }
            AddDeckParts(item, deck, top, openSide, Gaps(group, deck, bestSide), null, 0);
            item.FootprintX = DeckMm / 2;
            item.FootprintY = DeckMm / 2;
            prop.Item = item;
            return prop;
        }

        /// <summary>
        /// How much of a box (centre, sizes, from z0 to z1) the solids of the other items take: the volume of
        /// their bounding boxes inside it, mm³ (the platforms and rails of the items don't count).
        /// </summary>
        static double Clash(PlantModel model, Vec3 c, double sx, double sy, double z0, double z1)
        {
            double sum = 0;
            foreach (var e in model.Equipment)
            {
                if (e == null || !e.Visible || (e.Name ?? "").StartsWith("access-")) continue;
                foreach (var p in e.Parts)
                {
                    if (p.NoClash) continue;
                    Vec3 lo, hi;
                    Bounds(p, out lo, out hi);
                    lo = lo + e.Origin;
                    hi = hi + e.Origin;
                    var ox = Math.Min(c.X + sx / 2, hi.X) - Math.Max(c.X - sx / 2, lo.X);
                    var oy = Math.Min(c.Y + sy / 2, hi.Y) - Math.Max(c.Y - sy / 2, lo.Y);
                    var oz = Math.Min(z1, hi.Z) - Math.Max(z0, lo.Z);
                    if (ox > 0 && oy > 0 && oz > 0) sum += ox * oy * oz;
                }
            }
            // the lines that run through the box count too, at their own height
            foreach (var r in model.Pipes)
                for (var i = 1; i < r.Path.Count; i++)
                {
                    var m = (r.Path[i - 1] + r.Path[i]) * 0.5;
                    if (m.Z < z0 || m.Z > z1) continue;
                    if (Math.Abs(m.X - c.X) < sx / 2 && Math.Abs(m.Y - c.Y) < sy / 2) sum += 250000;
                }
            return sum;
        }

        /// <summary>The bounding box of a solid in its item's frame, mm.</summary>
        static void Bounds(Primitive p, out Vec3 lo, out Vec3 hi)
        {
            switch (p.Kind)
            {
                case PrimitiveKind.Box:
                    lo = p.Point - new Vec3(p.SizeX / 2, p.SizeY / 2, p.SizeZ / 2);
                    hi = p.Point + new Vec3(p.SizeX / 2, p.SizeY / 2, p.SizeZ / 2);
                    return;
                case PrimitiveKind.Torus:
                    var t = p.Major + p.Minor;
                    lo = p.Point - new Vec3(t, t, p.Minor);
                    hi = p.Point + new Vec3(t, t, p.Minor);
                    return;
                case PrimitiveKind.Cylinder:
                    var axis = p.AxisVector ?? (p.Axis == "X" ? Vec3.PlusX : p.Axis == "Y" ? new Vec3(0, 1, 0) : Vec3.PlusZ);
                    var end = p.Point + axis * p.Height;
                    var r = p.Diameter / 2;
                    lo = new Vec3(Math.Min(p.Point.X, end.X) - r, Math.Min(p.Point.Y, end.Y) - r, Math.Min(p.Point.Z, end.Z) - r);
                    hi = new Vec3(Math.Max(p.Point.X, end.X) + r, Math.Max(p.Point.Y, end.Y) + r, Math.Max(p.Point.Z, end.Z) + r);
                    return;
                default:
                    var h = Math.Max(p.Diameter, Math.Max(p.SizeX, Math.Max(p.SizeY, p.SizeZ))) / 2;
                    lo = p.Point - new Vec3(h, h, h);
                    hi = p.Point + new Vec3(h, h, h);
                    return;
            }
        }

        // --- the solids ---------------------------------------------------------------------------------------

        static Primitive Bar(string name, Vec3 from, Vec3 to, double d, string color)
        {
            var dir = to - from;
            var len = dir.Length;
            var c = Primitive.Cylinder(name, from, "Z", d, len, color, true);
            c.AxisVector = dir.Normalized();
            c.NoClash = true;
            return c;
        }

        static Primitive Plate(string name, Vec3 centre, double sx, double sy, double sz, string color)
        {
            var b = Primitive.Box(name, centre, sx, sy, sz, color, true);
            b.NoClash = true;
            return b;
        }

        /// <summary>
        /// The grating, its toe boards and its handrail (top and knee rails on posts), open on one side for the way up
        /// and at the points (an edge's normal and the place along it) where lines cross an edge.
        /// </summary>
        static double Plan(Vec3 a, Vec3 b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

        /// <summary>Half the size of a rectangular deck along a side (a unit vector along X or Y).</summary>
        static double Half(AccessDeck d, Vec3 side) => Math.Abs(side.X) > 0.5 ? d.SizeX / 2 : d.SizeY / 2;

        /// <summary>
        /// Whether a deck at a vessel's top can reach out over the vessel's ring: if it can, the deck's edge on that
        /// side moves to just past the shell, a ladder beside it stands on the inner half of the ring's walkway (so the
        /// climber at its back stands on the ring too), and <paramref name="u"/> is that side. The handwheels stay
        /// 300 mm inside the deck.
        /// </summary>
        static bool OverVessel(PlantModel model, AccessDeck ring, AccessDeck deck, List<AccessPoint> group, double top, out EquipmentItem vessel, out Vec3 u)
        {
            u = new Vec3(1, 0, 0);
            vessel = model.Equipment.FirstOrDefault(e => e != null && e.Name == ring.Item);
            if (vessel?.Envelope == null || vessel.Envelope.ZTop > top) return false;
            // the side of the deck that faces away from the vessel's axis
            var from = new Vec3(deck.Center.X - ring.Center.X, deck.Center.Y - ring.Center.Y, 0);
            var sides = new[] { new Vec3(1, 0, 0), new Vec3(-1, 0, 0), new Vec3(0, 1, 0), new Vec3(0, -1, 0) };
            var best = from.Length < 1 ? sides[0] : sides.OrderByDescending(s => Vec3.Dot(s, from)).First();
            // the edge, measured from the vessel's axis along that side: 150 mm past the shell, and 300 mm past the handwheels
            var target = ring.Inner + 150;
            foreach (var p in group)
                target = Math.Max(target, Vec3.Dot(best, new Vec3(p.At.X - ring.Center.X, p.At.Y - ring.Center.Y, 0)) + InsideMm);
            var edge = Vec3.Dot(best, from) + Half(deck, best);
            var move = target - edge;
            var size = (Math.Abs(best.X) > 0.5 ? deck.SizeX : deck.SizeY) + move;
            if (size < 900) return false;
            if (Math.Abs(best.X) > 0.5) deck.SizeX = size; else deck.SizeY = size;
            deck.Center = deck.Center + best * (move / 2);
            var foot = deck.Center + best * (Half(deck, best) + 150);
            var back = Plan(foot + best * 350, ring.Center);
            if (Plan(foot, ring.Center) < ring.Inner + 200 || back > ring.Outer - 150) return false;
            u = best;
            return true;
        }

        /// <summary>Where the line of each valve crosses the two edges along the side the deck stands on.</summary>
        static List<Tuple<Vec3, double>> Gaps(List<AccessPoint> group, AccessDeck deck, Vec3 side)
        {
            var gaps = new List<Tuple<Vec3, double>>();
            foreach (var p in group)
            {
                var local = new Vec3(p.At.X - deck.Center.X, p.At.Y - deck.Center.Y, 0);
                foreach (var nrm in new[] { new Vec3(-side.Y, side.X, 0), new Vec3(side.Y, -side.X, 0) })
                    gaps.Add(Tuple.Create(nrm, Vec3.Dot(local, new Vec3(-nrm.Y, nrm.X, 0))));
            }
            return gaps;
        }

        /// <summary>
        /// The deck, its beam, its posts and its guard. The posts stand on grade, or on the head of the vessel the deck
        /// rests on (<paramref name="vessel"/>) and on its ring (at <paramref name="ringTop"/>) where they are past the shell.
        /// </summary>
        static void AddDeckParts(EquipmentItem item, AccessDeck deck, double top, Vec3 open, List<Tuple<Vec3, double>> gaps, EquipmentItem vessel, double ringTop)
        {
            double hx = deck.SizeX / 2, hy = deck.SizeY / 2;
            item.Parts.Add(Plate("platform deck", new Vec3(0, 0, top - 25), deck.SizeX, deck.SizeY, 50, EquipmentTemplates.Grating));
            item.Parts.Add(Plate("platform beam", new Vec3(0, 0, top - 125), deck.SizeX, 100, 150, EquipmentTemplates.SafetyYellow));
            foreach (var sx in new[] { -1.0, 1.0 })
                foreach (var sy in new[] { -1.0, 1.0 })
                {
                    var at = new Vec3(sx * (hx - 50), sy * (hy - 50), 0);
                    var foot = 0.0;
                    if (vessel != null)
                    {
                        var shell = Plan(item.Origin + at, vessel.Origin) < vessel.Envelope.HalfX;
                        foot = shell ? vessel.Envelope.ZTop : ringTop;
                    }
                    if (top - 50 - foot < 50) continue;
                    item.Parts.Add(Plate("platform post", new Vec3(at.X, at.Y, (top - 50 + foot) / 2), 100, 100, top - 50 - foot, EquipmentTemplates.SafetyYellow));
                }
            var sides = new[] { new Vec3(1, 0, 0), new Vec3(-1, 0, 0), new Vec3(0, 1, 0), new Vec3(0, -1, 0) };
            foreach (var s in sides)
            {
                var along = new Vec3(-s.Y, s.X, 0);
                var h = Math.Abs(s.X) > 0.5 ? hy : hx;
                var edge = new Vec3(s.X * hx, s.Y * hy, 0);
                var isOpen = Vec3.Dot(s, open) > 0.9;
                // an open side keeps its rail on both ends of the opening for the hands
                var cuts = new List<Tuple<double, double>>();
                if (isOpen) cuts.Add(Tuple.Create(-StairWidthMm / 2, StairWidthMm / 2));
                foreach (var g in gaps ?? new List<Tuple<Vec3, double>>())
                    if (Vec3.Dot(s, g.Item1) > 0.9) cuts.Add(Tuple.Create(g.Item2 - LineGapMm, g.Item2 + LineGapMm));
                var spans = new List<Tuple<double, double>>();
                var from = -h;
                foreach (var c in cuts.OrderBy(q => q.Item1))
                {
                    if (c.Item1 > from + 50) spans.Add(Tuple.Create(from, Math.Min(h, c.Item1)));
                    from = Math.Max(from, c.Item2);
                }
                if (h > from + 50) spans.Add(Tuple.Create(from, h));
                foreach (var span in spans)
                {
                    var a = edge + along * span.Item1;
                    var b = edge + along * span.Item2;
                    foreach (var z in new[] { RailMm, RailMm / 2 })
                        item.Parts.Add(Bar("handrail", new Vec3(a.X, a.Y, top + z), new Vec3(b.X, b.Y, top + z), 45, EquipmentTemplates.SafetyYellow));
                    item.Parts.Add(Plate("toe board", new Vec3((a.X + b.X) / 2, (a.Y + b.Y) / 2, top + 50), Math.Abs(s.X) > 0.5 ? 10 : Math.Abs(b.X - a.X), Math.Abs(s.X) > 0.5 ? Math.Abs(b.Y - a.Y) : 10, 100, EquipmentTemplates.SafetyYellow));
                    foreach (var end in new[] { a, b })
                        item.Parts.Add(Bar("handrail post", new Vec3(end.X, end.Y, top), new Vec3(end.X, end.Y, top + RailMm), 45, EquipmentTemplates.SafetyYellow));
                }
            }
        }

        /// <summary>A stairway from the deck's edge down to grade along a direction: stringers, treads and handrails.</summary>
        static void AddStairParts(EquipmentItem item, Vec3 head, Vec3 dir, double top, double run)
        {
            var side = new Vec3(-dir.Y, dir.X, 0);
            var steps = Math.Max(1, (int)Math.Round(top / RiseMm));
            var rise = top / steps;
            var going = run / steps;
            foreach (var s in new[] { -1.0, 1.0 })
            {
                var o = side * (s * StairWidthMm / 2);
                var a = new Vec3(head.X, head.Y, top) + o;
                var b = new Vec3(head.X, head.Y, 0) + dir * run + o;
                item.Parts.Add(Bar("stair stringer", a - new Vec3(0, 0, 150), b, 120, EquipmentTemplates.SafetyYellow));
                item.Parts.Add(Bar("stair handrail", a + new Vec3(0, 0, 900), b + new Vec3(0, 0, 900), 45, EquipmentTemplates.SafetyYellow));
                item.Parts.Add(Bar("stair handrail post", b, b + new Vec3(0, 0, 900), 45, EquipmentTemplates.SafetyYellow));
            }
            for (var i = 1; i < steps; i++)
            {
                var at = new Vec3(head.X, head.Y, top - i * rise) + dir * (i * going);
                item.Parts.Add(Plate("stair tread", at, Math.Abs(dir.X) > 0.5 ? going : StairWidthMm, Math.Abs(dir.X) > 0.5 ? StairWidthMm : going, 30, EquipmentTemplates.Grating));
            }
        }

        /// <summary>A ladder at a point up to a height: rails, rungs every 300 mm and, when caged, hoops and straps.</summary>
        public static void AddLadderParts(EquipmentItem item, Vec3 foot, Vec3 outward, double top, bool cage)
        {
            var side = new Vec3(-outward.Y, outward.X, 0);
            foreach (var s in new[] { -1.0, 1.0 })
            {
                var o = foot + side * (s * 225);
                item.Parts.Add(Bar("ladder rail", new Vec3(o.X, o.Y, foot.Z), new Vec3(o.X, o.Y, top), 60, EquipmentTemplates.SafetyYellow));
            }
            for (var z = foot.Z + 300; z < top - 100; z += 300)
                item.Parts.Add(Bar("ladder rung", new Vec3(foot.X, foot.Y, z) - side * 225, new Vec3(foot.X, foot.Y, z) + side * 225, 25, EquipmentTemplates.SafetyYellow));
            if (cage) AddCageParts(item, foot, outward, foot.Z + CageFromMm, top);
        }

        /// <summary>The cage of a ladder: hoops every 900 mm and five straps, from a height to the top.</summary>
        public static void AddCageParts(EquipmentItem item, Vec3 foot, Vec3 outward, double from, double top)
        {
            if (top <= from) return;
            var centre = foot + outward * 350;
            for (var z = from; z <= top; z += 900)
                item.Parts.Add(Primitive.Torus("ladder cage hoop", new Vec3(centre.X, centre.Y, z), 350, 15, EquipmentTemplates.SafetyYellow));
            for (var k = 0; k < 5; k++)
            {
                var ang = Math.PI * (0.15 + 0.175 * k) - Math.PI / 2;
                var dir = outward * Math.Sin(ang + Math.PI / 2) + new Vec3(-outward.Y, outward.X, 0) * Math.Cos(ang + Math.PI / 2);
                var at = centre + dir * 350;
                item.Parts.Add(Bar("ladder cage strap", new Vec3(at.X, at.Y, from), new Vec3(at.X, at.Y, top), 20, EquipmentTemplates.SafetyYellow));
            }
        }

        // --- for the 3D window ------------------------------------------------------------------------------

        static JArray V(Vec3 v) => new JArray(Math.Round(v.X), Math.Round(v.Y), Math.Round(v.Z));

        /// <summary>
        /// The access as the scene carries it ("access"), mm, DWSIM's frame (Z up): decks (ring or rect),
        /// ladders (foot, top, out, cage, decks), stairs (foot, head, width) and the points worked by hand.
        /// </summary>
        public JObject ToJson()
        {
            return new JObject
            {
                ["decks"] = new JArray(Decks.Select(d => new JObject
                {
                    ["id"] = d.Id, ["item"] = d.Item, ["kind"] = d.Kind, ["c"] = V(d.Center),
                    ["inner"] = Math.Round(d.Inner), ["outer"] = Math.Round(d.Outer), ["sx"] = Math.Round(d.SizeX), ["sy"] = Math.Round(d.SizeY),
                    ["poly"] = d.Outline == null ? null : new JArray(d.Outline.Select(q => new JArray(Math.Round(q.X), Math.Round(q.Y)))),
                    ["more"] = d.More == null ? null : new JArray(d.More.Select(p => new JArray(p.Select(q => new JArray(Math.Round(q.X), Math.Round(q.Y)))))),
                    ["tag"] = d.Tag, ["source"] = d.Source, ["drawn"] = d.Drawn, ["saved"] = d.Saved,
                    ["guard"] = new JArray(d.Handrail, d.KneeRail, d.ToeBoard)
                })),
                ["ladders"] = new JArray(Ladders.Select(l => new JObject
                {
                    ["id"] = l.Id, ["foot"] = V(l.Foot), ["top"] = Math.Round(l.Top), ["out"] = new JArray(Math.Round(l.Out.X, 3), Math.Round(l.Out.Y, 3)),
                    ["cage"] = l.Cage, ["decks"] = new JArray(l.Decks), ["source"] = l.Source, ["drawn"] = l.Drawn, ["saved"] = l.Saved
                })),
                ["stairs"] = new JArray(Stairs.Select(s => new JObject
                {
                    ["id"] = s.Id, ["deck"] = s.Deck, ["foot"] = V(s.Foot), ["head"] = V(s.Head), ["width"] = Math.Round(s.Width),
                    ["source"] = s.Source, ["drawn"] = s.Drawn, ["saved"] = s.Saved
                })),
                ["proposals"] = new JArray(Proposals.Select(p => new JObject
                {
                    ["deck"] = p.Deck.Id, ["tag"] = p.Deck.Tag, ["c"] = V(p.Deck.Center), ["sx"] = Math.Round(p.Deck.SizeX), ["sy"] = Math.Round(p.Deck.SizeY),
                    ["stairway"] = p.Stair == null ? null : new JObject { ["foot"] = V(p.Stair.Foot), ["head"] = V(p.Stair.Head), ["width"] = Math.Round(p.Stair.Width) },
                    ["ladder"] = p.Ladder == null ? null : new JObject
                    {
                        ["foot"] = V(p.Ladder.Foot), ["top"] = Math.Round(p.Ladder.Top), ["out"] = new JArray(Math.Round(p.Ladder.Out.X, 3), Math.Round(p.Ladder.Out.Y, 3)), ["cage"] = p.Ladder.Cage
                    },
                    ["valves"] = new JArray(p.Points.Select(q => q.Name))
                })),
                ["points"] = new JArray(Points.Where(p => p.At.Z > PlantAccess.OverheadMm || p.Deck != null).Select(p => new JObject
                {
                    ["id"] = p.Id, ["item"] = p.Item, ["name"] = p.Name, ["kind"] = p.Kind, ["at"] = V(p.At), ["frequent"] = p.Frequent, ["deck"] = p.Deck
                }))
            };
        }
    }
}
