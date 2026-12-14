using System;
using System.Collections.Generic;
using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace DWSIM.FluentAPI.Tests
{
    /// <summary>The construction sequence (4D) of the 3D plant: the stages, the order of the items, the team's dates and the cost from the TEA.</summary>
    [TestFixture]
    public class ConstructionScheduleTests
    {
        static Flowsheet Plant()
        {
            var fs = Flowsheet.Create("construction").WithCompound("Water").WithPropertyPackage(PropertyPackages.SteamTables);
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

        static string Id(Flowsheet fs, string tag) => fs.Inner.SimulationObjects.Values.First(o => o.GraphicObject.Tag == tag).Name;

        [Test]
        public void DwsimProposesTheStagesAndTheOrder()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Construction.Start(new DateTime(2027, 1, 1));
            var plan = plant.Construction.Plan();
            Assert.That(plan.Months, Is.EqualTo(24), "without a TEA analysis the construction takes 24 months");
            Assert.That(plan.MonthsBasis, Is.EqualTo("default"));
            Assert.That(plan.Start, Is.EqualTo(new DateTime(2027, 1, 1)));
            Assert.That(plan.Stages.Select(s => s.Key), Is.EqualTo(ConstructionSchedule.StageKeys));
            Assert.That(plan.Stages.Last().End, Is.EqualTo(plan.Days).Within(0.1));
            Assert.That(plan.HasCost, Is.False);

            var eq = plan.Tasks.Where(t => t.Kind == "equipment").ToList();
            Assert.That(eq.Select(t => t.Tag), Is.EquivalentTo(new[] { "P-1", "E-1", "V-1" }));
            var stage = plan.Stages.First(s => s.Key == "equipment");
            Assert.That(eq.All(t => t.Start >= stage.Start - 0.1 && t.End <= stage.End + 0.1), Is.True, "the equipment is set within its stage");
            Assert.That(eq.Select(t => t.Start), Is.Ordered, "one after another, largest first");
            Assert.That(eq.First().Tag, Is.Not.EqualTo("P-1"), "the pump is the smallest item");

            var lines = plan.Tasks.Where(t => t.Kind == "line").ToList();
            Assert.That(lines.Count, Is.GreaterThanOrEqualTo(3));
            var piping = plan.Stages.First(s => s.Key == "piping");
            Assert.That(lines.All(t => t.Stage == "piping" && t.Start >= piping.Start - 0.1), Is.True);
            Assert.That(plan.Tasks.Count(t => t.Kind == "group"), Is.EqualTo(3));

            Assert.That(plan.BuiltAt(0), Is.EqualTo(0));
            Assert.That(plan.BuiltAt(plan.Days), Is.EqualTo(1));
            Assert.That(plan.StageAt(stage.Start + 1).Key, Is.EqualTo("equipment"));
        }

        [Test]
        public void TheTeamsDatesAndTheCostFromTheTea()
        {
            var fs = Plant();
            var plant = Plant3D.Of(fs.Inner);
            plant.Construction.Start(new DateTime(2027, 1, 1));
            var ep = (IDictionary<string, object>)fs.Inner.ExtraProperties;
            ep[ConstructionSchedule.TeaSummaryKey] = new JObject
            {
                ["version"] = 1, ["construction_years"] = 3, ["total_capital_usd"] = 1000000.0, ["equipment_usd"] = 300000.0,
                ["equipment"] = new JObject { [Id(fs, "E-1")] = 200000.0, [Id(fs, "V-1")] = 100000.0 }
            }.ToString();
            var plan = plant.Construction.Plan();
            Assert.That(plan.Months, Is.EqualTo(36), "the TEA's construction period");
            Assert.That(plan.MonthsBasis, Is.EqualTo("TEA"));
            Assert.That(plan.HasCost, Is.True);
            Assert.That(plan.Tasks.First(t => t.Tag == "E-1").CostUsd, Is.EqualTo(200000));
            Assert.That(plan.CostAt(0), Is.EqualTo(0).Within(1));
            Assert.That(plan.CostAt(plan.Days), Is.EqualTo(1000000).Within(1), "the whole capital is spent by the end");
            var mid = plan.CostAt(plan.Days / 2);
            Assert.That(mid, Is.GreaterThan(0).And.LessThan(1000000));

            plant.Construction.Months(30).Item("V-1", startDay: 10, days: 20);
            plan = plant.Construction.Plan();
            Assert.That(plan.Months, Is.EqualTo(30));
            var v = plan.Tasks.First(t => t.Tag == "V-1");
            Assert.That(v.User, Is.True);
            Assert.That(v.Start, Is.EqualTo(10));
            Assert.That(v.End, Is.EqualTo(30));
            plant.Construction.Item("P-1", stage: "commissioning");
            plan = plant.Construction.Plan();
            var p = plan.Tasks.First(t => t.Tag == "P-1");
            Assert.That(p.Stage, Is.EqualTo("commissioning"));
            Assert.That(p.Start, Is.EqualTo(plan.Stages.First(s => s.Key == "commissioning").Start).Within(0.1));
            Assert.Throws<Plant3DException>(() => plant.Construction.Item("P-1", stage: "painting"));
            plant.Construction.Reset("V-1");
            Assert.That(plant.Construction.Plan().Tasks.First(t => t.Tag == "V-1").User, Is.False);
            plant.Construction.Reset();
            Assert.That(plant.Construction.Plan().Tasks.Any(t => t.User), Is.False);
            Assert.That(plant.Construction.Plan().Months, Is.EqualTo(36), "the reset gives the length back to the TEA");
        }

        [Test]
        public void TheAssistantReadsAndChangesTheSequence()
        {
            var fs = Plant();
            Func<string, object, JObject> call = (route, body) => JObject.Parse(
                DWSIM.Extensions.SolidCraft.Assistant.Plant3DRoutes.Handle(fs.Inner, "POST", route, Newtonsoft.Json.JsonConvert.SerializeObject(body ?? new { }), () => { }));
            var a = call("construction", null);
            Assert.That((bool)a["success"], Is.True, a.ToString());
            Assert.That(((JArray)a["stages"]).Count, Is.EqualTo(6));
            Assert.That((bool)a["has_cost"], Is.False);
            var b = call("construction_edit", new { op = "item", tag = "E-1", start = 5, days = 15 });
            Assert.That((bool)b["success"], Is.True, b.ToString());
            var e = b["tasks"].First(t => (string)t["tag"] == "E-1");
            Assert.That((double)e["start"], Is.EqualTo(5));
            Assert.That((double)e["end"], Is.EqualTo(20));
            Assert.That((bool)e["user"], Is.True);
            var c = call("construction_edit", new { op = "start", value = "2028-03-01" });
            Assert.That((string)c["start"], Is.EqualTo("2028-03-01"));
            var d = call("construction_edit", new { op = "months", value = 500 });
            Assert.That((bool)d["success"], Is.False);
        }
    }
}
