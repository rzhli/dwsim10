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

namespace DWSIM.Extensions.SolidCraft.Viewer3D.Fluent
{
    /// <summary>
    /// The crew of the plant (see <see cref="CrewSettings"/>): the people, by name, that the rounds and the inspections of
    /// the DWSIM 3D window send out. The crew is saved with the flowsheet.
    /// </summary>
    public sealed class Plant3DCrew
    {
        readonly Plant3D plant;

        internal Plant3DCrew(Plant3D owner)
        {
            plant = owner;
        }

        /// <summary>The members of the crew (a copy: change them through the methods of this class).</summary>
        public IReadOnlyList<CrewMember> Members => CrewSettings.Load(plant.Flowsheet).Members;

        /// <summary>The member with an id or a name (case ignored), or null.</summary>
        public CrewMember Find(string idOrName) => CrewSettings.Load(plant.Flowsheet).Find(idOrName);

        /// <summary>Adds a member: a role ("operator", "mechanic" or "engineer"), a character ("operator-a" to "operator-d", or "" for any) and a colour of coverall ("" for one of the role's).</summary>
        public CrewMember Add(string name, string role = "operator", string model = "", string cloth = "")
        {
            var s = CrewSettings.Load(plant.Flowsheet);
            var m = s.Add(name, role, model, cloth);
            CrewSettings.Save(plant.Flowsheet, s);
            return m;
        }

        public Plant3DCrew Rename(string idOrName, string name) => Change(idOrName, m => m.Name = (name ?? "").Trim());

        public Plant3DCrew SetRole(string idOrName, string role) => Change(idOrName, m => m.Role = role);

        public Plant3DCrew SetModel(string idOrName, string model) => Change(idOrName, m => m.Model = model ?? "");

        public Plant3DCrew SetCloth(string idOrName, string cloth) => Change(idOrName, m => m.Cloth = cloth ?? "");

        /// <summary>Takes a member away.</summary>
        public Plant3DCrew Remove(string idOrName)
        {
            var s = CrewSettings.Load(plant.Flowsheet);
            var m = s.Find(idOrName) ?? throw new Plant3DException("the crew doesn't have " + idOrName);
            s.Members.Remove(m);
            CrewSettings.Save(plant.Flowsheet, s);
            return this;
        }

        /// <summary>Gives the flowsheet the crew it starts with again (the four characters of the window).</summary>
        public Plant3DCrew Reset()
        {
            CrewSettings.Save(plant.Flowsheet, null);
            return this;
        }

        /// <summary>
        /// Sends a member of the crew (id or name) on an inspection of units (tags or ids; all the units when none are
        /// given) and gives the report, which is also saved with the flowsheet. With the 3D window open, the person walks it
        /// there and the call waits until the person is back in (at most <paramref name="timeoutSeconds"/>); without the
        /// window, or with <paramref name="walk"/> false, DWSIM works out the way, the time and the notes at once.
        /// </summary>
        public InspectionReport Inspect(string member, IEnumerable<string> units = null, bool? walk = null, int timeoutSeconds = 900)
        {
            var fs = plant.Flowsheet;
            var who = CrewSettings.Load(fs).Find(member) ?? throw new Plant3DException("the crew doesn't have " + member);
            var ids = (units ?? Enumerable.Empty<string>()).Select(plant.IdOf).ToList();
            InspectionReport report;
            if (plant.IsOpen && walk != false)
            {
                var id = "insp-" + System.DateTime.UtcNow.ToString("yyyyMMddHHmmssfff", System.Globalization.CultureInfo.InvariantCulture);
                Newtonsoft.Json.Linq.JObject answer;
                try { answer = plant.Link.Inspect(who.Id, ids, id, timeoutSeconds * 1000).GetAwaiter().GetResult(); }
                catch (System.TimeoutException ex) { throw new Plant3DException(ex.Message); }
                plant.Link.Sync();
                report = Inspections.FromWindow(fs, plant.Link.Scene, answer);
            }
            else
            {
                plant.Link.Sync();
                try { report = Inspections.Simulate(fs, plant.Link.Scene, who.Id, ids); }
                catch (System.ArgumentException ex) { throw new Plant3DException(ex.Message); }
            }
            InspectionStore.Add(fs, report);
            return report;
        }

        /// <summary>
        /// Sends a member of the crew on an inspection in the open 3D window and returns at once with the id of the
        /// inspection; the report is saved with the flowsheet when the person is back in (see <see cref="Reports"/>).
        /// </summary>
        public string Start(string member, IEnumerable<string> units = null)
        {
            if (!plant.IsOpen) throw new Plant3DException("the DWSIM 3D window isn't open: Inspect works the inspection out without it");
            var fs = plant.Flowsheet;
            var who = CrewSettings.Load(fs).Find(member) ?? throw new Plant3DException("the crew doesn't have " + member);
            var ids = (units ?? Enumerable.Empty<string>()).Select(plant.IdOf).ToList();
            var id = "insp-" + System.DateTime.UtcNow.ToString("yyyyMMddHHmmssfff", System.Globalization.CultureInfo.InvariantCulture);
            var link = plant.Link;
            link.Inspect(who.Id, ids, id, 3600 * 1000).ContinueWith(t =>
            {
                if (t.Status != System.Threading.Tasks.TaskStatus.RanToCompletion) return;
                try { fs.RunCodeOnUIThread(() => InspectionStore.Add(fs, Inspections.FromWindow(fs, link.Scene, t.Result))); }
                catch (System.Exception) { }
            });
            return id;
        }

        /// <summary>Sends a member of the crew on an inspection of some units (tags or ids).</summary>
        public InspectionReport Inspect(string member, params string[] units) => Inspect(member, (IEnumerable<string>)units);

        /// <summary>The reports of the inspections saved with the flowsheet, the last one at the end.</summary>
        public IReadOnlyList<InspectionReport> Reports => InspectionStore.Load(plant.Flowsheet);

        Plant3DCrew Change(string idOrName, System.Action<CrewMember> change)
        {
            var s = CrewSettings.Load(plant.Flowsheet);
            var m = s.Find(idOrName) ?? throw new Plant3DException("the crew doesn't have " + idOrName);
            change(m);
            try { CrewSettings.Check(m); }
            catch (System.ArgumentException ex) { throw new Plant3DException(ex.Message); }
            CrewSettings.Save(plant.Flowsheet, s);
            return this;
        }
    }
}
