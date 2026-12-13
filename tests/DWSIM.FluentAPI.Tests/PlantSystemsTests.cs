//    The systems of the plant: the main process and the auxiliary systems, and which objects belong to each one.
//
//    This file is part of DWSIM.
//
//    DWSIM is free software: you can redistribute it and/or modify
//    it under the terms of the GNU General Public License as published by
//    the Free Software Foundation, either version 3 of the License, or
//    (at your option) any later version.
//
//    DWSIM is distributed in the hope that it will be useful,
//    but WITHOUT ANY WARRANTY; without even the implied warranty of
//    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//    GNU General Public License for more details.
//
//    You should have received a copy of the GNU General Public License
//    along with DWSIM.  If not, see <http://www.gnu.org/licenses/>.

using System.Collections.Generic;
using System.IO;
using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Interfaces;
using DWSIM.SharedClasses.PlantSystems;
using DWSIM.Drawing.SkiaSharp;
using DWSIM.Extensions.SolidCraft;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using FB = DWSIM.FlowsheetBase.FlowsheetBase;

namespace DWSIM.FluentAPI.Tests
{
    [TestFixture]
    public class PlantSystemsTests
    {
        private static Flowsheet Plant(string name)
        {
            var fs = Flowsheet.Create(name).WithCompounds("Methane", "Water", "Nitrogen").WithPropertyPackage(PropertyPackages.PengRobinson);
            var feed = fs.AddMaterialStream("FEED").At(30.0.Celsius(), 3000000.0.Pascal()).WithMassFlow(1.0.KgPerSecond())
                .WithComposition(c => c.Mole("Methane", 1.0));
            var hot = fs.AddMaterialStream("HOT");
            fs.AddHeater("E-1").ConnectFeed(feed).ConnectProduct(hot);
            var cwIn = fs.AddMaterialStream("CW-SUP").WithComposition(c => c.Mole("Water", 1.0));
            var cwMid = fs.AddMaterialStream("CW-1");
            var cwOut = fs.AddMaterialStream("CW-RET");
            fs.AddPump("P-CW").ConnectFeed(cwIn).ConnectProduct(cwMid);
            fs.AddCooler("E-CW").ConnectFeed(cwMid).ConnectProduct(cwOut);
            return fs;
        }

        private static ISimulationObject Obj(Flowsheet fs, string tag) =>
            fs.Inner.SimulationObjects.Values.Single(o => o.GraphicObject.Tag == tag);

        [Test]
        public void AFlowsheetWithoutSystemsHasOnlyTheMainProcessAndDoesNotChange()
        {
            var fs = Plant("NoSystems");
            Assert.That(fs.Systems.All.Select(s => s.Id), Is.EqualTo(new[] { PlantSystemSet.ProcessId }));
            Assert.That(fs.Systems.SystemOf("E-1"), Is.EqualTo(PlantSystemSet.ProcessId));
            Assert.That(fs.Systems.Members(PlantSystemSet.ProcessId), Does.Contain("E-1").And.Contain("CW-1"));
            var props = (IDictionary<string, object>)fs.Inner.ExtraProperties;
            Assert.That(props.ContainsKey(PlantSystemSet.Key), Is.False, "reading the systems doesn't write them into the file");
            Assert.That(Obj(fs, "E-1").GraphicObject.PlantSystem, Is.EqualTo(""));
        }

