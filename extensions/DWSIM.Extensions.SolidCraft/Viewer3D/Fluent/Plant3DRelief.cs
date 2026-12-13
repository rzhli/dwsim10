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

namespace DWSIM.Extensions.SolidCraft.Viewer3D.Fluent
{
    /// <summary>
    /// The relief of the plant (see <see cref="ReliefCalc"/>): a pressure relief valve on each vessel, drum, column and
    /// pressurized tank, with its design pressure, its loads, its orifice and its line, and the flare the plant needs.
    /// </summary>
    public sealed class Plant3DRelief
    {
        readonly Plant3D plant;

        internal Plant3DRelief(Plant3D owner)
        {
            plant = owner;
        }

        /// <summary>The relief of the plant as the flowsheet and its settings give it now.</summary>
        public ReliefBasis Basis() => ReliefCalc.Compute(plant.Flowsheet);

        /// <summary>The settings saved with the flowsheet (a copy: change it and give it to <see cref="Save"/>).</summary>
        public ReliefSettings Settings() => ReliefSettings.Load(plant.Flowsheet);

        public void Save(ReliefSettings settings) => ReliefSettings.Save(plant.Flowsheet, settings);

        /// <summary>The name of the flowsheet object a tag or a name stands for.</summary>
        string NameOf(string obj)
        {
            foreach (var o in plant.Flowsheet.SimulationObjects.Values)
                if (o.Name == obj || o.GraphicObject?.Tag == obj) return o.Name;
            return obj;
        }

        /// <summary>Types the design pressure of a piece of equipment (its tag or name; Pa absolute), or takes DWSIM's back (NaN).</summary>
        public void SetDesignPressure(string obj, double pa)
        {
            var s = Settings();
            s.ItemOf(NameOf(obj), true).DesignPa = pa;
            Save(s);
        }

        /// <summary>Generates the relief system in the plant model (valves, lines, knock-out drum, flare, vents), or takes it away.</summary>
        public void Generate(bool on = true)
        {
            var s = Settings();
            s.Generated = on;
            Save(s);
        }

        /// <summary>Moves the flare to a place of the plant (x, y, m), or gives it back to DWSIM (null).</summary>
        public void MoveFlare(double[] at)
        {
            var s = Settings();
            s.FlareAt = at == null ? null : new[] { at[0] * 1000, at[1] * 1000 };
            Save(s);
        }

        /// <summary>Leaves a piece of equipment (its tag or name) out of the relief, or brings it back.</summary>
        public void SetOff(string obj, bool off)
        {
            var s = Settings();
            s.ItemOf(NameOf(obj), true).Off = off;
            Save(s);
        }
    }
}
