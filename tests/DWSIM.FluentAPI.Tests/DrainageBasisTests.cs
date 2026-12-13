using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>The drainage of the plant (open): drain points, closed and oily water drains, the storm water and the separator.</summary>
    [TestFixture]
    public class DrainageBasisTests
    {
        /// <summary>A hydrocarbon separator at 30 bar with a pump on its oil, a drum of water and nitrogen at 8 bar and an atmospheric hexane tank.</summary>
        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("drainage").WithCompounds("Methane", "Propane", "N-butane", "N-hexane", "Water", "Nitrogen").WithPropertyPackage(PropertyPackages.PengRobinson);
            var feed = fs.AddMaterialStream("1").At(30.0.Celsius(), 3000000.0.Pascal()).WithMassFlow(5.0.KgPerSecond())
                .WithComposition(c => c.Mole("Methane", 0.5).Mole("Propane", 0.2).Mole("N-butane", 0.15).Mole("N-hexane", 0.15));
            var gas = fs.AddMaterialStream("2");
            var oil = fs.AddMaterialStream("3");
            fs.AddSeparator("V-100").ConnectFeed(feed, 0).ConnectProduct(gas, 0).ConnectProduct(oil, 1);
            var pumped = fs.AddMaterialStream("3P");
            fs.AddPump("P-100").ConnectFeed(oil, 0).ConnectProduct(pumped, 0).WithOutletPressure(4000000.0.Pascal());
            var water = fs.AddMaterialStream("4").At(80.0.Celsius(), 800000.0.Pascal()).WithMassFlow(2.0.KgPerSecond())
                .WithComposition(c => c.Mole("Water", 0.95).Mole("Nitrogen", 0.05));
            var wgas = fs.AddMaterialStream("5");
            var wliq = fs.AddMaterialStream("6");
            fs.AddSeparator("V-200").ConnectFeed(water, 0).ConnectProduct(wgas, 0).ConnectProduct(wliq, 1);
            var tin = fs.AddMaterialStream("7").At(30.0.Celsius(), 101325.0.Pascal()).WithMassFlow(1.0.KgPerSecond())
                .WithComposition(c => c.Mole("N-hexane", 1.0));
            var tout = fs.AddMaterialStream("8");
            fs.AddTank("TK-1").ConnectFeed(tin, 0).ConnectProduct(tout, 0);
            fs.AutoLayout();
            fs.Solve();
            return fs;
        }

        [Test]
        public void TheDrainsOfThePlant()
        {
            var fs = Plant();
            var drainage = Plant3D.Of(fs.Inner).Drainage;
            var b = drainage.Basis();
            foreach (var p in b.Points)
                TestContext.WriteLine(string.Join(" | ", p.Tag, p.Kind, p.Off, p.Reason, p.Hazardous, p.Route, p.DoubleBlock, p.TemperatureC.ToString("0"), p.PressureBarg.ToString("0.0"),
                    p.ValveNps, p.LiquidM3.ToString("0.00"), string.Join(" ", p.Warnings)));
            TestContext.WriteLine("drum " + b.DrumM3.ToString("0.0") + " m3 " + b.DrumDiameterMm + "x" + b.DrumLengthMm + ", pump " + b.PumpM3h + " m3/h; area " + b.AreaM2.ToString("0") + " m2, storm "
                + b.StormM3h.ToString("0") + " m3/h, " + b.CatchBasins + " basins, DN " + b.StormPipeDn + "; separator " + b.SeparatorM3h.ToString("0") + " m3/h, " + b.SeparatorM2.ToString("0") + " m2, "
                + b.SeparatorWidthMm + " x " + b.SeparatorLengthMm);

            var v100 = b.Points.Single(p => p.Tag == "V-100");
            Assert.That(v100.Hazardous && v100.Route == "closed", "the oil goes to the closed drain");
            Assert.That(v100.DoubleBlock, "29 barg is above the 10 barg of the double block");
            Assert.That(v100.LiquidM3, Is.GreaterThan(0));
            var v200 = b.Points.Single(p => p.Tag == "V-200");
            Assert.That(v200.Hazardous, Is.False);
            Assert.That(v200.Route, Is.EqualTo("open"), "water goes to a funnel of the oily water drain");
            Assert.That(v200.DoubleBlock, Is.False);
            Assert.That(v200.TemperatureC, Is.EqualTo(80).Within(2));
            var tank = b.Points.Single(p => p.Tag == "TK-1");
            Assert.That(tank.Route == "closed" && !tank.DoubleBlock, "an atmospheric hexane tank drains to the closed drain with one valve");
            var pump = b.Points.Single(p => p.Tag == "P-100");
            Assert.That(pump.Kind, Is.EqualTo("pump"));
            Assert.That(pump.PressureBarg, Is.EqualTo(40 - 1.01325).Within(0.1), "the casing holds the discharge");
            Assert.That(pump.DoubleBlock && pump.ValveNps == 0.75);

            // the closed drain drum holds the largest hold-up with 20 % more, and its pump empties it in an hour
            var largest = b.Points.Where(p => p.Route == "closed" && !p.Off).Max(p => p.LiquidM3);
            Assert.That(b.DrumM3, Is.EqualTo(System.Math.Max(5, 1.2 * largest)).Within(1e-9));
            Assert.That(b.PumpM3h, Is.GreaterThanOrEqualTo(b.DrumM3));
            // Q = C i A, a basin for every 400 m², a pipe that carries it full
            Assert.That(b.AreaM2, Is.GreaterThan(50));
            Assert.That(b.StormM3h, Is.EqualTo(0.9 * 0.120 * b.AreaM2).Within(1e-6));
            Assert.That(b.CatchBasins, Is.EqualTo(System.Math.Max(2, (int)System.Math.Ceiling(b.AreaM2 / 400))));
            Assert.That(DrainageCalc.FullPipeM3h(b.StormPipeDn), Is.GreaterThanOrEqualTo(b.StormM3h));
            // API 421: droplets of 150 µm rise at 1.8 mm/s; the area is 1.6 Q / Vt, five times as long as wide
            Assert.That(DrainageCalc.RiseVelocity, Is.EqualTo(1.81e-3).Within(0.02e-3));
            Assert.That(b.SeparatorM2, Is.EqualTo(1.6 * b.SeparatorM3h / 3600 / DrainageCalc.RiseVelocity).Within(1e-6));
            Assert.That(b.SeparatorWidthMm * b.SeparatorLengthMm / 1e6, Is.GreaterThanOrEqualTo(b.SeparatorM2 * 0.999));
        }

        [Test]
        public void TheDrainageInThePlantModel()
        {
            var fs = Plant();
            var drainage = Plant3D.Of(fs.Inner).Drainage;
            Assert.That(PlantModelBuilder.Build(fs.Inner, "drainage").Drainage, Is.Null, "nothing until the user generates it");
            drainage.Generate();
            var model = PlantModelBuilder.Build(fs.Inner, "drainage");
            var r = model.Drainage;
            Assert.That(r, Is.Not.Null);
            var items = model.Equipment.Where(e => (e.Name ?? "").StartsWith(DrainageLayout.Prefix)).ToList();
            TestContext.WriteLine(string.Join(", ", items.Select(e => e.Name)));
            var valves = items.Where(e => e.Name.StartsWith(DrainageLayout.Prefix + "valve-")).ToList();
            Assert.That(valves.Count, Is.EqualTo(4), "V-100, P-100, V-200 and TK-1");
            // a double block on the separator and the pump: two handwheels; one on the water drum and the tank
            Assert.That(valves.Sum(v => v.Parts.Count(p => (p.Name ?? "").EndsWith(" handwheel"))), Is.EqualTo(6));
            var water = valves.Single(v => v.Tag == "DR-V-200");
            Assert.That(water.Parts.Any(p => p.Name == "drain funnel"), "the water drum drains to a funnel");
            Assert.That(valves.Where(v => v.Tag != "DR-V-200").All(v => v.Parts.Any(p => p.Name == "closed drain hub")));
            Assert.That(water.InternalPipes.Single().Pressure, Is.EqualTo(800000).Within(20000), "the ergonomics reads the pressure for the torque");
            foreach (var n in new[] { "curb", "pit", "drum", "pump", "slop", "separator", "treatment", "outfall", "closed-header", "oily-sewer", "slop-line", "oil-line", "water-line", "outfall-line" })
                Assert.That(items.Any(e => e.Name == DrainageLayout.Prefix + n), n);
            Assert.That(items.Count(e => e.Name.StartsWith(DrainageLayout.Prefix + "basin-")), Is.EqualTo(r.Basis.CatchBasins));
            // the closed drain header ends in the drum, the sewer in the separator; both stay below grade
            Assert.That(r.ClosedHeader.Last().Z, Is.LessThan(0));
            Assert.That(System.Math.Abs(r.ClosedHeader.Last().Y - r.Drum.Y), Is.LessThan(1));
            Assert.That(r.Sewer.All(p => p.Z < 0));
            Assert.That(System.Math.Abs(r.Sewer.Last().X - r.Separator.X), Is.LessThan(1));
            // the drum sits in its pit below grade, beside the plant
            Assert.That(r.Drum.Z + r.Basis.DrumDiameterMm / 2, Is.LessThan(0));
            Assert.That(r.Drum.X, Is.GreaterThan(r.Basis.AreaX1).Or.LessThan(r.Basis.AreaX0));
            // the drain valves are found by the access of the plant, low enough that they don't need a platform
            Assert.That(model.Access?.Proposals?.Count ?? 0, Is.EqualTo(0));

            var scene = DWSIM.Extensions.SolidCraft.Viewer3D.SceneBuilder.FromModel(model, fs.Inner);
            Assert.That(scene["items"].Count(i => (string)i["drainage"] == "body"), Is.EqualTo(6));
            var dump = System.Environment.GetEnvironmentVariable("DRAINAGE_SCENE_OUT");
            if (!string.IsNullOrEmpty(dump)) System.IO.File.WriteAllText(dump, scene.ToString());
        }

        static JObject Ok(JObject answer)
        {
            Assert.That((string)answer["type"], Is.Not.EqualTo(SceneProtocol.Error), (string)answer["message"]);
            return answer;
        }

        static JObject Edit(JObject m)
        {
            m["type"] = SceneProtocol.DrainageEdit;
            return m;
        }

        [Test]
        public void ThePanelOfTheWindow()
        {
            var fs = Plant();
            var link = new FlowsheetLink(fs.Inner);
            link.Sync();
            var info = Ok(link.Handle(new JObject { ["type"] = SceneProtocol.DrainageBasis }));
            Assert.That((string)info["type"], Is.EqualTo(SceneProtocol.DrainageInfo));
            Assert.That((bool)info["generated"], Is.False);
            Assert.That((double)info["rain"], Is.EqualTo(120));
            var v100 = info["points"].Single(p => (string)p["tag"] == "V-100");
            Assert.That((string)v100["route"], Is.EqualTo("closed"));
            Assert.That((bool)v100["doubleBlock"]);
            var id = (string)v100["id"];

            Ok(link.Handle(Edit(new JObject { ["op"] = "generate", ["on"] = true })));
            link.Sync();
            Assert.That(link.Scene["items"].Count(i => ((string)i["id"] ?? "").StartsWith(DrainageLayout.Prefix)), Is.GreaterThan(10));
            Ok(link.Handle(Edit(new JObject { ["op"] = "route", ["id"] = id, ["route"] = "open" })));
            Ok(link.Handle(Edit(new JObject { ["op"] = "rain", ["mmh"] = 150 })));
            Ok(link.Handle(Edit(new JObject { ["op"] = "doubleBlock", ["barg"] = 50 })));
            Ok(link.Handle(Edit(new JObject { ["op"] = "separator", ["at"] = new JArray(80000, 5000) })));
            link.Sync();
            info = Ok(link.Handle(new JObject { ["type"] = SceneProtocol.DrainageBasis }));
            v100 = info["points"].Single(p => (string)p["tag"] == "V-100");
            Assert.That((string)v100["route"] == "open" && (bool)v100["typed"]);
            Assert.That((bool)v100["doubleBlock"], Is.False, "29 barg is under the 50 barg typed");
            Assert.That((double)info["storm"], Is.EqualTo(0.9 * 0.150 * (double)info["area"]).Within(0.6));
            Assert.That((bool)info["movedSeparator"]);
            var sep = link.Scene["items"].Single(i => (string)i["id"] == DrainageLayout.Prefix + "separator");
            TestContext.WriteLine(sep["o"]?.ToString() ?? sep.ToString().Substring(0, 300));

            Ok(link.Handle(Edit(new JObject { ["op"] = "off", ["id"] = id, ["off"] = true })));
            link.Handle(new JObject { ["type"] = SceneProtocol.Undo });
            Assert.That(DrainageSettings.Load(fs.Inner).ItemOf(id, false).Off, Is.False, "the undo brings the drain back");

            foreach (var bad in new[]
            {
                new JObject { ["op"] = "route", ["id"] = id, ["route"] = "river" },
                new JObject { ["op"] = "rain", ["mmh"] = -1 },
                new JObject { ["op"] = "runoff", ["c"] = 2 },
                new JObject { ["op"] = "slop", ["at"] = new JArray(1) },
                new JObject { ["op"] = "paint" }
            })
                Assert.That((string)link.Handle(Edit(bad))["type"], Is.EqualTo(SceneProtocol.Error), bad.ToString());
            var dump = System.Environment.GetEnvironmentVariable("DRAINAGE_INFO_OUT");
            if (!string.IsNullOrEmpty(dump))
            {
                System.IO.File.WriteAllText(dump, info.ToString());
                System.IO.File.WriteAllText(dump + ".scene.json", link.Scene.ToString());
            }
        }

        [Test]
        public void WhatTheUserChanges()
        {
            var fs = Plant();
            var drainage = Plant3D.Of(fs.Inner).Drainage;
            drainage.SetRoute("V-100", "open");
            drainage.SetOff("TK-1", true);
            drainage.SetRain(200);
            var b = drainage.Basis();
            var v100 = b.Points.Single(p => p.Tag == "V-100");
            Assert.That(v100.Route == "open" && v100.TypedRoute);
            Assert.That(v100.Warnings, Has.Some.Contains("open funnel"));
            Assert.That(b.Points.Single(p => p.Tag == "TK-1").Off);
            Assert.That(b.StormM3h, Is.EqualTo(0.9 * 0.200 * b.AreaM2).Within(1e-6));
            Assert.Throws<System.ArgumentException>(() => drainage.SetRoute("V-100", "river"));
            Assert.Throws<System.ArgumentException>(() => drainage.SetRain(-5));
            drainage.SetRoute("V-100", null);
            Assert.That(drainage.Basis().Points.Single(p => p.Tag == "V-100").Route, Is.EqualTo("closed"), "DWSIM's choice back");
        }
    }
}
