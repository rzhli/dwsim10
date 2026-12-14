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
using DWSIM.Localization;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>
    /// The maintenance of the plant for the window ("maintenance.info"): the envelopes with what blocks them and whether a
    /// vehicle reaches them, the laydown areas, the crane pads, the envelopes the user left out, and the settings. Lengths
    /// are mm in the plant frame.
    /// </summary>
    public static class MaintenanceScene
    {
        /// <param name="windowSite">The site that the 3D window draws until the user adopts it (fence, road, control room, vehicles), counted like the flowsheet's site; null without it.</param>
        public static JObject Info(IFlowsheet fs, List<SiteObject> windowSite = null)
        {
            var s = MaintenanceSettings.Load(fs);
            var model = SceneBuilder.Model(fs);
            var env = MaintenanceLayout.Find(model, fs, s, windowSite);
            var grid = GroundGrid.Build(model, fs, 3, windowSite);
            var laydowns = MaintenanceAccess.Laydowns(model, fs, env, grid, s);
            var reach = MaintenanceAccess.Check(grid, env, laydowns).ToDictionary(r => r.Id);
            var pads = CraneLift.Pads(model, fs, env, grid, s);
            Func<double[], JArray> arr = a => new JArray(a.Select(v => (object)Math.Round(v)));
            Func<string, JToken> way = id =>
            {
                Reach r;
                if (!reach.TryGetValue(id, out r)) return JValue.CreateNull();
                return r.Reachable ? (JToken)Math.Round(r.PathM, 1) : JValue.CreateNull();
            };
            var envelopes = new JArray(env.Select(e => new JObject
            {
                ["id"] = e.Id, ["item"] = e.Item, ["tag"] = e.Tag, ["kind"] = e.Kind, ["name"] = MaintenanceLayout.KindName(e.Kind),
                ["box"] = arr(e.Box), ["blockers"] = new JArray(e.Blockers.Cast<object>().ToArray()), ["flip"] = e.Flipped, ["heavy"] = e.HeavyLift,
                ["road"] = reach.ContainsKey(e.Id), ["reach"] = way(e.Id)
            }));
            var lays = new JArray(laydowns.Select(l => new JObject
            {
                ["id"] = l.Id, ["box"] = arr(l.Box), ["items"] = new JArray(l.Items.Cast<object>().ToArray()), ["user"] = l.User, ["reach"] = way(l.Id)
            }));
            var cranes = new JArray(pads.Select(p =>
            {
                var o = new JObject
                {
                    ["id"] = p.Id, ["lift"] = p.Lift, ["tag"] = p.Tag, ["kind"] = p.Kind, ["name"] = MaintenanceLayout.KindName(p.Kind),
                    ["found"] = p.Found, ["user"] = p.User, ["reach"] = p.Reachable, ["radius"] = p.RadiusM, ["hook"] = p.HookM,
                    ["blockers"] = new JArray(p.PathBlockers.Cast<object>().ToArray())
                };
                if (p.Found) { o["centre"] = arr(p.Centre); o["box"] = arr(p.Box); }
                return o;
            }));
            var off = new JArray(s.Items.Where(kv => kv.Value != null && kv.Value.Off).Select(kv => (object)kv.Key).ToArray());
            var settings = new JObject
            {
                ["on"] = s.On, ["drop"] = s.DropM, ["dropHeight"] = s.DropHeightM, ["valveIn"] = s.ValveInches, ["bundleExtraM"] = s.BundleExtraM,
                ["padM"] = s.PadM, ["radiusM"] = s.RadiusM, ["hookM"] = s.HookClearanceM, ["maxHookM"] = s.MaxHookM
            };
            return new JObject { ["envelopes"] = envelopes, ["laydowns"] = lays, ["pads"] = cranes, ["off"] = off, ["settings"] = settings, ["roads"] = grid.HasRoads };
        }

        /// <summary>
        /// Applies a change from the window: {op: "off" | "flip" (id, value), "pad" (id, x, y in m, or null), "laydown" (id,
        /// box [x0, y0, x1, y1] in m, or null), "set" (name, value), "on" (value)}. Returns an error text, or null.
        /// </summary>
        public static string Apply(MaintenanceSettings s, JObject m)
        {
            var op = (string)m["op"] ?? "";
            var id = (string)m["id"];
            switch (op)
            {
                case "off":
                case "flip":
                    if (string.IsNullOrEmpty(id)) return L10n.T("The change of an envelope needs its id.");
                    var e = s.Of(id, true);
                    var v = (bool?)m["value"] ?? true;
                    if (op == "off") e.Off = v; else e.Flip = v;
                    if (!e.Off && !e.Flip) s.Items.Remove(id);
                    return null;
                case "pad":
                    if (string.IsNullOrEmpty(id)) return L10n.T("The change of a crane pad needs its id.");
                    if (m["x"] == null || m["x"].Type == JTokenType.Null || m["y"] == null || m["y"].Type == JTokenType.Null) s.Pads.Remove(id);
                    else s.Pads[id] = new[] { (double)m["x"] * 1000, (double)m["y"] * 1000 };
                    return null;
                case "laydown":
                    if (string.IsNullOrEmpty(id)) return L10n.T("The change of a laydown area needs its id.");
                    var b = m["box"] as JArray;
                    if (b == null || b.Count != 4) s.Laydowns.Remove(id);
                    else s.Laydowns[id] = b.Select(x => (double)x * 1000).ToArray();
                    return null;
                case "on":
                    s.On = (bool?)m["value"] ?? true;
                    return null;
                case "set":
                    var name = (string)m["name"] ?? "";
                    double value;
                    try { value = (double)m["value"]; }
                    catch (Exception) { return L10n.T("The maintenance setting {0} needs a number.", name); }
                    if (!(value >= 0) || double.IsInfinity(value)) return L10n.T("The maintenance setting {0} needs a number.", name);
                    switch (name)
                    {
                        case "drop": s.DropM = value; break;
                        case "dropHeight": s.DropHeightM = value; break;
                        case "valveIn": s.ValveInches = value; break;
                        case "bundleExtraM": s.BundleExtraM = value; break;
                        case "padM": s.PadM = Math.Max(1, value); break;
                        case "radiusM": s.RadiusM = Math.Max(1, value); break;
                        case "hookM": s.HookClearanceM = value; break;
                        case "maxHookM": s.MaxHookM = Math.Max(1, value); break;
                        default: return L10n.T("The maintenance doesn't have a setting called {0}.", name);
                    }
                    return null;
                default:
                    return L10n.T("The maintenance doesn't have a change called {0}.", op);
            }
        }
    }
}