        [Test]
        public void SystemsMembershipAndAreasSurviveASave()
        {
            var fs = Plant("SystemsSave");
            var cw = fs.Systems.Add(PlantSystemKind.CoolingWater);
            Assert.That(cw.Id, Is.EqualTo("coolingwater"));
            Assert.That(cw.DisplayCode, Is.EqualTo("CWS"));
            var second = fs.Systems.Add(PlantSystemKind.CoolingWater, "Tempered water", "TWS");
            Assert.That(second.Id, Is.EqualTo("coolingwater-2"));
            Assert.That(fs.Systems.Assign(cw.Id, "P-CW", "E-CW", "CW-1", "missing"), Is.EqualTo(3));
            Assert.That(fs.Systems.SetArea("U-100", "E-1", "FEED"), Is.EqualTo(2));
            fs.Systems.Edit(cw.Id, colour: "#00AACC");

            var path = Path.Combine(Path.GetTempPath(), "dwsim_plant_systems_" + System.Guid.NewGuid().ToString("N") + ".dwxmz");
            try
            {
                fs.Save(path);
                var back = Flowsheet.Load(path);
                Assert.That(back.Systems.All.Select(s => s.Id), Is.EqualTo(new[] { "process", "coolingwater", "coolingwater-2" }));
                Assert.That(back.Systems.Get("coolingwater-2").DisplayName, Is.EqualTo("Tempered water"));
                Assert.That(back.Systems.Get("coolingwater").DisplayColour, Is.EqualTo("#00AACC"));
                Assert.That(back.Systems.Members("coolingwater"), Is.EquivalentTo(new[] { "P-CW", "E-CW", "CW-1" }));
                Assert.That(back.Systems.SystemOf("E-1"), Is.EqualTo("process"));
                Assert.That(back.Systems.Areas, Is.EqualTo(new[] { "U-100" }));
                Assert.That(Obj(back, "FEED").GraphicObject.PlantArea, Is.EqualTo("U-100"));
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [Test]
        public void APastedObjectKeepsItsSystemAndArea()
        {
            var fs = Plant("SystemsPaste");
            var cw = fs.Systems.Add(PlantSystemKind.CoolingWater);
            fs.Systems.Assign(cw.Id, "P-CW");
            fs.Systems.SetArea("U-900", "P-CW");
            var fb = (FB)fs.Inner;
            var pasted = fb.PasteObjectsXml(fb.GetObjectsXml(new[] { Obj(fs, "P-CW").Name }), 40);
            var copy = pasted.Single();
            Assert.That(copy.GraphicObject.Tag, Is.EqualTo("P-CW_copy"));
            Assert.That(fs.Systems.SystemOf("P-CW_copy"), Is.EqualTo(cw.Id));
            Assert.That(copy.GraphicObject.PlantArea, Is.EqualTo("U-900"));
        }

        [Test]
        public void RemovingASystemPutsItsObjectsBackInTheMainProcess()
        {
            var fs = Plant("SystemsRemove");
            var cw = fs.Systems.Add(PlantSystemKind.CoolingWater);
            fs.Systems.Assign(cw.Id, "P-CW", "E-CW");
            Assert.That(fs.Systems.Remove(PlantSystemSet.ProcessId), Is.False, "the main process can't be removed");
            Assert.That(fs.Systems.Remove(cw.Id), Is.True);
            Assert.That(fs.Systems.SystemOf("P-CW"), Is.EqualTo(PlantSystemSet.ProcessId));
            Assert.That(Obj(fs, "E-CW").GraphicObject.PlantSystem, Is.EqualTo(""));
            Assert.That(fs.Systems.All.Count, Is.EqualTo(1));
        }

        [Test]
        public void AnObjectInASystemThatNoLongerExistsBelongsToTheMainProcess()
        {
            var fs = Plant("SystemsStale");
            Obj(fs, "E-1").GraphicObject.PlantSystem = "steam-7";
            Assert.That(fs.Systems.SystemOf("E-1"), Is.EqualTo(PlantSystemSet.ProcessId));
            Assert.That(fs.Systems.Members(PlantSystemSet.ProcessId), Does.Contain("E-1"));
        }

        [Test]
        public void StreamsFollowTheAuxiliaryObjectsTheyConnect()
        {
            var fs = Plant("SystemsFollow");
            var cw = fs.Systems.Add(PlantSystemKind.CoolingWater);
            fs.Systems.Assign(cw.Id, "P-CW", "E-CW");
            var proposals = fs.Systems.Propose();
            var byTag = proposals.ToDictionary(p => fs.Inner.SimulationObjects[p.ObjectName].GraphicObject.Tag, p => p.Kind);
            Assert.That(byTag["CW-SUP"], Is.EqualTo(PlantSystemKind.CoolingWater), "a feed of the pump, with nothing upstream");
            Assert.That(byTag["CW-1"], Is.EqualTo(PlantSystemKind.CoolingWater), "between the pump and the cooler");
            Assert.That(byTag["CW-RET"], Is.EqualTo(PlantSystemKind.CoolingWater));
            Assert.That(byTag.ContainsKey("FEED"), Is.False, "process streams stay in the main process");
            Assert.That(fs.Systems.ApplyProposals(proposals), Is.EqualTo(3));
            Assert.That(fs.Systems.Members(cw.Id), Is.EquivalentTo(new[] { "P-CW", "E-CW", "CW-SUP", "CW-1", "CW-RET" }));
            Assert.That(fs.Systems.Propose(), Is.Empty, "applied proposals aren't proposed again");
        }

        [Test]
        public void TheOutletOfAReliefValveGoesToTheReliefSystem()
        {
            var fs = Plant("SystemsRelief");
            var inlet = fs.AddMaterialStream("PSV-IN").At(30.0.Celsius(), 3000000.0.Pascal()).WithMassFlow(0.5.KgPerSecond())
                .WithComposition(c => c.Mole("Methane", 1.0));
            var outlet = fs.AddMaterialStream("PSV-OUT");
            fs.AddExternalUnitOperation("Relief Valve", "PSV-1").ConnectFeed(inlet).ConnectProduct(outlet);
            var proposals = fs.Systems.Propose();
            var byTag = proposals.ToDictionary(p => fs.Inner.SimulationObjects[p.ObjectName].GraphicObject.Tag, p => p);
            Assert.That(byTag["PSV-OUT"].Kind, Is.EqualTo(PlantSystemKind.Relief));
            Assert.That(byTag["PSV-OUT"].Reason, Does.Contain("PSV-1"));
            Assert.That(byTag.ContainsKey("PSV-1"), Is.False, "the valve stays with the equipment it protects");
            Assert.That(byTag.ContainsKey("PSV-IN"), Is.False);
            fs.Systems.ApplyProposals();
            Assert.That(fs.Systems.All.Select(s => s.Kind), Does.Contain(PlantSystemKind.Relief));
            Assert.That(fs.Systems.SystemOf("PSV-OUT"), Is.EqualTo("relief"));
        }

        [Test]
        public void PureSteamAndPureNitrogenStreamsAreProposedAsUtilities()
        {
            var fs = Flowsheet.Create("SystemsUtilities").WithCompounds("Methane", "Water", "Nitrogen").WithPropertyPackage(PropertyPackages.PengRobinson);
            fs.AddMaterialStream("LPS").At(200.0.Celsius(), 500000.0.Pascal()).WithMassFlow(1.0.KgPerSecond()).WithComposition(c => c.Mole("Water", 1.0));
            fs.AddMaterialStream("BFW").At(40.0.Celsius(), 500000.0.Pascal()).WithMassFlow(1.0.KgPerSecond()).WithComposition(c => c.Mole("Water", 1.0));
            fs.AddMaterialStream("N2").At(30.0.Celsius(), 700000.0.Pascal()).WithMassFlow(0.1.KgPerSecond()).WithComposition(c => c.Mole("Nitrogen", 1.0));
            fs.AddMaterialStream("GAS").At(30.0.Celsius(), 700000.0.Pascal()).WithMassFlow(1.0.KgPerSecond())
                .WithComposition(c => c.Mole("Methane", 0.9).Mole("Nitrogen", 0.1));
            fs.Solve();
            var byTag = fs.Systems.Propose().ToDictionary(p => fs.Inner.SimulationObjects[p.ObjectName].GraphicObject.Tag, p => p.Kind);
            Assert.That(byTag["LPS"], Is.EqualTo(PlantSystemKind.Steam));
            Assert.That(byTag["N2"], Is.EqualTo(PlantSystemKind.Nitrogen));
            Assert.That(byTag.ContainsKey("BFW"), Is.False, "liquid water isn't proposed: it may be process water");
            Assert.That(byTag.ContainsKey("GAS"), Is.False);
        }
    
        [Test]
        public void TheCanvasColoursTheAuxiliarySystemsAndFadesTheOthersWhenOneIsShown()
        {
            var fs = Plant("SystemsCanvas");
            var cw = fs.Systems.Add(PlantSystemKind.CoolingWater);
            fs.Systems.Assign(cw.Id, "P-CW", "E-CW", "CW-1");
            var pump = Obj(fs, "P-CW").GraphicObject;
            var heater = Obj(fs, "E-1").GraphicObject;

            Assert.That(PlantSystemOverlay.HaloOf(fs.Inner, pump), Is.Null, "the systems are hidden until the user shows them");
            Assert.That(PlantSystemOverlay.IsFaded(fs.Inner, heater), Is.False);

            fs.Systems.SetView(PlantSystemView.Colour);
            Assert.That(PlantSystemOverlay.HaloOf(fs.Inner, pump), Is.EqualTo(PlantSystemOverlay.ParseColour(PlantSystemSet.DefaultColour(PlantSystemKind.CoolingWater))));
            Assert.That(PlantSystemOverlay.HaloOf(fs.Inner, heater), Is.Null, "the main process doesn't get a halo");
            Assert.That(PlantSystemOverlay.IsFaded(fs.Inner, heater), Is.False);

            fs.Systems.SetView(PlantSystemView.Focus, cw.Id);
            Assert.That(PlantSystemOverlay.HaloOf(fs.Inner, pump), Is.Not.Null);
            Assert.That(PlantSystemOverlay.IsFaded(fs.Inner, pump), Is.False);
            Assert.That(PlantSystemOverlay.IsFaded(fs.Inner, heater), Is.True);
            var feedLine = (IGraphicObject)Obj(fs, "FEED").GraphicObject.OutputConnectors[0].AttachedConnector;
            var cwLine = (IGraphicObject)Obj(fs, "CW-1").GraphicObject.OutputConnectors[0].AttachedConnector;
            Assert.That(PlantSystemOverlay.IsFaded(fs.Inner, feedLine), Is.True, "a line between two faded objects is faded");
            Assert.That(PlantSystemOverlay.IsFaded(fs.Inner, cwLine), Is.False);

            // the colour the user picks shows at once
            fs.Systems.Edit(cw.Id, colour: "#112233");
            Assert.That(PlantSystemOverlay.HaloOf(fs.Inner, pump), Is.EqualTo(PlantSystemOverlay.ParseColour("#112233")));
            Assert.Throws<System.ArgumentException>(() => fs.Systems.SetView(PlantSystemView.Focus, "missing"));
        }

        [Test]
        public void The3DItemsCarryTheColourOfTheirSystem()
        {
            var fs = Plant("Systems3D");
            var cw = fs.Systems.Add(PlantSystemKind.CoolingWater);
            fs.Systems.Assign(cw.Id, "P-CW", "E-CW");
            JObject Item(string tag) => ((JArray)SceneBuilder.Build(fs.Inner)["items"]).OfType<JObject>().Single(i => (string)i["id"] == Obj(fs, tag).Name);

            Assert.That(Item("P-CW")["sys"], Is.Null);
            var before = FlowsheetFingerprint.Compute(fs.Inner);
            fs.Systems.SetView(PlantSystemView.Colour);
            Assert.That(FlowsheetFingerprint.Compute(fs.Inner), Is.Not.EqualTo(before), "a change of the view rebuilds the 3D scene");
            Assert.That((string)Item("P-CW")["sys"], Is.EqualTo(PlantSystemSet.DefaultColour(PlantSystemKind.CoolingWater)));
            Assert.That(Item("E-1")["sys"], Is.Null);

            fs.Systems.SetView(PlantSystemView.Focus, PlantSystemSet.ProcessId);
            Assert.That((bool?)Item("P-CW")["fade"], Is.True);
            Assert.That((string)Item("E-1")["sys"], Is.EqualTo(PlantSystemSet.DefaultColour(PlantSystemKind.Process)));

            var moved = FlowsheetFingerprint.Compute(fs.Inner);
            fs.Systems.Assign(PlantSystemSet.ProcessId, "P-CW");
            Assert.That(FlowsheetFingerprint.Compute(fs.Inner), Is.Not.EqualTo(moved), "moving an object to another system rebuilds the scene");
        }

        [Test]
        public void ASystemExportedToItsOwnFileOpensWithItsBoundaryStreams()
        {
            var fs = Plant("SystemsExport");
            fs.Solve();
            var cw = fs.Systems.Add(PlantSystemKind.CoolingWater);
            fs.Systems.Assign(cw.Id, "P-CW", "E-CW", "CW-1");
            var keep = PlantSystemExport.ObjectsOf(fs.Inner, cw.Id).Select(n => fs.Inner.SimulationObjects[n].GraphicObject.Tag).ToList();
            Assert.That(keep, Is.EquivalentTo(new[] { "P-CW", "E-CW", "CW-1", "CW-SUP", "CW-RET" }), "the members and the streams at the boundary");

            foreach (var ext in new[] { ".dwxmz", ".dwxml" })
            {
                var path = Path.Combine(Path.GetTempPath(), "dwsim_system_" + System.Guid.NewGuid().ToString("N") + ext);
                try
                {
                    Assert.That(PlantSystemExport.ToFile(fs.Inner, cw.Id, path), Is.EqualTo(5));
                    var back = Flowsheet.Load(path);
                    Assert.That(back.Inner.SimulationObjects.Values.Select(o => o.GraphicObject.Tag), Is.EquivalentTo(keep));
                    Assert.That(back.Systems.SystemOf("P-CW"), Is.EqualTo(cw.Id), "the objects keep their system");
                    var feed = (IMaterialStream)Obj(back, "CW-SUP");
                    Assert.That(feed.GetMassFlow(), Is.EqualTo(((IMaterialStream)Obj(fs, "CW-SUP")).GetMassFlow()).Within(1e-9));
                    var pump = Obj(back, "P-CW").GraphicObject;
                    Assert.That(pump.InputConnectors[0].IsAttached && pump.OutputConnectors[0].IsAttached, Is.True, "the pump keeps its streams");
                }
                finally { if (File.Exists(path)) File.Delete(path); }
            }
            Assert.Throws<System.ArgumentException>(() => PlantSystemExport.ToFile(fs.Inner, "missing", Path.GetTempFileName()));
        }

        [Test]
        public void AReportOfOneSystemListsItsObjectsAndNamesIt()
        {
            var fs = Plant("SystemsReport");
            var cw = fs.Systems.Add(PlantSystemKind.CoolingWater);
            fs.Systems.Assign(cw.Id, "P-CW", "E-CW", "CW-1");
            var definition = new DWSIM.Reports.ReportDefinition { PlantSystem = cw.Id };
            var context = new DWSIM.Reports.ReportContext { Flowsheet = fs.Inner, Definition = definition };
            var entry = new DWSIM.Reports.ReportSectionEntry();
            var objects = DWSIM.Reports.Sections.SectionTools.Objects(context, entry, o => true).Select(o => o.GraphicObject.Tag).ToList();
            Assert.That(objects, Is.EquivalentTo(new[] { "P-CW", "E-CW", "CW-1" }));
            entry.Objects.Add("E-1");
            Assert.That(DWSIM.Reports.Sections.SectionTools.Objects(context, entry, o => true).Single().GraphicObject.Tag, Is.EqualTo("E-1"), "objects the section names stay");
            definition.PlantSystem = "";
            Assert.That(DWSIM.Reports.Sections.SectionTools.Objects(context, new DWSIM.Reports.ReportSectionEntry(), o => true).Count, Is.EqualTo(fs.Inner.SimulationObjects.Count));
            var before = ((IDictionary<string, object>)fs.Inner.ExtraProperties)[PlantSystemSet.Key];
            var path = Path.Combine(Path.GetTempPath(), "dwsim_system_report_" + System.Guid.NewGuid().ToString("N") + ".html");
            try
            {
                definition.PlantSystem = cw.Id;
                definition.Sections.Add(new DWSIM.Reports.ReportSectionEntry { Section = DWSIM.Reports.Sections.FlowsheetDiagramSection.SectionId });
                DWSIM.Reports.ReportGenerator.Generate(fs.Inner, definition, path);
                Assert.That(File.ReadAllText(path), Does.Contain("CWS Cooling water"), "the subtitle names the system");
                Assert.That(((IDictionary<string, object>)fs.Inner.ExtraProperties)[PlantSystemSet.Key], Is.EqualTo(before), "the flowsheet's own view is left as it was");
            }
            finally { if (File.Exists(path)) File.Delete(path); }
        }

        [Test]
        public void TheDocumentsOfASystemAreMadeInAFolderOfTheirOwn()
        {
            var cadcraft = CadExport.CADCraftFolder;
            Assume.That(cadcraft, Is.Not.Null, "CADCraft is not installed");
            var fs = Plant("SystemsDocuments");
            fs.Solve();
            var cw = fs.Systems.Add(PlantSystemKind.CoolingWater);
            fs.Systems.Assign(cw.Id, "P-CW", "E-CW", "CW-1");
            var folder = Path.Combine(Path.GetTempPath(), "dwsim_system_docs_" + System.Guid.NewGuid().ToString("N"));
            try
            {
                var r = CadExport.ExportSystemDocuments(fs.Inner, cw.Id, new SystemDocuments.Options { DataSheets = false, EquipmentDrawings = false }, folder);
                Assert.That(r.Errors, Is.Empty, string.Join("; ", r.Errors));
                var names = r.Files.Select(Path.GetFileName).ToList();
                Assert.That(names, Has.Some.EndsWith("CWS - PFD.pdf"));
                Assert.That(names, Has.Some.EndsWith("CWS - PID.pdf"));
                Assert.That(names, Has.Some.EndsWith("CWS - Plot Plan.pdf"));
                Assert.That(names, Has.Some.EndsWith("CWS.dwxmz"));
                var list = File.ReadAllText(r.Files.Single(f => f.EndsWith("equipment list.csv")));
                Assert.That(list, Does.Contain("P-CW").And.Contain("E-CW"));
                Assert.That(list, Does.Not.Contain("E-1"), "the heater is in the main process");
                // the off-page connectors name the other side
                var dxf = File.ReadAllText(r.Files.Single(f => f.EndsWith("CWS - PFD.dxf")));
                Assert.That(dxf, Does.Contain("PFD-CWS-001"));
            }
            finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
        }
}
}
