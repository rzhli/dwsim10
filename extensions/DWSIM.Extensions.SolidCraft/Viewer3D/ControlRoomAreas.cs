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
using DWSIM.Interfaces;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>The part of the plant one desk of the control room answers for: its units and where they are on the flowsheet.</summary>
    public sealed class ControlRoomArea
    {
        /// <summary>The unit of the desk, or empty for "Area n" in the window.</summary>
        public string Name = "";

        /// <summary>The unit operations of the area (object names).</summary>
        public List<string> Ids = new List<string>();

        /// <summary>The rectangle of the flowsheet drawing the units take, with a margin round them.</summary>
        public float X, Y, W, H;
    }

    /// <summary>
    /// The areas of responsibility of the desks: the unit operations in the order the material goes
    /// through them (<see cref="ProcessOrder"/>), cut into as many runs as there are desks, each run
    /// as even as the count allows. When the plant has fewer units than desks, the desks beyond the
    /// units watch the whole flowsheet.
    /// </summary>
    public static class ControlRoomAreas
    {
        /// <summary>The margin round the units of an area on the flowsheet drawing.</summary>
        public const float Margin = 60f;

        public static List<ControlRoomArea> Of(IFlowsheet fs, ControlRoomLayout layout)
        {
            var desks = Math.Max(1, layout?.Positions?.Count ?? 1);
            var order = fs == null ? new List<string>() : ProcessOrder.Of(fs);
            var areas = new List<ControlRoomArea>();
            var runs = Math.Min(desks, Math.Max(1, order.Count));
            var start = 0;
            for (var i = 0; i < desks; i++)
            {
                var area = new ControlRoomArea { Name = layout?.Positions != null && i < layout.Positions.Count ? layout.Positions[i].Unit : "" };
                if (i < runs && order.Count > 0)
                {
                    // the first (count mod runs) runs take one unit more
                    var size = order.Count / runs + (i < order.Count % runs ? 1 : 0);
                    area.Ids.AddRange(order.Skip(start).Take(size));
                    start += size;
                }
                Frame(fs, area);
                areas.Add(area);
            }
            return areas;
        }

        /// <summary>The rectangle round the units of an area; the whole drawing for an area without units.</summary>
        static void Frame(IFlowsheet fs, ControlRoomArea area)
        {
            var graphics = new List<IGraphicObject>();
            if (fs != null)
            {
                if (area.Ids.Count > 0)
                {
                    foreach (var id in area.Ids)
                        if (fs.SimulationObjects.TryGetValue(id, out var o) && o?.GraphicObject != null) graphics.Add(o.GraphicObject);
                }
                else
                    // the gauges are left out: their drawing grows and shrinks with the text of their value
                    graphics.AddRange(fs.SimulationObjects.Values.Where(o => o?.GraphicObject != null && !(o is IIndicator)).Select(o => o.GraphicObject));
            }
            if (graphics.Count == 0)
            {
                area.X = 0; area.Y = 0; area.W = 800; area.H = 450;
                return;
            }
            float x0 = graphics.Min(g => (float)g.X) - Margin, y0 = graphics.Min(g => (float)g.Y) - Margin;
            float x1 = graphics.Max(g => (float)(g.X + g.Width)) + Margin, y1 = graphics.Max(g => (float)(g.Y + g.Height)) + Margin;
            area.X = x0; area.Y = y0; area.W = Math.Max(1f, x1 - x0); area.H = Math.Max(1f, y1 - y0);
        }

        /// <summary>The areas as the scene carries them ("room"."areas"): name, ids and [x, y, w, h].</summary>
        public static JArray ToJson(List<ControlRoomArea> areas) => new JArray(areas.Select(a => new JObject
        {
            ["name"] = a.Name,
            ["ids"] = new JArray(a.Ids),
            ["rect"] = new JArray(Math.Round(a.X), Math.Round(a.Y), Math.Round(a.W), Math.Round(a.H))
        }));
    }
}
