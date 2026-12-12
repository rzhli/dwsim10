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
using System.Linq;
using DWSIM.Interfaces;
using DWSIM.Localization;
using DWSIM.Thermodynamics.Streams;
using DynEnums = DWSIM.Interfaces.Enums.Dynamics;

namespace DWSIM.Automation.DynamicRunner.Setup
{
    /// <summary>Where a material stream sits in the pressure-flow network.</summary>
    public enum StreamRole
    {
        /// <summary>Nothing feeds the stream, and it enters a unit.</summary>
        Feed,
        /// <summary>A unit feeds the stream, and it doesn't enter any unit.</summary>
        Product,
        /// <summary>The stream connects two units.</summary>
        Interior,
    }

    /// <summary>
    /// The dynamic specification of one material stream: whether the dynamic model holds its pressure or its flow.
    /// The other variable is the one the network calculates.
    /// </summary>
    public sealed class StreamSpecDesign
    {
        public MaterialStream Stream { get; internal set; }
        public string Tag { get; internal set; }
        public StreamRole Role { get; internal set; }
        /// <summary>The specification the stream has now.</summary>
        public DynEnums.DynamicsSpecType Current { get; internal set; }
        /// <summary>The specification of the design.</summary>
        public DynEnums.DynamicsSpecType Spec { get; set; }
        /// <summary>The pressure of the stream, in Pa: the converged one, or the one the valve design gives a product.</summary>
        public double Pressure { get; set; }
        /// <summary>The mass flow of the stream, in kg/s.</summary>
        public double MassFlow { get; internal set; }
        /// <summary>The tag of the unit that calculates the variable the stream doesn't hold, or an empty text.</summary>
        public string SetBy { get; internal set; } = "";
        public bool NeedsChange => Spec != Current;
        /// <summary>Why the design wants this specification, in sentences.</summary>
        public string Reason { get; internal set; } = "";
    }

    /// <summary>
    /// Proposes the dynamic specifications of the material streams. A feed holds its flow, and the unit it enters
    /// calculates its pressure. A product holds its pressure, and the unit it leaves calculates its flow. An interior
    /// stream holds its pressure, which is what every stream has by default, because two units that both calculate a
    /// pressure from the flows can't agree on a stream that holds its flow.
    /// </summary>
    public static class BoundaryStreams
    {
        /// <summary>The material streams that are connected on at least one side, with the specification each should have. Nothing changes on the flowsheet.</summary>
        public static List<StreamSpecDesign> Propose(IFlowsheet flowsheet)
        {
            var designs = new List<StreamSpecDesign>();
            foreach (var obj in flowsheet.SimulationObjects.Values)
            {
                if (!(obj is MaterialStream stream)) continue;
                var g = obj.GraphicObject;
                if (g == null || !g.Active) continue;
                var hasSource = g.InputConnectors.Any(c => c.IsAttached);
                var hasSink = g.OutputConnectors.Any(c => c.IsAttached);
                if (!hasSource && !hasSink) continue;

                var d = new StreamSpecDesign
                {
                    Stream = stream,
                    Tag = g.Tag,
                    Role = !hasSource ? StreamRole.Feed : !hasSink ? StreamRole.Product : StreamRole.Interior,
                    Current = obj.DynamicsSpec,
                    Pressure = FlowsheetTopology.Safe(stream.GetPressure),
                    MassFlow = FlowsheetTopology.Safe(stream.GetMassFlow),
                };
                var source = FlowsheetTopology.Source(flowsheet, obj);
                var sink = FlowsheetTopology.Sink(flowsheet, obj);
                switch (d.Role)
                {
                    case StreamRole.Feed:
                        d.Spec = DynEnums.DynamicsSpecType.Flow;
                        d.SetBy = FlowsheetTopology.Tag(sink);
                        d.Reason = d.NeedsChange
                            ? L10n.T("This is a feed, so it holds its flow, and {0} calculates its pressure.", d.SetBy)
                            : L10n.T("This feed holds its flow, and {0} calculates its pressure.", d.SetBy);
                        break;
                    case StreamRole.Product:
                        d.Spec = DynEnums.DynamicsSpecType.Pressure;
                        d.SetBy = FlowsheetTopology.Tag(source);
                        d.Reason = d.NeedsChange
                            ? L10n.T("This is a product, so it holds its pressure, and {0} calculates its flow.", d.SetBy)
                            : L10n.T("This product holds its pressure, and {0} calculates its flow.", d.SetBy);
                        break;
                    default:
                        d.Spec = DynEnums.DynamicsSpecType.Pressure;
                        d.Reason = d.NeedsChange
                            ? L10n.T("This stream connects {0} and {1}. If it holds its flow, the two units can't both calculate the pressure from it, so it should hold its pressure.",
                                FlowsheetTopology.Tag(source), FlowsheetTopology.Tag(sink))
                            : L10n.T("This stream connects {0} and {1}, and the network calculates its flow.",
                                FlowsheetTopology.Tag(source), FlowsheetTopology.Tag(sink));
                        break;
                }
                designs.Add(d);
            }
            return designs
                .OrderBy(d => (int)d.Role)
                .ThenBy(d => d.Tag, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// The pressure each feed and each product takes from the valve design: a product that leaves a valve, or that
        /// gets a new valve, takes the outlet pressure of the valve's design, and a feed that enters a valve takes its
        /// inlet pressure. When <paramref name="applies"/> leaves a valve out, the stream keeps its present pressure.
        /// </summary>
        public static void TakePressuresFromValves(IEnumerable<StreamSpecDesign> streams, IEnumerable<ValveDesign> valves, Func<ValveDesign, bool> applies = null)
        {
            // a valve that the wizard inserts goes on the product stream itself, and the product leaves it at its outlet pressure
            var chosen = valves.Where(v => applies == null || applies(v)).ToList();
            var byProduct = chosen
                .Select(v => (Valve: v, Stream: v.IsNew ? v.Inlet : v.Outlet))
                .Where(x => x.Stream != null)
                .GroupBy(x => x.Stream.Name)
                .ToDictionary(g => g.Key, g => g.First().Valve);
            var byFeed = chosen
                .Where(v => !v.IsNew && v.Inlet != null && v.FreeSide == ValveFreeSide.Inlet)
                .GroupBy(v => v.Inlet.Name)
                .ToDictionary(g => g.Key, g => g.First());
            foreach (var s in streams)
            {
                if (s.Role == StreamRole.Product && byProduct.TryGetValue(s.Stream.Name, out var p) && p.P2 > 0.0) s.Pressure = p.P2;
                else if (s.Role == StreamRole.Feed && byFeed.TryGetValue(s.Stream.Name, out var f) && f.P1 > 0.0) s.Pressure = f.P1;
                else if (s.Role != StreamRole.Interior) s.Pressure = FlowsheetTopology.Safe(s.Stream.GetPressure);
            }
        }

        /// <summary>Gives the stream the specification of the design.</summary>
        public static void Apply(StreamSpecDesign d)
        {
            d.Stream.DynamicsSpec = d.Spec;
        }
    }
}
