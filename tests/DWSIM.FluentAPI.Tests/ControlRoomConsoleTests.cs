using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using DWSIM.Automation.FluentAPI;
using DWSIM.Interfaces;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using SkiaSharp;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>
    /// The consoles of the control room: trainees on other computers connect with a 3D window each,
    /// sit at a desk no one else has, work the monitors and the buttons of that desk with their name,
    /// can't edit anything, and the monitors two consoles see alike are drawn once.
    /// </summary>
    [TestFixture]
    public class ControlRoomConsoleTests
    {
        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("consoles").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("1").At(300.Kelvin(), 101325.0.Pascal()).WithMassFlow(10.KgPerSecond());
            var s2 = fs.AddMaterialStream("2");
            var s3 = fs.AddMaterialStream("3");
            fs.AddPump("P-1").ConnectFeed(feed, 0).ConnectProduct(s2, 0);
            fs.AddHeater("E-1").ConnectFeed(s2, 0).ConnectProduct(s3, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs;
        }

        static int FreePort()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            var port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            return port;
        }

        sealed class Console : IDisposable
        {
            public TcpClient Client;
            public StreamReader Reader;
            public StreamWriter Writer;

            public JObject Next() => SceneProtocol.Decode(Reader.ReadLine());

            public void Send(JObject m) => Writer.Write(SceneProtocol.Encode(m));

            /// <summary>Reads until a message of a type comes that passes the test (others come between).</summary>
            public JObject Until(string type, Func<JObject, bool> ok = null)
            {
                for (var k = 0; k < 400; k++)
                {
                    var m = Next();
                    Assert.That(m, Is.Not.Null, "the link closed before sending " + type);
                    if ((string)m["type"] == type && (ok == null || ok(m))) return m;
                }
                Assert.Fail("no " + type + " came");
                return null;
            }

            public void Dispose() => Client.Close();
        }

        static Console Join(int port, string password, string name)
        {
            var c = new TcpClient("127.0.0.1", port) { ReceiveTimeout = 30000 };
            var s = c.GetStream();
            var w = new Console
            {
                Client = c,
                Reader = new StreamReader(s, new UTF8Encoding(false)),
                Writer = new StreamWriter(s, new UTF8Encoding(false)) { AutoFlush = true }
            };
            w.Send(new JObject { ["type"] = SceneProtocol.Hello, ["token"] = password, ["version"] = SceneProtocol.Version, ["name"] = name });
            return w;
        }

        static JObject Claim(Console c, int desk)
        {
            c.Send(new JObject { ["type"] = SceneProtocol.ConsoleClaim, ["desk"] = desk });
            for (var k = 0; k < 400; k++)
            {
                var m = c.Next();
                Assert.That(m, Is.Not.Null);
                var t = (string)m["type"];
                if (t == SceneProtocol.ConsoleDesk || t == SceneProtocol.Error && (string)m["for"] == SceneProtocol.ConsoleClaim) return m;
            }
            Assert.Fail("the claim wasn't answered");
            return null;
        }

        [Test]
        public void TwoConsolesSitAtTwoDesksAndEveryWindowHearsWhereTheySit()
        {
            var fs = Plant();
            var port = FreePort();
            ConsoleHost.Start(fs.Inner, port, "room-12", false);
            try
            {
                using (var ana = Join(port, "room-12", "Ana"))
                using (var bruno = Join(port, "room-12", "Bruno"))
                {
                    Assert.That((string)ana.Until(SceneProtocol.Welcome)["role"], Is.EqualTo(FlowsheetLink.RoleConsole));
                    bruno.Until(SceneProtocol.Welcome);
                    Assert.That((int)Claim(ana, -1)["desk"], Is.EqualTo(0), "the first free desk");
                    var taken = Claim(bruno, 0);
                    Assert.That((string)taken["type"], Is.EqualTo(SceneProtocol.Error), "a desk someone sits at isn't free");
                    var got = Claim(bruno, -1);
                    Assert.That((int)got["desk"], Is.EqualTo(1));
                    Assert.That((string)got["desk_name"], Is.EqualTo("Console 2"));
                    var seen = ana.Until(SceneProtocol.RoomOccupants, m => ((JArray)m["desks"]).Count == 2);
                    Assert.That(seen["desks"].Select(d => (string)d["name"]), Is.EqualTo(new[] { "Ana", "Bruno" }));
                    var status = ConsoleHost.Status(fs.Inner);
                    Assert.That(status["consoles"].Select(c => (string)c["name"] + "@" + (int)c["desk"]), Is.EquivalentTo(new[] { "Ana@0", "Bruno@1" }));

                    // the instructor moves Ana; she hears of it
                    Assert.That(ConsoleHost.Move(fs.Inner, "Ana", 4), Is.True);
                    Assert.That((int)ana.Until(SceneProtocol.ConsoleDesk)["desk"], Is.EqualTo(4));
                    Assert.That(ConsoleHost.Move(fs.Inner, "Ana", 1), Is.False, "Bruno sits there");
                    // and sends Bruno away
                    Assert.That(ConsoleHost.Kick(fs.Inner, "Bruno"), Is.True);
                    JObject last = null;
                    try { for (var k = 0; k < 400 && (last = bruno.Next()) != null; k++) { } } catch (IOException) { last = null; }
                    Assert.That(last, Is.Null, "Bruno's link closed");
                    var after = ana.Until(SceneProtocol.RoomOccupants, m => ((JArray)m["desks"]).Count == 1);
                    Assert.That((int)after["desks"][0]["desk"], Is.EqualTo(4));
                }
            }
            finally { ConsoleHost.Stop(fs.Inner); }
        }

        [Test]
        public void AConsoleEditsNeitherTheFlowsheetNorTheRoom()
        {
            var fs = Plant();
            var port = FreePort();
            ConsoleHost.Start(fs.Inner, port, "room-12", false);
            try
            {
                using (var ana = Join(port, "room-12", "Ana"))
                {
                    ana.Until(SceneProtocol.SceneFull);
                    var count = fs.Inner.SimulationObjects.Count;
                    ana.Send(new JObject { ["type"] = SceneProtocol.Add, ["objectType"] = "Cooler", ["tag"] = "C-9", ["x"] = 30000, ["y"] = 0 });
                    Assert.That((string)ana.Until(SceneProtocol.Error)["message"], Does.Contain("console").And.Contain("cannot"));
                    ana.Send(new JObject { ["type"] = SceneProtocol.RoomEdit, ["positions"] = new JArray() });
                    Assert.That((string)ana.Until(SceneProtocol.Error)["message"], Does.Contain("cannot"));
                    ana.Send(new JObject { ["type"] = SceneProtocol.ConsoleStart, ["port"] = 5000, ["password"] = "abcd" });
                    Assert.That((string)ana.Until(SceneProtocol.Error)["message"], Does.Contain("only the 3D window"));
                    Assert.That(fs.Inner.SimulationObjects.Count, Is.EqualTo(count), "nothing was added");
                }
            }
            finally { ConsoleHost.Stop(fs.Inner); }
        }

        [Test]
        public void AConsolePressesTheButtonsOfItsOwnDeskWithItsName()
        {
            var fs = Plant();
            var port = FreePort();
            var before = ControlRoomHooks.Request;
            string who = null;
            int desk = -9;
            ControlRoomHooks.Request = (f, m) => { who = ScreenHost.Who; desk = (int)m["desk"]; return new JObject { ["done"] = true }; };
            ConsoleHost.Start(fs.Inner, port, "room-12", false);
            try
            {
                using (var ana = Join(port, "room-12", "Ana"))
                {
                    ana.Until(SceneProtocol.Welcome);
                    Assert.That((int)Claim(ana, 2)["desk"], Is.EqualTo(2));
                    // the message names another desk; the console presses its own
                    ana.Send(new JObject { ["type"] = SceneProtocol.RoomRequest, ["action"] = "ack", ["desk"] = 5 });
                    Assert.That((bool)ana.Until(SceneProtocol.RoomReply)["done"], Is.True);
                    Assert.That(desk, Is.EqualTo(2));
                    Assert.That(who, Is.EqualTo("Console 3 (Ana)"));
                    Assert.That(ControlRoomHooks.DeskPart(who), Is.EqualTo("Console 3"));
                }
            }
            finally
            {
                ConsoleHost.Stop(fs.Inner);
                ControlRoomHooks.Request = before;
            }
        }

        [Test]
        public void TheRoomSeesTheFieldOperatorAndTalksToItOnTheRadio()
        {
            var fs = Plant();
            var consolePort = FreePort();
            var fieldPort = FreePort();
            ConsoleHost.Start(fs.Inner, consolePort, "room-12", false);
            FieldStationHost.Start(fs.Inner, fieldPort, "field-12");
            var before = ControlRoomHooks.Request;
            ControlRoomHooks.Request = null;
            try
            {
                using (var ana = Join(consolePort, "room-12", "Ana"))
                using (var carlos = Join(fieldPort, "field-12", "Carlos"))
                {
                    Assert.That((string)carlos.Until(SceneProtocol.Welcome)["role"], Is.EqualTo(FlowsheetLink.RoleField));
                    ana.Until(SceneProtocol.Welcome);
                    Assert.That((int)Claim(ana, -1)["desk"], Is.EqualTo(0));

                    // the field operator walks: the console sees where
                    carlos.Send(new JObject { ["type"] = SceneProtocol.FieldPosition, ["x"] = 12000, ["y"] = -3000, ["z"] = 0 });
                    var seen = ana.Until(SceneProtocol.RoomField);
                    Assert.That((double)seen["x"], Is.EqualTo(12000));
                    Assert.That((string)seen["who"], Is.EqualTo("Carlos"));

                    // the field calls: the desks hear it
                    carlos.Send(new JObject { ["type"] = SceneProtocol.FieldRadio, ["text"] = "At the separator." });
                    var call = ana.Until(SceneProtocol.RoomRadio);
                    Assert.That((string)call["from"], Is.EqualTo("field"));
                    Assert.That((string)call["text"], Is.EqualTo("At the separator."));

                    // the desk answers: the field hears it with the desk's name, and the desks see it too
                    ana.Send(new JObject { ["type"] = SceneProtocol.RoomRequest, ["action"] = "radio", ["text"] = "Copy.", ["desk"] = 6 });
                    var heard = carlos.Until(SceneProtocol.FieldRadio);
                    Assert.That((string)heard["text"], Is.EqualTo("Copy."));
                    Assert.That((string)heard["who"], Is.EqualTo("Console 1 (Ana)"));
                    var echo = ana.Until(SceneProtocol.RoomRadio, m => (string)m["from"] == "board");
                    Assert.That((string)echo["who"], Is.EqualTo("Console 1 (Ana)"));
                }
            }
            finally
            {
                ControlRoomHooks.Request = before;
                FieldStationHost.Stop(fs.Inner);
                ConsoleHost.Stop(fs.Inner);
            }
        }

        /// <summary>A screen that counts the pointer events it gets.</summary>
        sealed class Counting : IScreenSource
        {
            public int Pointers;
            public void Draw(SKCanvas c, int w, int h) => c.Clear(SKColors.DarkSlateGray);
            public void Pointer(string kind, float x, float y, int button, float delta, int w, int h) => Pointers++;
            public void Key(string key, int w, int h) { }
        }

        [Test]
        public void AConsoleWorksTheMonitorsOfItsOwnDeskOnly()
        {
            var fs = Plant();
            var before = ControlRoomHooks.Screen;
            var sources = new Dictionary<string, Counting>();
            ControlRoomHooks.Screen = (f, src, id, h) => { var c = new Counting(); lock (sources) sources[id] = c; return c; };
            ControlRoomHooks.Version++;
            var sent = new List<JObject>();
            var host = new ScreenHost(fs.Inner, m => { lock (sent) sent.Add(m); }, a => a(), new TrendStore()) { OnlyDesk = 0, Person = "Ana" };
            try
            {
                host.Subscribe(new JArray
                {
                    new JObject { ["id"] = "b0.d0.m0", ["src"] = "area:0", ["w"] = 192, ["h"] = 108 },
                    new JObject { ["id"] = "b0.d1.m0", ["src"] = "area:1", ["w"] = 192, ["h"] = 108 }
                });
                for (var k = 0; k < 100 && sources.Count < 2; k++) System.Threading.Thread.Sleep(50);
                host.Input(new JObject { ["id"] = "b0.d0.m0", ["kind"] = "down", ["x"] = 10, ["y"] = 10 });
                host.Input(new JObject { ["id"] = "b0.d1.m0", ["kind"] = "down", ["x"] = 10, ["y"] = 10 });
                Assert.That(sources["b0.d0.m0"].Pointers, Is.EqualTo(1), "its own desk");
                Assert.That(sources["b0.d1.m0"].Pointers, Is.EqualTo(0), "another desk");
                host.OnlyDesk = -2;
                host.Input(new JObject { ["id"] = "b0.d0.m0", ["kind"] = "down", ["x"] = 10, ["y"] = 10 });
                Assert.That(sources["b0.d0.m0"].Pointers, Is.EqualTo(1), "a console that stands works none");
            }
            finally
            {
                host.Dispose();
                ControlRoomHooks.Screen = before;
                ControlRoomHooks.Version++;
            }
        }

        [Test]
        public void TwoConsolesOnTheSameScreenCostOneDrawing()
        {
            var fs = Plant();
            var a = new List<JObject>();
            var b = new List<JObject>();
            var ha = new ScreenHost(fs.Inner, m => { lock (a) a.Add(m); }, x => x(), new TrendStore());
            var hb = new ScreenHost(fs.Inner, m => { lock (b) b.Add(m); }, x => x(), new TrendStore());
            try
            {
                var draws = System.Threading.Interlocked.Read(ref SharedFrames.Draws);
                ha.Subscribe(new JArray { new JObject { ["id"] = "b0.d2.m2", ["src"] = "flowsheet", ["w"] = 320, ["h"] = 180 } });
                for (var k = 0; k < 100 && a.Count == 0; k++) System.Threading.Thread.Sleep(20);
                hb.Subscribe(new JArray { new JObject { ["id"] = "b0.d2.m2", ["src"] = "flowsheet", ["w"] = 320, ["h"] = 180 } });
                for (var k = 0; k < 100 && b.Count == 0; k++) System.Threading.Thread.Sleep(20);
                Assert.That(a.Count, Is.GreaterThan(0));
                Assert.That(b.Count, Is.GreaterThan(0));
                Assert.That(System.Threading.Interlocked.Read(ref SharedFrames.Draws) - draws, Is.EqualTo(1), "the second console took the first one's drawing");
                Assert.That((string)b[0]["full"], Is.EqualTo((string)a[0]["full"]), "the same picture");
                // a size of its own is drawn apart
                hb.Subscribe(new JArray { new JObject { ["id"] = "b0.d2.m2", ["src"] = "flowsheet", ["w"] = 640, ["h"] = 360 } });
                for (var k = 0; k < 100 && b.Count < 2; k++) System.Threading.Thread.Sleep(20);
                Assert.That(System.Threading.Interlocked.Read(ref SharedFrames.Draws) - draws, Is.EqualTo(2));
            }
            finally
            {
                ha.Dispose();
                hb.Dispose();
            }
        }
    }
}
