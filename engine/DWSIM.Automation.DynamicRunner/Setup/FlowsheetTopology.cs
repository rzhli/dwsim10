//    Copyright 2026 Daniel Wagner Oliveira de Medeiros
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
using DWSIM.Interfaces.Enums.GraphicObjects;
using DWSIM.Thermodynamics.Streams;
using DWSIM.UnitOperations.UnitOperations;

namespace DWSIM.Automation.DynamicRunner.Setup
{
    /// <summary>How the objects of a flowsheet connect: the streams on the ports of a unit, and the units on the ends of a stream.</summary>
    internal static class FlowsheetTopology
    {
        /// <summary>How many units a search walks through, past heaters, coolers and pipes, before it gives up.</summary>
        internal const int MaxHops = 4;

        internal static string Tag(ISimulationObject obj) => obj?.GraphicObject != null ? obj.GraphicObject.Tag : obj?.Name ?? "";

        private static readonly WizardColumn FourDigits = new WizardColumn { Digits = 4 };

        /// <summary>A number rounded to four significant digits, as the tables of the Dynamics wizard show it.</summary>
        internal static string Round(double value) =>
            double.IsNaN(value) || double.IsInfinity(value) ? value.ToString(CultureInfo.InvariantCulture) : FourDigits.FormatNumber(value);

        /// <summary>A value with the unit that the flowsheet shows for its kind, such as "7.247 bar".</summary>
        internal static string Show(IFlowsheet flowsheet, DWSIM.Interfaces.Enums.UnitOfMeasure kind, double si)
        {
            string unit = "";
            var v = si;
            try
            {
                unit = flowsheet?.FlowsheetOptions.SelectedUnitSystem.GetCurrentUnits(kind) ?? "";
                if (unit != "") v = DWSIM.SharedClasses.SystemsOfUnits.Converter.ConvertFromSI(unit, si);
            }
            catch { unit = ""; v = si; }
            // L10n: a value with its unit, such as "2.5 m".
            return unit == "" ? Round(v) : DWSIM.Localization.L10n.T("{0} {1}", Round(v), unit);
        }

        internal static ISimulationObject Get(IFlowsheet flowsheet, string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            return flowsheet.SimulationObjects.TryGetValue(name, out var obj) ? obj : null;
        }

        /// <summary>The material stream on an inlet port of a unit, or null.</summary>
        internal static MaterialStream InletStream(IFlowsheet flowsheet, ISimulationObject unit, int port)
        {
            var g = unit?.GraphicObject;
            if (g == null || port < 0 || port >= g.InputConnectors.Count) return null;
            var c = g.InputConnectors[port];
            if (!c.IsAttached || c.AttachedConnector?.AttachedFrom == null) return null;
            return Get(flowsheet, c.AttachedConnector.AttachedFrom.Name) as MaterialStream;
        }

        /// <summary>The material stream on an outlet port of a unit, or null.</summary>
        internal static MaterialStream OutletStream(IFlowsheet flowsheet, ISimulationObject unit, int port)
        {
            var g = unit?.GraphicObject;
            if (g == null || port < 0 || port >= g.OutputConnectors.Count) return null;
            var c = g.OutputConnectors[port];
            if (!c.IsAttached || c.AttachedConnector?.AttachedTo == null) return null;
            return Get(flowsheet, c.AttachedConnector.AttachedTo.Name) as MaterialStream;
        }

        /// <summary>The unit a stream leaves, or null for a feed.</summary>
        internal static ISimulationObject Source(IFlowsheet flowsheet, ISimulationObject stream)
        {
            var c = stream?.GraphicObject?.InputConnectors.FirstOrDefault(x => x.IsAttached);
            return c?.AttachedConnector?.AttachedFrom == null ? null : Get(flowsheet, c.AttachedConnector.AttachedFrom.Name);
        }

        /// <summary>The unit a stream enters, or null for a product.</summary>
        internal static ISimulationObject Sink(IFlowsheet flowsheet, ISimulationObject stream)
        {
            var c = stream?.GraphicObject?.OutputConnectors.FirstOrDefault(x => x.IsAttached);
            return c?.AttachedConnector?.AttachedTo == null ? null : Get(flowsheet, c.AttachedConnector.AttachedTo.Name);
        }

        /// <summary>True for a stream that nothing feeds, and that enters a unit.</summary>
        internal static bool IsFeed(ISimulationObject stream)
        {
            var g = stream?.GraphicObject;
            return g != null && !g.InputConnectors.Any(c => c.IsAttached) && g.OutputConnectors.Any(c => c.IsAttached);
        }

