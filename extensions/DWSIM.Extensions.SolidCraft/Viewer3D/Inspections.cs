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
using System.Globalization;
using System.Linq;
using DWSIM.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>What a member of the crew noted at a unit during an inspection.</summary>
    public class InspectionEntry
    {
        /// <summary>The id of the unit (its object name) and its tag.</summary>
        [JsonProperty("unit")] public string Unit;
        [JsonProperty("tag")] public string Tag;
        /// <summary>"normal", "alarm" or "error".</summary>
        [JsonProperty("status")] public string Status = "normal";
        /// <summary>The note of the person, as the window wrote it, or as DWSIM writes it for an inspection without the window.</summary>
        [JsonProperty("note")] public string Note;
        /// <summary>The values of the unit when the report came in (the properties the 3D window shows).</summary>
        [JsonProperty("values")] public Dictionary<string, string> Values = new Dictionary<string, string>();
    }

    /// <summary>An inspection of the plant: who walked it, which units, what was noted at each one, how long and how far.</summary>
    public class InspectionReport
    {
        [JsonProperty("id")] public string Id;
        /// <summary>The id of the member of the crew, its name and its role.</summary>
        [JsonProperty("member")] public string Member;
        [JsonProperty("name")] public string Name;
        [JsonProperty("role")] public string Role;
        /// <summary>When the report came in (UTC, ISO 8601).</summary>
        [JsonProperty("when")] public string When;
        /// <summary>How long the walk took, seconds, and how far it went, metres.</summary>
        [JsonProperty("seconds")] public double Seconds;
        [JsonProperty("distance")] public double DistanceM;
        /// <summary>"window" when the person walked it in the 3D window, "simulated" when DWSIM worked it out without the window.</summary>
        [JsonProperty("source")] public string Source;
        [JsonProperty("entries")] public List<InspectionEntry> Entries = new List<InspectionEntry>();

        /// <summary>The report as a few lines of text.</summary>
        public string Text()
        {
            var ci = CultureInfo.InvariantCulture;
            var lines = new List<string>
            {
                string.Format(ci, "{0} ({1}), {2}: {3} units in {4:0} s, {5:0} m ({6})", Name, Role, When, Entries.Count, Seconds, DistanceM, Source)
            };
            lines.AddRange(Entries.Select(e => "  " + e.Note));
            return string.Join(Environment.NewLine, lines);
        }
    }

    /// <summary>The inspections of the plant, saved with the flowsheet: the last <see cref="Kept"/> reports.</summary>
    public static class InspectionStore
    {
        public const string Key = "Plant3DInspections";
        public const int Kept = 50;

        static IDictionary<string, object> Props(IFlowsheet fs) => fs?.ExtraProperties as IDictionary<string, object>;

        public static List<InspectionReport> Load(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return new List<InspectionReport>();
            try { return JsonConvert.DeserializeObject<List<InspectionReport>>(value.ToString()) ?? new List<InspectionReport>(); }
            catch (Exception) { return new List<InspectionReport>(); }
        }

        public static void Add(IFlowsheet fs, InspectionReport report)
        {
            var props = Props(fs);
            if (props == null || report == null) return;
            var list = Load(fs);
            list.RemoveAll(r => r.Id == report.Id);
            list.Add(report);
            while (list.Count > Kept) list.RemoveAt(0);
            props[Key] = JsonConvert.SerializeObject(list);
        }

        public static void Clear(IFlowsheet fs) => Props(fs)?.Remove(Key);
    }

    /// <summary>
    /// The inspections: a member of the crew walks from the control room to the units, in the order of the way, notes the
    /// values or the alarm of each one and walks back. The 3D window walks it and sends the notes ("inspect.report");
    /// without the window, DWSIM works out the way, the time and the notes from the plant (<see cref="Simulate"/>).
    /// </summary>
    public static class Inspections
    {
        /// <summary>The walking pace of the rounds, m/s, and how long a person looks a unit over, s (the 3D window's).</summary>
        public const double Pace = 1.3, LookSeconds = 6.5;
        /// <summary>A walk round the equipment is this much longer than the straight lines.</summary>
        public const double RouteFactor = 1.3;

        /// <summary>The report of an inspection the window walked ({id, member, entries: [{id, note}], seconds, distance}).</summary>
        public static InspectionReport FromWindow(IFlowsheet fs, JObject scene, JObject m)
        {
            var crew = CrewSettings.Load(fs);
            var member = crew.Find((string)m["member"]);
            var notes = new List<KeyValuePair<string, string>>();
            foreach (var e in (m["entries"] as JArray) ?? new JArray())
                if (e is JObject o && (string)o["id"] != null) notes.Add(new KeyValuePair<string, string>((string)o["id"], (string)o["note"]));
            var report = New(fs, (string)m["id"], member, (string)m["member"], "window");
            report.Seconds = Math.Round((double?)m["seconds"] ?? 0, 1);
            report.DistanceM = Math.Round((double?)m["distance"] ?? 0, 1);
            report.Entries = Entries(fs, scene, notes);
            return report;
        }

        /// <summary>
        /// An inspection worked out without the window: the way from the control room (or from the front of the plant) to the
        /// units, nearest first, and back, 30 % longer than the straight lines, at the pace of the rounds, with the time to look
        /// each unit over; the notes come from the plant as it is now.
        /// </summary>
        public static InspectionReport Simulate(IFlowsheet fs, JObject scene, string member, IEnumerable<string> units)
        {
            var crew = CrewSettings.Load(fs);
            var who = crew.Find(member) ?? throw new ArgumentException("the crew doesn't have " + member);
            var items = ((scene?["items"] as JArray) ?? new JArray()).OfType<JObject>().ToList();
            var at = new Dictionary<string, double[]>();
            foreach (var it in items)
            {
                var id = (string)it["id"];
                var o = it["o"] as JArray;
                if (id != null && o != null && o.Count >= 2) at[id] = new[] { (double)o[0] / 1000.0, (double)o[1] / 1000.0 };
            }
            var wanted = units?.Where(u => u != null && at.ContainsKey(u)).Distinct().ToList() ?? new List<string>();
            if (wanted.Count == 0) wanted = Units(fs, scene);
            var start = Start(fs, wanted.Select(u => at[u]).ToList());
            var order = new List<string>();
            var here = start;
            var dist = 0.0;
            var left = new List<string>(wanted);
            while (left.Count > 0)
            {
                var next = left.OrderBy(u => Dist(here, at[u])).First();
                dist += Dist(here, at[next]);
                here = at[next];
                order.Add(next);
                left.Remove(next);
            }
            dist += Dist(here, start);
            dist *= RouteFactor;
            var report = New(fs, "insp-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture), who, who.Id, "simulated");
            report.DistanceM = Math.Round(dist, 1);
            report.Seconds = Math.Round(dist / Pace + LookSeconds * order.Count, 1);
            report.Entries = Entries(fs, scene, order.Select(u => new KeyValuePair<string, string>(u, null)));
            return report;
        }

        /// <summary>The units an inspection of the whole plant visits: the equipment with a body (not streams, badges or site objects).</summary>
        public static List<string> Units(IFlowsheet fs, JObject scene)
        {
            var ids = new List<string>();
            foreach (var it in ((scene?["items"] as JArray) ?? new JArray()).OfType<JObject>())
            {
                var id = (string)it["id"];
                if (id == null || it["site"] != null || it["badge"] != null || it["relief"] != null || it["drainage"] != null) continue;
                if (!fs.SimulationObjects.ContainsKey(id)) continue;
                if ((it["parts"] as JArray)?.Count > 0) ids.Add(id);
            }
            return ids;
        }

        /// <summary>Where the walk starts: the control room of the site the user laid out, else the middle of the front (south) edge of the plant.</summary>
        static double[] Start(IFlowsheet fs, List<double[]> units)
        {
            var room = SiteLayout.Load(fs)?.FirstOrDefault(b => b?.Kind == "controlroom");
            if (room != null) return new[] { room.X / 1000.0, room.Y / 1000.0 };
            if (units.Count == 0) return new[] { 0.0, 0.0 };
            return new[] { units.Average(u => u[0]), units.Min(u => u[1]) - 10.0 };
        }

        static double Dist(double[] a, double[] b) => Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]));

        static InspectionReport New(IFlowsheet fs, string id, CrewMember member, string memberId, string source) => new InspectionReport
        {
            Id = string.IsNullOrWhiteSpace(id) ? "insp-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) : id,
            Member = member?.Id ?? memberId,
            Name = member?.Name ?? memberId,
            Role = member?.Role ?? "operator",
            When = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
            Source = source
        };

        /// <summary>The entries of the units, in order, with their values and their state now; a missing note is written as the window writes it.</summary>
        static List<InspectionEntry> Entries(IFlowsheet fs, JObject scene, IEnumerable<KeyValuePair<string, string>> notes)
        {
            var values = SceneBuilder.Values(fs, scene);
            var alarms = new HashSet<string>(((values["alarms"] as JArray) ?? new JArray()).Select(t => (string)t));
            var errors = new HashSet<string>(((values["errors"] as JArray) ?? new JArray()).Select(t => (string)t));
            var list = new List<InspectionEntry>();
            foreach (var pair in notes)
            {
                ISimulationObject obj;
                fs.SimulationObjects.TryGetValue(pair.Key, out obj);
                var e = new InspectionEntry { Unit = pair.Key, Tag = obj?.GraphicObject?.Tag ?? pair.Key };
                e.Status = alarms.Contains(pair.Key) ? "alarm" : errors.Contains(pair.Key) ? "error" : "normal";
                if (values["items"]?[pair.Key]?["props"] is JObject props)
                    foreach (var p in props.Properties()) e.Values[p.Name] = (string)p.Value;
                e.Note = string.IsNullOrWhiteSpace(pair.Value) ? Note(e) : pair.Value;
                list.Add(e);
            }
            return list;
        }

        /// <summary>The note of a unit as the 3D window writes it in English: its alarm or its error first, else two of its main values.</summary>
        public static string Note(InspectionEntry e)
        {
            if (e.Status == "alarm") return e.Tag + ": alarm, reported to the control room";
            if (e.Status == "error") return e.Tag + ": calculation error, to check";
            var parts = new List<string>();
            foreach (var pair in new[] { new[] { "Operating temperature (C)", "{0} C" }, new[] { "Operating pressure (bar)", "{0} bar" }, new[] { "Power (kW)", "{0} kW" }, new[] { "Duty (kW)", "{0} kW" } })
            {
                string v;
                if (parts.Count < 2 && e.Values.TryGetValue(pair[0], out v)) parts.Add(string.Format(CultureInfo.InvariantCulture, pair[1], v));
            }
            return parts.Count == 0 ? e.Tag + ": looked over, normal" : e.Tag + ": " + string.Join(", ", parts) + ", normal";
        }
    }
}
