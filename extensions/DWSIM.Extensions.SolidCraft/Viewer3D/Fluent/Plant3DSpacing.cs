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
    /// The spacing check of the plant (see <see cref="SpacingCheck"/>): the minimum distances between classes of equipment
    /// and of the site, the class of each item, and the pairs that stand too close.
    /// </summary>
    public sealed class Plant3DSpacing
    {
        readonly Plant3D plant;

        internal Plant3DSpacing(Plant3D owner)
        {
            plant = owner;
        }

        /// <summary>The table saved with the flowsheet (a copy: change it and give it to <see cref="Save"/>).</summary>
        public SpacingTable Table() => SpacingTable.Load(plant.Flowsheet);

        public void Save(SpacingTable table) => SpacingTable.Save(plant.Flowsheet, table);

        /// <summary>The distance between two classes, m (null gives it back to DWSIM's default).</summary>
        public Plant3DSpacing Distance(string classA, string classB, double? metres)
        {
            var t = Table();
            t.Set(classA, classB, metres);
            Save(t);
            return this;
        }

        /// <summary>The class of an item (its tag or name), one of <see cref="SpacingTable.Classes"/>; "" leaves it out of the check, null gives it DWSIM's class.</summary>
        public Plant3DSpacing Class(string tag, string cls)
        {
            var id = plant.IdOf(tag);
            var t = Table();
            if (cls == null) t.ItemClasses.Remove(id);
            else
            {
                if (cls != "" && System.Array.IndexOf(SpacingTable.Classes, cls) < 0) throw new Plant3DException("the spacing table doesn't have the class '" + cls + "'");
                t.ItemClasses[id] = cls;
            }
            Save(t);
            return this;
        }

        /// <summary>The pairs closer than the table allows, the tightest first.</summary>
        public List<SpacingViolation> Check() => SpacingCheck.Find(SceneBuilder.Model(plant.Flowsheet), plant.Flowsheet);

        /// <summary>The table as CSV, and a table taken from CSV (the cells that differ from DWSIM's defaults become the user's).</summary>
        public string ExportCsv() => Table().ExportCsv();

        public void ImportCsv(string csv)
        {
            var t = Table();
            var wrong = t.ImportCsv(csv);
            if (wrong != null) throw new Plant3DException(wrong);
            Save(t);
        }
    }
}
