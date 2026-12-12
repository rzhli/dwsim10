using System.Linq;
using DWSIM.Automation.FluentAPI;
using DWSIM.Extensions.SolidCraft;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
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
