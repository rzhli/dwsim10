//    The wizard of the Depressurization Study card of the welcome screen.
//    Copyright 2026 Daniel Wagner O. de Medeiros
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

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums;
using DWSIM.Interfaces.Enums.GraphicObjects;
using DWSIM.Localization;
using DWSIM.SharedClasses.Welcome;

namespace DWSIM.Automation.DynamicRunner.Depressurization
{
    /// <summary>
    /// The wizard of the Depressurization Study card: where the composition comes from (a typical fluid, a stream
    /// of a saved simulation or a typed composition), the vessel, the scenario (API 521 pool fire or a blowdown
    /// without fire) with its target and its device, and a summary. <see cref="Create"/> builds the wizard for
    /// both interfaces, and <see cref="Prepare"/> turns the answers into a study on a flowsheet.
    /// </summary>
    public static class DepressurizationWizard
    {
        public const string FluidSourceId = "fluid-source";
        public const string FluidId = "fluid";
        public const string StreamId = "stream";
        public const string CompositionId = "composition";
        public const string OrientationId = "orientation";
        public const string DiameterId = "diameter";
        public const string LengthId = "length";
        public const string LiquidId = "liquid";
        public const string PressureId = "pressure";
        public const string TemperatureId = "temperature";
        public const string ScenarioId = "scenario";
        public const string TargetId = "target";
        public const string DesignPressureId = "design-pressure";
        public const string TargetTimeId = "target-time";
        public const string DeviceId = "device";
        public const string OrificeId = "orifice";
        public const string CvId = "cv";
        public const string BackPressureId = "back-pressure";

        public const string Typical = "typical";
        public const string Simulation = "simulation";
        public const string Typed = "typed";

        /// <summary>The tag of the stream that the wizard adds for a typical or a typed fluid.</summary>
        public const string StreamTag = "VESSEL-FLUID";

        /// <summary>The atmospheric pressure, Pa: the targets are gauge pressures.</summary>
        public const double Atmosphere = 101325.0;

        /// <summary>A typical fluid: its id, its compounds (names of the DWSIM database) and their mole fractions.</summary>
        public sealed class Fluid
        {
            public string Id;
            public string[] Compounds;
            public double[] Fractions;
            public string Title => FluidTitle(Id);
        }

        public static readonly Fluid[] TypicalFluids =
        {
            new Fluid { Id = "lean-gas", Compounds = new[] { "Methane", "Ethane", "Propane", "N-butane", "Nitrogen", "Carbon dioxide" },
                        Fractions = new[] { 0.90, 0.05, 0.02, 0.01, 0.01, 0.01 } },
            new Fluid { Id = "rich-gas", Compounds = new[] { "Methane", "Ethane", "Propane", "Isobutane", "N-butane", "N-pentane", "Nitrogen", "Carbon dioxide" },
                        Fractions = new[] { 0.75, 0.10, 0.07, 0.02, 0.03, 0.02, 0.005, 0.005 } },
            new Fluid { Id = "condensate", Compounds = new[] { "Methane", "Ethane", "Propane", "N-butane", "N-pentane", "N-hexane", "N-heptane", "N-octane" },
                        Fractions = new[] { 0.60, 0.08, 0.06, 0.05, 0.05, 0.06, 0.05, 0.05 } },
            new Fluid { Id = "lpg", Compounds = new[] { "Propane", "Isobutane", "N-butane" },
                        Fractions = new[] { 0.60, 0.10, 0.30 } },
            new Fluid { Id = "hydrogen", Compounds = new[] { "Hydrogen", "Methane", "Ethane", "Propane" },
                        Fractions = new[] { 0.80, 0.12, 0.05, 0.03 } },
            new Fluid { Id = "co2", Compounds = new[] { "Carbon dioxide", "Nitrogen", "Methane" },
                        Fractions = new[] { 0.95, 0.02, 0.03 } },
        };

        public static string FluidTitle(string id)
        {
            switch (id)
            {
                case "lean-gas": return L10n.T("Lean natural gas");
                case "rich-gas": return L10n.T("Rich associated gas");
                case "condensate": return L10n.T("Gas condensate");
                case "lpg": return L10n.T("LPG (propane and butanes)");
                case "hydrogen": return L10n.T("Hydrogen-rich refinery gas");
                case "co2": return L10n.T("Dense CO2 with impurities");
                default: return id;
            }
        }

