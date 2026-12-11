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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>One operator position of the control room: the unit it controls and how many monitors its desk has.</summary>
    public sealed class ControlRoomPosition
    {
        /// <summary>The name on the plate over the desk ("U-100 Separation"); empty for "Console n".</summary>
        public string Unit { get; set; } = "";

        /// <summary>The monitors on the desk, 2 to 4.</summary>
        public int Monitors { get; set; } = 4;
    }

    /// <summary>
    /// The arrangement of the inside of the control room, kept in the flowsheet (its extra
    /// properties, key Plant3DControlRoom): the operator positions along three walls of the main
    /// room, at most four on each, and the grid of the security-camera screens on the fourth wall,
    /// beside the door. The building around them (corridor, equipment room, kitchen and restrooms)
    /// follows from it in the window.
    /// </summary>
    public sealed class ControlRoomLayout
    {
        /// <summary>The key of the arrangement among the flowsheet's extra properties.</summary>
        public const string Key = "Plant3DControlRoom";

        /// <summary>At most this many positions: four on each of three walls.</summary>
        public const int MaxPositions = 12;

        /// <summary>The positions a new control room has, as in a plant with several units.</summary>
        public const int DefaultPositions = 8;

        /// <summary>The version of the text.</summary>
        public int V { get; set; } = 1;

        /// <summary>The operator positions, 1 to <see cref="MaxPositions"/>.</summary>
        public List<ControlRoomPosition> Positions { get; set; } = new List<ControlRoomPosition>();

        /// <summary>The columns of security-camera screens on the wall, 1 to 3.</summary>
        public int CameraColumns { get; set; } = 3;

        /// <summary>The rows of security-camera screens on the wall, 1 to 3.</summary>
        public int CameraRows { get; set; } = 2;

        /// <summary>A control room with <see cref="DefaultPositions"/> positions of four monitors.</summary>
        public static ControlRoomLayout Default()
        {
            var layout = new ControlRoomLayout();
            for (var i = 0; i < DefaultPositions; i++) layout.Positions.Add(new ControlRoomPosition());
            return layout;
        }

        /// <summary>Keeps every number in its range: 1 to 12 positions, 2 to 4 monitors, a grid of 1 to 3 by 1 to 3 screens.</summary>
        public ControlRoomLayout Normalized()
        {
            if (Positions == null) Positions = new List<ControlRoomPosition>();
            Positions.RemoveAll(p => p == null);
            if (Positions.Count == 0) Positions.Add(new ControlRoomPosition());
            if (Positions.Count > MaxPositions) Positions.RemoveRange(MaxPositions, Positions.Count - MaxPositions);
            foreach (var p in Positions)
            {
                p.Unit = (p.Unit ?? "").Trim();
                if (p.Unit.Length > 40) p.Unit = p.Unit.Substring(0, 40);
                p.Monitors = Math.Max(2, Math.Min(4, p.Monitors));
            }
            CameraColumns = Math.Max(1, Math.Min(3, CameraColumns));
            CameraRows = Math.Max(1, Math.Min(3, CameraRows));
            V = 1;
            return this;
        }

        /// <summary>The arrangement of the flowsheet, or the default one when it has none or its text does not read.</summary>
        public static ControlRoomLayout Load(IFlowsheet fs)
        {
            var props = fs?.ExtraProperties as IDictionary<string, object>;
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return Default();
            try { return (JsonConvert.DeserializeObject<ControlRoomLayout>(value.ToString()) ?? Default()).Normalized(); }
            catch (Exception) { return Default(); }
        }

        /// <summary>Keeps the arrangement in the flowsheet, normalized first.</summary>
        public static void Save(IFlowsheet fs, ControlRoomLayout layout)
        {
            var props = fs?.ExtraProperties as IDictionary<string, object>;
            if (props == null || layout == null) return;
            props[Key] = JsonConvert.SerializeObject(layout.Normalized());
        }

        /// <summary>The arrangement as the window reads it in the scene ("room") and sends it back in "room.edit".</summary>
        public JObject ToJson() => new JObject
        {
            ["positions"] = new JArray(Positions.Select(p => new JObject { ["unit"] = p.Unit, ["monitors"] = p.Monitors })),
            ["cameras"] = new JArray(CameraColumns, CameraRows)
        };

        /// <summary>
        /// The arrangement the window sent; null when the message does not hold one. Numbers out of range
        /// are brought into it, as in <see cref="Normalized"/>.
        /// </summary>
        public static ControlRoomLayout FromJson(JObject room)
        {
            var list = room?["positions"] as JArray;
            if (list == null) return null;
            var layout = new ControlRoomLayout();
            foreach (var p in list.OfType<JObject>())
            {
                int monitors;
                layout.Positions.Add(new ControlRoomPosition
                {
                    Unit = (string)p["unit"] ?? "",
                    Monitors = p["monitors"] != null && int.TryParse(p["monitors"].ToString(), out monitors) ? monitors : 4
                });
            }
            var cams = room["cameras"] as JArray;
            int c, r;
            if (cams != null && cams.Count >= 2 && int.TryParse(cams[0].ToString(), out c) && int.TryParse(cams[1].ToString(), out r))
            {
                layout.CameraColumns = c;
                layout.CameraRows = r;
            }
            return layout.Normalized();
        }
    }
}
