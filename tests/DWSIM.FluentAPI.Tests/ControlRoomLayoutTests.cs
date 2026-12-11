using System.Collections.Generic;
using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>
    /// The arrangement of the inside of the control room in the DWSIM 3D window: what a flowsheet
    /// starts with, what the window may change through the link, and how the change reaches the scene.
    /// </summary>
    [TestFixture]
    public class ControlRoomLayoutTests
    {
        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("control room").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("1").At(300.Kelvin(), 101325.0.Pascal()).WithMassFlow(10.KgPerSecond());
            var product = fs.AddMaterialStream("2");
            fs.AddPump("P-1").ConnectFeed(feed, 0).ConnectProduct(product, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs;
        }

        static JObject Command(string type, JObject fields)
        {
            fields["type"] = type;
            return fields;
        }

        [Test]
        public void AFlowsheetStartsWithEightPositionsOfFourMonitors()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var room = link.Scene["room"] as JObject;
            Assert.That(room, Is.Not.Null, "the scene carries the arrangement");
            var positions = (JArray)room["positions"];
            Assert.That(positions.Count, Is.EqualTo(ControlRoomLayout.DefaultPositions));
            Assert.That(positions.All(p => (int)p["monitors"] == 4 && (string)p["unit"] == ""), Is.True);
            Assert.That(room["cameras"].Select(t => (int)t), Is.EqualTo(new[] { 3, 2 }));
            var props = (IDictionary<string, object>)fs.Inner.ExtraProperties;
            Assert.That(props.ContainsKey(ControlRoomLayout.Key), Is.False, "the default is not written into the file");
        }

        [Test]
        public void AnArrangementFromTheWindowIsKeptAndComesBackInTheScene()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var before = link.Scene;
            var sent = new JObject
            {
                ["positions"] = new JArray(
                    new JObject { ["unit"] = "U-100 Separation", ["monitors"] = 3 },
                    new JObject { ["unit"] = "  U-200 Compression  ", ["monitors"] = 2 },
                    new JObject { ["unit"] = "", ["monitors"] = 4 }),
                ["cameras"] = new JArray(2, 1)
            };
            var answer = link.Handle(Command(SceneProtocol.RoomEdit, new JObject { ["room"] = sent }));
            Assert.That((string)answer["type"], Is.Not.EqualTo(SceneProtocol.Error), (string)answer["message"]);

            var kept = ControlRoomLayout.Load(fs.Inner);
            Assert.That(kept.Positions.Select(p => p.Unit), Is.EqualTo(new[] { "U-100 Separation", "U-200 Compression", "" }), "names are trimmed");
            Assert.That(kept.Positions.Select(p => p.Monitors), Is.EqualTo(new[] { 3, 2, 4 }));
            Assert.That(kept.CameraColumns, Is.EqualTo(2));
            Assert.That(kept.CameraRows, Is.EqualTo(1));

            link.Sync();
            Assert.That(link.Scene, Is.Not.SameAs(before), "the change makes a new scene");
            var delta = SceneDiff.Delta(before, link.Scene);
            Assert.That(delta?["room"], Is.Not.Null, "the window gets the arrangement in the delta");
            Assert.That(((JArray)delta["room"]["positions"]).Count, Is.EqualTo(3));
            Assert.That(delta["upsert"], Is.Null, "the equipment did not change");
        }

        [Test]
        public void NumbersOutOfRangeAreBroughtIntoIt()
        {
            var many = new JArray(Enumerable.Range(0, 20).Select(i => new JObject { ["unit"] = new string('x', 60), ["monitors"] = i % 2 == 0 ? 9 : 0 }));
            var layout = ControlRoomLayout.FromJson(new JObject { ["positions"] = many, ["cameras"] = new JArray(7, -2) });
            Assert.That(layout.Positions.Count, Is.EqualTo(ControlRoomLayout.MaxPositions));
            Assert.That(layout.Positions.Select(p => p.Monitors).Distinct().OrderBy(m => m), Is.EqualTo(new[] { 2, 4 }));
            Assert.That(layout.Positions.All(p => p.Unit.Length == 40), Is.True, "a name keeps 40 characters");
            Assert.That(layout.CameraColumns, Is.EqualTo(3));
            Assert.That(layout.CameraRows, Is.EqualTo(1));
        }

        [Test]
        public void AMessageWithoutPositionsIsRefused()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            var answer = link.Handle(Command(SceneProtocol.RoomEdit, new JObject { ["room"] = new JObject { ["cameras"] = new JArray(1, 1) } }));
            Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.Error));
            Assert.That(((IDictionary<string, object>)fs.Inner.ExtraProperties).ContainsKey(ControlRoomLayout.Key), Is.False);
        }

        static Flowsheet Train(int pumps)
        {
            var fs = Flowsheet.Create("train").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            var s = fs.AddMaterialStream("S0").At(300.Kelvin(), 101325.0.Pascal()).WithMassFlow(10.KgPerSecond());
            for (var i = 1; i <= pumps; i++)
            {
                var next = fs.AddMaterialStream("S" + i);
                fs.AddPump("P-" + i).ConnectFeed(s, 0).ConnectProduct(next, 0);
                s = next;
            }
            fs.AutoLayout();
            return fs;
        }

        [Test]
        public void TheUnitsAreSharedAmongTheDesksInTheOrderOfTheProcess()
        {
            var fs = Train(7);
            var layout = ControlRoomLayout.Default();
            layout.Positions.RemoveRange(3, layout.Positions.Count - 3);
            layout.Positions[0].Unit = "U-100";
            var areas = ControlRoomAreas.Of(fs.Inner, layout);
            Assert.That(areas.Count, Is.EqualTo(3));
            string Tag(string id) => fs.Inner.SimulationObjects[id].GraphicObject.Tag;
            Assert.That(areas.Select(a => a.Ids.Count), Is.EqualTo(new[] { 3, 2, 2 }), "seven units over three desks, the first one takes the extra unit");
            Assert.That(areas.SelectMany(a => a.Ids).Select(Tag), Is.EqualTo(Enumerable.Range(1, 7).Select(i => "P-" + i)), "the order of the process");
            Assert.That(areas[0].Name, Is.EqualTo("U-100"));
            foreach (var a in areas)
                foreach (var id in a.Ids)
                {
                    var g = fs.Inner.SimulationObjects[id].GraphicObject;
                    Assert.That(g.X >= a.X && g.Y >= a.Y && g.X + g.Width <= a.X + a.W && g.Y + g.Height <= a.Y + a.H, Is.True, Tag(id) + " lies in its area");
                }
        }

        [Test]
        public void DesksBeyondTheUnitsWatchTheWholeFlowsheet()
        {
            var fs = Train(2);
            var areas = ControlRoomAreas.Of(fs.Inner, ControlRoomLayout.Default());
            Assert.That(areas.Count, Is.EqualTo(ControlRoomLayout.DefaultPositions));
            Assert.That(areas.Take(2).All(a => a.Ids.Count == 1), Is.True);
            Assert.That(areas.Skip(2).All(a => a.Ids.Count == 0), Is.True);
            var all = areas[5];
            Assert.That(all.W, Is.GreaterThanOrEqualTo(areas[0].W + areas[1].W - 2 * ControlRoomAreas.Margin), "the whole drawing");
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            Assert.That(((JArray)link.Scene["room"]["areas"]).Count, Is.EqualTo(ControlRoomLayout.DefaultPositions), "the scene carries the areas");
        }

        [Test]
        public void ATextThatDoesNotReadGivesTheDefault()
        {
            var fs = Plant();
            ((IDictionary<string, object>)fs.Inner.ExtraProperties)[ControlRoomLayout.Key] = "{not json";
            var layout = ControlRoomLayout.Load(fs.Inner);
            Assert.That(layout.Positions.Count, Is.EqualTo(ControlRoomLayout.DefaultPositions));
        }
    }
}
