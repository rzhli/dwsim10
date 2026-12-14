using System;
using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>The maintenance envelopes of the 3D plant: the spaces kept free for bundles, rotors and drop zones, and what blocks them.</summary>
    [TestFixture]
    public class MaintenanceLayoutTests
    {
        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("maintenance").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("1").At(300.Kelvin(), 101325.0.Pascal()).WithMassFlow(10.KgPerSecond());
            var s2 = fs.AddMaterialStream("2");
            var s3 = fs.AddMaterialStream("3");
            var s4 = fs.AddMaterialStream("4");
            var hot = fs.AddMaterialStream("5").At(400.Kelvin(), 500000.0.Pascal()).WithMassFlow(5.KgPerSecond());
            var hot2 = fs.AddMaterialStream("6");
            fs.AddPump("P-1").ConnectFeed(feed, 0).ConnectProduct(s2, 0);
            fs.AddHeatExchanger("E-1").ConnectFeed(hot, 0).ConnectFeed(s2, 1).ConnectProduct(hot2, 0).ConnectProduct(s3, 1);
            fs.AddSeparator("V-1").ConnectFeed(s3, 0).ConnectProduct(s4, 0);
            fs.AutoLayout();
            try { fs.Solve(); } catch (Exception) { }
            return fs;
        }

        static double[] BoxOf(Plant3D plant, string tag)
        {
            var model = DWSIM.Extensions.SolidCraft.Viewer3D.SceneBuilder.Model(plant.Flowsheet);
            var solids = ClashCheck.Solids(model);
            var item = solids.Keys.First(e => e.Tag == tag);
            var b = ClashCheck.Bounds(solids[item]);
            return new[] { b.Item1.X, b.Item1.Y, b.Item1.Z, b.Item2.X, b.Item2.Y, b.Item2.Z };
        }

        [Test]
        public void APumpsRotorAndDropZone()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", 0, 0);
            plant.Place("E-1", 30, 0);
            plant.Place("V-1", 60, 0);
            var env = plant.Maintenance.Envelopes();
            var rotor = env.FirstOrDefault(e => e.Tag == "P-1" && e.Kind == "rotor");
            Assert.That(rotor, Is.Not.Null);
            Assert.That(env.Any(e => e.Tag == "P-1" && e.Kind == "drop"), Is.True);
            Assert.That(rotor.Clear, Is.True, string.Join(", ", rotor.Blockers));
            var pump = BoxOf(plant, "P-1");
            Assert.That(rotor.Box[0], Is.GreaterThanOrEqualTo(pump[3] - 1), "the rotor comes out on the motor side (+X)");

            // a vessel where the rotor comes out
            plant.Place("V-1", (pump[3] + rotor.Box[3]) / 2000 + 0.5, 0);
            rotor = plant.Maintenance.Envelopes().First(e => e.Tag == "P-1" && e.Kind == "rotor");
            Assert.That(rotor.Blockers, Does.Contain("V-1"));

            // turned to the other side, it is clear again
            plant.Maintenance.Flip(rotor.Id);
            rotor = plant.Maintenance.Envelopes().First(e => e.Tag == "P-1" && e.Kind == "rotor");
            Assert.That(rotor.Box[3], Is.LessThanOrEqualTo(pump[0] + 1));
            Assert.That(rotor.Clear, Is.True, string.Join(", ", rotor.Blockers));
            plant.Maintenance.Off(rotor.Id);
            Assert.That(plant.Maintenance.Envelopes().Any(e => e.Id == rotor.Id), Is.False);
        }

        [Test]
        public void AnExchangersBundleComesOutOnTheChannelSide()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", -40, 0);
            plant.Place("V-1", 40, 0);
            plant.Place("E-1", 0, 0);
            var bundle = plant.Maintenance.Envelopes().FirstOrDefault(e => e.Tag == "E-1" && e.Kind == "bundle");
            Assert.That(bundle, Is.Not.Null);
            var hx = BoxOf(plant, "E-1");
            var shellLength = hx[3] - hx[0];
            Assert.That(bundle.Box[3], Is.LessThanOrEqualTo(hx[0] + 1), "the channel is on the -X side of the template");
            Assert.That(bundle.Box[3] - bundle.Box[0], Is.GreaterThan(0.6 * shellLength), "a bundle as long as the shell and 1 m more");
            Assert.That(bundle.HeavyLift, Is.True);
            // the exchanger turned a quarter: the bundle turns with it
            plant.Place("E-1", 0, 0, 0, 90);
            bundle = plant.Maintenance.Envelopes().First(e => e.Tag == "E-1" && e.Kind == "bundle");
            Assert.That(bundle.Box[4] - bundle.Box[1], Is.GreaterThan(bundle.Box[3] - bundle.Box[0]), "now along Y");
        }

        [Test]
        public void LaydownAreasAndTheWayInFromTheRoad()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", 0, 0);
            plant.Place("E-1", 40, 0);
            plant.Place("V-1", 80, 0);
            var laydowns = plant.Maintenance.Laydowns();
            Assert.That(laydowns.Count, Is.EqualTo(3), "a laydown area for each group of equipment");
            Assert.That(laydowns.All(l => l.Box[2] - l.Box[0] >= 5999 && l.Box[3] - l.Box[1] >= 5999), Is.True);
            var hxLay = laydowns.First(l => l.Items.Contains("E-1"));
            var bundle = plant.Maintenance.Envelopes().First(e => e.Kind == "bundle");
            Assert.That(Math.Max(hxLay.Box[2] - hxLay.Box[0], hxLay.Box[3] - hxLay.Box[1]), Is.GreaterThanOrEqualTo(Math.Max(bundle.Box[3] - bundle.Box[0], bundle.Box[4] - bundle.Box[1]) + 1999), "long enough for the bundle");

            // without roads the edge of the plant is the way in
            Assert.That(plant.Maintenance.Access().All(r => r.Reachable), Is.True);

            // a fence round the pump and a road outside it: the pump's drop zone can't be reached
            plant.Site.AddLine("fence", -12, -12, 12, -12, 12, 12, -12, 12, -12, -12);
            plant.Site.AddLine("road", -60, -30, 120, -30);
            var access = plant.Maintenance.Access();
            var drop = access.First(r => r.Tag == "P-1" && r.Kind == "drop");
            Assert.That(drop.Reachable, Is.False, "fenced in");
            Assert.That(access.First(r => r.Tag.Contains("E-1") && r.Kind == "laydown").Reachable, Is.True);
            Assert.That(access.First(r => r.Tag.Contains("E-1") && r.Kind == "laydown").PathM, Is.GreaterThan(0));

            // a road through the fence is the gate
            plant.Site.AddLine("road", 0, -30, 0, -8);
            drop = plant.Maintenance.Access().First(r => r.Tag == "P-1" && r.Kind == "drop");
            Assert.That(drop.Reachable, Is.True, "in through the gate");

            // the user's laydown area
            plant.Maintenance.PlaceLaydown(hxLay.Id, new[] { 40.0, 20, 50, 30 });
            var moved = plant.Maintenance.Laydowns().First(l => l.Id == hxLay.Id);
            Assert.That(moved.User, Is.True);
            Assert.That(moved.Box[0], Is.EqualTo(40000));
        }

        [Test]
        public void ACranePadForTheBundleAndABuildingInTheHooksWay()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", -60, 0);
            plant.Place("V-1", 60, 0);
            plant.Place("E-1", 0, 0);
            var pads = plant.Maintenance.CranePads();
            var pad = pads.FirstOrDefault(p => p.Tag == "E-1" && p.Kind == "bundle");
            Assert.That(pad, Is.Not.Null, "the bundle is a heavy lift");
            Assert.That(pad.Found, Is.True);
            Assert.That(pad.Reachable, Is.True);
            Assert.That(pad.RadiusM, Is.LessThanOrEqualTo(20));
            Assert.That(pad.Clear, Is.True, string.Join(", ", pad.PathBlockers));
            Assert.That(pads.Any(p => p.Tag == "P-1"), Is.False, "a pump's rotor isn't a crane lift");

            // the user puts the crane behind an office building 10 m tall: the load swings over it
            var low = pad.HookM;
            var lift = plant.Maintenance.Envelopes().First(e => e.Id == pad.Lift);
            double lx = (lift.Box[0] + lift.Box[3]) / 2000, ly = (lift.Box[1] + lift.Box[4]) / 2000;
            plant.Site.Add("office", lx, ly - 9);
            plant.Maintenance.PlacePad(pad.Id, lx, ly - 18);
            pad = plant.Maintenance.CranePads().First(p => p.Id == pad.Id);
            Assert.That(pad.User, Is.True);
            Assert.That(pad.HookM, Is.GreaterThanOrEqualTo(13 - 0.01), "over the 10 m office with 3 m of room");
            Assert.That(pad.HookM, Is.GreaterThan(low));
            Assert.That(pad.Clear, Is.True, "a 13 m swing is within a 40 m hook: " + string.Join(", ", pad.PathBlockers));
            // a crane with a 12 m hook can't make that swing; a pad 40 m away is beyond the working radius
            var st = plant.Maintenance.Settings();
            st.MaxHookM = 12;
            plant.Maintenance.Save(st);
            Assert.That(plant.Maintenance.CranePads().First(p => p.Id == pad.Id).Clear, Is.False);
            st.MaxHookM = 40;
            plant.Maintenance.Save(st);
            plant.Maintenance.PlacePad(pad.Id, lx, ly - 40);
            Assert.That(plant.Maintenance.CranePads().First(p => p.Id == pad.Id).Clear, Is.False, "beyond 20 m");
            plant.Maintenance.PlacePad(pad.Id, null, null);
            Assert.That(plant.Maintenance.CranePads().First(p => p.Id == pad.Id).User, Is.False);
        }

        [Test]
        public void TheWindowsMaintenanceInfoAndEdits()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", -40, 0);
            plant.Place("V-1", 40, 0);
            plant.Place("E-1", 0, 0);
            var info = DWSIM.Extensions.SolidCraft.Viewer3D.MaintenanceScene.Info(fs.Inner);
            var envelopes = (Newtonsoft.Json.Linq.JArray)info["envelopes"];
            Assert.That(envelopes.Count, Is.GreaterThanOrEqualTo(3));
            Assert.That(envelopes.Any(e => (string)e["kind"] == "bundle" && (string)e["name"] == "Tube bundle pull-out"), Is.True);
            Assert.That(((Newtonsoft.Json.Linq.JArray)info["laydowns"]).Count, Is.EqualTo(3));
            Assert.That(((Newtonsoft.Json.Linq.JArray)info["pads"]).Count, Is.GreaterThanOrEqualTo(1));
            var rotor = (string)envelopes.First(e => (string)e["kind"] == "rotor")["id"];

            var s = plant.Maintenance.Settings();
            Assert.That(DWSIM.Extensions.SolidCraft.Viewer3D.MaintenanceScene.Apply(s, Newtonsoft.Json.Linq.JObject.FromObject(new { op = "off", id = rotor, value = true })), Is.Null);
            Assert.That(DWSIM.Extensions.SolidCraft.Viewer3D.MaintenanceScene.Apply(s, Newtonsoft.Json.Linq.JObject.FromObject(new { op = "set", name = "radiusM", value = 25.0 })), Is.Null);
            Assert.That(DWSIM.Extensions.SolidCraft.Viewer3D.MaintenanceScene.Apply(s, Newtonsoft.Json.Linq.JObject.FromObject(new { op = "set", name = "nothing", value = 1.0 })), Is.Not.Null);
            Assert.That(DWSIM.Extensions.SolidCraft.Viewer3D.MaintenanceScene.Apply(s, Newtonsoft.Json.Linq.JObject.FromObject(new { op = "explode" })), Is.Not.Null);
            plant.Maintenance.Save(s);
            info = DWSIM.Extensions.SolidCraft.Viewer3D.MaintenanceScene.Info(fs.Inner);
            Assert.That(((Newtonsoft.Json.Linq.JArray)info["off"]).Select(x => (string)x), Does.Contain(rotor));
            Assert.That(((Newtonsoft.Json.Linq.JArray)info["envelopes"]).Any(e => (string)e["id"] == rotor), Is.False);
            Assert.That((double)info["settings"]["radiusM"], Is.EqualTo(25));
        }

        /// <summary>The scene of the window's self-test "maintenance" (written to MAINTENANCE_SCENE_OUT): the plant with a site road, an office in a pump's way and the maintenance saved in the scene.</summary>
        [Test]
        public void ThePlantOfTheWindowSelfTest()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", -20, 0);
            plant.Place("E-1", 5, 0);
            plant.Place("V-1", 30, 0);
            plant.Site.AddLine("road", -60, -25, 70, -25);
            var info = DWSIM.Extensions.SolidCraft.Viewer3D.MaintenanceScene.Info(fs.Inner);
            Assert.That(((Newtonsoft.Json.Linq.JArray)info["pads"]).Count, Is.GreaterThanOrEqualTo(1));
            var dump = Environment.GetEnvironmentVariable("MAINTENANCE_SCENE_OUT");
            if (!string.IsNullOrEmpty(dump))
            {
                var scene = DWSIM.Extensions.SolidCraft.Viewer3D.SceneBuilder.Build(fs.Inner);
                scene["maintenance"] = info;
                var full = DWSIM.Extensions.SolidCraft.Viewer3D.SceneProtocol.Message(DWSIM.Extensions.SolidCraft.Viewer3D.SceneProtocol.SceneFull);
                full["scene"] = scene;
                System.IO.File.WriteAllText(dump, full.ToString());
            }
        }

        [Test]
        public void TheAssistantRoutes()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", -40, 0);
            plant.Place("V-1", 40, 0);
            plant.Place("E-1", 0, 0);
            Func<string, object, Newtonsoft.Json.Linq.JObject> call = (route, body) => Newtonsoft.Json.Linq.JObject.Parse(
                DWSIM.Extensions.SolidCraft.Assistant.Plant3DRoutes.Handle(fs.Inner, "POST", route, Newtonsoft.Json.JsonConvert.SerializeObject(body ?? new { }), () => { }));
            var sp = call("spacing", null);
            Assert.That((bool)sp["success"], Is.True, sp.ToString());
            Assert.That(sp["violations"].Count(), Is.EqualTo(0));
            sp = call("spacing", new { a = "pump", b = "exchanger", m = 50.0 });
            Assert.That(sp["violations"].Count(), Is.GreaterThan(0), "a 50 m rule between the pump and the exchanger 40 m away");
            var mt = call("maintenance", null);
            Assert.That((bool)mt["success"], Is.True, mt.ToString());
            var rotor = (string)mt["envelopes"].First(e => (string)e["kind"] == "rotor")["id"];
            mt = call("maintenance_edit", new { op = "off", id = rotor, value = true });
            Assert.That(mt["off"].Select(x => (string)x), Does.Contain(rotor));
            var bad = call("maintenance_edit", new { op = "explode" });
            Assert.That((bool)bad["success"], Is.False);
            var unknown = call("nothing_here", null);
            Assert.That((string)unknown["message"], Does.Contain("maintenance_edit"));
        }

        [Test]
        public void TheSiteTheWindowDrawsCountsUntilItIsAdopted()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", -40, 0);
            plant.Place("V-1", 40, 0);
            plant.Place("E-1", 0, 0);
            var link = new DWSIM.Extensions.SolidCraft.Viewer3D.FlowsheetLink(fs.Inner);
            var first = link.Handle(new Newtonsoft.Json.Linq.JObject { ["type"] = "maintenance.basis" });
            var lay = first["laydowns"].First(l => l["items"].Any(t => (string)t == "E-1"));
            double cx = ((double)lay["box"][0] + (double)lay["box"][2]) / 2, cy = ((double)lay["box"][1] + (double)lay["box"][3]) / 2;
            // the window draws its control room right where that laydown area was
            var drawn = new Newtonsoft.Json.Linq.JArray(new Newtonsoft.Json.Linq.JObject { ["kind"] = "controlroom", ["x"] = cx, ["y"] = cy, ["z"] = 0, ["rot"] = 0 });
            var second = link.Handle(new Newtonsoft.Json.Linq.JObject { ["type"] = "maintenance.basis", ["site"] = drawn });
            var moved = second["laydowns"].First(l => l["items"].Any(t => (string)t == "E-1"));
            Assert.That(moved["box"].ToString(), Is.Not.EqualTo(lay["box"].ToString()), "the laydown area keeps off the drawn control room");
            Assert.That(DWSIM.Extensions.SolidCraft.Viewer3D.SiteLayout.Load(fs.Inner).Count, Is.EqualTo(0), "the drawn site isn't saved with the flowsheet");
        }
    }
}
