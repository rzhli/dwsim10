//    Adding a compound to a flowsheet and taking it out again, with its streams.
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

using System.Collections.Generic;
using System.Linq;
using DWSIM.Interfaces;
using DWSIM.Thermodynamics.BaseClasses;
using DWSIM.Thermodynamics.PropertyPackages;
using DWSIM.Thermodynamics.Streams;

namespace DWSIM.Automation.DynamicRunner.Wizards
{
    /// <summary>
    /// Adds a compound to a flowsheet and takes it out again. The streams that the flowsheet already has (a drawing
    /// imported by SolidCraft, for example) get the compound too, and lose it with what it carried.
    /// </summary>
    public static class FlowsheetCompounds
    {
        public static void Add(IFlowsheet flowsheet, ICompoundConstantProperties compound)
        {
            if (flowsheet.SelectedCompounds.ContainsKey(compound.Name)) return;
            flowsheet.AddCompound(compound.Name);
            AddToStreams(flowsheet, compound);
        }

        /// <summary>Adds the compound to the phases of every material stream that doesn't have it yet.</summary>
        public static void AddToStreams(IFlowsheet flowsheet, ICompoundConstantProperties compound)
        {
            foreach (var stream in Streams(flowsheet))
            {
                foreach (var phase in stream.Phases.Values)
                {
                    if (phase.Compounds.ContainsKey(compound.Name)) continue;
                    // created by its type, because the compound class also implements the CAPE-OPEN interfaces
                    var c = (ICompound)System.Activator.CreateInstance(typeof(Compound), compound.Name, "");
                    c.ConstantProperties = compound;
                    phase.Compounds.Add(compound.Name, c);
                }
            }
        }

        /// <summary>
        /// Removes the compound, takes what it carried out of the flows of the streams, and normalizes what is left.
        /// </summary>
        public static void Remove(IFlowsheet flowsheet, ICompoundConstantProperties compound)
        {
            if (!flowsheet.SelectedCompounds.ContainsKey(compound.Name)) return;

            // IFlowsheet.SelectedCompounds may hand back a sorted copy, so the compound leaves through the options
            if (flowsheet.FlowsheetOptions is DWSIM.SharedClasses.DWSIM.Flowsheet.FlowsheetVariables options)
            {
                options.SelectedComponents.Remove(compound.Name);
                if (options.NotSelectedComponents != null && !options.NotSelectedComponents.ContainsKey(compound.Name))
                    options.NotSelectedComponents.Add(compound.Name, compound);
            }
            else
            {
                flowsheet.SelectedCompounds.Remove(compound.Name);
            }

            foreach (var stream in Streams(flowsheet))
            {
                var overall = stream.Phases[0];
                if (!overall.Compounds.ContainsKey(compound.Name)) continue;
                var comp = overall.Compounds[compound.Name];
                if (overall.Properties.massflow.HasValue) overall.Properties.massflow -= comp.MassFlow.GetValueOrDefault();
                if (overall.Properties.molarflow.HasValue) overall.Properties.molarflow -= comp.MolarFlow.GetValueOrDefault();
                if (overall.Properties.volumetric_flow.HasValue) overall.Properties.volumetric_flow -= comp.VolumetricFlow.GetValueOrDefault();
                foreach (var phase in stream.Phases.Values) phase.Compounds.Remove(compound.Name);
                stream.ClearCalculatedProps();
                stream.NormalizeOverallMoleComposition();
                stream.NormalizeOverallMassComposition();
                stream.Calculated = false;
                if (stream.GraphicObject != null) stream.GraphicObject.Calculated = false;
            }

            foreach (var pp in flowsheet.PropertyPackages.Values.OfType<PropertyPackage>())
                if (pp.ForcedSolids.Contains(compound.Name)) pp.ForcedSolids.Remove(compound.Name);
        }

        private static List<MaterialStream> Streams(IFlowsheet flowsheet) =>
            flowsheet.SimulationObjects.Values.OfType<MaterialStream>().ToList();
    }
}
