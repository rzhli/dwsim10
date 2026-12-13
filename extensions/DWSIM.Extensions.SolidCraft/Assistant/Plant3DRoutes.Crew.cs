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
using DWSIM.Extensions.SolidCraft.Viewer3D;
using DWSIM.Extensions.SolidCraft.Viewer3D.Fluent;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Assistant
{
    /// <summary>
    /// The crew of the plant and its inspections over the assistant's HTTP API, under <c>/api/ext/plant3d/</c>: <c>crew</c>
    /// lists the members, <c>crew_edit</c> changes them, <c>crew_inspect</c> sends a member on an inspection (walked in the
    /// open window, or worked out at once without it) and <c>crew_inspections</c> reads the reports.
    /// </summary>
    public static partial class Plant3DRoutes
    {
        static readonly string[] CrewRouteNames = { "crew", "crew_edit", "crew_inspect", "crew_inspections" };

        static string CrewRoute(Plant3D plant, string route, JObject p)
        {
            switch (route)
            {
                case "crew": return Json(CrewOf(plant));
                case "crew_edit": return CrewEdit(plant, p);
                case "crew_inspect": return CrewInspect(plant, p);
                case "crew_inspections": return CrewInspections(plant, p);
                default: return null;
            }
        }

        static JObject CrewOf(Plant3D plant) => new JObject
        {
            ["success"] = true,
            ["members"] = CrewSettings.Load(plant.Flowsheet).ToJson(),
            ["roles"] = new JArray(CrewSettings.Roles),
            ["characters"] = new JArray(CrewSettings.Models),
            ["coveralls"] = new JArray(CrewSettings.Cloths),
            ["window_open"] = plant.IsOpen
        };

        static string CrewEdit(Plant3D plant, JObject p)
        {
            var crew = plant.Crew;
            var op = Str(p, "op", "");
            var who = Str(p, "member", null);
            switch (op)
            {
                case "add": crew.Add(Str(p, "name", null), Str(p, "role", "operator"), Str(p, "character", ""), Str(p, "coverall", "")); break;
                case "rename": crew.Rename(who, Str(p, "name", null)); break;
                case "role": crew.SetRole(who, Str(p, "role", null)); break;
                case "character": crew.SetModel(who, Str(p, "character", "")); break;
                case "coverall": crew.SetCloth(who, Str(p, "coverall", "")); break;
                case "remove": crew.Remove(who); break;
                case "reset": crew.Reset(); break;
                default: return Fail("invalid_argument", "op is one of add, rename, role, character, coverall, remove, reset");
            }
            return Json(CrewOf(plant));
        }

        static string CrewInspect(Plant3D plant, JObject p)
        {
            var member = Str(p, "member", null);
            var units = (p["units"] as JArray)?.Select(t => (string)t).Where(t => !string.IsNullOrWhiteSpace(t)).ToList() ?? new List<string>();
            var walk = p["walk"] == null || p["walk"].Type == JTokenType.Null ? (bool?)null : (bool)p["walk"];
            if (plant.IsOpen && walk != false)
            {
                var id = plant.Crew.Start(member, units);
                return Json(new JObject
                {
                    ["success"] = true, ["started"] = id, ["walking"] = true,
                    ["message"] = "The person walks the inspection in the 3D window; read the report with crew_inspections when the person is back in (about a minute per unit)."
                });
            }
            var report = plant.Crew.Inspect(member, units, false);
            return Json(new JObject { ["success"] = true, ["walking"] = false, ["report"] = JObject.FromObject(report) });
        }

        static string CrewInspections(Plant3D plant, JObject p)
        {
            var reports = plant.Crew.Reports.Reverse().ToList();
            var id = Str(p, "id", null);
            if (id != null) reports = reports.Where(r => r.Id == id).ToList();
            var count = p["count"] == null || p["count"].Type == JTokenType.Null ? 5 : System.Math.Max(1, (int)p["count"]);
            return Json(new JObject
            {
                ["success"] = true,
                ["reports"] = new JArray(reports.Take(count).Select(r => JObject.FromObject(r))),
                ["total"] = plant.Crew.Reports.Count
            });
        }
    }
}
