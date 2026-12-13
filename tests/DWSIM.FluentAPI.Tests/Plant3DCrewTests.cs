using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft.Assistant;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>The crew of the plant: the people, by name, that the rounds and the inspections of the 3D window send out.</summary>
    [TestFixture]
    public class Plant3DCrewTests
    {
        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("crew").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            var a = fs.AddMaterialStream("1").At(30.0.Celsius(), 300000.0.Pascal()).WithMassFlow(1.0.KgPerSecond());
            var b = fs.AddMaterialStream("2");
            fs.AddHeater("E-100").ConnectFeed(a, 0).ConnectProduct(b, 0).WithOutletTemperature(60.0.Celsius());
            fs.AutoLayout();
            fs.Solve();
            return fs;
        }

        [Test]
        public void TheCrewOfAFlowsheet()
        {
            var fs = Plant();
            var crew = Plant3D.Of(fs.Inner).Crew;
            Assert.That(crew.Members.Select(m => m.Model), Is.EqualTo(CrewSettings.Models), "a flowsheet starts with the four characters of the window");
            Assert.That(crew.Members.All(m => !string.IsNullOrWhiteSpace(m.Name)), "each with a name");
            var first = crew.Members[0];
            crew.Rename(first.Id, "Maria Souza");
            Assert.That(crew.Find("maria souza")?.Id, Is.EqualTo(first.Id), "found by name, case ignored");
            var added = crew.Add("Rafael Dias", "mechanic", "operator-a", "navy");
            Assert.That(added.Id, Is.EqualTo("crew-5"));
            crew.SetCloth("Rafael Dias", "green").SetRole("Rafael Dias", "operator");
            Assert.That(crew.Find("crew-5").Cloth, Is.EqualTo("green"));
            crew.Remove("Ana Ribeiro");
            Assert.That(crew.Members.Count, Is.EqualTo(4));
            Assert.Throws<Plant3DException>(() => crew.SetRole("Rafael Dias", "pilot"));
            Assert.Throws<Plant3DException>(() => crew.Rename("Rafael Dias", " "));
            Assert.Throws<Plant3DException>(() => crew.Remove("Nobody Here"));
            Assert.That(crew.Find("Rafael Dias").Role, Is.EqualTo("operator"), "a wrong change leaves the member as it was");
            crew.Reset();
            Assert.That(crew.Members.Count, Is.EqualTo(4));
            Assert.That(crew.Find("Ana Ribeiro"), Is.Not.Null);
        }

        static JObject Ok(JObject answer)
        {
            Assert.That((string)answer["type"], Is.Not.EqualTo(SceneProtocol.Error), (string)answer["message"]);
            return answer;
        }

        [Test]
        public void TheWindowChangesTheCrew()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var crew = (JArray)link.Scene["crew"];
            Assert.That(crew.Count, Is.EqualTo(4), "the scene carries the crew");
            var id = (string)crew[1]["id"];
            Ok(link.Handle(new JObject { ["type"] = SceneProtocol.CrewEdit, ["op"] = "rename", ["id"] = id, ["value"] = "Beatriz Nunes" }));
            Ok(link.Handle(new JObject { ["type"] = SceneProtocol.CrewEdit, ["op"] = "cloth", ["id"] = id, ["value"] = "red" }));
            Ok(link.Handle(new JObject { ["type"] = SceneProtocol.CrewEdit, ["op"] = "add", ["name"] = "Operator 5", ["role"] = "operator" }));
            link.Sync();
            crew = (JArray)link.Scene["crew"];
            Assert.That(crew.Count, Is.EqualTo(5));
            Assert.That((string)crew[1]["name"], Is.EqualTo("Beatriz Nunes"));
            Assert.That((string)crew[1]["cloth"], Is.EqualTo("red"));
            Ok(link.Handle(new JObject { ["type"] = SceneProtocol.CrewEdit, ["op"] = "remove", ["id"] = "crew-5" }));
            link.Handle(new JObject { ["type"] = SceneProtocol.Undo });
            Assert.That(CrewSettings.Load(fs.Inner).Find("crew-5"), Is.Not.Null, "the undo brings the member back");
            foreach (var bad in new[]
            {
                new JObject { ["op"] = "rename", ["id"] = id, ["value"] = "" },
                new JObject { ["op"] = "role", ["id"] = id, ["value"] = "pilot" },
                new JObject { ["op"] = "model", ["id"] = id, ["value"] = "operator-z" },
                new JObject { ["op"] = "remove", ["id"] = "crew-99" },
                new JObject { ["op"] = "paint", ["id"] = id }
            })
            {
                bad["type"] = SceneProtocol.CrewEdit;
                Assert.That((string)link.Handle(bad)["type"], Is.EqualTo(SceneProtocol.Error), bad.ToString());
            }
            var dump = System.Environment.GetEnvironmentVariable("CREW_SCENE_OUT");
            if (!string.IsNullOrEmpty(dump)) System.IO.File.WriteAllText(dump, link.Scene.ToString());
        }

        [Test]
        public void AnInspectionWithoutTheWindow()
        {
            var fs = Plant();
            var crew = Plant3D.Of(fs.Inner).Crew;
            var r = crew.Inspect("Ana Ribeiro");
            TestContext.WriteLine(r.Text());
            Assert.That(r.Source, Is.EqualTo("simulated"));
            Assert.That(r.Name, Is.EqualTo("Ana Ribeiro"));
            Assert.That(r.Entries.Select(e => e.Tag), Is.EqualTo(new[] { "E-100" }), "the whole plant: its one unit");
            var e100 = r.Entries[0];
            Assert.That(e100.Status, Is.EqualTo("normal"));
            Assert.That(e100.Values.ContainsKey("Operating temperature (C)"), string.Join(", ", e100.Values.Keys));
            Assert.That(e100.Note, Does.StartWith("E-100: ").And.EndWith(", normal"));
            Assert.That(r.DistanceM, Is.GreaterThan(0));
            Assert.That(r.Seconds, Is.EqualTo(r.DistanceM / Inspections.Pace + Inspections.LookSeconds).Within(0.2));
            Assert.That(crew.Reports.Single().Id, Is.EqualTo(r.Id), "saved with the flowsheet");
            Assert.Throws<Plant3DException>(() => crew.Inspect("Nobody Here"));
            Assert.Throws<Plant3DException>(() => crew.Inspect("Ana Ribeiro", "V-999"));
        }

        [Test]
        public void TheWindowReportsAnInspection()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var e100 = fs.Inner.GetFlowsheetSimulationObject("E-100").Name;
            // an inspection the user started in the window: DWSIM saves the report
            link.Handle(new JObject
            {
                ["type"] = SceneProtocol.InspectReport, ["id"] = "insp-w1", ["member"] = "crew-3",
                ["entries"] = new JArray(new JObject { ["id"] = e100, ["note"] = "E-100: 60 C, 3 bar, normal" }), ["seconds"] = 84.2, ["distance"] = 61.5
            });
            var saved = InspectionStore.Load(fs.Inner).Single();
            Assert.That(saved.Name, Is.EqualTo("Daniel Wagner"));
            Assert.That(saved.Source, Is.EqualTo("window"));
            Assert.That(saved.Entries.Single().Note, Is.EqualTo("E-100: 60 C, 3 bar, normal"), "the window's note is kept");
            Assert.That(saved.Entries.Single().Values, Is.Not.Empty);
            // an inspection DWSIM asked for: the call waits for the window's report
            var task = link.Inspect("crew-1", new[] { e100 }, "insp-d1", 5000);
            Assert.That(task.IsCompleted, Is.False);
            link.Handle(new JObject { ["type"] = SceneProtocol.InspectReport, ["id"] = "insp-d1", ["member"] = "crew-1", ["entries"] = new JArray(), ["seconds"] = 10 });
            Assert.That(task.Wait(1000) && (string)task.Result["id"] == "insp-d1");
            Assert.That(InspectionStore.Load(fs.Inner).Count, Is.EqualTo(1), "a report someone waits for is that caller's to save");
            var late = link.Inspect("crew-1", null, "insp-d2", 200);
            Assert.Throws<System.AggregateException>(() => late.Wait(2000));
        }

        static JObject Call(Flowsheet fs, string route, object body = null) =>
            JObject.Parse(Plant3DRoutes.Handle(fs.Inner, "POST", route, body == null ? "{}" : Newtonsoft.Json.JsonConvert.SerializeObject(body), () => { }));

        [Test]
        public void TheAssistantsRoutes()
        {
            var fs = Plant();
            var crew = Call(fs, "crew");
            Assert.That((bool)crew["success"]);
            Assert.That(crew["members"].Select(m => (string)m["name"]), Is.EqualTo(new[] { "Carlos Lima", "Ana Ribeiro", "Daniel Wagner", "Nicolas Spogis" }));
            Assert.That((bool)crew["window_open"], Is.False);
            var edited = Call(fs, "crew_edit", new { op = "add", name = "Rafael Dias", role = "mechanic", coverall = "navy" });
            Assert.That(edited["members"].Count(), Is.EqualTo(5));
            Assert.That((string)Call(fs, "crew_edit", new { op = "role", member = "Rafael Dias", role = "pilot" })["error"], Is.EqualTo("plant3d"));
            var inspect = Call(fs, "crew_inspect", new { member = "Nicolas Spogis", units = new[] { "E-100" } });
            Assert.That((bool)inspect["success"] && !(bool)inspect["walking"]);
            Assert.That((string)inspect["report"]["entries"][0]["tag"], Is.EqualTo("E-100"));
            var reports = Call(fs, "crew_inspections");
            Assert.That((int)reports["total"], Is.EqualTo(1));
            Assert.That((string)reports["reports"][0]["name"], Is.EqualTo("Nicolas Spogis"));
        }
    }
}
