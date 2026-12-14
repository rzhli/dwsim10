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
using System.Linq;
using DWSIM.Extensions.SolidCraft.Viewer3D;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Assistant
{
    /// <summary>
    /// The spacing and the maintenance of the plant over the assistant's HTTP API, under <c>/api/ext/plant3d/</c>:
    /// <c>spacing</c> lists the pairs closer than the spacing table allows and, with <c>a</c>, <c>b</c> and <c>m</c>, sets the
    /// distance of a pair of classes, or with <c>tag</c> and <c>class</c> the class of an item; <c>maintenance</c> reads the
    /// envelopes, the laydown areas and the crane pads with what blocks them; <c>maintenance_edit</c> turns an envelope to the
    /// other side or leaves it out, places a crane pad or a laydown area, or changes a setting.
    /// </summary>
    public static partial class Plant3DRoutes
    {
        static readonly string[] MaintenanceRouteNames = { "spacing", "maintenance", "maintenance_edit", "export", "construction", "construction_edit" };

        static string MaintenanceRoute(Plant3D plant, string route, JObject p)
        {
            switch (route)
            {
                case "spacing": return Spacing(plant, p);
                case "maintenance": return Maintenance(plant);
                case "maintenance_edit": return MaintenanceEditRoute(plant, p);
                case "export": return Export(plant, p);
                case "construction": return Construction(plant);
                case "construction_edit": return ConstructionEdit(plant, p);
                default: return null;
            }
        }

        static string Spacing(Plant3D plant, JObject p)
        {
            var a = Str(p, "a", null);
            var b = Str(p, "b", null);
            if (a != null && b != null) plant.Spacing.Distance(a, b, Num(p, "m"));
            var tag = Str(p, "tag", null);
            if (tag != null) plant.Spacing.Class(tag, p["class"] == null || p["class"].Type == JTokenType.Null ? null : (string)p["class"]);
            var table = plant.Spacing.Table();
            var found = plant.Spacing.Check();
            return Json(new JObject
            {
                ["success"] = true,
                ["on"] = table.On,
                ["classes"] = new JArray(SpacingTable.Classes.Cast<object>().ToArray()),
                ["violations"] = new JArray(found.Select(v => new JObject
                {
                    ["a"] = v.TagA, ["b"] = v.TagB, ["class_a"] = v.ClassA, ["class_b"] = v.ClassB,
                    ["required_m"] = Math.Round(v.Required, 1), ["actual_m"] = Math.Round(v.Actual, 1)
                })),
                ["message"] = found.Count == 0 ? "Every pair keeps the distance of the spacing table." : found.Count + " pairs are closer than the spacing table allows."
            });
        }

        /// <summary>{path}: writes the plant to a .glb, .ifc or .html file (see <see cref="Plant3D.Export"/>).</summary>
        static string Export(Plant3D plant, JObject p)
        {
            var path = Str(p, "path", null);
            if (string.IsNullOrWhiteSpace(path)) return Fail("invalid_argument", "Give the path of the file to write (.glb, .ifc or .html).");
            var full = plant.Export(path, 600, p["surroundings"] != null && p["surroundings"].Type == JTokenType.Boolean && (bool)p["surroundings"]);
            return Json(new JObject { ["success"] = true, ["file"] = full, ["bytes"] = new System.IO.FileInfo(full).Length });
        }

        /// <summary>The construction sequence: the dates, the stages, the items with their days and the cost by date.</summary>
        static string Construction(Plant3D plant)
        {
            var plan = plant.Construction.Plan();
            var o = ConstructionSchedule.ToJson(plan);
            o.Remove("cost");
            o["success"] = true;
            o["end"] = plan.Date(plan.Days).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            o["has_cost"] = plan.HasCost;
            if (plan.HasCost)
            {
                o["total_cost_usd"] = Math.Round(plan.TotalCostUsd);
                o["cost_by_stage_end_usd"] = new JArray(plan.Stages.Select(x => new JObject { ["stage"] = x.Key, ["date"] = plan.Date(x.End).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), ["cost_to_date_usd"] = Math.Round(plan.CostAt(x.End)) }));
            }
            o["note"] = "Days count from the start. DWSIM proposes the stages and spreads the equipment (largest first) and the lines (after the equipment they join) over them; items with user=true carry the team's dates. The cost needs a TEA analysis of the flowsheet.";
            return Json(o);
        }

        /// <summary>{op: start (value yyyy-mm-dd) | months (value) | item (id or tag, stage, start, days) | stage (key, start, end shares) | reset (id?)}.</summary>
        static string ConstructionEdit(Plant3D plant, JObject p)
        {
            var op = Str(p, "op", "");
            if (op == "item" || (op == "reset" && p["id"] != null))
            {
                var id = Str(p, "id", null) ?? Str(p, "tag", null);
                var t = id == null ? null : plant.Construction.Plan().Tasks.FirstOrDefault(x => x.Id == id || string.Equals(x.Tag, id, StringComparison.OrdinalIgnoreCase));
                if (t == null) return Fail("invalid_argument", "The construction sequence doesn't have the item " + id + ".");
                p["id"] = t.Id;
            }
            var s = plant.Construction.Settings();
            var wrong = ConstructionSchedule.Apply(s, p);
            if (wrong != null) return Fail("invalid_argument", wrong);
            plant.Construction.Save(s);
            return Construction(plant);
        }

        static string Maintenance(Plant3D plant)
        {
            var info = MaintenanceScene.Info(plant.Flowsheet);
            info["success"] = true;
            return Json(info);
        }

        static string MaintenanceEditRoute(Plant3D plant, JObject p)
        {
            var s = plant.Maintenance.Settings();
            var wrong = MaintenanceScene.Apply(s, p);
            if (wrong != null) return Fail("invalid_argument", wrong);
            plant.Maintenance.Save(s);
            return Maintenance(plant);
        }
    }
}
