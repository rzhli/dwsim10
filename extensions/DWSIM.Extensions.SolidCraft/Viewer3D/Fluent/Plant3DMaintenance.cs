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

namespace DWSIM.Extensions.SolidCraft.Viewer3D.Fluent
{
    /// <summary>
    /// The maintenance of the plant (see <see cref="MaintenanceLayout"/>): the spaces kept free to pull out bundles, take
    /// out rotors, lower internals and catalyst, withdraw filter elements and lift large valves, and what blocks them.
    /// </summary>
    public sealed class Plant3DMaintenance
    {
        readonly Plant3D plant;

        internal Plant3DMaintenance(Plant3D owner)
        {
            plant = owner;
        }

        public MaintenanceSettings Settings() => MaintenanceSettings.Load(plant.Flowsheet);

        public void Save(MaintenanceSettings settings) => MaintenanceSettings.Save(plant.Flowsheet, settings);

        /// <summary>The envelopes of the plant, with the things that block each one.</summary>
        public List<MaintenanceEnvelope> Envelopes() => MaintenanceLayout.Find(SceneBuilder.Model(plant.Flowsheet), plant.Flowsheet);

        /// <summary>The laydown areas: the user's, and the ones DWSIM proposes beside each group of equipment.</summary>
        public List<Laydown> Laydowns()
        {
            var model = SceneBuilder.Model(plant.Flowsheet);
            var grid = GroundGrid.Build(model, plant.Flowsheet);
            return MaintenanceAccess.Laydowns(model, plant.Flowsheet, MaintenanceLayout.Find(model, plant.Flowsheet), grid, Settings());
        }

        /// <summary>Whether a vehicle reaches each drop zone, bundle and laydown area from a road of the site, and the length of the way.</summary>
        public List<Reach> Access()
        {
            var model = SceneBuilder.Model(plant.Flowsheet);
            var grid = GroundGrid.Build(model, plant.Flowsheet);
            var env = MaintenanceLayout.Find(model, plant.Flowsheet);
            return MaintenanceAccess.Check(grid, env, MaintenanceAccess.Laydowns(model, plant.Flowsheet, env, grid, Settings()));
        }

        /// <summary>The crane pads of the heavy lifts, with their radius, their access and what blocks the hook's way.</summary>
        public List<CranePad> CranePads()
        {
            var model = SceneBuilder.Model(plant.Flowsheet);
            var grid = GroundGrid.Build(model, plant.Flowsheet);
            return CraneLift.Pads(model, plant.Flowsheet, MaintenanceLayout.Find(model, plant.Flowsheet), grid, Settings());
        }

        /// <summary>Puts a crane pad (its id from <see cref="CranePads"/>) with its centre at (x, y), m; null gives it back to DWSIM.</summary>
        public Plant3DMaintenance PlacePad(string id, double? x, double? y)
        {
            var s = Settings();
            if (x == null || y == null) s.Pads.Remove(id);
            else s.Pads[id] = new[] { x.Value * 1000, y.Value * 1000 };
            Save(s);
            return this;
        }

        /// <summary>Puts a laydown area (its id from <see cref="Laydowns"/>) at a box on the plan, m; null gives it back to DWSIM.</summary>
        public Plant3DMaintenance PlaceLaydown(string id, double[] boxM)
        {
            var s = Settings();
            if (boxM == null) s.Laydowns.Remove(id);
            else s.Laydowns[id] = new[] { boxM[0] * 1000, boxM[1] * 1000, boxM[2] * 1000, boxM[3] * 1000 };
            Save(s);
            return this;
        }

        /// <summary>The id of an envelope of an item (its tag or name) and kind ("bundle", "rotor", "drop", ...).</summary>
        public string IdOf(string tag, string kind) => "mnt-" + kind + "-" + plant.IdOf(tag);

        /// <summary>Turns an envelope to the other side of its item, or back.</summary>
        public Plant3DMaintenance Flip(string envelopeId, bool flipped = true)
        {
            var s = Settings();
            s.Of(envelopeId, true).Flip = flipped;
            Save(s);
            return this;
        }

        /// <summary>Leaves an envelope out of the plant (the team handles that job another way), or brings it back.</summary>
        public Plant3DMaintenance Off(string envelopeId, bool off = true)
        {
            var s = Settings();
            s.Of(envelopeId, true).Off = off;
            Save(s);
            return this;
        }
    }
}
