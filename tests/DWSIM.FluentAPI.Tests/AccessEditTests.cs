using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>
    /// The platforms, ladders and stairways the user draws in the DWSIM 3D window ("access.edit"): what DWSIM keeps,
    /// how the scene carries it back, and the undo of the window.
    /// </summary>
    [TestFixture]
    public class AccessEditTests
    {
        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("access edit").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("1").At(300.Kelvin(), 101325.0.Pascal()).WithMassFlow(10.KgPerSecond());
            var product = fs.AddMaterialStream("2");
            fs.AddPump("P-1").ConnectFeed(feed, 0).ConnectProduct(product, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs;
        }

        static JObject Edit(JObject fields)
        {
            fields["type"] = SceneProtocol.AccessEdit;
            return fields;
        }

        static JArray Square(double x, double y, double size) => new JArray(
            new JArray(x, y), new JArray(x + size, y), new JArray(x + size, y + size), new JArray(x, y + size));

        [Test]
        public void APlatformDrawnInTheWindowComesBackInTheScene()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var answer = link.Handle(Edit(new JObject { ["op"] = "add", ["deck"] = new JObject { ["poly"] = Square(20000, 20000, 3000), ["top"] = 3500, ["drawn"] = true } }));
            Assert.That((string)answer["type"], Is.Not.EqualTo(SceneProtocol.Error), (string)answer["message"]);
            var id = (string)answer["id"];
            Assert.That(id, Is.EqualTo("user-deck-1"));
            link.Sync();
            var deck = link.Scene["access"]["decks"].Single(d => (string)d["id"] == id);
            Assert.That((string)deck["kind"], Is.EqualTo("poly"));
            Assert.That((bool)deck["saved"], Is.True);
            Assert.That((double)deck["c"][2], Is.EqualTo(3500));

            // a ladder on its edge and a stairway, then the guard and the name change
            answer = link.Handle(Edit(new JObject { ["op"] = "add", ["ladder"] = new JObject { ["foot"] = new JArray(21500, 19850, 0), ["top"] = 3500, ["out"] = new JArray(0, -1), ["cage"] = true } }));
            Assert.That((string)answer["type"], Is.Not.EqualTo(SceneProtocol.Error), (string)answer["message"]);
            answer = link.Handle(Edit(new JObject { ["op"] = "add", ["stair"] = new JObject { ["deck"] = id, ["foot"] = new JArray(26900, 21500, 0), ["head"] = new JArray(23000, 21500, 3500), ["width"] = 800 } }));
            Assert.That((string)answer["type"], Is.Not.EqualTo(SceneProtocol.Error), (string)answer["message"]);
            answer = link.Handle(Edit(new JObject { ["op"] = "set", ["id"] = id, ["knee"] = false, ["tag"] = "PL-1" }));
            Assert.That((string)answer["type"], Is.Not.EqualTo(SceneProtocol.Error), (string)answer["message"]);
            link.Sync();
            var access = link.Scene["access"];
            Assert.That(access["ladders"].Single(l => (string)l["id"] == "user-ladder-1")["decks"].Select(x => (string)x), Is.EqualTo(new[] { id }));
            Assert.That(access["stairs"].Single(s => (string)s["id"] == "user-stair-1")["deck"].ToString(), Is.EqualTo(id));
            deck = access["decks"].Single(d => (string)d["id"] == id);
            Assert.That((string)deck["tag"], Is.EqualTo("PL-1"));
            Assert.That((bool)deck["guard"][1], Is.False);

            // the undo of the window takes the last change back
            link.Handle(new JObject { ["type"] = SceneProtocol.Undo });
            Assert.That(AccessLayout.Load(fs.Inner).Decks.Single().KneeRail, Is.True);

            // taking the platform away takes its stairway with it
            answer = link.Handle(Edit(new JObject { ["op"] = "remove", ["id"] = id }));
            Assert.That((string)answer["type"], Is.Not.EqualTo(SceneProtocol.Error), (string)answer["message"]);
            var kept = AccessLayout.Load(fs.Inner);
            Assert.That(kept.Decks, Is.Empty);
            Assert.That(kept.Stairs, Is.Empty);
            Assert.That(kept.Ladders.Count, Is.EqualTo(1));
        }

        [Test]
        public void WrongEditsAreRefused()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var answer = link.Handle(Edit(new JObject { ["op"] = "add", ["deck"] = new JObject { ["poly"] = new JArray(new JArray(0, 0), new JArray(1000, 0)), ["top"] = 3000 } }));
            Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.Error));
            answer = link.Handle(Edit(new JObject { ["op"] = "add", ["deck"] = new JObject { ["poly"] = Square(0, 0, 2000), ["top"] = 100 } }));
            Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.Error), "a platform lower than 0.2 m");
            answer = link.Handle(Edit(new JObject { ["op"] = "set", ["id"] = "user-deck-9", ["knee"] = false }));
            Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.Error));
            answer = link.Handle(Edit(new JObject { ["op"] = "fly" }));
            Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.Error));
            Assert.That(AccessLayout.Load(fs.Inner).IsEmpty, "nothing is kept");
        }

        [Test]
        public void AProposalIsAcceptedOrDiscarded()
        {
            var layout = new AccessLayout();
            var proposal = new JObject
            {
                ["deck"] = "access-L-2-1", ["tag"] = "PF-1", ["c"] = new JArray(9000, -450, 2000), ["sx"] = 1500, ["sy"] = 1500,
                ["stairway"] = new JObject { ["foot"] = new JArray(9000, -3421, 0), ["head"] = new JArray(9000, -1200, 2000), ["width"] = 800 }
            };
            string id;
            Assert.That(layout.Apply(new JObject { ["op"] = "accept", ["proposal"] = proposal }, out id), Is.Null);
            var deck = layout.Decks.Single();
            Assert.That(deck.Id, Is.EqualTo(id));
            Assert.That(deck.Source, Is.EqualTo(PlantAccess.Generator));
            Assert.That(deck.Poly.Count, Is.EqualTo(4));
            Assert.That(deck.Top, Is.EqualTo(2000));
            Assert.That(layout.Stairs.Single().Deck, Is.EqualTo(id));
            Assert.That(layout.Removed, Does.Contain("access-L-2-1"), "the proposal is not made again");
            Assert.That(layout.Apply(new JObject { ["op"] = "discard", ["deck"] = "access-L-3-1" }, out id), Is.Null);
            Assert.That(layout.Removed, Does.Contain("access-L-3-1"));
            // a DWSIM valve deck the user takes away
            Assert.That(layout.Apply(new JObject { ["op"] = "remove", ["id"] = "access-L-4-1" }, out id), Is.Null);
            Assert.That(layout.Removed, Does.Contain("access-L-4-1"));
        }
    }
}
