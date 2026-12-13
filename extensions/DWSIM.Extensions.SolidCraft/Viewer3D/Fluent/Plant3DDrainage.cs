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
    /// The drainage of the plant (see <see cref="DrainageCalc"/>): a drain valve on each vessel, column, tank and pump and
    /// at the low points of the liquid lines, to the closed drain or to the oily water drain, and the storm water of the
    /// paved process area to the oil-water separator.
    /// </summary>
    public sealed class Plant3DDrainage
    {
        readonly Plant3D plant;

        internal Plant3DDrainage(Plant3D owner)
        {
            plant = owner;
        }

        /// <summary>The drainage of the plant as the flowsheet and its settings give it now.</summary>
        public DrainageBasis Basis() => DrainageCalc.Compute(plant.Flowsheet);

        /// <summary>The settings saved with the flowsheet (a copy: change it and give it to <see cref="Save"/>).</summary>
        public DrainageSettings Settings() => DrainageSettings.Load(plant.Flowsheet);

        public void Save(DrainageSettings settings) => DrainageSettings.Save(plant.Flowsheet, settings);

        /// <summary>The id of the drain point of a piece of equipment (its tag or name).</summary>
        public string PointOf(string obj)
        {
            foreach (var o in plant.Flowsheet.SimulationObjects.Values)
                if (o.Name == obj || o.GraphicObject?.Tag == obj) return "drain-" + o.Name;
            return "drain-" + obj;
        }

        /// <summary>Generates the drainage in the plant model, or takes it away.</summary>
        public void Generate(bool on = true)
        {
            var s = Settings();
            s.Generated = on;
            Save(s);
        }

        /// <summary>Sends the drain of a piece of equipment (its tag or name) to the "closed" or the "open" drain, or gives the choice back to DWSIM (null).</summary>
        public void SetRoute(string obj, string route)
        {
            var s = Settings();
            var wrong = s.Apply(new Newtonsoft.Json.Linq.JObject { ["op"] = "route", ["id"] = PointOf(obj), ["route"] = route });
            if (wrong != null) throw new System.ArgumentException(wrong);
            Save(s);
        }

        /// <summary>Leaves the drain of a piece of equipment (its tag or name) out, or brings it back.</summary>
        public void SetOff(string obj, bool off)
        {
            var s = Settings();
            s.ItemOf(PointOf(obj), true).Off = off;
            Save(s);
        }

        /// <summary>The design rain, mm/h.</summary>
        public void SetRain(double mmh)
        {
            var s = Settings();
            var wrong = s.Apply(new Newtonsoft.Json.Linq.JObject { ["op"] = "rain", ["mmh"] = mmh });
            if (wrong != null) throw new System.ArgumentException(wrong);
            Save(s);
        }
    }
}