        public static WelcomeWizard Create(IWelcomeContext context)
        {
            var w = new WelcomeWizard { Title = L10n.T("Depressurization Study") };

            // 1. the fluid
            var s1 = w.AddStep(L10n.T("Fluid"), L10n.T("Choose where the composition of the vessel content comes from."));
            var src = s1.Add(new WizardChoiceField { Id = FluidSourceId, Value = Typical });
            src.AddOption(Typical, L10n.T("A Typical Fluid"), L10n.T("Natural gas, LPG, a gas condensate and a few other fluids, with the Peng-Robinson package."), "examples");
            src.AddOption(Simulation, L10n.T("A Stream of My Simulation"), L10n.T("The study takes the compounds, the property package and the composition from a stream of a saved simulation."), "open-sim");
            src.AddOption(Typed, L10n.T("A Composition That I Type"), L10n.T("Type the compounds and their mole fractions."), "file");

            var fluid = s1.Add(new WizardChoiceField { Id = FluidId, Label = L10n.T("Fluid"), Style = WizardChoiceStyle.List, IsVisible = () => src.Value == Typical });
            foreach (var f in TypicalFluids) fluid.AddOption(f.Id, f.Title);
            fluid.Value = TypicalFluids[0].Id;

            var choice = WelcomeFlowsheetSource.Add(s1, context);
            choice.Label = L10n.T("Simulation");
            choice.IsVisible = () => src.Value == Simulation;
            var file = w.Field(WelcomeFlowsheetSource.FileFieldId);
            var fileVisible = file.IsVisible;
            file.IsVisible = () => src.Value == Simulation && fileVisible();
            s1.Add(new WizardTextField
            {
                Id = StreamId, Label = L10n.T("Stream"), IsVisible = () => src.Value == Simulation,
                Help = L10n.T("The tag of the stream, as the flowsheet shows it. If you leave it empty, you choose the stream in the tool."),
            });

            var comp = s1.Add(new WizardTableField
            {
                Id = CompositionId, Label = L10n.T("Composition"), IsVisible = () => src.Value == Typed,
                Help = L10n.T("Use the names of the compound database, for example Methane or Carbon dioxide. The wizard normalizes the fractions."),
                EmptyMessage = L10n.T("Add at least one compound."),
            });
            comp.AddColumn("compound", L10n.T("Compound")).Weight = 2;
            comp.AddColumn("fraction", L10n.T("Mole fraction"), WizardColumnKind.Number);
            comp.Rows.Add(new object[] { "Methane", 0.9 });
            comp.Rows.Add(new object[] { "Ethane", 0.1 });
            s1.Validate = () =>
            {
                if (src.Value == Simulation) return WelcomeFlowsheetSource.Validate(w);
                if (src.Value == Typed)
                {
                    var rows = Composition(w);
                    if (rows.Count == 0 || rows.Sum(r => r.Value) <= 0) return L10n.T("Type the compounds and fractions that add up to more than zero.");
                }
                return null;
            };

            // 2. the vessel
            var s2 = w.AddStep(L10n.T("Vessel"), L10n.T("The size of the vessel and the state of its content when the depressurization starts."));
            var orient = s2.Add(new WizardChoiceField { Id = OrientationId, Label = L10n.T("Orientation"), Style = WizardChoiceStyle.Inline, Value = "vertical" });
            orient.AddOption("vertical", L10n.T("Vertical"));
            orient.AddOption("horizontal", L10n.T("Horizontal"));
            var positive = L10n.T("The value must be greater than zero.");
            s2.Add(new WizardNumberField { Id = DiameterId, Label = L10n.T("Inside diameter"), Unit = UnitOfMeasure.distance, DisplayUnit = "m", Value = 1.5, Minimum = 1e-3, RangeMessage = positive, RequiredMessage = positive });
            s2.Add(new WizardNumberField
            {
                Id = LengthId, Label = L10n.T("Length between tangent lines"), Unit = UnitOfMeasure.distance, DisplayUnit = "m", Value = 6.0, Minimum = 1e-3, RangeMessage = positive, RequiredMessage = positive,
                Help = L10n.T("For a vertical vessel, this is its height."),
            });
            s2.Add(new WizardNumberField
            {
                Id = LiquidId, Label = L10n.T("Liquid share of the volume (%)"), Value = 0, Minimum = 0, Maximum = 100,
                RangeMessage = L10n.T("The liquid share must be between 0 and 100%."), RequiredMessage = L10n.T("The liquid share must be between 0 and 100%."),
                Help = L10n.T("When the fluid has one phase at the initial state, the study ignores this value."),
            });
            s2.Add(new WizardNumberField { Id = PressureId, Label = L10n.T("Initial pressure"), Unit = UnitOfMeasure.pressure, DisplayUnit = "bar", Value = 70e5, Minimum = Atmosphere, RangeMessage = L10n.T("The initial pressure must be above the atmospheric pressure."), RequiredMessage = positive });
            s2.Add(new WizardNumberField { Id = TemperatureId, Label = L10n.T("Initial temperature"), Unit = UnitOfMeasure.temperature, DisplayUnit = "C", Value = 313.15, Minimum = 1, RangeMessage = positive, RequiredMessage = positive });

            // 3. the scenario
            var s3 = w.AddStep(L10n.T("Scenario"), L10n.T("The case that the depressurization must handle, its target and the device that releases the gas."));
            var scen = s3.Add(new WizardChoiceField { Id = ScenarioId, Value = "fire" });
            scen.AddOption("fire", L10n.T("Pool Fire (API 521)"), L10n.T("The fire heats the wetted wall, and the vessel must lose pressure before the wall weakens."), "depressurization");
            scen.AddOption("adiabatic", L10n.T("Depressurization Without Fire"), L10n.T("The content cools as it expands, and the study shows the lowest temperatures of the fluid and of the wall."), "depressurization");
            var target = s3.Add(new WizardChoiceField { Id = TargetId, Label = L10n.T("Target pressure"), Style = WizardChoiceStyle.Inline, Value = "690" });
            target.AddOption("690", L10n.T("690 kPa gauge"));
            target.AddOption("half", L10n.T("Half of the design pressure"));
            target.AddOption("none", L10n.T("No target"));
            s3.Add(new WizardNumberField
            {
                Id = DesignPressureId, Label = L10n.T("Design pressure (gauge)"), Unit = UnitOfMeasure.deltaP, DisplayUnit = "bar", Value = 80e5, Minimum = 1, RangeMessage = positive, RequiredMessage = positive,
                IsVisible = () => target.Value == "half",
            });
            s3.Add(new WizardNumberField
            {
                Id = TargetTimeId, Label = L10n.T("Time to reach the target"), Unit = UnitOfMeasure.time, DisplayUnit = "min.", Value = 900, Minimum = 1, RangeMessage = positive, RequiredMessage = positive,
                IsVisible = () => target.Value != "none",
            });
            var device = s3.Add(new WizardChoiceField { Id = DeviceId, Label = L10n.T("Device"), Style = WizardChoiceStyle.Inline, Value = "orifice" });
            device.AddOption("orifice", L10n.T("Restriction orifice"));
            device.AddOption("valve", L10n.T("Valve with a known Cv"));
            s3.Add(new WizardNumberField { Id = OrificeId, Label = L10n.T("Orifice diameter"), Unit = UnitOfMeasure.diameter, DisplayUnit = "mm", Value = 0.020, Minimum = 1e-4, RangeMessage = positive, RequiredMessage = positive, IsVisible = () => device.Value == "orifice" });
            s3.Add(new WizardNumberField { Id = CvId, Label = L10n.T("Flow coefficient Cv (US gpm/psi^0.5)"), Value = 50, Minimum = 1e-6, RangeMessage = positive, RequiredMessage = positive, IsVisible = () => device.Value == "valve" });
            s3.Add(new WizardNumberField
            {
                Id = BackPressureId, Label = L10n.T("Back pressure"), Unit = UnitOfMeasure.pressure, DisplayUnit = "bar", Value = Atmosphere, Minimum = 0, RangeMessage = positive, RequiredMessage = positive,
                Help = L10n.T("The pressure at the outlet of the device, usually the pressure of the flare header."),
            });
            s3.Validate = () =>
            {
                if (w.Number(BackPressureId) >= w.Number(PressureId)) return L10n.T("The back pressure must be below the initial pressure.");
                var t = TargetPressure(w);
                if (t > 0 && t >= w.Number(PressureId)) return L10n.T("The target pressure must be below the initial pressure.");
                return null;
            };

            // 4. the summary
            var s4 = w.AddStep(L10n.T("Summary"), L10n.T("Check the study. When you click Finish, DWSIM opens the depressurization tool with these values."));
            s4.Add(new WizardInfoField { Id = "summary", Content = () => Summary(w, context) });
            return w;
        }

