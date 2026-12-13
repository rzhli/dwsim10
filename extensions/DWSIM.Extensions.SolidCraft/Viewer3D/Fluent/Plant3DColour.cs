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

using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D.Fluent
{
    /// <summary>
    /// The colour mode of the 3D window (see <see cref="ColourSettings"/>): the lines in the colour of a process variable
    /// of their stream and, for temperature and pressure, the equipment in the colour of its operating conditions. The
    /// mode is saved with the flowsheet; an open window takes each change at once.
    /// </summary>
    public sealed class Plant3DColour
    {
        readonly Plant3D plant;

        internal Plant3DColour(Plant3D owner)
        {
            plant = owner;
        }

        /// <summary>The mode saved with the flowsheet (a copy).</summary>
        public ColourSettings Settings() => ColourSettings.Load(plant.Flowsheet);

        /// <summary>
        /// Colours the plant by "temperature", "pressure", "vaporFraction", "massFlow", "velocity", "density" or "fraction"
        /// (see <see cref="ByFraction"/>), with the scale over the range of the plant.
        /// </summary>
        public Plant3DColour By(string variable)
        {
            Edit("variable", variable);
            return this;
        }

        /// <summary>Colours the lines by the fraction of a compound, on a "mole" or "mass" basis.</summary>
        public Plant3DColour ByFraction(string compound, string basis = "mole")
        {
            Edit("variable", "fraction");
            Edit("compound", compound);
            Edit("basis", basis);
            return this;
        }

        /// <summary>The ends of the scale in SI units (K, Pa, kg/s, m/s, kg/m³ or a fraction); null for the range of the plant.</summary>
        public Plant3DColour Range(double? min, double? max)
        {
            plant.Send(SceneProtocol.ColourEdit, new JObject { ["op"] = "range", ["min"] = min, ["max"] = max });
            return this;
        }

        /// <summary>A logarithmic scale (flows start on one).</summary>
        public Plant3DColour Log(bool on = true)
        {
            plant.Send(SceneProtocol.ColourEdit, new JObject { ["op"] = "log", ["value"] = on });
            return this;
        }

        /// <summary>The lines and the equipment take their own colours again.</summary>
        public void Off() => Edit("variable", "");

        /// <summary>
        /// The value of the mode's variable on each line, SI, by the tag of its stream: what the window colours. Empty when
        /// the mode is off.
        /// </summary>
        public IDictionary<string, double> Values()
        {
            var s = Settings();
            var result = new Dictionary<string, double>();
            if (!s.On) return result;
            string key;
            switch (s.Variable)
            {
                case "temperature": key = "t"; break;
                case "pressure": key = "p"; break;
                case "vaporFraction": key = "vf"; break;
                case "massFlow": key = "m"; break;
                case "velocity": key = "v"; break;
                case "density": key = "rho"; break;
                default: key = "x"; break;
            }
            // the scene the window shows (its pipes give the velocity), else one built now
            var scene = plant.Link.Scene ?? SceneBuilder.FromModel(SceneBuilder.Model(plant.Flowsheet), plant.Flowsheet);
            var values = SceneBuilder.Values(plant.Flowsheet, scene);
            foreach (var p in ((JObject)values["lines"]).Properties())
            {
                var num = p.Value["num"] as JObject;
                if (num?[key] == null) continue;
                result[plant.TagOf(p.Name)] = (double)num[key];
            }
            return result;
        }

        void Edit(string op, string value) => plant.Send(SceneProtocol.ColourEdit, new JObject { ["op"] = op, ["value"] = value });
    }
}
