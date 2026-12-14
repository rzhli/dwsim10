using System;
using System.IO;
using System.Linq;
using System.Text;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>
    /// The export of the 3D plant to GLB, IFC 4 and a web page, by the DWSIM 3D window on its own. The window is found
    /// next to DWSIM, or through DWSIM_VIEWER3D (the Godot project) and DWSIM_GODOT (the Godot executable).
    /// </summary>
    [TestFixture]
    public class PlantExportTests
    {
        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("export").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
            var feed = fs.AddMaterialStream("1").At(300.Kelvin(), 101325.0.Pascal()).WithMassFlow(10.KgPerSecond());
            var s2 = fs.AddMaterialStream("2");
            var s3 = fs.AddMaterialStream("3");
            fs.AddPump("P-1").ConnectFeed(feed, 0).ConnectProduct(s2, 0);
            fs.AddValve("V-1").ConnectFeed(s2, 0).ConnectProduct(s3, 0);
            fs.AutoLayout();
            try { fs.Solve(); } catch (Exception) { }
            return fs;
        }

        [Test]
        public void ThePlantGoesOutAsGlbIfcAndAWebPage()
        {
            string exe, prefix;
            if (!ViewerLauncher.Resolve(out exe, out prefix)) Assert.Ignore("the DWSIM 3D window isn't here (set DWSIM_VIEWER3D and DWSIM_GODOT)");
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Place("P-1", 0, 0);
            plant.Place("V-1", 6, 0);
            var dir = Path.Combine(Path.GetTempPath(), "dwsim3d-export-test-" + Guid.NewGuid().ToString("N"));
            try
            {
                var glb = plant.Export(Path.Combine(dir, "plant.glb"));
                var bytes = File.ReadAllBytes(glb);
                Assert.That(BitConverter.ToUInt32(bytes, 0), Is.EqualTo(0x46546C67u), "glTF binary");
                var jsonLength = BitConverter.ToInt32(bytes, 12);
                var json = Newtonsoft.Json.Linq.JObject.Parse(Encoding.UTF8.GetString(bytes, 20, jsonLength));
                var tagged = json["nodes"].Where(n => n["extras"] != null).ToList();
                Assert.That(tagged.Select(n => (string)n["extras"]["tag"]), Does.Contain("P-1").And.Contain("V-1"));
                Assert.That(tagged.First(n => (string)n["extras"]["tag"] == "P-1")["extras"]["kind"].ToString(), Is.Not.Empty);
                Assert.That(json["nodes"].Any(n => (string)n["name"] == "Props"), Is.False, "the trees and vehicles stay out unless asked for");

                var full = File.ReadAllBytes(plant.Export(Path.Combine(dir, "with-surroundings.glb"), 300, true));
                var fullJson = Newtonsoft.Json.Linq.JObject.Parse(Encoding.UTF8.GetString(full, 20, BitConverter.ToInt32(full, 12)));
                Assert.That(fullJson["nodes"].Any(n => (string)n["name"] == "Props"), Is.True, "the trees and vehicles go out when asked for");
                Assert.That(full.Length, Is.GreaterThan(bytes.Length));

                var ifc = File.ReadAllText(plant.Export(Path.Combine(dir, "plant.ifc")));
                Assert.That(ifc, Does.StartWith("ISO-10303-21;"));
                Assert.That(ifc, Does.Contain("FILE_SCHEMA(('IFC4'));"));
                Assert.That(ifc, Does.Contain("IFCPUMP(").And.Contain("IFCVALVE(").And.Contain("IFCPIPESEGMENT("));
                Assert.That(ifc, Does.Contain("IFCTRIANGULATEDFACESET(").And.Contain("IFCPROPERTYSET("));
                Assert.That(ifc.TrimEnd(), Does.EndWith("END-ISO-10303-21;"));

                var html = File.ReadAllText(plant.Export(Path.Combine(dir, "plant.html")));
                Assert.That(html, Does.Contain("<canvas id=\"view\">"));
                Assert.That(html, Does.Not.Contain("%%GLB%%"));
                var b64 = html.Substring(html.IndexOf("application/octet-stream\">", StringComparison.Ordinal) + 26);
                b64 = b64.Substring(0, b64.IndexOf("</script>", StringComparison.Ordinal)).Trim();
                Assert.That(BitConverter.ToUInt32(Convert.FromBase64String(b64), 0), Is.EqualTo(0x46546C67u), "the GLB inside the page");

                Assert.Throws<Plant3DException>(() => plant.Export(Path.Combine(dir, "plant.obj")));
            }
            finally
            {
                try { Directory.Delete(dir, true); } catch (Exception) { }
            }
        }
    }
}