        /// <summary>The target pressure, absolute, Pa, or 0 when the study doesn't have a target.</summary>
        public static double TargetPressure(WelcomeWizard w)
        {
            switch (w.Choice(TargetId))
            {
                case "690": return 690e3 + Atmosphere;
                case "half": return 0.5 * w.Number(DesignPressureId) + Atmosphere;
                default: return 0;
            }
        }

        /// <summary>The typed composition: compound name and fraction, without empty rows, normalized.</summary>
        public static List<KeyValuePair<string, double>> Composition(WelcomeWizard w)
        {
            var list = new List<KeyValuePair<string, double>>();
            var table = w.Table(CompositionId);
            if (table == null) return list;
            foreach (var r in table.Rows)
            {
                var name = (r[0] as string ?? "").Trim();
                var x = r[1] is double d ? d : double.NaN;
                if (name.Length == 0 || double.IsNaN(x) || x <= 0) continue;
                list.Add(new KeyValuePair<string, double>(name, x));
            }
            var sum = list.Sum(p => p.Value);
            return sum > 0 ? list.Select(p => new KeyValuePair<string, double>(p.Key, p.Value / sum)).ToList() : list;
        }

        public static string Summary(WelcomeWizard w, IWelcomeContext context)
        {
            string fluid;
            switch (w.Choice(FluidSourceId))
            {
                case Simulation:
                    var stream = w.Text(StreamId);
                    fluid = string.IsNullOrWhiteSpace(stream)
                        ? L10n.T("A stream of {0}, chosen in the tool.", WelcomeFlowsheetSource.Describe(w, context))
                        : L10n.T("The stream {0} of {1}.", stream.Trim(), WelcomeFlowsheetSource.Describe(w, context));
                    break;
                case Typed:
                    fluid = L10n.T("{0} compounds that you typed, with the Peng-Robinson package, in a new simulation.", Composition(w).Count);
                    break;
                default:
                    fluid = L10n.T("{0}, with the Peng-Robinson package, in a new simulation.", FluidTitle(w.Choice(FluidId)));
                    break;
            }
            var lines = new List<string>
            {
                L10n.T("Fluid: {0}", fluid),
                w.Choice(OrientationId) == "horizontal"
                    ? L10n.T("Vessel: horizontal, {0} m in diameter and {1} m long, at {2} bar and {3} °C.", Fmt(w.Number(DiameterId)), Fmt(w.Number(LengthId)), Fmt(w.Number(PressureId) / 1e5), Fmt(w.Number(TemperatureId) - 273.15))
                    : L10n.T("Vessel: vertical, {0} m in diameter and {1} m high, at {2} bar and {3} °C.", Fmt(w.Number(DiameterId)), Fmt(w.Number(LengthId)), Fmt(w.Number(PressureId) / 1e5), Fmt(w.Number(TemperatureId) - 273.15)),
                w.Choice(ScenarioId) == "fire" ? L10n.T("Scenario: pool fire by API 521.") : L10n.T("Scenario: depressurization without fire."),
            };
            var t = TargetPressure(w);
            if (t > 0) lines.Add(L10n.T("Target: {0} bar (absolute) in {1} min.", Fmt(t / 1e5), Fmt(w.Number(TargetTimeId) / 60)));
            lines.Add(w.Choice(DeviceId) == "valve"
                ? L10n.T("Device: a valve with a Cv of {0}, discharging at {1} bar.", Fmt(w.Number(CvId)), Fmt(w.Number(BackPressureId) / 1e5))
                : L10n.T("Device: a {0} mm orifice, discharging at {1} bar.", Fmt(w.Number(OrificeId) * 1000), Fmt(w.Number(BackPressureId) / 1e5)));
            return string.Join(Environment.NewLine, lines);
        }

