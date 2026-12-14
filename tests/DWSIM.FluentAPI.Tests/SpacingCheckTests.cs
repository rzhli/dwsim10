using System;
using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>The spacing check of the 3D plant: the classes, the table, its CSV and the pairs that stand too close.</summary>
    [TestFixture]
    public class SpacingCheckTests
    {
        static Flowsheet PumpAndFiredHeater()
        {
            var fs = Flowsheet.Create("spacing").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("1").At(300.Kelvin(), 101325.0.Pascal()).WithMassFlow(10.KgPerSecond());
            var s2 = fs.AddMaterialStream("2");
            var s3 = fs.AddMaterialStream("3");
            fs.AddPump("P-1").ConnectFeed(feed, 0).ConnectProduct(s2, 0);
            fs.AddHeater("H-1").WithHeatAdded(8000.0.Kilowatts()).ConnectFeed(s2, 0).ConnectProduct(s3, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs;
        }

        [Test]
        public void TheDefaultsAreSymmetricAndCover()
        {
            foreach (var a in SpacingTable.Classes)
                foreach (var b in SpacingTable.Classes)
                    Assert.That(SpacingTable.Default(a, b), Is.EqualTo(SpacingTable.Default(b, a)), a + " " + b);
            Assert.That(SpacingTable.Default("heater", "pump"), Is.EqualTo(15));
            Assert.That(SpacingTable.Default("pump", "vessel"), Is.EqualTo(3), "a walkway between process items");
            Assert.That(SpacingTable.Default("road", "fence"), Is.EqualTo(0), "the site against itself isn't checked");
        }

        [Test]
        public void AFiredHeaterTooCloseToAPumpAndAFence()
        {
            var fs = PumpAndFiredHeater();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", 0, 0);
            plant.Place("H-1", 8, 0);
            var v = plant.Spacing.Check();
            var hp = v.FirstOrDefault(x => new[] { x.ClassA, x.ClassB }.OrderBy(c => c).SequenceEqual(new[] { "heater", "pump" }));
            Assert.That(hp, Is.Not.Null, "a fired heater 8 m from a pump");
            Assert.That(hp.Required, Is.EqualTo(15));
            Assert.That(hp.Actual, Is.LessThan(8));

            plant.Place("H-1", 40, 0);
            Assert.That(plant.Spacing.Check().Any(x => x.ClassA == "heater" || x.ClassB == "heater"), Is.False, "40 m apart");

            // a fence 5 m from the pump
            plant.Site.AddLine("fence", -10, 5, 10, 5);
            Func<SpacingViolation, bool> pumpFence = x => new[] { x.ClassA, x.ClassB }.OrderBy(c => c).SequenceEqual(new[] { "fence", "pump" });
            var fence = plant.Spacing.Check().FirstOrDefault(pumpFence);
            Assert.That(fence, Is.Not.Null);
            Assert.That(fence.Required, Is.EqualTo(15));

            // the user's class and distance
            plant.Spacing.Distance("pump", "fence", 2);
            Assert.That(plant.Spacing.Check().Any(pumpFence), Is.False, "the company asks 2 m");
            Assert.That(plant.Spacing.Check().Any(x => x.ClassA == "heater" || x.ClassB == "heater"), Is.True, "the heater stands 25 m from the end of the fence, which asks 30 m");
            plant.Spacing.Class("P-1", "");
            plant.Spacing.Distance("pump", "fence", null);
            Assert.That(plant.Spacing.Check().Any(x => x.A == fs.Inner.GetFlowsheetSimulationObject("P-1").Name || x.B == fs.Inner.GetFlowsheetSimulationObject("P-1").Name), Is.False, "an item left out");
            Assert.Throws<Plant3DException>(() => plant.Spacing.Class("P-1", "rocket"));
        }

        [Test]
        public void TheTableGoesToCsvAndBack()
        {
            var t = new SpacingTable();
            t.Set("heater", "pump", 20);
            var csv = t.ExportCsv();
            Assert.That(csv.Split('\n')[0], Does.StartWith("class,heater,compressor"));
            var u = new SpacingTable();
            Assert.That(u.ImportCsv(csv), Is.Null);
            Assert.That(u.Required("pump", "heater"), Is.EqualTo(20));
            Assert.That(u.Distances.Count, Is.EqualTo(1), "only the cells that differ from the defaults are kept");
            Assert.That(u.ImportCsv(csv.Replace("class,heater", "class,rocket")), Is.Not.Null);
            Assert.Throws<ArgumentException>(() => t.Set("heater", "pump", -1));
            // semicolons and decimal commas, as a spreadsheet in Portuguese writes them
            var semi = "class;heater;pump\nheater;7,5;12,5\npump;12,5;1\n";
            Assert.That(u.ImportCsv(semi), Is.Null);
            Assert.That(u.Required("heater", "pump"), Is.EqualTo(12.5));
        }

        [Test]
        public void TheDistanceBetweenOutlines()
        {
            var a = new System.Collections.Generic.List<double[]> { new[] { 0.0, 0 }, new[] { 1000.0, 0 }, new[] { 1000.0, 1000 }, new[] { 0.0, 1000 } };
            var b = a.Select(p => new[] { p[0] + 4000, p[1] + 3000 }).ToList();
            double[] pa, pb;
            Assert.That(SpacingCheck.Distance(a, b, out pa, out pb), Is.EqualTo(Math.Sqrt(3000.0 * 3000 + 2000.0 * 2000)).Within(1e-6));
            var c = a.Select(p => new[] { p[0] + 500, p[1] + 500 }).ToList();
            Assert.That(SpacingCheck.Distance(a, c, out pa, out pb), Is.EqualTo(0), "overlapping outlines");
        }

        /// <summary>The scene of the window's self-test "spacing" (written to SPACING_SCENE_OUT): a pump 22 m from a fired heater and a fence 6 m from the pump.</summary>
        [Test]
        public void ThePlantOfTheWindowSelfTest()
        {
            var fs = PumpAndFiredHeater();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", 0, 0);
            plant.Place("H-1", 22, 0);
            plant.Site.AddLine("fence", -15, 6, 15, 6);
            var scene = DWSIM.Extensions.SolidCraft.Viewer3D.SceneBuilder.Build(fs.Inner);
            var sp = (Newtonsoft.Json.Linq.JObject)scene["spacing"];
            Assert.That(sp, Is.Not.Null);
            Assert.That((string)sp["classes"][fs.Inner.GetFlowsheetSimulationObject("H-1").Name], Is.EqualTo("heater"));
            Assert.That(sp["violations"].Count(), Is.GreaterThan(0), "the fence is too close to the pump");
            Assert.That((double)sp["dist"]["heater|pump"], Is.EqualTo(15));
            var dump = Environment.GetEnvironmentVariable("SPACING_SCENE_OUT");
            if (!string.IsNullOrEmpty(dump))
            {
                var full = DWSIM.Extensions.SolidCraft.Viewer3D.SceneProtocol.Message(DWSIM.Extensions.SolidCraft.Viewer3D.SceneProtocol.SceneFull);
                full["scene"] = scene;
                System.IO.File.WriteAllText(dump, full.ToString());
            }
        }

        [Test]
        public void TheWindowEditsTheTableAndTheFlowsheetCheckSeesIt()
        {
            var fs = PumpAndFiredHeater();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", 0, 0);
            plant.Place("H-1", 8, 0);
            var link = new DWSIM.Extensions.SolidCraft.Viewer3D.FlowsheetLink(fs.Inner);
            var cmd = new Newtonsoft.Json.Linq.JObject { ["type"] = "spacing.edit", ["op"] = "distance", ["a"] = "heater", ["b"] = "pump", ["m"] = 4 };
            var answer = link.Handle(cmd);
            Assert.That((string)answer["type"], Is.EqualTo("ack"), answer.ToString());
            Assert.That(SpacingTable.Load(fs.Inner).Required("pump", "heater"), Is.EqualTo(4));
            answer = link.Handle(new Newtonsoft.Json.Linq.JObject { ["type"] = "spacing.edit", ["op"] = "class", ["id"] = "nothing", ["value"] = "rocket" });
            Assert.That((string)answer["type"], Is.EqualTo("error"));
            link.Handle(new Newtonsoft.Json.Linq.JObject { ["type"] = "spacing.edit", ["op"] = "distance", ["a"] = "heater", ["b"] = "pump", ["m"] = null });

            // the Flowsheet Check: the check registers itself, and a plant arranged in 3D gets a finding for the pair
            SpacingCheck.Register();
            var findings = DWSIM.Automation.FluentAPI.Diagnostics.FlowsheetDiagnostics.Check(fs.Inner);
            var f = findings.FirstOrDefault(x => x.Code == "SPACING_TOO_CLOSE");
            Assert.That(f, Is.Not.Null, string.Join("; ", findings.Select(x => x.Code)));
            Assert.That(f.Message, Does.Contain("15"));
            Assert.That(DWSIM.Automation.FluentAPI.Diagnostics.FindingExplanations.For(f).Title, Is.EqualTo("Equipment too close"));
        }
    }
}