        /// <summary>True for a stream that a unit feeds, and that doesn't enter any unit.</summary>
        internal static bool IsProduct(ISimulationObject stream)
        {
            var g = stream?.GraphicObject;
            return g != null && g.InputConnectors.Any(c => c.IsAttached) && !g.OutputConnectors.Any(c => c.IsAttached);
        }

        /// <summary>The outlet port of a unit that a stream leaves through, or -1.</summary>
        internal static int OutletPortOf(ISimulationObject unit, ISimulationObject stream)
        {
            var g = unit?.GraphicObject;
            if (g == null || stream == null) return -1;
            for (int i = 0; i < g.OutputConnectors.Count; i++)
            {
                var c = g.OutputConnectors[i];
                if (c.IsAttached && c.AttachedConnector?.AttachedTo?.Name == stream.Name) return i;
            }
            return -1;
        }

        /// <summary>A unit with one material inlet and one material outlet that the flow just passes through: a heater, a cooler or a pipe.</summary>
        internal static bool IsPassThrough(ISimulationObject unit)
        {
            var type = unit?.GraphicObject?.ObjectType;
            return type == ObjectType.Heater || type == ObjectType.Cooler || type == ObjectType.Pipe;
        }

        /// <summary>True for a unit that holds liquid with a level: a separator vessel or a tank.</summary>
        internal static bool IsHoldup(ISimulationObject unit) => unit is Vessel || unit is Tank;

        /// <summary>
        /// The first valve a stream reaches, walking downstream past heaters, coolers and pipes, or null. A vessel
        /// that drains through a cooler and then a valve still has its level moved by that valve.
        /// </summary>
        internal static Valve FirstValveDownstream(IFlowsheet flowsheet, ISimulationObject stream)
        {
            var current = stream;
            for (int hop = 0; hop < MaxHops && current != null; hop++)
            {
                var sink = Sink(flowsheet, current);
                if (sink == null) return null;
                if (sink is Valve valve) return valve;
                if (!IsPassThrough(sink)) return null;
                current = OutletStream(flowsheet, sink, 0);
            }
            return null;
        }

        /// <summary>
        /// The separator or tank a stream comes from, walking upstream past heaters, coolers and pipes, with the
        /// outlet port it leaves through; null when the stream doesn't come from one.
        /// </summary>
        internal static ISimulationObject HoldupUpstream(IFlowsheet flowsheet, ISimulationObject stream, out int port)
        {
            port = -1;
            var current = stream;
            for (int hop = 0; hop < MaxHops && current != null; hop++)
            {
                var source = Source(flowsheet, current);
                if (source == null) return null;
                if (IsHoldup(source))
                {
                    port = OutletPortOf(source, current);
                    return source;
                }
                if (!IsPassThrough(source)) return null;
                current = InletStream(flowsheet, source, 0);
            }
            return null;
        }

        /// <summary>A tag that no other object of the flowsheet has: the wanted one, or the wanted one with -2, -3...</summary>
        internal static string UniqueTag(IFlowsheet flowsheet, string wanted) => UniqueTag(flowsheet, null, wanted);

        /// <summary>A tag that neither the flowsheet nor the given list uses yet: the wanted one, or the wanted one with a number.</summary>
        internal static string UniqueTag(IFlowsheet flowsheet, IEnumerable<string> alsoTaken, string wanted)
        {
            var taken = new HashSet<string>(flowsheet.SimulationObjects.Values
                .Where(o => o.GraphicObject != null)
                .Select(o => o.GraphicObject.Tag));
            if (alsoTaken != null) taken.UnionWith(alsoTaken.Where(t => t != null));
            if (!taken.Contains(wanted)) return wanted;
            for (var i = 2; i < 1000; i++)
            {
                var candidate = wanted + "-" + i.ToString(CultureInfo.InvariantCulture);
                if (!taken.Contains(candidate)) return candidate;
            }
            return wanted + "-" + Guid.NewGuid().ToString("N").Substring(0, 4);
        }

        internal static double Safe(Func<double> read)
        {
            try
            {
                var v = read();
                return double.IsNaN(v) || double.IsInfinity(v) ? 0.0 : v;
            }
            catch { return 0.0; }
        }

        /// <summary>The molar fraction of vapour of a stream, between 0 and 1.</summary>
        internal static double VapourFraction(IMaterialStream stream) =>
            Math.Max(0.0, Math.Min(1.0, Safe(() => stream.Phases[2].Properties.molarfraction.GetValueOrDefault())));
    }
}
