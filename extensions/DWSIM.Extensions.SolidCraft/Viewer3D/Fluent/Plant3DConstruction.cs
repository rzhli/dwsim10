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
using System.Linq;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D.Fluent
{
    /// <summary>
    /// The construction sequence (4D) of the plant (see <see cref="ConstructionSchedule"/>): the stages over the
    /// construction period, the days of each equipment and line, and the cost by date when the flowsheet has a TEA analysis.
    /// </summary>
    public sealed class Plant3DConstruction
    {
        readonly Plant3D plant;

        internal Plant3DConstruction(Plant3D owner)
        {
            plant = owner;
        }

        public ConstructionSettings Settings() => ConstructionSettings.Load(plant.Flowsheet);

        public void Save(ConstructionSettings settings) => ConstructionSettings.Save(plant.Flowsheet, settings);

        /// <summary>The sequence as it stands: the dates, the stages, the items and the cost.</summary>
        public ConstructionPlan Plan() => ConstructionSchedule.Plan(plant.Flowsheet, SceneBuilder.Model(plant.Flowsheet));

        Plant3DConstruction Apply(JObject change)
        {
            var s = Settings();
            var wrong = ConstructionSchedule.Apply(s, change);
            if (wrong != null) throw new Plant3DException(wrong);
            Save(s);
            return this;
        }

        /// <summary>The first day of the construction; null takes the first day of the next month.</summary>
        public Plant3DConstruction Start(DateTime? date) => Apply(new JObject { ["op"] = "start", ["value"] = date?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) ?? "" });

        /// <summary>The length of the construction, months; 0 takes the TEA's period, else 24 months.</summary>
        public Plant3DConstruction Months(double months) => Apply(new JObject { ["op"] = "months", ["value"] = months });

        /// <summary>
        /// Changes an item (its tag, or its id in the plan): the stage (site, structures, equipment, piping, insulation,
        /// commissioning), the start in days from the start of the construction and the length in days; null keeps what it has.
        /// </summary>
        public Plant3DConstruction Item(string tagOrId, string stage = null, double? startDay = null, double? days = null)
        {
            var change = new JObject { ["op"] = "item", ["id"] = IdOf(tagOrId) };
            if (stage != null) change["stage"] = stage;
            if (startDay != null) change["start"] = startDay.Value;
            if (days != null) change["days"] = days.Value;
            return Apply(change);
        }

        /// <summary>Sets the span of a stage as shares of the construction period, from 0 to 1.</summary>
        public Plant3DConstruction Stage(string key, double start, double end) => Apply(new JObject { ["op"] = "stage", ["key"] = key, ["start"] = start, ["end"] = end });

        /// <summary>Gives an item back to DWSIM's dates; without an item, the whole sequence goes back to DWSIM's.</summary>
        public Plant3DConstruction Reset(string tagOrId = null)
        {
            var change = new JObject { ["op"] = "reset" };
            if (tagOrId != null) change["id"] = IdOf(tagOrId);
            return Apply(change);
        }

        string IdOf(string tagOrId)
        {
            if (string.IsNullOrEmpty(tagOrId)) throw new Plant3DException("give the tag of the item");
            var t = Plan().Tasks.FirstOrDefault(x => x.Id == tagOrId) ?? Plan().Tasks.FirstOrDefault(x => string.Equals(x.Tag, tagOrId, StringComparison.OrdinalIgnoreCase));
            if (t == null) throw new Plant3DException("the construction sequence doesn't have the item " + tagOrId);
            return t.Id;
        }
    }
}
