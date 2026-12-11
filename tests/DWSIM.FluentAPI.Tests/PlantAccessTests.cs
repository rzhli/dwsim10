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
            Assert.That(System.Math.Abs(deck.Center.Y), Is.GreaterThan(500), "the deck stands beside the line (along Y), not on it (the line runs along X)");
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
            Assert.That((bool?)scene["items"].Single(i => (string)i["id"] == "access-1")["access"], Is.True);
        }
    }
}
