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
using DWSIM.Interfaces;
using DWSIM.Localization;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>
    /// What an extension adds to the control room of the 3D window, when it is loaded: a training
    /// session puts its own screens on the monitors, answers the buttons of the desks and tells the
    /// room its alarms. Without an extension the room shows DWSIM's own drawings.
    /// </summary>
    public static class ControlRoomHooks
    {
        /// <summary>
        /// A source for a monitor in place of DWSIM's own: (flowsheet, what the window asks the
        /// monitor to show, the id of the monitor, the host) to a source, or null to keep DWSIM's.
        /// </summary>
        public static Func<IFlowsheet, string, string, ScreenHost, IScreenSource> Screen;

        /// <summary>
        /// A button of a desk of the room (<see cref="SceneProtocol.RoomRequest"/>: action, desk), run
        /// on the interface thread with <see cref="ScreenHost.Who"/> set to the desk; the answer goes to
        /// the window, or nothing when null.
        /// </summary>
        public static Func<IFlowsheet, JObject, JObject> Request;

        /// <summary>
        /// The state of the room for the window (<see cref="SceneProtocol.RoomState"/>): the alarms
        /// with the desk whose area they are in, the clock; null when there is nothing to tell.
        /// Called on the interface thread at each update of the values.
        /// </summary>
        public static Func<IFlowsheet, JObject> State;

        /// <summary>
        /// Goes up when what the hooks give changes (a training session started or ended), so that the
        /// monitors take their sources again.
        /// </summary>
        public static int Version;

        /// <summary>The name of a desk, as its plate shows it: its unit, or "Console n".</summary>
        public static string DeskName(IFlowsheet fs, int desk)
        {
            var layout = ControlRoomLayout.Load(fs);
            var unit = desk >= 0 && desk < layout.Positions.Count ? layout.Positions[desk].Unit : "";
            return string.IsNullOrEmpty(unit) ? L10n.T("Console {0}", desk + 1) : unit;
        }

        /// <summary>
        /// Who acts at a desk, as the journal names it: the name of the desk, and the trainee's name after
        /// it in brackets when a console on another computer sits there ("Console 2 (Ana)").
        /// </summary>
        public static string WhoAt(IFlowsheet fs, int desk, string person)
        {
            var name = DeskName(fs, desk);
            return string.IsNullOrEmpty(person) ? name : name + " (" + person + ")";
        }

        /// <summary>The name of the desk in a <see cref="WhoAt"/> text: what comes before the trainee's name in brackets.</summary>
        public static string DeskPart(string who)
        {
            if (string.IsNullOrEmpty(who) || !who.EndsWith(")")) return who;
            var i = who.LastIndexOf(" (", StringComparison.Ordinal);
            return i > 0 ? who.Substring(0, i) : who;
        }

        /// <summary>The desk of a monitor, from its id ("b0.d3.m1" is desk 3); -1 when the id says nothing.</summary>
        public static int DeskOf(string screenId)
        {
            if (string.IsNullOrEmpty(screenId)) return -1;
            foreach (var part in screenId.Split('.'))
            {
                int d;
                if (part.Length > 1 && part[0] == 'd' && int.TryParse(part.Substring(1), out d)) return d;
            }
            return -1;
        }
    }
}