        private static string Fmt(double v) => double.IsNaN(v) ? "?" : v.ToString("0.###", CultureInfo.CurrentCulture);

        /// <summary>True when the study works on a stream of a saved simulation, False when it builds its own fluid in a new flowsheet.</summary>
        public static bool UsesSimulation(WelcomeWizard w) => w.Choice(FluidSourceId) == Simulation;

        /// <summary>
        /// Adds the fluid to the flowsheet when the user picked a typical or a typed fluid (the compounds, the
        /// Peng-Robinson package when the flowsheet doesn't have a package, and a stream at the initial state),
        /// finds the stream otherwise, and returns the input of the study. Throws with a message for the user.
        /// </summary>
        public static DepressurizationInput Prepare(IFlowsheet fs, WelcomeWizard w)
        {
            if (fs == null) throw new ArgumentNullException(nameof(fs));
            var input = new DepressurizationInput();
            if (UsesSimulation(w))
            {
                input.SourceStreamName = FindStream(fs, w.Text(StreamId));
            }
            else
            {
                List<KeyValuePair<string, double>> comp;
                if (w.Choice(FluidSourceId) == Typed)
                    comp = Composition(w);
                else
                {
                    var f = TypicalFluids.FirstOrDefault(x => x.Id == w.Choice(FluidId)) ?? TypicalFluids[0];
                    comp = f.Compounds.Select((c, i) => new KeyValuePair<string, double>(c, f.Fractions[i])).ToList();
                }
                input.SourceStreamName = AddFluid(fs, comp, w.Number(PressureId), w.Number(TemperatureId));
            }
            input.Horizontal = w.Choice(OrientationId) == "horizontal";
            input.Diameter = w.Number(DiameterId);
            input.Length = w.Number(LengthId);
            input.InitialLiquidVolumeFraction = Math.Max(0, Math.Min(1, w.Number(LiquidId) / 100.0));
            input.InitialPressure = w.Number(PressureId);
            input.InitialTemperature = w.Number(TemperatureId);
            input.Mode = w.Choice(ScenarioId) == "fire" ? DepressurizationMode.Fire : DepressurizationMode.Adiabatic;
            if (w.Choice(DeviceId) == "valve")
                input.FlowCoefficientCv = w.Number(CvId);
            else
            {
                input.FlowCoefficientCv = 0;
                input.OrificeDiameter = w.Number(OrificeId);
            }
            input.BackPressure = w.Number(BackPressureId);
            var target = TargetPressure(w);
            input.StopAtPressure = target;
            // the run goes on past the target time, so that the result shows whether the vessel reaches the target in time
            input.Duration = target > 0 ? Math.Max(900, 2 * w.Number(TargetTimeId)) : 900;
            input.TimeStep = Math.Max(0.5, Math.Min(5, input.Duration / 600));
            return input;
        }

