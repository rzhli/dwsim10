using System;
using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Automation.FluentAPI.Builders;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>
    /// The colour mode of the DWSIM 3D window on the link side: the values each line and item carries as numbers, the
    /// settings saved with the flowsheet, the fraction of a chosen compound and the velocity in the pipe the window shows.
    /// </summary>
    [TestFixture]
    public class Viewer3DColourTests
    {
        static Flowsheet Plant(out MaterialStreamBuilder feed)
        {
            var fs = Flowsheet.Create("colour").WithCompounds("Water", "Ethanol").WithPropertyPackage(PropertyPackages.NRTL);
            feed = fs.AddMaterialStream("1").At(300.Kelvin(), 200000.0.Pascal()).WithMassFlow(2.KgPerSecond());
            feed.WithComposition(c => { c.Mole("Water", 0.5); c.Mole("Ethanol", 0.5); });
            var s2 = fs.AddMaterialStream("2");
            var s3 = fs.AddMaterialStream("3");
            fs.AddPump("P-1").ConnectFeed(feed, 0).ConnectProduct(s2, 0);
            fs.AddHeater("E-1").ConnectFeed(s2, 0).ConnectProduct(s3, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs;
        }

        static string Id(Flowsheet fs, string tag) => fs.Inner.GetFlowsheetSimulationObject(tag).Name;

        static JObject Line(JObject scene, string id) => scene["lines"].OfType<JObject>().Single(l => (string)l["id"] == id);

        static JObject Command(string type, object fields)
        {
            var m = JObject.FromObject(fields);
            m["type"] = type;
            return m;
        }

        [Test]
        public void LinesAndItemsCarryTheirValuesAsNumbersInSI()
        {
            var fs = Plant(out _);
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var line = Line(link.Scene, Id(fs, "1"));
            var num = (JObject)line["num"];
            Assert.That(num, Is.Not.Null, "a line carries its numbers");
            Assert.That((double)num["t"], Is.EqualTo(300).Within(0.01), "temperature in K");
            Assert.That((double)num["p"], Is.EqualTo(200000).Within(1), "pressure in Pa");
            Assert.That((double)num["m"], Is.EqualTo(2).Within(1e-3), "mass flow in kg/s");
            Assert.That((double)num["vf"], Is.EqualTo(0).Within(1e-6), "the feed is liquid");
            Assert.That((double)num["rho"], Is.InRange(700.0, 1000.0), "a water and ethanol liquid, kg/m3");
            Assert.That(num["x"], Is.Null, "fractions go only when the colour mode asks for a compound");

            var di = (double)line["di"];
            var q = 2 / (double)num["rho"];
            Assert.That((double)num["v"], Is.EqualTo(q / (Math.PI * Math.Pow(di / 1000, 2) / 4)).Within(0.01), "velocity in the drawn bore");

            var pump = link.Scene["items"].OfType<JObject>().Single(i => (string)i["id"] == Id(fs, "P-1"));
            Assert.That((double)pump["num"]["t"], Is.GreaterThan(299), "the pump's operating temperature in K");
            Assert.That((double)pump["num"]["p"], Is.GreaterThan(1e5), "the pump's operating pressure in Pa");
        }

        [Test]
        public void TheColourModeAsksForTheFractionOfACompound()
        {
            var fs = Plant(out _);
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();

            var info = link.Handle(Command(SceneProtocol.ColourEdit, new { op = "variable", value = "fraction" }));
            Assert.That((string)info["type"], Is.EqualTo(SceneProtocol.ColourInfo), (string)info["message"]);
            Assert.That((string)info["settings"]["compound"], Is.EqualTo("Water"), "the first compound is taken");
            Assert.That(info["compounds"].Select(c => (string)c), Is.EquivalentTo(new[] { "Water", "Ethanol" }));

            info = link.Handle(Command(SceneProtocol.ColourEdit, new { op = "compound", value = "Ethanol" }));
            var values = SceneBuilder.Values(fs.Inner, link.Scene);
            var x = (double)values["lines"][Id(fs, "1")]["num"]["x"];
            Assert.That(x, Is.EqualTo(0.5).Within(1e-4), "mole fraction of ethanol");

            link.Handle(Command(SceneProtocol.ColourEdit, new { op = "basis", value = "mass" }));
            values = SceneBuilder.Values(fs.Inner, link.Scene);
            x = (double)values["lines"][Id(fs, "1")]["num"]["x"];
            Assert.That(x, Is.EqualTo(46.068 / (46.068 + 18.015)).Within(2e-3), "mass fraction of ethanol");

            var saved = ColourSettings.Load(fs.Inner);
            Assert.That(saved.Variable, Is.EqualTo("fraction"));
            Assert.That(saved.Compound, Is.EqualTo("Ethanol"));
            Assert.That(saved.Basis, Is.EqualTo("mass"));
        }

        [Test]
        public void WrongChangesAreRefusedAndARangeIsKept()
        {
            var fs = Plant(out _);
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();

            var answer = link.Handle(Command(SceneProtocol.ColourEdit, new { op = "variable", value = "colour" }));
            Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.Error));
            answer = link.Handle(Command(SceneProtocol.ColourEdit, new { op = "compound", value = "Gold" }));
            Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.Error));

            link.Handle(Command(SceneProtocol.ColourEdit, new { op = "variable", value = "temperature" }));
            answer = link.Handle(Command(SceneProtocol.ColourEdit, new { op = "range", min = 350.0, max = 300.0 }));
            Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.Error), "the top must be above the bottom");
            link.Handle(Command(SceneProtocol.ColourEdit, new { op = "range", min = 280.0, max = 400.0 }));
            var s = ColourSettings.Load(fs.Inner);
            Assert.That(s.Min, Is.EqualTo(280));
            Assert.That(s.Max, Is.EqualTo(400));

            link.Handle(Command(SceneProtocol.ColourEdit, new { op = "variable", value = "massFlow" }));
            s = ColourSettings.Load(fs.Inner);
            Assert.That(s.Min, Is.Null, "another variable starts from the range of the plant");
            Assert.That(s.Log, Is.True, "flows start on a logarithmic scale");

            link.Handle(Command(SceneProtocol.ColourEdit, new { op = "variable", value = "" }));
            link.Handle(Command(SceneProtocol.ColourEdit, new { op = "log", value = false }));
            var props = (System.Collections.Generic.IDictionary<string, object>)fs.Inner.ExtraProperties;
            Assert.That(props.ContainsKey(ColourSettings.Key), Is.False, "a mode turned off leaves nothing in the file");
        }

        [Test]
        public void TheUnitsTurnSIIntoTheFlowsheetUnits()
        {
            var fs = Plant(out _);
            var link = new FlowsheetLink(fs.Inner);
            var info = link.Handle(Command(SceneProtocol.ColourBasis, new { }));
            var su = fs.Inner.FlowsheetOptions.SelectedUnitSystem;
            foreach (var pair in new[] { Tuple.Create("temperature", su.temperature, 350.0), Tuple.Create("pressure", su.pressure, 3e5), Tuple.Create("massFlow", su.massflow, 2.0) })
            {
                var u = (JObject)info["units"][pair.Item1];
                Assert.That((string)u["unit"], Is.EqualTo(pair.Item2));
                var shown = (double)u["a"] * pair.Item3 + (double)u["b"];
                Assert.That(shown, Is.EqualTo(SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(pair.Item2, pair.Item3)).Within(1e-6), pair.Item1);
            }
        }

        /// <summary>
        /// A plant whose lines span temperatures, pressures, phases and flows: the scene of the window's self-test
        /// "colourby" (written to COLOUR_SCENE_OUT when it is set), with the fraction of ethanol on the lines.
        /// </summary>
        [Test]
        public void ThePlantOfTheWindowSelfTestSpansTheScale()
        {
            var fs = Flowsheet.Create("colour plant").WithCompounds("Water", "Ethanol").WithPropertyPackage(PropertyPackages.NRTL);
            var feed = fs.AddMaterialStream("1").At(300.Kelvin(), 150000.0.Pascal()).WithMassFlow(2.KgPerSecond());
            feed.WithComposition(c => { c.Mole("Water", 0.7); c.Mole("Ethanol", 0.3); });
            var s2 = fs.AddMaterialStream("2");
            var s3 = fs.AddMaterialStream("3");
            var s4 = fs.AddMaterialStream("4");
            var vap = fs.AddMaterialStream("5");
            var liq = fs.AddMaterialStream("6");
            var cold = fs.AddMaterialStream("7");
            fs.AddPump("P-1").WithOutletPressure(600000.0.Pascal()).ConnectFeed(feed, 0).ConnectProduct(s2, 0);
            fs.AddHeater("E-1").WithOutletTemperature(395.Kelvin()).ConnectFeed(s2, 0).ConnectProduct(s3, 0);
            fs.AddValve("FV-1").WithOutletPressure(120000.0.Pascal()).ConnectFeed(s3, 0).ConnectProduct(s4, 0);
            fs.AddSeparator("V-1").ConnectFeed(s4, 0).ConnectProduct(vap, 0).ConnectProduct(liq, 1);
            fs.AddCooler("E-2").WithOutletTemperature(290.Kelvin()).ConnectFeed(vap, 0).ConnectProduct(cold, 0);
            fs.AutoLayout();
            fs.Solve();

            var link = new FlowsheetLink(fs.Inner);
            link.Handle(Command(SceneProtocol.ColourEdit, new { op = "variable", value = "fraction" }));
            link.Handle(Command(SceneProtocol.ColourEdit, new { op = "compound", value = "Ethanol" }));
            link.Sync();
            var scene = link.Scene;
            var nums = scene["lines"].OfType<JObject>().Where(l => l["num"] != null && l["num"].Type == JTokenType.Object).Select(l => (JObject)l["num"]).ToList();
            Assert.That(nums.Count, Is.GreaterThanOrEqualTo(7), "every stream is a line with its numbers");
            Assert.That(nums.Max(n => (double)n["t"]) - nums.Min(n => (double)n["t"]), Is.GreaterThan(80), "a span of temperatures");
            Assert.That(nums.Max(n => (double)n["vf"]), Is.GreaterThan(0.99), "a vapour line");
            Assert.That(nums.Where(n => n["x"] != null).Select(n => (double)n["x"]).Distinct().Count(), Is.GreaterThan(1), "the vapour is richer in ethanol");

            var dump = Environment.GetEnvironmentVariable("COLOUR_SCENE_OUT");
            if (!string.IsNullOrEmpty(dump))
            {
                var full = SceneProtocol.Message(SceneProtocol.SceneFull);
                full["scene"] = scene;
                System.IO.File.WriteAllText(dump, full.ToString());
            }
        }

        [Test]
        public void TheFluentApiSetsTheModeAndReadsTheValues()
        {
            var fs = Plant(out _);
            var colour = DWSIM.Extensions.SolidCraft.Viewer3D.Fluent.Plant3D.Of(fs.Inner).Colour;
            Assert.That(colour.Values(), Is.Empty, "the mode starts off");

            var t = colour.By("temperature").Values();
            Assert.That(t["1"], Is.EqualTo(300).Within(0.01), "the temperature of stream 1, K");
            Assert.That(t.Keys, Does.Contain("3"));

            colour.ByFraction("Ethanol", "mass").Range(0.1, 0.9);
            var s = colour.Settings();
            Assert.That(s.Variable, Is.EqualTo("fraction"));
            Assert.That(s.Basis, Is.EqualTo("mass"));
            Assert.That(s.Min, Is.EqualTo(0.1));
            Assert.That(colour.Values()["1"], Is.EqualTo(46.068 / (46.068 + 18.015)).Within(2e-3));

            Assert.Throws<DWSIM.Extensions.SolidCraft.Viewer3D.Fluent.Plant3DException>(() => colour.By("colour"));
            colour.Off();
            Assert.That(colour.Settings().On, Is.False);
        }

        static string Project()
        {
            var dir = new System.IO.DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                var p = System.IO.Path.Combine(dir.FullName, "ui", "DWSIM.Viewer3D");
                if (System.IO.File.Exists(System.IO.Path.Combine(p, "project.godot"))) return p;
                dir = dir.Parent;
            }
            return null;
        }

        static string WindowColour(DWSIM.Extensions.SolidCraft.Viewer3D.Fluent.Plant3D plant, string want)
        {
            string got = null;
            for (var i = 0; i < 60; i++)
            {
                System.Threading.Thread.Sleep(250);
                got = (string)plant.Link.UiState?["colour"];
                if (got == want) break;
            }
            return got;
        }

        /// <summary>The real window: it follows the mode the FluentAPI sets, and takes the saved mode again when it opens.</summary>
        [Test]
        public void TheWindowFollowsTheModeAndTakesItBackWhenItOpens()
        {
            var godot = Environment.GetEnvironmentVariable(ViewerLauncher.GodotVariable);
            var project = Project();
            if (string.IsNullOrWhiteSpace(godot) || !System.IO.File.Exists(godot) || project == null)
                Assert.Ignore("DWSIM_GODOT does not name a Godot console build, so the window cannot open here");
            var oldPath = Environment.GetEnvironmentVariable(ViewerLauncher.PathVariable);
            Environment.SetEnvironmentVariable(ViewerLauncher.PathVariable, project);
            var fs = Plant(out _);
            var plant = DWSIM.Extensions.SolidCraft.Viewer3D.Fluent.Plant3D.Of(fs.Inner);
            try
            {
                plant.Open(mute: true);
                Assert.That(WindowColour(plant, ""), Is.EqualTo(""), "the window opens without the mode");
                plant.Colour.By("temperature");
                Assert.That(WindowColour(plant, "temperature"), Is.EqualTo("temperature"), "the window takes the mode the API sets");
                plant.Colour.By("pressure");
                Assert.That(WindowColour(plant, "pressure"), Is.EqualTo("pressure"));
                plant.Close();

                plant.Open(mute: true);
                Assert.That(WindowColour(plant, "pressure"), Is.EqualTo("pressure"), "a window that opens takes the saved mode");
                plant.Colour.Off();
                Assert.That(WindowColour(plant, ""), Is.EqualTo(""));
            }
            finally
            {
                try { plant.Close(); } catch (Exception) { }
                Environment.SetEnvironmentVariable(ViewerLauncher.PathVariable, oldPath);
            }
        }

        [Test]
        public void ANewFlowChangesTheVelocityInThePipeTheWindowShows()
        {
            var fs = Plant(out var feed);
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var line = Line(link.Scene, Id(fs, "1"));
            var v1 = (double)line["num"]["v"];

            feed.WithMassFlow(8.KgPerSecond());
            fs.Solve();
            var values = SceneBuilder.Values(fs.Inner, link.Scene);
            var l = (JObject)values["lines"][Id(fs, "1")];
            Assert.That((double)l["num"]["v"], Is.EqualTo(4 * v1).Within(0.02 * 4 * v1), "four times the flow in the same pipe");
            Assert.That((double)l["v"], Is.EqualTo((double)l["num"]["v"]).Within(1e-3));
            Assert.That(l["props"]["Size"], Is.Null, "the size the window shows stays");
        }
    }
}
