using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>The relief of the plant (open screening of API 520 and API 521): valves, loads, orifices, lines and the flare.</summary>
    [TestFixture]
    public class ReliefBasisTests
    {
        const double Atm = 101325;

        /// <summary>A hydrocarbon separator at 30 bar, a drum of water and nitrogen at 8 bar and an atmospheric tank.</summary>
        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("relief").WithCompounds("Methane", "Propane", "N-butane", "N-hexane", "Water", "Nitrogen").WithPropertyPackage(PropertyPackages.PengRobinson);
            var feed = fs.AddMaterialStream("1").At(30.0.Celsius(), 3000000.0.Pascal()).WithMassFlow(5.0.KgPerSecond())
                .WithComposition(c => c.Mole("Methane", 0.5).Mole("Propane", 0.2).Mole("N-butane", 0.15).Mole("N-hexane", 0.15));
            var gas = fs.AddMaterialStream("2");
            var oil = fs.AddMaterialStream("3");
            fs.AddSeparator("V-100").ConnectFeed(feed, 0).ConnectProduct(gas, 0).ConnectProduct(oil, 1);
            var water = fs.AddMaterialStream("4").At(40.0.Celsius(), 800000.0.Pascal()).WithMassFlow(2.0.KgPerSecond())
                .WithComposition(c => c.Mole("Water", 0.95).Mole("Nitrogen", 0.05));
            var wgas = fs.AddMaterialStream("5");
            var wliq = fs.AddMaterialStream("6");
            fs.AddSeparator("V-200").ConnectFeed(water, 0).ConnectProduct(wgas, 0).ConnectProduct(wliq, 1);
            var tin = fs.AddMaterialStream("7").At(30.0.Celsius(), Atm.Pascal()).WithMassFlow(1.0.KgPerSecond())
                .WithComposition(c => c.Mole("N-hexane", 1.0));
            var tout = fs.AddMaterialStream("8");
            fs.AddTank("TK-1").ConnectFeed(tin, 0).ConnectProduct(tout, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs;
        }

        [Test]
        public void TheValvesOfThePlant()
        {
            var fs = Plant();
            var basis = Plant3D.Of(fs.Inner).Relief.Basis();
            foreach (var c in basis.Cases)
                TestContext.WriteLine(string.Join(" | ", c.Tag, c.Kind, c.Off, c.Reason, (c.OperatingPa / 1e5).ToString("0.00"), (c.DesignPa / 1e5).ToString("0.00"),
                    c.FireKgh.ToString("0"), c.BlockedKgh.ToString("0"), c.Governing, c.WettedM2.ToString("0.0"), c.LatentKJkg.ToString("0"), c.Phase, c.AreaMm2.ToString("0"), c.Orifice,
                    c.InletNps + "x" + c.OutletNps, c.Destination, c.LateralNps, string.Join(" ", c.Warnings)));
            TestContext.WriteLine("flare " + basis.FlareType + ", peak " + basis.PeakKgh.ToString("0") + " kg/h, header " + basis.HeaderNps);

            var v = basis.Cases.Single(c => c.Tag == "V-100");
            Assert.That(v.Off, Is.False);
            Assert.That(v.OperatingPa, Is.EqualTo(3000000).Within(1000));
            // the larger of plus 10 % and plus 1.7 bar, gauge
            var gauge = v.OperatingPa - Atm;
            Assert.That(v.DesignPa - Atm, Is.EqualTo(System.Math.Max(1.1 * gauge, gauge + 170000)).Within(1));
            Assert.That(v.BlockedKgh, Is.GreaterThan(0).And.LessThan(18000), "the vapour of what flows in");
            Assert.That(v.Phase, Is.EqualTo("vapour"));
            Assert.That(v.WettedM2, Is.GreaterThan(1), "the plant model gives its wetted area");
            Assert.That(v.FireKgh, Is.GreaterThan(0));
            Assert.That(v.LatentKJkg, Is.InRange(115, 600), "the heat to boil a light hydrocarbon liquid");
            Assert.That(v.RateKgh, Is.EqualTo(System.Math.Max(v.FireKgh, v.BlockedKgh)));
            Assert.That(v.AreaMm2, Is.GreaterThan(0));
            Assert.That(v.Orifice, Is.Not.Empty);
            Assert.That(v.OrificeMm2, Is.GreaterThanOrEqualTo(v.AreaMm2));
            Assert.That(v.Destination, Is.EqualTo("flare"));
            Assert.That(v.LateralNps, Is.GreaterThanOrEqualTo(v.OutletNps));

            var w = basis.Cases.Single(c => c.Tag == "V-200");
            Assert.That(w.Destination, Is.EqualTo("atmosphere"), "water and nitrogen don't burn");

            var tk = basis.Cases.Single(c => c.Tag == "TK-1");
            Assert.That(tk.Off, Is.True, "an atmospheric tank breathes through pressure and vacuum valves");

            Assert.That(basis.PeakKgh, Is.EqualTo(v.RateKgh), "only the separator goes to the flare");
            Assert.That(basis.FlareType, Is.EqualTo(v.RateKgh <= 50000 ? "ground" : "elevated"));
            Assert.That(basis.HeaderNps, Is.GreaterThanOrEqualTo(v.LateralNps));
        }

        [Test]
        public void TheReliefSystemInThePlantModel()
        {
            var fs = Plant();
            var relief = Plant3D.Of(fs.Inner).Relief;
            Assert.That(PlantModelBuilder.Build(fs.Inner, "relief").Relief, Is.Null, "nothing until the user generates it");
            relief.Generate();
            var model = PlantModelBuilder.Build(fs.Inner, "relief");
            var r = model.Relief;
            Assert.That(r, Is.Not.Null);
            var names = model.Equipment.Select(e => e.Name).Where(n => n.StartsWith(ReliefLayout.Prefix)).ToList();
            TestContext.WriteLine(string.Join(", ", names));
            Assert.That(names.Count(n => n.StartsWith("relief-psv-")), Is.EqualTo(2), "the separator and the water drum");
            Assert.That(names, Does.Contain("relief-header").And.Contain("relief-knockout").And.Contain("relief-flare").And.Contain("relief-flare-line"));
            Assert.That(names.Count(n => n.StartsWith("relief-vent-")), Is.EqualTo(1), "the water drum vents to the atmosphere");
            Assert.That(names.Count(n => n.StartsWith("relief-lateral-")), Is.EqualTo(1));
            // the lateral falls all the way to the header, and the header to the knock-out drum
            foreach (var n in new[] { names.Single(x => x.StartsWith("relief-lateral-")), "relief-header" })
            {
                var line = model.Equipment.Single(e => e.Name == n);
                var zs = line.Parts.Where(p => p.Name == "pipe").Select(p => line.Origin.Z + p.Point.Z).ToList();
                for (var i = 1; i < zs.Count; i++) Assert.That(zs[i], Is.LessThanOrEqualTo(zs[i - 1] + 1), n + " falls toward the flare");
            }
            // the flare stands clear of the plant: 45 m from the nearest equipment for an enclosed ground flare
            var plant = model.Equipment.Where(e => e.Visible && !e.Name.StartsWith(ReliefLayout.Prefix) && !e.Name.StartsWith("access-")).ToList();
            var nearest = plant.Min(e => System.Math.Sqrt(System.Math.Pow(e.Origin.X - r.Flare.X, 2) + System.Math.Pow(e.Origin.Y - r.Flare.Y, 2)));
            Assert.That(nearest, Is.GreaterThanOrEqualTo(40000));
            Assert.That(r.Basis.FlareType, Is.EqualTo("ground"));
            // the vent of the water drum rises 3 m above the top of its valve
            var vent = model.Equipment.Single(e => e.Name.StartsWith("relief-vent-"));
            Assert.That(vent.Parts.Max(p => vent.Origin.Z + p.Point.Z + (p.AxisVector?.Z ?? 0) * p.Height), Is.GreaterThan(vent.Origin.Z + 2900));
            // the user drags the flare
            relief.MoveFlare(new[] { -80.0, 0.0 });
            var moved = PlantModelBuilder.Build(fs.Inner, "relief").Relief;
            Assert.That(moved.Dragged);
            Assert.That(moved.Flare.X, Is.EqualTo(-80000).Within(1));
            // the scene for the window
            var scene = DWSIM.Extensions.SolidCraft.Viewer3D.SceneBuilder.FromModel(model, fs.Inner);
            Assert.That(scene["items"].Count(i => (string)i["relief"] == "line"), Is.EqualTo(4));
            var dump = System.Environment.GetEnvironmentVariable("RELIEF_SCENE_OUT");
            if (!string.IsNullOrEmpty(dump)) System.IO.File.WriteAllText(dump, scene.ToString());
            // an elevated flare when the ground flare's band ends lower
            relief.MoveFlare(null);
            var st = relief.Settings();
            st.GroundMaxKgh = 1;
            relief.Save(st);
            var high = PlantModelBuilder.Build(fs.Inner, "relief");
            Assert.That(high.Relief.Basis.FlareType, Is.EqualTo("elevated"));
            Assert.That(high.Relief.StackMm, Is.GreaterThanOrEqualTo(15000));
            Assert.That(high.Equipment.Single(e => e.Name == "relief-flare").Style, Is.EqualTo("flare"), "the window lights its flame");
            if (!string.IsNullOrEmpty(dump)) System.IO.File.WriteAllText(dump + ".elevated.json", DWSIM.Extensions.SolidCraft.Viewer3D.SceneBuilder.FromModel(high, fs.Inner).ToString());
        }

        static JObject Ok(JObject answer)
        {
            Assert.That((string)answer["type"], Is.Not.EqualTo(SceneProtocol.Error), (string)answer["message"]);
            return answer;
        }

        [Test]
        public void ThePanelOfTheWindow()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var info = Ok(link.Handle(new JObject { ["type"] = SceneProtocol.ReliefBasis }));
            Assert.That((string)info["type"], Is.EqualTo(SceneProtocol.ReliefInfo));
            Assert.That((bool)info["generated"], Is.False);
            Assert.That(info["flare"], Is.Null, "nothing drawn yet");
            Assert.That((string)info["flareType"], Is.EqualTo("ground"));
            var v = info["cases"].Single(c => (string)c["tag"] == "V-100");
            Assert.That((double)v["design"], Is.EqualTo(1.1 * (30 - 1.01325)).Within(0.02), "the operating pressure plus 10 %, gauge");
            Assert.That((string)v["orifice"], Is.Not.Empty);
            var obj = (string)v["object"];

            // generate it: the scene carries the relief items
            Ok(link.Handle(new JObject { ["type"] = SceneProtocol.ReliefEdit, ["op"] = "generate", ["on"] = true }));
            link.Sync();
            Assert.That(link.Scene["items"].Count(i => ((string)i["id"] ?? "").StartsWith(ReliefLayout.Prefix)), Is.GreaterThan(5));
            info = Ok(link.Handle(new JObject { ["type"] = SceneProtocol.ReliefBasis }));
            Assert.That((bool)info["generated"], Is.True);
            Assert.That(info["flare"], Is.Not.Null);

            // a design pressure, the bands, the flare moved, a separator left out
            Ok(link.Handle(new JObject { ["type"] = SceneProtocol.ReliefEdit, ["op"] = "design", ["object"] = obj, ["barg"] = 40 }));
            Ok(link.Handle(new JObject { ["type"] = SceneProtocol.ReliefEdit, ["op"] = "bands", ["ground"] = 1000, ["elevated"] = 200000 }));
            Ok(link.Handle(new JObject { ["type"] = SceneProtocol.ReliefEdit, ["op"] = "flare", ["at"] = new JArray(-90000, 5000) }));
            link.Sync();
            info = Ok(link.Handle(new JObject { ["type"] = SceneProtocol.ReliefBasis }));
            v = info["cases"].Single(c => (string)c["tag"] == "V-100");
            Assert.That((double)v["design"], Is.EqualTo(40).Within(0.01));
            Assert.That((bool)v["typed"], Is.True);
            Assert.That((string)info["flareType"], Is.EqualTo("elevated"));
            Assert.That((bool)info["dragged"], Is.True);
            Assert.That((double)info["flare"][0], Is.EqualTo(-90000).Within(1));
            var dumpInfo = System.Environment.GetEnvironmentVariable("RELIEF_INFO_OUT");
            if (!string.IsNullOrEmpty(dumpInfo))
            {
                System.IO.File.WriteAllText(dumpInfo, info.ToString());
                System.IO.File.WriteAllText(dumpInfo + ".scene.json", link.Scene.ToString());
            }
            Ok(link.Handle(new JObject { ["type"] = SceneProtocol.ReliefEdit, ["op"] = "off", ["object"] = obj, ["off"] = true }));
            link.Sync();
            Assert.That(link.Scene["items"].Any(i => (string)i["id"] == ReliefLayout.Prefix + "psv-" + obj), Is.False);

            // the undo of the window brings the valve back
            link.Handle(new JObject { ["type"] = SceneProtocol.Undo });
            Assert.That(ReliefSettings.Load(fs.Inner).ItemOf(obj, false).Off, Is.False);

            // what is wrong
            foreach (var bad in new[]
            {
                new JObject { ["op"] = "design", ["object"] = "nothing", ["barg"] = 5 },
                new JObject { ["op"] = "design", ["object"] = obj, ["barg"] = -1 },
                new JObject { ["op"] = "bands", ["ground"] = 9000, ["elevated"] = 100 },
                new JObject { ["op"] = "flare", ["at"] = new JArray(1) },
                new JObject { ["op"] = "paint" }
            })
            {
                bad["type"] = SceneProtocol.ReliefEdit;
                Assert.That((string)link.Handle(bad)["type"], Is.EqualTo(SceneProtocol.Error), bad.ToString());
            }
        }

        [Test]
        public void WhatTheUserChanges()
        {
            var fs = Plant();
            var relief = Plant3D.Of(fs.Inner).Relief;
            relief.SetDesignPressure("V-100", 50e5);
            var v = relief.Basis().Cases.Single(c => c.Tag == "V-100");
            Assert.That(v.TypedDesign);
            Assert.That(v.DesignPa, Is.EqualTo(50e5));
            relief.SetOff("V-100", true);
            var basis = relief.Basis();
            Assert.That(basis.Cases.Single(c => c.Tag == "V-100").Off);
            Assert.That(basis.FlareType, Is.Empty, "nothing goes to the flare any more");
            // the bands of the flare type
            relief.SetOff("V-100", false);
            var s = relief.Settings();
            s.GroundMaxKgh = 1;
            relief.Save(s);
            Assert.That(relief.Basis().FlareType, Is.EqualTo("elevated"));
            Assert.That(ReliefSettings.Load(fs.Inner).GroundMaxKgh, Is.EqualTo(1), "the settings go with the flowsheet");
        }
    }
}