        /// <summary>The name of the stream with the given tag, or of the first material stream when the tag is empty.</summary>
        public static string FindStream(IFlowsheet fs, string tag)
        {
            var streams = fs.SimulationObjects.Values.Where(o => o is IMaterialStream && o.GraphicObject != null).ToList();
            if (!string.IsNullOrWhiteSpace(tag))
            {
                var s = streams.FirstOrDefault(o => string.Equals(o.GraphicObject.Tag, tag.Trim(), StringComparison.CurrentCultureIgnoreCase));
                if (s == null) throw new InvalidOperationException(L10n.T("The simulation doesn't have a material stream with the tag {0}.", tag.Trim()));
                return s.Name;
            }
            var first = streams.OrderBy(o => o.GraphicObject.Tag, StringComparer.CurrentCultureIgnoreCase).FirstOrDefault();
            if (first == null) throw new InvalidOperationException(L10n.T("The simulation doesn't have any material stream."));
            return first.Name;
        }

        /// <summary>Adds the compounds, a package and a stream with the composition at the given state. Returns the name of the stream.</summary>
        public static string AddFluid(IFlowsheet fs, IList<KeyValuePair<string, double>> comp, double pressure, double temperature)
        {
            var missing = new List<string>();
            foreach (var c in comp)
            {
                try { fs.AddCompound(c.Key); }
                catch { missing.Add(c.Key); }
            }
            if (missing.Count > 0) throw new InvalidOperationException(L10n.T("The compound database doesn't have these compounds: {0}.", string.Join(", ", missing)));
            IPropertyPackage pp = fs.PropertyPackages.Values.FirstOrDefault();
            if (pp == null) pp = fs.CreateAndAddPropertyPackage("Peng-Robinson (PR)");
            var tag = StreamTag;
            var n = 2;
            while (fs.SimulationObjects.Values.Any(o => o.GraphicObject != null && o.GraphicObject.Tag == tag)) tag = StreamTag + "-" + n++;
            var obj = fs.AddObject(ObjectType.MaterialStream, 100, 100, tag);
            var ms = (IMaterialStream)fs.SimulationObjects[obj.Name];
            ((ISimulationObject)ms).PropertyPackage = pp;
            // the order of the compounds in the stream is the order of the flowsheet's list
            var names = fs.SelectedCompounds.Keys.ToList();
            var x = new double[names.Count];
            foreach (var c in comp)
            {
                var i = names.FindIndex(k => string.Equals(k, c.Key, StringComparison.OrdinalIgnoreCase));
                if (i >= 0) x[i] += c.Value;
            }
            ms.SetOverallComposition(x);
            ms.SetPressure(pressure);
            ms.SetTemperature(temperature);
            ms.SetMassFlow(1.0);
            return obj.Name;
        }
    }
}
