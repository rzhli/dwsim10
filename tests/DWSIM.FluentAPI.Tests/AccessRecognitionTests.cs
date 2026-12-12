using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using DWSIM.Extensions.SolidCraft.Viewer3D.ModelImport;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>
    /// The platforms, ladders and stairways DWSIM finds in an imported plant model: a structure of grating panels with
    /// a guard, a caged ladder and a stairway of two stringers, written as an OBJ file and read by the importer.
    /// </summary>
    [TestFixture]
    public class AccessRecognitionTests
    {
        string _dir;
        string _cacheRoot;

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetTempPath(), "dwsim-access-recognition-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
            _cacheRoot = ModelImporter.CacheRoot;
            ModelImporter.CacheRoot = Path.Combine(_dir, "cache");
        }

        [TearDown]
        public void TearDown()
        {
            ModelImporter.CacheRoot = _cacheRoot;
            try { Directory.Delete(_dir, true); } catch { }
        }

        /// <summary>A box along three axes (u, v, w unit vectors) round a centre, with its sizes along them.</summary>
        static MeshPart Box(string name, double[] c, double[] u, double[] v, double[] w, double lu, double lv, double lw)
        {
            var pos = new List<float>();
            var idx = new List<int>();
            Func<int, int, int, double[]> corner = (a, b, d) => Enumerable.Range(0, 3).Select(k => c[k] + a * lu / 2 * u[k] + b * lv / 2 * v[k] + d * lw / 2 * w[k]).ToArray();
            Action<double[][]> face = q =>
            {
                var at = pos.Count / 3;
                foreach (var p in q) pos.AddRange(p.Select(x => (float)x));
                idx.AddRange(new[] { at, at + 1, at + 2, at, at + 2, at + 3 });
            };
            face(new[] { corner(-1, -1, -1), corner(-1, 1, -1), corner(1, 1, -1), corner(1, -1, -1) });
            face(new[] { corner(-1, -1, 1), corner(1, -1, 1), corner(1, 1, 1), corner(-1, 1, 1) });
            face(new[] { corner(-1, -1, -1), corner(1, -1, -1), corner(1, -1, 1), corner(-1, -1, 1) });
            face(new[] { corner(-1, 1, -1), corner(-1, 1, 1), corner(1, 1, 1), corner(1, 1, -1) });
            face(new[] { corner(-1, -1, -1), corner(-1, -1, 1), corner(-1, 1, 1), corner(-1, 1, -1) });
            face(new[] { corner(1, -1, -1), corner(1, 1, -1), corner(1, 1, 1), corner(1, -1, 1) });
            return new MeshPart { Name = name, Material = 0, Positions = pos.ToArray(), Indices = idx.ToArray() };
        }

        static readonly double[] X = { 1, 0, 0 }, Y = { 0, 1, 0 }, Z = { 0, 0, 1 };

        /// <summary>An axis-aligned box from its corners.</summary>
        static MeshPart Aligned(string name, double x0, double y0, double z0, double x1, double y1, double z1) =>
            Box(name, new[] { (x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2 }, X, Y, Z, x1 - x0, y1 - y0, z1 - z0);

        /// <summary>
        /// A platform of two grating panels (3 x 1.5 m, top at 4 m) with a handrail, a knee rail and a toe board on its
        /// long edges and posts at its corners; a caged ladder up its west edge; a stairway down from its south edge to
        /// the south; and a box of equipment beside it.
        /// </summary>
        static ImportedModel Structure()
        {
            var m = new ImportedModel { Format = "test", Up = UpAxis.Z, Units = ModelUnits.Meters };
            m.Materials.Add(new ModelMaterial { Name = "steel", Color = new[] { 0.6f, 0.6f, 0.2f, 1f } });
            m.Parts.Add(Aligned("grating 1", 0, 0, 3.95, 1.5, 1.5, 4.0));
            m.Parts.Add(Aligned("grating 2", 1.5, 0, 3.95, 3.0, 1.5, 4.0));
            foreach (var y in new[] { 0.0, 1.5 })
            {
                m.Parts.Add(Aligned("handrail", 0, y - 0.02, 5.08, 3.0, y + 0.02, 5.12));
                m.Parts.Add(Aligned("knee rail", 0, y - 0.02, 4.53, 3.0, y + 0.02, 4.57));
                m.Parts.Add(Aligned("toe board", 0, y - 0.005, 4.0, 3.0, y + 0.005, 4.1));
            }
            foreach (var x in new[] { 0.0, 3.0 })
                foreach (var y in new[] { 0.0, 1.5 })
                    m.Parts.Add(Aligned("post", x - 0.03, y - 0.03, 0, x + 0.03, y + 0.03, 5.1));
            // the ladder on the west edge: rails 0.45 m apart, rungs every 0.3 m, a cage from 2.2 m up
            foreach (var y in new[] { 0.525, 0.975 })
                m.Parts.Add(Aligned("ladder rail", -0.18, y - 0.03, 0, -0.12, y + 0.03, 5.1));
            for (var z = 0.3; z < 5.0; z += 0.3)
                m.Parts.Add(Aligned("rung", -0.1625, 0.555, z - 0.0125, -0.1375, 0.945, z + 0.0125));
            for (var z = 2.2; z < 5.0; z += 0.7)
                foreach (var p in new[] { new[] { -0.55, 0.75 }, new[] { -0.45, 0.4 }, new[] { -0.45, 1.1 } })
                    m.Parts.Add(Aligned("cage", p[0] - 0.02, p[1] - 0.02, z - 0.02, p[0] + 0.02, p[1] + 0.02, z + 0.02));
            // the stairway: two stringers at 42 degrees from (x, -4.44, 0) up to (x, 0, 4), 0.8 m apart, with treads
            var run = 4.0 / Math.Tan(42 * Math.PI / 180);
            var len = Math.Sqrt(run * run + 16);
            var along = new[] { 0, run / len, 4 / len };
            var up = new[] { 0, -4 / len, run / len };
            foreach (var x in new[] { 1.8, 2.6 })
                m.Parts.Add(Box("stringer", new[] { x, -run / 2, 2.0 }, along, X, up, len, 0.08, 0.2));
            for (var k = 1; k < 20; k++)
            {
                var t = k / 20.0;
                m.Parts.Add(Aligned("tread", 1.82, -run * (1 - t) - 0.12, 4 * t - 0.03, 2.58, -run * (1 - t) + 0.12, 4 * t));
            }
            m.Parts.Add(Aligned("V-1", 8, -1, 0, 10, 1, 5));
            return m;
        }

        static string F(double d) => d.ToString("R", CultureInfo.InvariantCulture);

        /// <summary>The model as an OBJ file in mm with Y up, as CAD programs write it.</summary>
        static void WriteObj(ImportedModel m, string path)
        {
            var sb = new StringBuilder();
            var at = 1;
            var n = 0;
            foreach (var p in m.Parts)
            {
                sb.AppendLine("o " + p.Name.Replace(' ', '_') + "_" + (n++).ToString(CultureInfo.InvariantCulture));
                for (var i = 0; i < p.Positions.Length; i += 3)
                    sb.AppendLine("v " + F(p.Positions[i] * 1000.0) + " " + F(p.Positions[i + 2] * 1000.0) + " " + F(-p.Positions[i + 1] * 1000.0));
                for (var t = 0; t < p.Indices.Length; t += 3)
                    sb.AppendLine("f " + (p.Indices[t] + at) + " " + (p.Indices[t + 1] + at) + " " + (p.Indices[t + 2] + at));
                at += p.VertexCount;
            }
            File.WriteAllText(path, sb.ToString());
        }

        ModelImportResult Import()
        {
            var path = Path.Combine(_dir, "structure.obj");
            WriteObj(Structure(), path);
            // the file is in mm with Y up, as the user places it
            var result = ModelImporter.Import(path, new ModelReference { Place = new Placement3D { Scale = 0.001, Up = UpAxis.Y } });
            Assert.That(result.Islands.Count, Is.GreaterThan(40));
            return result;
        }

        [Test]
        public void TheStructureIsFound()
        {
            var result = Import();
            var found = AccessRecognition.Recognize(result, null);
            TestContext.WriteLine(Newtonsoft.Json.JsonConvert.SerializeObject(found));
            var deck = found.Decks.Single();
            Assert.That(deck.Source, Is.EqualTo(PlantAccess.Model));
            Assert.That(deck.Drawn, Is.False, "only data over the model's steel");
            Assert.That(deck.Top, Is.EqualTo(4000).Within(20));
            Assert.That(deck.More?.Count ?? 0, Is.EqualTo(1), "two panels of grating, one platform");
            Assert.That(deck.Handrail && deck.KneeRail && deck.ToeBoard, "its guard is found");

            var ladder = found.Ladders.Single();
            Assert.That(ladder.Top, Is.EqualTo(4000).Within(20), "it lands on the platform");
            Assert.That(ladder.Foot[2], Is.EqualTo(0).Within(20));
            Assert.That(ladder.Cage, Is.True);
            // the climber stands west of the ladder, away from the platform
            Assert.That(ladder.Out[0], Is.LessThan(-0.9));

            var stair = found.Stairs.Single();
            Assert.That(stair.Deck, Is.EqualTo(deck.Id));
            Assert.That(stair.Head[2], Is.EqualTo(4000).Within(20));
            Assert.That(stair.Foot[2], Is.EqualTo(0).Within(150));
            Assert.That(stair.Head[1] - stair.Foot[1], Is.EqualTo(4442).Within(300), "it runs south from the platform's edge");
            Assert.That(stair.Width, Is.EqualTo(800).Within(100));

            // the found access makes a platform the walking person and the study use
            var layout = new AccessLayout();
            string id;
            var adopt = JObject.Parse(Newtonsoft.Json.JsonConvert.SerializeObject(found));
            adopt["op"] = "adopt";
            Assert.That(layout.Apply(adopt, out id), Is.Null);
            var access = PlantAccess.Build(new PlantModel(), layout, null, true);
            Assert.That(access.Decks.Single().More.Count, Is.EqualTo(1));
            Assert.That(access.Ladders.Single().Decks, Is.EqualTo(new[] { deck.Id }));
        }

        /// <summary>
        /// An extraction of a point cloud: its ground, two level planes side by side at 4 m (2 x 1.5 m each), a wall and a
        /// level plane at 0.3 m; the cloud turned a quarter and moved in the plant.
        /// </summary>
        static DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudExtraction Scan(out DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudReference cloud)
        {
            var x = new DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudExtraction { Origin = new[] { 100.0, 200.0, 0.0 } };
            x.Ground = new DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.ExtractedPlane { Kind = "ground", Point = new[] { 0.0, 0, 0 }, Normal = new[] { 0.0, 0, 1 }, U = new[] { 1.0, 0, 0 }, Half = new[] { 20.0, 20 } };
            foreach (var cx in new[] { 0.0, 2.0 })
                x.Planes.Add(new DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.ExtractedPlane { Kind = "platform", Point = new[] { cx, 0, 4.0 }, Normal = new[] { 0.0, 0, 1 }, U = new[] { 1.0, 0, 0 }, Half = new[] { 1.0, 0.75 }, Area = 3 });
            x.Planes.Add(new DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.ExtractedPlane { Kind = "wall", Point = new[] { 5.0, 0, 2.0 }, Normal = new[] { 1.0, 0, 0 }, U = new[] { 0.0, 1, 0 }, Half = new[] { 3.0, 2.0 }, Area = 24 });
            x.Planes.Add(new DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.ExtractedPlane { Kind = "platform", Point = new[] { -5.0, 0, 0.3 }, Normal = new[] { 0.0, 0, 1 }, U = new[] { 1.0, 0, 0 }, Half = new[] { 1.0, 1.0 }, Area = 4 });
            cloud = new DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudReference
            {
                Id = "c1", Fingerprint = "0123456789abcdef0123456789abcdef",
                Place = new Placement3D { Up = UpAxis.Z, Scale = 1, Rotation = 90, Offset = new[] { 10.0, 0, 0 } }
            };
            return x;
        }

        [Test]
        public void ThePlatformsOfACloud()
        {
            DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudReference cloud;
            var x = Scan(out cloud);
            var found = AccessRecognition.FromCloud(x, cloud);
            var deck = found.Decks.Single();
            Assert.That(deck.Id, Is.EqualTo("cloud-deck-c1-0"));
            Assert.That(deck.Source, Is.EqualTo(PlantAccess.Cloud));
            Assert.That(deck.Drawn, Is.False);
            Assert.That(deck.Top, Is.EqualTo(4000).Within(1));
            Assert.That(deck.More.Count, Is.EqualTo(1), "two planes side by side, one platform");
            Assert.That(deck.Handrail || deck.KneeRail || deck.ToeBoard, Is.False, "a cloud doesn't show the guard");
            // the first plane in the plant: its middle where the cloud's placement puts it, its long side turned a quarter
            var place = x.Placement(cloud.Place);
            var c = DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudScene.ToPlant(place, 0, 0, 4.0);
            Assert.That(deck.Poly.Average(q => q[0]), Is.EqualTo(c[0] * 1000).Within(1));
            Assert.That(deck.Poly.Average(q => q[1]), Is.EqualTo(c[1] * 1000).Within(1));
            Assert.That(deck.Poly.Max(q => q[1]) - deck.Poly.Min(q => q[1]), Is.EqualTo(2000).Within(1));
            Assert.That(deck.Poly.Max(q => q[0]) - deck.Poly.Min(q => q[0]), Is.EqualTo(1500).Within(1));
        }

        [Test]
        public void TheWindowFindsTheCloudsPlatforms()
        {
            var root = DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudStore.CacheRoot;
            DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudStore.CacheRoot = Path.Combine(_dir, "clouds");
            try
            {
                DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudReference cloud;
                var x = Scan(out cloud);
                var folder = DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudStore.CacheFolder(cloud);
                Directory.CreateDirectory(folder);
                x.Save(Path.Combine(folder, DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudExtraction.FileName));
                var fs = Flowsheet.Create("cloud access").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
                var link = new FlowsheetLink(fs.Inner);
                var refused = link.Handle(new JObject { ["type"] = SceneProtocol.AccessRecognize });
                Assert.That((string)refused["type"], Is.EqualTo(SceneProtocol.Error), "neither a model nor a cloud yet");
                var clouds = new DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.PlantClouds();
                clouds.Clouds.Add(cloud);
                DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudStore.Save(fs.Inner, clouds);
                var answer = link.Handle(new JObject { ["type"] = SceneProtocol.AccessRecognize });
                Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.AccessFound), (string)answer["message"]);
                var deck = answer["access"]["decks"].Single();
                Assert.That((string)deck["source"], Is.EqualTo("cloud"));
                var keep = new JObject { ["type"] = SceneProtocol.AccessEdit, ["op"] = "adopt", ["decks"] = new JArray(deck) };
                Assert.That((string)link.Handle(keep)["type"], Is.Not.EqualTo(SceneProtocol.Error));
                Assert.That(AccessLayout.Load(fs.Inner).Decks.Single().Source, Is.EqualTo(PlantAccess.Cloud), "kept as found in the cloud");
            }
            finally { DWSIM.Extensions.SolidCraft.Viewer3D.PointCloud.CloudStore.CacheRoot = root; }
        }

        [Test]
        public void TheEquipmentOfTheModelIsLeftOut()
        {
            var result = Import();
            // the user said the grating belongs to the equipment V-1: it is not a platform any more
            var grating = result.Islands.Where(i => i.Max[2] - i.Min[2] < 0.1 && (i.Max[0] - i.Min[0]) > 1.2 && (i.Max[1] - i.Min[1]) > 1.2).Select(i => i.Index).ToList();
            Assert.That(grating.Count, Is.EqualTo(2));
            var groups = new List<ModelGroup> { new ModelGroup { Id = "g1", Role = "equipment", Islands = grating } };
            Assert.That(AccessRecognition.Recognize(result, groups).Decks, Is.Empty);
        }

        [Test]
        public void TheWindowAsksAndKeeps()
        {
            var result = Import();
            var fs = Flowsheet.Create("access recognition").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            ModelStore.Save(fs.Inner, new PlantModelImport { Model = result.Reference });
            var link = new FlowsheetLink(fs.Inner);
            var answer = link.Handle(new JObject { ["type"] = SceneProtocol.AccessRecognize });
            Assert.That((string)answer["type"], Is.EqualTo(SceneProtocol.AccessFound), (string)answer["message"]);
            var access = (JObject)answer["access"];
            Assert.That(access["decks"].Count(), Is.EqualTo(1));
            // the user keeps the platform and discards the ladder
            var keep = new JObject { ["type"] = SceneProtocol.AccessEdit, ["op"] = "adopt", ["decks"] = access["decks"] };
            Assert.That((string)link.Handle(keep)["type"], Is.Not.EqualTo(SceneProtocol.Error));
            var ladder = (string)access["ladders"][0]["id"];
            Assert.That((string)link.Handle(new JObject { ["type"] = SceneProtocol.AccessEdit, ["op"] = "discard", ["deck"] = ladder })["type"], Is.Not.EqualTo(SceneProtocol.Error));
            answer = link.Handle(new JObject { ["type"] = SceneProtocol.AccessRecognize });
            access = (JObject)answer["access"];
            Assert.That(access["decks"].Count(), Is.EqualTo(0), "the platform kept is not found again");
            Assert.That(access["ladders"].Count(), Is.EqualTo(0), "the ladder discarded is not found again");
            Assert.That(access["stairs"].Count(), Is.EqualTo(1));
            var kept = AccessLayout.Load(fs.Inner);
            Assert.That(kept.Decks.Single().Source, Is.EqualTo(PlantAccess.Model));
            Assert.That(kept.Decks.Single().Drawn, Is.False);
        }
    }
}
