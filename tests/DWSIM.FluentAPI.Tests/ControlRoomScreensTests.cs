using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using SkiaSharp;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>
    /// The monitors of the control room in the DWSIM 3D window: the frames the screen host sends for
    /// the flowsheet and the trends of an area, and what the mouse does on them.
    /// </summary>
    [TestFixture]
    public class ControlRoomScreensTests
    {
        sealed class Sink
        {
            public readonly List<JObject> Frames = new List<JObject>();
            public void Add(JObject m) { lock (Frames) Frames.Add(m); }
            public List<JObject> Of(string id) { lock (Frames) return Frames.Where(f => (string)f["id"] == id).ToList(); }
            public JObject Wait(string id, int after, int ms = 8000)
            {
                var until = DateTime.UtcNow.AddMilliseconds(ms);
                while (DateTime.UtcNow < until)
                {
                    var l = Of(id);
                    if (l.Count > after) return l[after];
                    Thread.Sleep(20);
                }
                return null;
            }
        }

        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("screens").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("1").At(300.Kelvin(), 101325.0.Pascal()).WithMassFlow(10.KgPerSecond());
            var s2 = fs.AddMaterialStream("2");
            var s3 = fs.AddMaterialStream("3");
            fs.AddPump("P-1").ConnectFeed(feed, 0).ConnectProduct(s2, 0);
            fs.AddHeater("E-1").ConnectFeed(s2, 0).ConnectProduct(s3, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs;
        }

        static JArray Subscribe(params object[][] screens) => new JArray(screens.Select(s => new JObject { ["id"] = (string)s[0], ["src"] = (string)s[1], ["w"] = (int)s[2], ["h"] = (int)s[3], ["fps"] = 5 }));

        [Test]
        public void AScreenSendsAWholeFrameThenOnlyWhatChanges()
        {
            var fs = Plant();
            var sink = new Sink();
            using (var host = new ScreenHost(fs.Inner, sink.Add, a => a(), new TrendStore()))
            {
                host.Subscribe(Subscribe(new object[] { "a", "area:0", 640, 360 }, new object[] { "t", "trend:0", 480, 270 }));
                var first = sink.Wait("a", 0);
                Assert.That(first, Is.Not.Null, "the area screen sends a frame");
                Assert.That((int)first["w"], Is.EqualTo(640));
                using (var bmp = SKBitmap.Decode(Convert.FromBase64String((string)first["full"])))
                {
                    Assert.That(bmp.Width, Is.EqualTo(640));
                    Assert.That(bmp.Height, Is.EqualTo(360));
                    var colours = new HashSet<SKColor>();
                    for (var x = 0; x < 640; x += 8) for (var y = 0; y < 360; y += 8) colours.Add(bmp.GetPixel(x, y));
                    Assert.That(colours.Count, Is.GreaterThan(5), "the flowsheet is drawn on it");
                }
                Assert.That(sink.Wait("t", 0), Is.Not.Null, "the trend screen sends a frame");
                Thread.Sleep(800);
                Assert.That(sink.Of("a").Count, Is.EqualTo(1), "a screen that did not change sends nothing more");

                // the wheel zooms in about the middle: the screen sends what changed
                var zoom = ((FlowsheetScreen)host.SourceOf("a")).Zoom;
                host.Input(new JObject { ["id"] = "a", ["kind"] = "wheel", ["x"] = 320, ["y"] = 180, ["delta"] = 1 });
                var second = sink.Wait("a", 1);
                Assert.That(second, Is.Not.Null);
                Assert.That(((FlowsheetScreen)host.SourceOf("a")).Zoom, Is.GreaterThan(zoom * 1.1f));
                Assert.That(second["full"] != null || second["tiles"] != null, Is.True);
                Assert.That((long)second["seq"], Is.EqualTo(2));

                host.Subscribe(new JArray());
                Assert.That(host.Count, Is.EqualTo(0), "the window stopped looking");
            }
        }

        [Test]
        public void AClickSelectsTheObjectAndADoubleClickOpensItsEditor()
        {
            var fs = Plant();
            var sink = new Sink();
            string clicked = null, edited = null;
            using (var host = new ScreenHost(fs.Inner, sink.Add, a => a(), new TrendStore()))
            {
                host.Selected = id => clicked = id;
                host.Edit = id => { edited = id; return true; };
                host.Subscribe(Subscribe(new object[] { "f", "flowsheet", 800, 450 }));
                Assert.That(sink.Wait("f", 0), Is.Not.Null);
                var heater = fs.Inner.GetFlowsheetSimulationObject("E-1").GraphicObject;
                var at = ((FlowsheetScreen)host.SourceOf("f")).ToScreen(heater.X + heater.Width / 2f, heater.Y + heater.Height / 2f);
                Assert.That(at.X > 0 && at.X < 800 && at.Y > 0 && at.Y < 450, Is.True, "the heater is on the screen");
                host.Input(new JObject { ["id"] = "f", ["kind"] = "down", ["x"] = at.X, ["y"] = at.Y, ["button"] = 1 });
                host.Input(new JObject { ["id"] = "f", ["kind"] = "up", ["x"] = at.X, ["y"] = at.Y, ["button"] = 1 });
                Assert.That(clicked, Is.EqualTo(heater.Name));
                host.Input(new JObject { ["id"] = "f", ["kind"] = "dblclick", ["x"] = at.X, ["y"] = at.Y, ["button"] = 1 });
                Assert.That(edited, Is.EqualTo(heater.Name));
                // a drag pans: the heater moves on the screen by the drag
                host.Input(new JObject { ["id"] = "f", ["kind"] = "down", ["x"] = 100, ["y"] = 100, ["button"] = 1 });
                host.Input(new JObject { ["id"] = "f", ["kind"] = "move", ["x"] = 160, ["y"] = 130, ["button"] = 1 });
                host.Input(new JObject { ["id"] = "f", ["kind"] = "up", ["x"] = 160, ["y"] = 130, ["button"] = 1 });
                var moved = ((FlowsheetScreen)host.SourceOf("f")).ToScreen(heater.X + heater.Width / 2f, heater.Y + heater.Height / 2f);
                Assert.That(moved.X - at.X, Is.EqualTo(60).Within(0.5));
                Assert.That(moved.Y - at.Y, Is.EqualTo(30).Within(0.5));
            }
        }

        sealed class Painted : IScreenSource
        {
            public string Src, Id, WhoOnClick;
            public void Draw(SKCanvas c, int w, int h) { c.Clear(SKColors.Purple); }
            public void Pointer(string kind, float x, float y, int button, float delta, int w, int h) { if (kind == "up") WhoOnClick = ScreenHost.Who; }
            public void Key(string key, int w, int h) { }
        }

        [Test]
        public void AnExtensionPutsItsOwnScreensAndFaceplatesOnTheMonitors()
        {
            var fs = Plant();
            var sink = new Sink();
            var made = new List<Painted>();
            var applied = new List<string>();
            ControlRoomHooks.Screen = (f, src, id, host) =>
            {
                if (!src.StartsWith("area:", StringComparison.Ordinal)) return null;
                var p = new Painted { Src = src, Id = id };
                made.Add(p);
                return p;
            };
            try
            {
                using (var host = new ScreenHost(fs.Inner, sink.Add, a => a(), new TrendStore()))
                {
                    host.Subscribe(Subscribe(new object[] { "b0.d2.m0", "area:2", 320, 180 }, new object[] { "b0.d2.m2", "flowsheet", 320, 180 }));
                    var f = sink.Wait("b0.d2.m0", 0);
                    using (var bmp = SKBitmap.Decode(Convert.FromBase64String((string)f["full"])))
                        Assert.That(bmp.GetPixel(10, 10), Is.EqualTo(SKColors.Purple), "the extension draws the area monitor");
                    Assert.That(host.SourceOf("b0.d2.m2"), Is.InstanceOf<FlowsheetScreen>(), "the others keep DWSIM's drawing");
                    host.Input(new JObject { ["id"] = "b0.d2.m0", ["kind"] = "up", ["x"] = 1, ["y"] = 1 });
                    Assert.That(made[0].WhoOnClick, Is.EqualTo("Console 3"), "the source knows the desk");

                    // a faceplate over the monitor: it goes now, its row runs as the desk, and it closes
                    var value = 1.0;
                    host.OpenFaceplate("b0.d2.m0", () => new JObject { ["title"] = "PIC-100", ["rows"] = new JArray(new JObject { ["kind"] = "Entry", ["caption"] = "SP", ["text"] = value.ToString() }) },
                        (row, v) => { applied.Add(ScreenHost.Who + ":" + row + ":" + v); value = v; });
                    var plate = sink.Wait("b0.d2.m0", 1);
                    Assert.That((string)plate["type"], Is.EqualTo(SceneProtocol.ScreenFaceplate));
                    Assert.That((string)plate["title"], Is.EqualTo("PIC-100"));
                    host.FaceplateRow("b0.d2.m0", 0, 32.5);
                    Assert.That(applied, Is.EqualTo(new[] { "Console 3:0:32.5" }));
                    Thread.Sleep(700);
                    Assert.That(sink.Of("b0.d2.m0").Any(m => (string)m["type"] == SceneProtocol.ScreenFaceplate && (string)m["rows"][0]["text"] == "32.5"), Is.True, "the faceplate keeps up with the plant");
                    host.CloseFaceplate("b0.d2.m0");
                    Assert.That(host.FaceplateCount, Is.EqualTo(0));
                    Assert.That((bool?)sink.Of("b0.d2.m0").Last()["closed"], Is.True);

                    // a new session: the monitors take their sources again
                    var before = made.Count;
                    ControlRoomHooks.Version++;
                    host.Input(new JObject { ["id"] = "b0.d2.m0", ["kind"] = "move", ["x"] = 1, ["y"] = 1 });
                    Assert.That(made.Count, Is.EqualTo(before + 1));
                }
            }
            finally { ControlRoomHooks.Screen = null; }
        }

        [Test]
        public void ADeskButtonReachesTheExtensionAsItsDeskAndTheStateGoesToTheWindow()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            var sent = new List<JObject>();
            link.MessageSent += m => { lock (sent) sent.Add(m); };
            string seen = null;
            ControlRoomHooks.Request = (f, m) => { seen = (string)m["action"] + "@" + ScreenHost.Who; return new JObject { ["acked"] = 3 }; };
            ControlRoomHooks.State = f => new JObject { ["alarms"] = new JArray(new JObject { ["tag"] = "PIC-100", ["desk"] = 0 }) };
            try
            {
                var answer = link.Handle(new JObject { ["type"] = SceneProtocol.RoomRequest, ["action"] = "ack", ["desk"] = 1 });
                Assert.That(seen, Is.EqualTo("ack@Console 2"));
                Assert.That((int)answer["acked"], Is.EqualTo(3));
                link.Sync();
                JObject state;
                lock (sent) state = sent.LastOrDefault(m => (string)m["type"] == SceneProtocol.RoomState);
                Assert.That(state, Is.Not.Null, "the state of the room goes with the values");
                Assert.That((string)state["alarms"][0]["tag"], Is.EqualTo("PIC-100"));
                var count = sent.Count(m => (string)m["type"] == SceneProtocol.RoomState);
                link.Sync();
                Assert.That(sent.Count(m => (string)m["type"] == SceneProtocol.RoomState), Is.EqualTo(count), "the same state is not sent again");
            }
            finally
            {
                ControlRoomHooks.Request = null;
                ControlRoomHooks.State = null;
                link.Stop();
            }
        }

        [Test]
        public void TheLinkHandsTheScreensToItsHost()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            link.Handle(new JObject { ["type"] = SceneProtocol.ScreenSubscribe, ["screens"] = Subscribe(new object[] { "x", "area:1", 320, 180 }) });
            Assert.That(link.Monitors, Is.Not.Null);
            Assert.That(link.Monitors.Count, Is.EqualTo(1));
            link.Stop();
        }
    }
}
