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
using DWSIM.Localization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>What the team set for one item of the construction sequence: its stage, its start and its length, days.</summary>
    public class ConstructionItemSetting
    {
        public string Stage;
        /// <summary>Days from the start of the construction; null takes DWSIM's.</summary>
        public double? Start;
        /// <summary>Days the item takes; null takes DWSIM's.</summary>
        public double? Days;

        [JsonIgnore]
        public bool Empty => Stage == null && Start == null && Days == null;
    }

    /// <summary>
    /// The settings of the construction sequence (4D) of the 3D plant, kept with the flowsheet: the start, the length,
    /// the shares of the period the stages take, and what the team changed for each item.
    /// </summary>
    public class ConstructionSettings
    {
        public const string Key = "Plant3DConstruction";

        /// <summary>The first day of the construction; null takes the first day of the next month.</summary>
        public DateTime? Start;
        /// <summary>The length of the construction, months; 0 takes the construction period of the TEA, else 24 months.</summary>
        public double Months;
        /// <summary>The span of each stage as shares of the period [start, end], by its key; a missing stage takes DWSIM's.</summary>
        public Dictionary<string, double[]> Stages = new Dictionary<string, double[]>();
        public Dictionary<string, ConstructionItemSetting> Items = new Dictionary<string, ConstructionItemSetting>();

        static IDictionary<string, object> Props(IFlowsheet fs) => fs?.ExtraProperties as IDictionary<string, object>;

        public static ConstructionSettings Load(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return new ConstructionSettings();
            try
            {
                var s = JsonConvert.DeserializeObject<ConstructionSettings>(value.ToString()) ?? new ConstructionSettings();
                if (s.Stages == null) s.Stages = new Dictionary<string, double[]>();
                if (s.Items == null) s.Items = new Dictionary<string, ConstructionItemSetting>();
                foreach (var k in s.Stages.Keys.ToList())
                {
                    var v = s.Stages[k];
                    if (v == null || v.Length != 2 || !(v[0] >= 0) || !(v[1] > v[0]) || v[1] > 1 || Array.IndexOf(ConstructionSchedule.StageKeys, k) < 0) s.Stages.Remove(k);
                }
                foreach (var k in s.Items.Keys.ToList())
                    if (s.Items[k] == null || s.Items[k].Empty) s.Items.Remove(k);
                if (!(s.Months >= 0) || s.Months > 240) s.Months = 0;
                return s;
            }
            catch (Exception) { return new ConstructionSettings(); }
        }

        public static void Save(IFlowsheet fs, ConstructionSettings s)
        {
            var props = Props(fs);
            if (props == null) return;
            if (s == null) props.Remove(Key); else props[Key] = JsonConvert.SerializeObject(s);
        }

        public static string Text(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            return props != null && props.TryGetValue(Key, out value) && value != null ? value.ToString() : null;
        }

        public static void SetText(IFlowsheet fs, string text)
        {
            var props = Props(fs);
            if (props == null) return;
            if (text == null) props.Remove(Key); else props[Key] = text;
        }
    }

    /// <summary>One item of the construction sequence: an equipment, a line or a group of the scenery, with its days.</summary>
    public class ConstructionTask
    {
        /// <summary>The id of the item in the 3D window (the flowsheet object of an equipment or a line), or "group:..." for the scenery.</summary>
        public string Id;
        public string Tag;
        /// <summary>"equipment", "line" or "group".</summary>
        public string Kind;
        public string Stage;
        /// <summary>Days from the start of the construction.</summary>
        public double Start, End;
        /// <summary>The purchased price from the TEA, US dollars (0 when the TEA doesn't price the item).</summary>
        public double CostUsd;
        /// <summary>The team set its stage, start or length.</summary>
        public bool User;
    }

    /// <summary>A stage of the construction and its days.</summary>
    public class ConstructionSpan
    {
        public string Key, Name;
        public double Start, End;
        /// <summary>The share of the capital the stage takes besides the equipment prices, US dollars.</summary>
        public double CostUsd;
    }

    /// <summary>The construction sequence of the plant: the dates, the stages, the items and the cost.</summary>
    public class ConstructionPlan
    {
        public DateTime Start;
        public double Days, Months;
        /// <summary>Where the length comes from: "user", "TEA" or "default".</summary>
        public string MonthsBasis = "default";
        public List<ConstructionSpan> Stages = new List<ConstructionSpan>();
        public List<ConstructionTask> Tasks = new List<ConstructionTask>();
        /// <summary>The flowsheet has a TEA analysis to take the cost from.</summary>
        public bool HasCost;
        public double TotalCostUsd;

        public DateTime Date(double day) => Start.AddDays(day);

        /// <summary>The cost spent by a day, US dollars: the equipment prices and the rest of the capital, each spread evenly over its days.</summary>
        public double CostAt(double day)
        {
            Func<double, double, double> share = (a, b) => b <= a ? (day >= a ? 1 : 0) : Math.Max(0, Math.Min(1, (day - a) / (b - a)));
            return Tasks.Sum(t => t.CostUsd * share(t.Start, t.End)) + Stages.Sum(s => s.CostUsd * share(s.Start, s.End));
        }

        /// <summary>The share of the items finished by a day, 0 to 1.</summary>
        public double BuiltAt(double day)
        {
            var items = Tasks.Where(t => t.Kind != "group").ToList();
            return items.Count == 0 ? 0 : items.Count(t => t.End <= day) / (double)items.Count;
        }

        /// <summary>The stage in progress on a day (the last one that started), or null before the start.</summary>
        public ConstructionSpan StageAt(double day) => Stages.Where(s => s.Start <= day).OrderBy(s => s.Start).LastOrDefault();
    }

    /// <summary>
    /// The construction sequence (4D) of the 3D plant that DWSIM proposes: six stages over the construction period, with
    /// the equipment set largest first, the lines piped after the equipment they join, and the valves and instruments
    /// fitted in the second half of the piping; the team changes the dates of any item. When the flowsheet has a TEA analysis, the equipment prices and the rest of the capital give the cost by date.
    /// </summary>
    public static class ConstructionSchedule
    {
        public static readonly string[] StageKeys = { "site", "structures", "equipment", "piping", "insulation", "commissioning" };

        /// <summary>DWSIM's spans of the stages, as shares of the construction period.</summary>
        static readonly double[][] DefaultSpans =
        {
            new[] { 0.0, 0.20 }, new[] { 0.12, 0.40 }, new[] { 0.30, 0.62 }, new[] { 0.45, 0.82 }, new[] { 0.72, 0.92 }, new[] { 0.90, 1.0 }
        };

        /// <summary>The key of the summary that the TEA writes at each analysis.</summary>
        public const string TeaSummaryKey = "TEAConstructionSummary";

        public static string StageName(string key)
        {
            switch (key)
            {
                case "site": return L10n.T("Site preparation and foundations");
                case "structures": return L10n.T("Steel structures and pipe racks");
                case "equipment": return L10n.T("Equipment setting");
                case "piping": return L10n.T("Piping and instruments");
                case "insulation": return L10n.T("Insulation and painting");
                case "commissioning": return L10n.T("Commissioning");
                default: return key;
            }
        }

        public static double[] DefaultSpan(string key)
        {
            var i = Array.IndexOf(StageKeys, key);
            return i < 0 ? new[] { 0.0, 1.0 } : (double[])DefaultSpans[i].Clone();
        }

        /// <summary>The summary of the last TEA analysis of the flowsheet, or null.</summary>
        public static JObject TeaSummary(IFlowsheet fs)
        {
            var props = fs?.ExtraProperties as IDictionary<string, object>;
            object value;
            if (props == null || !props.TryGetValue(TeaSummaryKey, out value) || value == null) return null;
            try { return JObject.Parse(value.ToString()); }
            catch (Exception) { return null; }
        }

        /// <summary>The first day of the month after today.</summary>
        public static DateTime DefaultStart()
        {
            var t = DateTime.Today;
            return new DateTime(t.Year, t.Month, 1).AddMonths(1);
        }

        static double Size(EquipmentItem e)
        {
            var env = e.Envelope;
            if (env != null && env.HalfX > 0 && env.HalfY > 0 && env.ZTop > env.ZBottom) return 4 * env.HalfX * env.HalfY * (env.ZTop - env.ZBottom);
            double v = 0;
            foreach (var p in e.Parts)
                if (p.Kind == PrimitiveKind.Cylinder) v += Math.PI / 4 * p.Diameter * p.Diameter * Math.Max(p.Height, 1);
            return v;
        }

        /// <summary>Spreads items one after another over a span: each takes a share of it, and they start in order.</summary>
        static void Spread(IList<ConstructionTask> tasks, double a, double b)
        {
            var span = Math.Max(1, b - a);
            var n = tasks.Count;
            if (n == 0) return;
            var d = Math.Max(Math.Min(span, 7), Math.Min(span, Math.Max(span * 0.3, span / n * 2)));
            for (var i = 0; i < n; i++)
            {
                var s = n == 1 ? a : a + (span - d) * i / (n - 1);
                tasks[i].Start = Math.Round(s, 1);
                tasks[i].End = Math.Round(s + d, 1);
            }
        }

        public static ConstructionPlan Plan(IFlowsheet fs, PlantModel model)
        {
            var s = ConstructionSettings.Load(fs);
            var tea = TeaSummary(fs);
            var plan = new ConstructionPlan { Start = (s.Start ?? DefaultStart()).Date };
            if (s.Months > 0) { plan.Months = s.Months; plan.MonthsBasis = "user"; }
            else if (tea != null && tea["construction_years"] != null && (double)tea["construction_years"] > 0) { plan.Months = 12 * (double)tea["construction_years"]; plan.MonthsBasis = "TEA"; }
            else plan.Months = 24;
            plan.Days = Math.Round(plan.Months * 365.25 / 12, 1);
            foreach (var k in StageKeys)
            {
                double[] span;
                if (!s.Stages.TryGetValue(k, out span)) span = DefaultSpan(k);
                plan.Stages.Add(new ConstructionSpan { Key = k, Name = StageName(k), Start = Math.Round(span[0] * plan.Days, 1), End = Math.Round(span[1] * plan.Days, 1) });
            }
            Func<string, ConstructionSpan> stage = k => plan.Stages.First(x => x.Key == k);

            // the equipment, largest first; the lines after the equipment they join, and the valves and instruments last
            Func<EquipmentItem, bool> minor = e =>
            {
                if (e.IsInstrument) return true;
                ISimulationObject so;
                return fs != null && fs.SimulationObjects.TryGetValue(e.Name, out so) && so.GraphicObject != null
                    && so.GraphicObject.ObjectType == DWSIM.Interfaces.Enums.GraphicObjects.ObjectType.Valve;
            };
            var all = (model?.Equipment ?? new List<EquipmentItem>()).Where(e => e.Visible && e.Name != null).ToList();
            var equipment = all.Where(e => !minor(e)).OrderByDescending(Size).ThenBy(e => e.Tag, StringComparer.Ordinal).ToList();
            var fittings = all.Where(minor).OrderBy(e => e.IsInstrument ? 1 : 0).ThenBy(e => e.Tag, StringComparer.Ordinal).ToList();
            var order = new Dictionary<string, int>();
            for (var i = 0; i < equipment.Count; i++)
            {
                if (equipment[i].Tag != null && !order.ContainsKey(equipment[i].Tag)) order[equipment[i].Tag] = i;
                if (!order.ContainsKey(equipment[i].Name)) order[equipment[i].Name] = i;
            }
            var eqTasks = equipment.Select(e => new ConstructionTask { Id = e.Name, Tag = e.Tag ?? e.Name, Kind = "equipment", Stage = "equipment" }).ToList();
            Spread(eqTasks, stage("equipment").Start, stage("equipment").End);
            int ix;
            var lines = (model?.Pipes ?? new List<PipeRun>()).Where(r => r.Name != null && r.Path.Count > 1)
                .GroupBy(r => r.Name).Select(g => g.First())
                .OrderBy(r => Math.Max(r.From != null && order.TryGetValue(r.From, out ix) ? ix : -1, r.To != null && order.TryGetValue(r.To, out ix) ? ix : -1))
                .ThenBy(r => r.Tag ?? r.Name, StringComparer.Ordinal).ToList();
            var lineTasks = lines.Select(r => new ConstructionTask { Id = r.Name, Tag = r.Tag ?? r.Name, Kind = "line", Stage = "piping" }).ToList();
            var pipe = stage("piping");
            Spread(lineTasks, pipe.Start, pipe.Start + 0.75 * (pipe.End - pipe.Start));
            var fitTasks = fittings.Select(e => new ConstructionTask { Id = e.Name, Tag = e.Tag ?? e.Name, Kind = "equipment", Stage = "piping" }).ToList();
            Spread(fitTasks, pipe.Start + 0.5 * (pipe.End - pipe.Start), pipe.End);
            var groups = new[]
            {
                new ConstructionTask { Id = "group:site", Tag = L10n.T("Site and buildings"), Kind = "group", Stage = "site" },
                new ConstructionTask { Id = "group:structures", Tag = L10n.T("Pipe racks and access structures"), Kind = "group", Stage = "structures" },
                new ConstructionTask { Id = "group:insulation", Tag = L10n.T("Insulation"), Kind = "group", Stage = "insulation" },
            };
            foreach (var g in groups) { g.Start = stage(g.Stage).Start; g.End = stage(g.Stage).End; }
            plan.Tasks.AddRange(groups);
            plan.Tasks.AddRange(eqTasks);
            plan.Tasks.AddRange(lineTasks);
            plan.Tasks.AddRange(fitTasks);

            // what the team set
            foreach (var t in plan.Tasks)
            {
                ConstructionItemSetting set;
                if (!s.Items.TryGetValue(t.Id, out set) || set == null) continue;
                var length = t.End - t.Start;
                if (set.Stage != null && Array.IndexOf(StageKeys, set.Stage) >= 0 && set.Stage != t.Stage)
                {
                    var st = stage(set.Stage);
                    t.Stage = set.Stage;
                    t.Start = st.Start;
                    length = Math.Min(length, st.End - st.Start);
                }
                if (set.Start != null) t.Start = Math.Max(0, set.Start.Value);
                if (set.Days != null) length = Math.Max(0, set.Days.Value);
                t.End = Math.Round(t.Start + length, 1);
                t.User = true;
            }

            // the cost: the equipment prices over their setting, the rest of the capital over the other stages by their length
            if (tea != null)
            {
                plan.HasCost = true;
                plan.TotalCostUsd = tea["total_capital_usd"] != null ? (double)tea["total_capital_usd"] : 0;
                var prices = tea["equipment"] as JObject;
                double priced = 0;
                foreach (var t in plan.Tasks.Where(x => x.Kind == "equipment"))
                {
                    var p = prices?[t.Id];
                    if (p == null || p.Type == JTokenType.Null) continue;
                    t.CostUsd = (double)p;
                    priced += t.CostUsd;
                }
                var rest = Math.Max(0, plan.TotalCostUsd - priced);
                var others = plan.Stages.Where(x => x.Key != "equipment").ToList();
                var length = others.Sum(x => x.End - x.Start);
                foreach (var x in others) x.CostUsd = length > 0 ? rest * (x.End - x.Start) / length : 0;
            }
            return plan;
        }

        /// <summary>The plan as the 3D window takes it ("construction.info").</summary>
        public static JObject ToJson(ConstructionPlan plan)
        {
            var curve = new JArray();
            for (var i = 0; i <= 40; i++)
            {
                var d = plan.Days * i / 40;
                curve.Add(new JArray(Math.Round(d, 1), Math.Round(plan.CostAt(d))));
            }
            return new JObject
            {
                ["start"] = plan.Start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["days"] = plan.Days, ["months"] = plan.Months, ["monthsBasis"] = plan.MonthsBasis,
                ["stages"] = new JArray(plan.Stages.Select(x => new JObject { ["key"] = x.Key, ["name"] = x.Name, ["start"] = x.Start, ["end"] = x.End })),
                ["tasks"] = new JArray(plan.Tasks.Select(t => new JObject
                {
                    ["id"] = t.Id, ["tag"] = t.Tag, ["kind"] = t.Kind, ["stage"] = t.Stage, ["start"] = t.Start, ["end"] = t.End,
                    ["cost"] = Math.Round(t.CostUsd), ["user"] = t.User
                })),
                ["cost"] = new JObject { ["has"] = plan.HasCost, ["total"] = Math.Round(plan.TotalCostUsd), ["currency"] = "USD", ["curve"] = curve }
            };
        }

        /// <summary>
        /// Takes a change from the window or a script: {op: "start", value: "yyyy-mm-dd" or ""}, {op: "months", value},
        /// {op: "item", id, stage?, start? (days), days?}, {op: "stage", key, start, end (shares 0 to 1)} or {op: "reset", id?}
        /// (an id gives the item back to DWSIM; without it, everything goes back). Returns what is wrong, or null.
        /// </summary>
        public static string Apply(ConstructionSettings s, JObject m)
        {
            var op = (string)m["op"] ?? "";
            switch (op)
            {
                case "start":
                    {
                        var v = ((string)m["value"] ?? "").Trim();
                        if (v == "") { s.Start = null; return null; }
                        DateTime d;
                        if (!DateTime.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return L10n.T("Type the date as year-month-day, such as 2026-12-31.");
                        s.Start = d.Date;
                        return null;
                    }
                case "months":
                    {
                        var t = m["value"];
                        if (t == null || t.Type == JTokenType.Null) { s.Months = 0; return null; }
                        double v;
                        if (!double.TryParse(t.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out v) || v < 0 || v > 240) return L10n.T("The construction takes 1 to 240 months, or 0 to take the TEA's period.");
                        s.Months = v;
                        return null;
                    }
                case "item":
                    {
                        var id = (string)m["id"];
                        if (string.IsNullOrEmpty(id)) return L10n.T("The item is missing.");
                        ConstructionItemSetting set;
                        if (!s.Items.TryGetValue(id, out set) || set == null) set = new ConstructionItemSetting();
                        if (m["stage"] != null)
                        {
                            var k = (string)m["stage"];
                            if (k != null && Array.IndexOf(StageKeys, k) < 0) return L10n.T("The stage is one of site, structures, equipment, piping, insulation or commissioning.");
                            set.Stage = k;
                        }
                        double v;
                        if (m["start"] != null)
                        {
                            if (m["start"].Type == JTokenType.Null) set.Start = null;
                            else if (!double.TryParse(m["start"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out v) || v < 0) return L10n.T("The start needs a number of days of 0 or more.");
                            else set.Start = v;
                        }
                        if (m["days"] != null)
                        {
                            if (m["days"].Type == JTokenType.Null) set.Days = null;
                            else if (!double.TryParse(m["days"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out v) || v < 0) return L10n.T("The length needs a number of days of 0 or more.");
                            else set.Days = v;
                        }
                        if (set.Empty) s.Items.Remove(id); else s.Items[id] = set;
                        return null;
                    }
                case "stage":
                    {
                        var k = (string)m["key"];
                        if (Array.IndexOf(StageKeys, k) < 0) return L10n.T("The stage is one of site, structures, equipment, piping, insulation or commissioning.");
                        double a, b;
                        if (m["start"] == null || m["end"] == null
                            || !double.TryParse(m["start"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out a)
                            || !double.TryParse(m["end"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out b)
                            || a < 0 || b > 1 || b <= a) return L10n.T("A stage needs a start and an end as shares of the period, from 0 to 1, with the end after the start.");
                        s.Stages[k] = new[] { a, b };
                        return null;
                    }
                case "reset":
                    {
                        var id = (string)m["id"];
                        if (string.IsNullOrEmpty(id)) { s.Items.Clear(); s.Stages.Clear(); s.Months = 0; s.Start = null; }
                        else s.Items.Remove(id);
                        return null;
                    }
                default: return L10n.T("The change is start, months, item, stage or reset.");
            }
        }
    }
}
