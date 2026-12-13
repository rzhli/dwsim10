using System.Linq;
using DWSIM.Extensions.SolidCraft;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>
    /// The access of the plant model: the rings and the ladder of a tall vertical vessel, and a deck with a
    /// stairway or a ladder for the manual valves that stand out of reach from grade.
    /// </summary>
    [TestFixture]
    public class PlantAccessTests
    {
        static EquipmentItem Column(string name, double x, double y)
        {
            var item = EquipmentTemplates.VerticalVessel(2000, 20000, 2000, EquipmentTemplates.ColumnShell);
            EquipmentTemplates.AddPlatforms(item, 2000);
            item.Name = name;
            item.Tag = name;
            item.Origin = new Vec3(x, y, 0);
            return item;
        }

        /// <summary>A piece of line with one valve whose handwheel stands at a height.</summary>
        static EquipmentItem Line(string name, string valve, double x, double y, double wheelZ)
        {
            var item = new EquipmentItem { Name = name, Tag = name, Origin = new Vec3(x, y, 0), Envelope = new Envelope(), Routed = true };
            item.Parts.Add(Primitive.Cylinder("pipe", new Vec3(-3000, 0, wheelZ - 400), "X", 168, 6000, EquipmentTemplates.Steel));
            item.Parts.Add(Primitive.Torus(valve + " handwheel", new Vec3(0, 0, wheelZ), 150, 12, EquipmentTemplates.Valve));
            return item;
        }

        [Test]
        public void ATallVesselHasRingsAndACagedLadder()
        {
            var model = new PlantModel();
            model.Equipment.Add(Column("T-100", 0, 0));
            var a = PlantAccess.Build(model);
            var rings = a.Decks.Where(d => d.Kind == "ring").ToList();
            Assert.That(rings.Count, Is.GreaterThanOrEqualTo(3), "a ring every 6 m and one near the top");
            Assert.That(rings.All(r => r.Inner == 1000 && r.Outer == 2000), "the ring runs from the shell 1 m out");
            var ladder = a.Ladders.Single();
            Assert.That(ladder.Cage, Is.True, "a ladder higher than 3 m has a cage");
            Assert.That(ladder.Decks, Is.EqualTo(rings.OrderBy(r => r.Top).Select(r => r.Id)), "it lands on every ring");
            Assert.That(ladder.Out.Y, Is.EqualTo(-1).Within(1e-9), "the climber stands on the -Y side, where the ladder is");
            Assert.That(model.Equipment[0].Parts.Any(p => p.Name == "ladder rung"), "the ladder has rungs");
            Assert.That(model.Equipment[0].Parts.Any(p => p.Name == "ladder cage hoop"), "and hoops");
        }

        [Test]
        public void AValveWithinReachFromGradeDoesNotGetADeck()
        {
            var model = new PlantModel();
            model.Equipment.Add(Line("L-1", "gate valve 1", 0, 0, 1500));
            var a = PlantAccess.Build(model);
            Assert.That(a.Decks, Is.Empty);
            Assert.That(model.Equipment.Count, Is.EqualTo(1));
        }

        [Test]
        public void AnIsolationValveOverheadGetsADeckWithALadder()
        {
            var model = new PlantModel();
            model.Equipment.Add(Line("L-1", "gate valve 1", 0, 0, 5000));
            var a = PlantAccess.Build(model);
            var deck = a.Decks.Single();
            Assert.That(deck.Kind, Is.EqualTo("rect"));
            Assert.That(deck.Top, Is.EqualTo(5000 - PlantAccess.WheelAboveDeckMm), "the handwheel 1 m above the deck (ABS category 1)");
            Assert.That(PlantAccess.Outside(deck, new Vec3(0, 0, 5000)), Is.LessThanOrEqualTo(PlantAccess.ReachMm), "the valve is within reach of the deck");
            Assert.That(a.Stairs, Is.Empty, "a gate valve is worked now and then: a ladder");
            var ladder = a.Ladders.Single();
            Assert.That(ladder.Cage, Is.True, "4 m up: a cage");
            Assert.That(a.Points.Single().Deck, Is.EqualTo(deck.Id));
            Assert.That(System.Math.Abs(deck.Center.Y), Is.EqualTo(PlantAccess.DeckMm / 2 - PlantAccess.InsideMm).Within(1), "the deck stands on the side of the line (along Y), the line runs along X");
            Assert.That(PlantAccess.Outside(deck, new Vec3(0, 0, 5000)), Is.EqualTo(0), "the handwheel is inside the deck, within the handrail");
            var item = model.Equipment.Single(e => e.Name == deck.Id);
            Assert.That(item.Parts.Any(p => p.Name == "platform deck"));
            Assert.That(item.Parts.Count(p => p.Name == "handrail") >= 8, "top and knee rails round the deck");
        }

        [Test]
        public void AThrottlingValveOverheadGetsAStairway()
        {
            var model = new PlantModel();
            model.Equipment.Add(Line("L-2", "globe valve 1", 0, 0, 3000));
            var a = PlantAccess.Build(model);
            var deck = a.Decks.Single();
            var stair = a.Stairs.Single();
            Assert.That(stair.Deck, Is.EqualTo(deck.Id));
            Assert.That(stair.Head.Z, Is.EqualTo(deck.Top));
            Assert.That(stair.Foot.Z, Is.EqualTo(0));
            var run = new Vec3(stair.Foot.X - stair.Head.X, stair.Foot.Y - stair.Head.Y, 0).Length;
            Assert.That(System.Math.Atan2(deck.Top, run) * 180 / System.Math.PI, Is.EqualTo(42).Within(0.5), "a stairway at 42 degrees (ISO 14122-3: 30 to 45)");
            Assert.That(a.Ladders, Is.Empty);
        }

        [Test]
        public void AValveOnTopOfAColumnIsReachedFromItsTopRing()
        {
            var model = new PlantModel();
            var column = Column("T-100", 0, 0);
            model.Equipment.Add(column);
            var top = column.Envelope.ZTop;
            // a relief valve on the column's head, its lever 2 m above the top
            model.Equipment.Add(Line("PSV-1", "relief valve lever", 100, 0, top + 2000));
            var a = PlantAccess.Build(model);
            var ring = a.Decks.Where(d => d.Kind == "ring").OrderBy(d => d.Top).Last();
            var deck = a.Decks.Single(d => d.Kind == "rect");
            var ladder = a.Ladders.Single(l => l.Decks.Contains(deck.Id));
            Assert.That(deck.Top, Is.GreaterThan(top), "the deck stands over the head");
            Assert.That(ladder.Foot.Z, Is.EqualTo(ring.Top), "its ladder starts on the highest ring, not on grade");
            Assert.That(deck.Top - ladder.Foot.Z, Is.LessThan(6000), "one short flight");
            var r = System.Math.Sqrt(ladder.Foot.X * ladder.Foot.X + ladder.Foot.Y * ladder.Foot.Y);
            Assert.That(r, Is.InRange(ring.Inner + 200, ring.Outer - 200), "the ladder stands on the ring's walkway");
            var back = ladder.Foot + ladder.Out * 350;
            Assert.That(System.Math.Sqrt(back.X * back.X + back.Y * back.Y), Is.LessThan(ring.Outer), "and so does the climber at its back");
            Assert.That(PlantAccess.Outside(deck, new Vec3(100, 0, top + 2000)), Is.EqualTo(0), "the lever is within the deck's handrail");
            var item = model.Equipment.Single(e => e.Name == deck.Id);
            Assert.That(item.Parts.Where(p => p.Name == "platform post").All(p => p.Point.Z - p.SizeZ / 2 >= ring.Top - 1), "its posts stand on the head and on the ring, not on grade");
            Assert.That(item.Parts.Where(p => p.Name == "ladder rail").All(p => p.Point.Z >= ring.Top - 1), "the ladder's rails start on the ring");
        }

        [Test]
        public void AValveNearARingIsReachedFromIt()
        {
            var model = new PlantModel();
            var column = Column("T-100", 0, 0);
            model.Equipment.Add(column);
            var first = PlantAccess.Build(new PlantModel { Equipment = { Column("T-x", 0, 0) } }).Decks.OrderBy(d => d.Top).First();
            // a valve 1 m above the first ring, just outside its edge
            model.Equipment.Add(Line("L-3", "gate valve 1", 2300, 0, first.Top + 1000));
            var a = PlantAccess.Build(model);
            Assert.That(a.Decks.Count(d => d.Kind == "rect"), Is.EqualTo(0), "the ring reaches it");
            Assert.That(a.Points.Single().Deck, Is.EqualTo(first.Id.Replace("T-x", "T-100")));
        }

        [Test]
        public void TheSceneCarriesTheAccess()
        {
            var model = new PlantModel { Name = "access" };
            model.Equipment.Add(Line("L-1", "gate valve 1", 0, 0, 5000));
            model.Access = PlantAccess.Build(model);
            var scene = DWSIM.Extensions.SolidCraft.Viewer3D.SceneBuilder.FromModel(model);
            Assert.That(scene["access"]["decks"].Count(), Is.EqualTo(1));
            Assert.That(scene["access"]["ladders"].Count(), Is.EqualTo(1));
            var id = (string)scene["access"]["decks"][0]["id"];
            Assert.That(id, Is.EqualTo("access-L-1-1"), "the id of a valve deck follows its first handwheel");
            Assert.That((bool?)scene["items"].Single(i => (string)i["id"] == id)["access"], Is.True);
        }

        /// <summary>A platform of the user's, as an outline at a height, and a ladder of the user's up to it.</summary>
        static AccessLayout UserDeck()
        {
            var saved = new AccessLayout();
            saved.Decks.Add(new AccessLayout.Deck
            {
                Id = "user-deck-1", Tag = "PL-1", Top = 4000,
                Poly = new System.Collections.Generic.List<double[]> { new[] { -1000.0, -300.0 }, new[] { 2000.0, -300.0 }, new[] { 2000.0, -1500.0 }, new[] { 500.0, -2500.0 }, new[] { -1000.0, -1500.0 } }
            });
            saved.Ladders.Add(new AccessLayout.Ladder { Id = "user-ladder-1", Foot = new[] { 500.0, -2650.0, 0.0 }, Top = 4000, Out = new[] { 0.0, -1.0 }, Cage = true });
            return saved;
        }

        [Test]
        public void TheUsersPlatformReachesTheValve()
        {
            var model = new PlantModel { Name = "access" };
            model.Equipment.Add(Line("L-1", "gate valve 1", 0, 0, 5000));
            var a = PlantAccess.Build(model, UserDeck(), null, true);
            var deck = a.Decks.Single();
            Assert.That(deck.Kind, Is.EqualTo("poly"));
            Assert.That(deck.Source, Is.EqualTo(PlantAccess.User));
            Assert.That(deck.Tag, Is.EqualTo("PL-1"));
            Assert.That(PlantAccess.Outside(deck, new Vec3(0, 0, 0)), Is.EqualTo(300).Within(1), "the valve is 300 mm past the edge of the outline");
            Assert.That(PlantAccess.Outside(deck, new Vec3(500, -1000, 0)), Is.EqualTo(0), "a point inside the outline");
            Assert.That(a.Points.Single().Deck, Is.EqualTo("user-deck-1"), "the user's platform reaches the handwheel");
            Assert.That(a.Proposals, Is.Empty);
            Assert.That(model.Equipment.Count, Is.EqualTo(1), "the generator adds nothing");
            var ladder = a.Ladders.Single();
            Assert.That(ladder.Decks, Is.EqualTo(new[] { "user-deck-1" }), "the ladder lands on the platform its line passes");
            var json = a.ToJson();
            Assert.That(json["decks"][0]["poly"].Count(), Is.EqualTo(5));
            Assert.That((string)json["decks"][0]["source"], Is.EqualTo("user"));
        }

        [Test]
        public void TheGeneratorOnlyProposes()
        {
            var model = new PlantModel { Name = "access" };
            model.Equipment.Add(Line("L-1", "gate valve 1", 0, 0, 5000));
            model.Equipment.Add(Line("L-2", "globe valve 1", 20000, 0, 3000));
            var saved = UserDeck();
            var a = PlantAccess.Build(model, saved, null, true);
            Assert.That(a.Proposals.Count, Is.EqualTo(1), "the globe valve far from the user's platform");
            Assert.That(a.Proposals[0].Stair, Is.Not.Null);
            Assert.That(a.Proposals[0].Points.Single().Deck, Is.Null, "a proposal doesn't reach the valve until it is accepted");
            Assert.That(a.Decks.Count, Is.EqualTo(1));
            Assert.That(model.Equipment.Count, Is.EqualTo(2), "a proposal doesn't add an item");
            Assert.That(a.ToJson()["proposals"].Count(), Is.EqualTo(1));
            // the user takes the proposal away for good
            saved.Removed.Add(a.Proposals[0].Deck.Id);
            Assert.That(PlantAccess.Build(model, saved, null, true).Proposals, Is.Empty);
        }

        [Test]
        public void TheUserTakesDwsimsAccessAway()
        {
            var model = new PlantModel { Name = "access" };
            model.Equipment.Add(Column("T-100", 0, 0));
            var full = PlantAccess.Build(model);
            var rings = full.Decks.Count;
            var saved = new AccessLayout();
            saved.Removed.Add(full.Decks[0].Id);
            var a = PlantAccess.Build(model, saved, null, false);
            Assert.That(a.Decks.Count, Is.EqualTo(rings - 1));
            Assert.That(a.Ladders.Single().Decks, Does.Not.Contain(full.Decks[0].Id));
            // an imported model stands for the column: its own platforms are in the model
            var modelled = PlantAccess.Build(model, null, new System.Collections.Generic.HashSet<string> { "T-100" }, true);
            Assert.That(modelled.Decks, Is.Empty);
            Assert.That(modelled.Ladders, Is.Empty);
        }

        [Test]
        public void TheLayoutGoesWithTheFlowsheet()
        {
            var fs = DWSIM.Automation.FluentAPI.Flowsheet.Create("access");
            Assert.That(AccessLayout.Load(fs.Inner).IsEmpty);
            var saved = UserDeck();
            saved.Stairs.Add(new AccessLayout.Stair { Id = "user-stair-1", Deck = "user-deck-1", Foot = new[] { 2000.0, -6000.0, 0.0 }, Head = new[] { 2000.0, -2500.0, 4000.0 } });
            saved.Removed.Add("T-1/platform-1");
            AccessLayout.Save(fs.Inner, saved);
            var again = AccessLayout.Load(fs.Inner);
            Assert.That(again.Decks.Single().Poly.Count, Is.EqualTo(5));
            Assert.That(again.Decks.Single().Top, Is.EqualTo(4000));
            Assert.That(again.Ladders.Single().Cage, Is.True);
            Assert.That(again.Stairs.Single().Width, Is.EqualTo(PlantAccess.StairWidthMm));
            Assert.That(again.Removed, Is.EqualTo(new[] { "T-1/platform-1" }));
            Assert.That(again.NewId("deck"), Is.EqualTo("user-deck-2"));
            // the plant model of the flowsheet carries it, and the generator only proposes
            var model = PlantModelBuilder.Build(fs.Inner, "access");
            Assert.That(model.Access.Decks.Any(d => d.Id == "user-deck-1"));
            AccessLayout.Save(fs.Inner, new AccessLayout());
            Assert.That(AccessLayout.Load(fs.Inner).IsEmpty);
        }
    }
}
