using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace DWSIM.Engine.SmokeTests
{
    /// <summary>
    /// The Gibbs reactor of the Gibbs and Equilibrium Reactors sample, pinned against what the
    /// native IPOPT produces.
    ///
    /// This is the end-to-end check on the managed solver. The reactor runs in direct
    /// minimisation mode with UseIPOPTSolver on, so it minimises the Gibbs energy through
    /// MathEx.Optimization.IPOPTSolver with the element balance folded into the objective as a
    /// penalty: a bound-constrained problem, which is the case the managed solver serves. The
    /// expected values below were produced by the .NET Framework build of this same engine,
    /// where that wrapper binds Ipopt39.dll, with
    ///
    ///   DWSIM.Automation.FluentAPI.Tests.exe gibbsdump
    ///
    /// in the DWSIM_Private tree. A steam reformer at 1000 K: methane and water in, synthesis
    /// gas out.
    /// </summary>
    [TestFixture]
    public class GibbsReactorTests
    {
        private const string Sample = "GibbsAndEquilibriumReactors.dwxml";

        // Mole fractions of the reactor outlet, from the native run.
        private static readonly (string Compound, double Fraction)[] Expected =
        {
            ("Carbon dioxide",  0.03687075218353978),
            ("Carbon monoxide", 0.17421807267619011),
            ("Hydrogen",        0.67013598646554906),
            ("Methane",         0.020079580519437049),
            ("Water",           0.098695608155284109),
        };

        private const double NativeInitialGibbs = -808.69816311351428;
        private const double NativeFinalGibbs = -984.06203055084325;

        // Measured, not guessed. The managed solver lands 2.7e-5 percent from the native one on
        // the final Gibbs energy, which is the objective both minimised, and up to 8.9e-5 away in
        // mole fraction. The two numbers are consistent with each other rather than independent:
        // at a minimum the energy is stationary, so an error eps in composition costs eps^2 in
        // energy, and sqrt(2.7e-7) is 5e-4, the order of the relative composition spread seen
        // here. In other words both solvers found the same minimum and stopped at slightly
        // different points of its floor. The reactor asks for tol = 1e-20, which neither can
        // reach, so where each stops is its own business.
        private const double EnergyTolerancePercent = 1e-4;
        private const double FractionTolerance = 1e-4;

        [Test]
        public void TheGibbsReactorMatchesTheNativeSolver()
        {
            var flowsheet = LoadSample();

            var errors = flowsheet.SolveFlowsheet2();

            Assert.That(errors, Is.Empty,
                        "the solver reported: " + string.Join("; ", errors.Select(e => e.Message)));

            dynamic reactor = flowsheet.SimulationObjects.Values
                .First(o => o.GetType().Name == "Reactor_Gibbs");

            Assert.That((bool)reactor.UseIPOPTSolver, Is.True,
                        "the reactor is not the IPOPT path any more, so this test no longer checks it");
            Assert.That((bool)reactor.AlternateSolvingMethod, Is.False,
                        "the reactor switched to the Lagrange method, which does not use IPOPT");

            TestContext.WriteLine("initial Gibbs energy  native {0:R17}  managed {1:R17}",
                                  NativeInitialGibbs, (double)reactor.InitialGibbsEnergy);
            TestContext.WriteLine("final Gibbs energy    native {0:R17}  managed {1:R17}",
                                  NativeFinalGibbs, (double)reactor.FinalGibbsEnergy);

            Assert.That((double)reactor.InitialGibbsEnergy,
                        Is.EqualTo(NativeInitialGibbs).Within(EnergyTolerancePercent).Percent);
            Assert.That((double)reactor.FinalGibbsEnergy,
                        Is.EqualTo(NativeFinalGibbs).Within(EnergyTolerancePercent).Percent);

            var outlet = flowsheet.SimulationObjects.Values
                .First(o => o.GraphicObject != null && o.GraphicObject.Tag == "2");

            dynamic stream = outlet;

            foreach (var (compound, fraction) in Expected)
            {
                var found = ((System.Collections.IEnumerable)stream.Phases[0].Compounds.Values)
                            .Cast<dynamic>()
                            .First(c => (string)c.Name == compound);

                double x = found.MoleFraction ?? 0.0;

                TestContext.WriteLine("{0,-18} native {1:R17}  managed {2:R17}  diff {3:E3}",
                                      compound, fraction, x, Math.Abs(x - fraction));

                Assert.That(x, Is.EqualTo(fraction).Within(FractionTolerance),
                            compound + " leaves the reactor at a different fraction than the native solver gave");
            }
        }

        /// <summary>
        /// In adiabatic mode, the steam reformer of the sample takes up heat until the gas has cooled to where the
        /// equilibrium stops it. The Gibbs reactor and the Equilibrium reactor of the same sample take the same feed, so
        /// they reach the same outlet temperature, and the Gibbs reactor's energy balance closes.
        /// </summary>
        [Test]
        public void TheAdiabaticGibbsReactorMatchesTheEquilibriumReactor()
        {
            var flowsheet = LoadSample();

            dynamic gibbs = flowsheet.SimulationObjects.Values.First(o => o.GetType().Name == "Reactor_Gibbs");
            dynamic equilibrium = flowsheet.SimulationObjects.Values.First(o => o.GetType().Name == "Reactor_Equilibrium");

            // both start from the feed temperature, 1000 K, where the products of the Gibbs minimisation hold more
            // enthalpy than the feed brings in at any temperature (a PH flash of them has no answer)
            gibbs.ReactorOperationMode = DWSIM.UnitOperations.Reactors.OperationMode.Adiabatic;
            gibbs.OutletTemperature = 1000.0;
            equilibrium.ReactorOperationMode = DWSIM.UnitOperations.Reactors.OperationMode.Adiabatic;
            equilibrium.OutletTemperature = 1000.0;

            var errors = flowsheet.SolveFlowsheet2();

            Assert.That(errors, Is.Empty,
                        "the solver reported: " + string.Join("; ", errors.Select(e => e.Message)));

            double Tg = OutletTemperature(flowsheet, gibbs);
            double Te = OutletTemperature(flowsheet, equilibrium);

            TestContext.WriteLine("adiabatic outlet: Gibbs {0:F3} K, Equilibrium {1:F3} K", Tg, Te);

            Assert.That(Tg, Is.LessThan(900.0), "the endothermic reforming did not cool the gas");
            Assert.That(Tg, Is.EqualTo(Te).Within(0.05));

            // the same reactor at that outlet temperature takes no heat
            gibbs.ReactorOperationMode = DWSIM.UnitOperations.Reactors.OperationMode.OutletTemperature;
            gibbs.OutletTemperature = Tg;
            gibbs.Calculate();

            TestContext.WriteLine("duty at the adiabatic temperature: {0:F4} kW", (double)gibbs.DeltaQ);

            Assert.That((double)gibbs.DeltaQ, Is.EqualTo(0.0).Within(0.05));
        }

        private static double OutletTemperature(DWSIM.DynamicRunner.Flowsheet flowsheet, dynamic reactor)
        {
            string name = reactor.GraphicObject.OutputConnectors[0].AttachedConnector.AttachedTo.Name;
            dynamic stream = flowsheet.SimulationObjects[name];
            return stream.Phases[0].Properties.temperature;
        }

        private static DWSIM.DynamicRunner.Flowsheet LoadSample()
        {
            var folder = TestContext.CurrentContext.TestDirectory;

            while (folder != null && !Directory.Exists(Path.Combine(folder, "tests", "flowsheets")))
            {
                folder = Path.GetDirectoryName(folder);
            }

            Assert.That(folder, Is.Not.Null, "could not find tests/flowsheets above the test directory");

            var path = Path.Combine(folder, "tests", "flowsheets", Sample);

            Assert.That(File.Exists(path), Sample + " is not in tests/flowsheets");

            var flowsheet = new DWSIM.DynamicRunner.Flowsheet(null, null);
            flowsheet.Init();
            flowsheet.LoadFromXML(System.Xml.Linq.XDocument.Load(path));

            return flowsheet;
        }
    }
}
