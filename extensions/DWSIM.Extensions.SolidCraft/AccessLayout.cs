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
    /// <summary>
    /// The access of the plant that the user drew, accepted or recognised in an imported model or a point cloud, saved
    /// with the flowsheet (key <see cref="Key"/>, open JSON, mm, Z up): platforms as outlines at a height, ladders and
    /// stairways, and the ids of DWSIM's own access the user took away. <see cref="PlantAccess.Build(PlantModel, AccessLayout, ICollection{string}, bool)"/>
    /// joins it to the access DWSIM makes.
    /// </summary>
    public class AccessLayout
    {
        public const string Key = "Plant3DAccess";

        [JsonProperty("v")] public int Version = 1;
        [JsonProperty("decks")] public List<Deck> Decks = new List<Deck>();
        [JsonProperty("ladders")] public List<Ladder> Ladders = new List<Ladder>();
        [JsonProperty("stairs")] public List<Stair> Stairs = new List<Stair>();
        /// <summary>The ids of DWSIM's rings, ladders and valve decks the user took away (they stay away when the model is built again).</summary>
        [JsonProperty("removed")] public List<string> Removed = new List<string>();

        /// <summary>A platform: its outline in plan (x, y mm, in order round it) at the height of its top.</summary>
        public class Deck
        {
            [JsonProperty("id")] public string Id;
            [JsonProperty("tag", NullValueHandling = NullValueHandling.Ignore)] public string Tag;
            [JsonProperty("source")] public string Source = PlantAccess.User;
            /// <summary>The window draws it; else it is only data over the steel of an imported model.</summary>
            [JsonProperty("drawn")] public bool Drawn = true;
            [JsonProperty("top")] public double Top;
            [JsonProperty("poly")] public List<double[]> Poly = new List<double[]>();
            /// <summary>More outlines of the same platform at its height (the panels of grating beside the first one), or null.</summary>
            [JsonProperty("more", NullValueHandling = NullValueHandling.Ignore)] public List<List<double[]>> More;
            [JsonProperty("handrail")] public bool Handrail = true;
            [JsonProperty("knee")] public bool KneeRail = true;
            [JsonProperty("toe")] public bool ToeBoard = true;
            /// <summary>The group of the imported model it was recognised in, if any.</summary>
            [JsonProperty("group", NullValueHandling = NullValueHandling.Ignore)] public string Group;
        }

        /// <summary>A vertical ladder: the middle of its foot (x, y, z mm), its top (z mm) and the side the climber's back is on (x, y).</summary>
        public class Ladder
        {
            [JsonProperty("id")] public string Id;
            [JsonProperty("source")] public string Source = PlantAccess.User;
            [JsonProperty("drawn")] public bool Drawn = true;
            [JsonProperty("foot")] public double[] Foot;
            [JsonProperty("top")] public double Top;
            [JsonProperty("out")] public double[] Out;
            [JsonProperty("cage")] public bool Cage;
            [JsonProperty("group", NullValueHandling = NullValueHandling.Ignore)] public string Group;
        }

        /// <summary>A stairway from the middle of its first step (x, y, z mm) to the middle of its landing edge at a deck.</summary>
        public class Stair
        {
            [JsonProperty("id")] public string Id;
            [JsonProperty("source")] public string Source = PlantAccess.User;
            [JsonProperty("drawn")] public bool Drawn = true;
            [JsonProperty("deck")] public string Deck;
            [JsonProperty("foot")] public double[] Foot;
            [JsonProperty("head")] public double[] Head;
            [JsonProperty("width")] public double Width = PlantAccess.StairWidthMm;
            [JsonProperty("group", NullValueHandling = NullValueHandling.Ignore)] public string Group;
        }

        /// <summary>Whether the user has any access of their own (drawn, accepted or recognised).</summary>
        [JsonIgnore] public bool HasOwn => Decks.Count > 0 || Ladders.Count > 0 || Stairs.Count > 0;

        [JsonIgnore] public bool IsEmpty => !HasOwn && Removed.Count == 0;

        /// <summary>A new id with a prefix ("deck", "ladder", "stair") that the layout does not use yet.</summary>
        public string NewId(string prefix)
        {
            var used = new HashSet<string>(Decks.Select(d => d.Id).Concat(Ladders.Select(l => l.Id)).Concat(Stairs.Select(s => s.Id)));
            for (var n = 1; ; n++)
            {
                var id = "user-" + prefix + "-" + n.ToString(CultureInfo.InvariantCulture);
                if (!used.Contains(id)) return id;
            }
        }

        /// <summary>
        /// Applies an edit of the window ("access.edit"): {op: "add", deck | ladder | stair}, {op: "set", id, and the
        /// fields to change}, {op: "remove", id}, {op: "accept", proposal} or {op: "discard", deck}. Lengths in mm, Z up.
        /// Returns what is wrong with it, or null; <paramref name="id"/> is the item added or changed.
        /// </summary>
        public string Apply(JObject m, out string id)
        {
            id = null;
            var op = (string)m["op"] ?? "";
            switch (op)
            {
                case "add":
                    if (m["deck"] is JObject dk)
                    {
                        var d = new Deck { Id = NewId("deck") };
                        var wrong = ReadDeck(dk, d, true);
                        if (wrong != null) return wrong;
                        Decks.Add(d);
                        id = d.Id;
                        return null;
                    }
                    if (m["ladder"] is JObject ld)
                    {
                        var l = new Ladder { Id = NewId("ladder") };
                        var wrong = ReadLadder(ld, l);
                        if (wrong != null) return wrong;
                        Ladders.Add(l);
                        id = l.Id;
                        return null;
                    }
                    if (m["stair"] is JObject sd)
                    {
                        var s = new Stair { Id = NewId("stair") };
                        var wrong = ReadStair(sd, s);
                        if (wrong != null) return wrong;
                        Stairs.Add(s);
                        id = s.Id;
                        return null;
                    }
                    return L10n.T("the edit must add a deck, a ladder or a stairway");
                case "set":
                    {
                        var key = (string)m["id"];
                        id = key;
                        var d = Decks.FirstOrDefault(x => x.Id == key);
                        if (d != null) return ReadDeck(m, d, false);
                        var l = Ladders.FirstOrDefault(x => x.Id == key);
                        if (l != null) return ReadLadder(m, l);
                        var s = Stairs.FirstOrDefault(x => x.Id == key);
                        if (s != null) return ReadStair(m, s);
                        return L10n.T("there is no platform, ladder or stairway '{0}' of the user's", key ?? "");
                    }
                case "remove":
                    {
                        var key = (string)m["id"];
                        id = key;
                        if (string.IsNullOrEmpty(key)) return L10n.T("the edit must name what it takes away");
                        var mine = Decks.RemoveAll(x => x.Id == key) + Ladders.RemoveAll(x => x.Id == key) + Stairs.RemoveAll(x => x.Id == key);
                        if (mine > 0)
                        {
                            // the ways up to a platform that is gone go with it
                            Stairs.RemoveAll(x => x.Deck == key);
                            return null;
                        }
                        if (key.StartsWith("user-", StringComparison.Ordinal)) return L10n.T("there is no platform, ladder or stairway '{0}' of the user's", key);
                        // DWSIM's own access: it stays away when the model is built again
                        if (!Removed.Contains(key)) Removed.Add(key);
                        return null;
                    }
                case "accept":
                    {
                        var p = m["proposal"] as JObject;
                        var c = p?["c"] as JArray;
                        double sx, sy;
                        if (p == null || c == null || c.Count < 3 || !Num(p["sx"], out sx) || !Num(p["sy"], out sy))
                            return L10n.T("the proposal must have the centre and the size of its deck");
                        double cx = (double)c[0], cy = (double)c[1], top = (double)c[2];
                        var d = new Deck
                        {
                            Id = NewId("deck"), Source = PlantAccess.Generator, Drawn = true, Top = top, Tag = (string)p["tag"],
                            Poly = new List<double[]> { new[] { cx - sx / 2, cy - sy / 2 }, new[] { cx + sx / 2, cy - sy / 2 }, new[] { cx + sx / 2, cy + sy / 2 }, new[] { cx - sx / 2, cy + sy / 2 } }
                        };
                        Decks.Add(d);
                        if (p["stairway"] is JObject st)
                        {
                            var s = new Stair { Id = NewId("stair"), Source = PlantAccess.Generator, Deck = d.Id };
                            var wrong = ReadStair(st, s);
                            if (wrong == null) Stairs.Add(s);
                        }
                        if (p["ladder"] is JObject lt)
                        {
                            var l = new Ladder { Id = NewId("ladder"), Source = PlantAccess.Generator };
                            var wrong = ReadLadder(lt, l);
                            if (wrong == null) Ladders.Add(l);
                        }
                        id = d.Id;
                        // the proposal is not made again
                        var was = (string)p["deck"];
                        if (!string.IsNullOrEmpty(was) && !Removed.Contains(was)) Removed.Add(was);
                        return null;
                    }
                case "adopt":
                    {
                        // the access recognised in an imported model or a point cloud, with the ids it was found with
                        var used = new HashSet<string>(Decks.Select(x => x.Id).Concat(Ladders.Select(x => x.Id)).Concat(Stairs.Select(x => x.Id)));
                        var n = 0;
                        foreach (var t in (m["decks"] as JArray ?? new JArray()).OfType<JObject>())
                        {
                            var d = new Deck { Id = (string)t["id"], Source = PlantAccess.Model, Drawn = false };
                            if (!Foreign(d.Id) || used.Contains(d.Id) || Removed.Contains(d.Id)) continue;
                            var wrong = ReadDeck(t, d, true);
                            if (wrong != null) return wrong;
                            Decks.Add(d);
                            used.Add(d.Id);
                            n++;
                        }
                        foreach (var t in (m["ladders"] as JArray ?? new JArray()).OfType<JObject>())
                        {
                            var l = new Ladder { Id = (string)t["id"], Source = PlantAccess.Model, Drawn = false };
                            if (!Foreign(l.Id) || used.Contains(l.Id) || Removed.Contains(l.Id)) continue;
                            var wrong = ReadLadder(t, l);
                            if (wrong != null) return wrong;
                            Ladders.Add(l);
                            used.Add(l.Id);
                            n++;
                        }
                        foreach (var t in (m["stairs"] as JArray ?? new JArray()).OfType<JObject>())
                        {
                            var s = new Stair { Id = (string)t["id"], Source = PlantAccess.Model, Drawn = false };
                            if (!Foreign(s.Id) || used.Contains(s.Id) || Removed.Contains(s.Id)) continue;
                            var wrong = ReadStair(t, s);
                            if (wrong != null) return wrong;
                            Stairs.Add(s);
                            used.Add(s.Id);
                            n++;
                        }
                        if (n == 0) return L10n.T("there is nothing new to keep of the access found");
                        id = n.ToString(CultureInfo.InvariantCulture);
                        return null;
                    }
                case "discard":
                    {
                        id = (string)m["deck"];
                        if (string.IsNullOrEmpty(id)) return L10n.T("the edit must name the proposal it discards");
                        if (!Removed.Contains(id)) Removed.Add(id);
                        return null;
                    }
            }
            return L10n.T("the edit of the access must be add, set, remove, accept, adopt or discard");
        }

        /// <summary>An id of access found in an imported model or a point cloud.</summary>
        static bool Foreign(string id) => id != null && (id.StartsWith("model-", StringComparison.Ordinal) || id.StartsWith("cloud-", StringComparison.Ordinal));

        static bool Num(JToken t, out double v)
        {
            v = 0;
            if (t == null || (t.Type != JTokenType.Float && t.Type != JTokenType.Integer)) return false;
            v = (double)t;
            return !double.IsNaN(v) && !double.IsInfinity(v);
        }

        static double[] Point(JToken t, int n)
        {
            var a = t as JArray;
            if (a == null || a.Count < n) return null;
            var p = new double[n];
            for (var i = 0; i < n; i++)
                if (!Num(a[i], out p[i])) return null;
            return p;
        }

        static void Flag(JObject m, string key, ref bool field)
        {
            if (m[key] != null && m[key].Type == JTokenType.Boolean) field = (bool)m[key];
        }

        static string ReadDeck(JObject m, Deck d, bool full)
        {
            if (m["poly"] != null || full)
            {
                var poly = (m["poly"] as JArray)?.Select(q => Point(q, 2)).ToList();
                if (poly == null || poly.Count < 3 || poly.Any(q => q == null)) return L10n.T("a platform needs an outline of three corners or more");
                d.Poly = poly;
            }
            if (m["more"] is JArray more)
            {
                var list = new List<List<double[]>>();
                foreach (var part in more)
                {
                    var q = (part as JArray)?.Select(x => Point(x, 2)).ToList();
                    if (q == null || q.Count < 3 || q.Any(x => x == null)) return L10n.T("a platform needs an outline of three corners or more");
                    list.Add(q);
                }
                d.More = list.Count > 0 ? list : null;
            }
            if (m["group"] != null) d.Group = (string)m["group"];
            double top;
            if (m["top"] != null || full)
            {
                if (!Num(m["top"], out top) || top < 200 || top > 150000) return L10n.T("the height of a platform must be from 0.2 to 150 m");
                d.Top = top;
            }
            if (m["tag"] != null) d.Tag = ((string)m["tag"] ?? "").Trim();
            Flag(m, "drawn", ref d.Drawn);
            Flag(m, "handrail", ref d.Handrail);
            Flag(m, "knee", ref d.KneeRail);
            Flag(m, "toe", ref d.ToeBoard);
            if (m["source"] != null) d.Source = (string)m["source"];
            return null;
        }

        static string ReadLadder(JObject m, Ladder l)
        {
            if (m["foot"] != null || l.Foot == null)
            {
                var foot = Point(m["foot"], 3);
                if (foot == null) return L10n.T("a ladder needs the place of its foot");
                l.Foot = foot;
            }
            double top;
            if (m["top"] != null || l.Top == 0)
            {
                if (!Num(m["top"], out top) || top < l.Foot[2] + 300) return L10n.T("a ladder must climb at least 0.3 m");
                l.Top = top;
            }
            if (m["out"] != null || l.Out == null)
            {
                var o = Point(m["out"], 2);
                if (o == null || Math.Abs(o[0]) + Math.Abs(o[1]) < 1e-6) return L10n.T("a ladder needs the side its climber stands on");
                l.Out = o;
            }
            Flag(m, "cage", ref l.Cage);
            Flag(m, "drawn", ref l.Drawn);
            if (m["group"] != null) l.Group = (string)m["group"];
            if (m["source"] != null) l.Source = (string)m["source"];
            return null;
        }

        static string ReadStair(JObject m, Stair s)
        {
            if (m["foot"] != null || s.Foot == null)
            {
                var foot = Point(m["foot"], 3);
                var head = Point(m["head"], 3);
                if (foot == null || head == null || head[2] - foot[2] < 200) return L10n.T("a stairway needs its foot and its head, the head at least 0.2 m higher");
                s.Foot = foot;
                s.Head = head;
            }
            double w;
            if (m["width"] != null)
            {
                if (!Num(m["width"], out w) || w < 400 || w > 3000) return L10n.T("the width of a stairway must be from 0.4 to 3 m");
                s.Width = w;
            }
            if (m["deck"] != null) s.Deck = (string)m["deck"];
            Flag(m, "drawn", ref s.Drawn);
            if (m["group"] != null) s.Group = (string)m["group"];
            if (m["source"] != null) s.Source = (string)m["source"];
            return null;
        }

        static IDictionary<string, object> Props(IFlowsheet fs) => fs?.ExtraProperties as IDictionary<string, object>;

        /// <summary>The access the user saved with the flowsheet; an empty one when it has none or its text does not read.</summary>
        public static AccessLayout Load(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return new AccessLayout();
            try
            {
                var a = JsonConvert.DeserializeObject<AccessLayout>(value.ToString()) ?? new AccessLayout();
                if (a.Decks == null) a.Decks = new List<Deck>();
                if (a.Ladders == null) a.Ladders = new List<Ladder>();
                if (a.Stairs == null) a.Stairs = new List<Stair>();
                if (a.Removed == null) a.Removed = new List<string>();
                a.Decks.RemoveAll(d => d?.Id == null);
                a.Ladders.RemoveAll(l => l?.Id == null);
                a.Stairs.RemoveAll(s => s?.Id == null);
                return a;
            }
            catch (Exception) { return new AccessLayout(); }
        }

        /// <summary>The text the flowsheet keeps (for the undo of the window), or null.</summary>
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
            if (text == null) props.Remove(Key);
            else props[Key] = text;
        }

        /// <summary>Saves the access with the flowsheet; an empty one takes the key away.</summary>
        public static void Save(IFlowsheet fs, AccessLayout a)
        {
            var props = Props(fs);
            if (props == null) return;
            if (a == null || a.IsEmpty) props.Remove(Key);
            else props[Key] = JsonConvert.SerializeObject(a);
        }

        /// <summary>
        /// The flowsheet objects that a group of the imported plant model stands for, when the model's view is ready
        /// (the window then draws the model there instead of DWSIM's equipment, and its own platforms with it).
        /// </summary>
        public static HashSet<string> Modelled(IFlowsheet fs)
        {
            var set = new HashSet<string>();
            try
            {
                var m = Viewer3D.ModelImport.ModelStore.Load(fs);
                if (m == null || m.Groups.Count == 0) return set;
                if (!System.IO.File.Exists(Viewer3D.ModelImport.ModelImporter.ViewPathOf(m.Model))) return set;
                foreach (var g in m.Groups)
                    if (g.Min != null && g.Max != null)
                        foreach (var o in g.Objects()) set.Add(o);
            }
            catch (Exception) { }
            return set;
        }

        /// <summary>Whether the flowsheet has an imported plant model.</summary>
        public static bool HasModel(IFlowsheet fs)
        {
            try { return Viewer3D.ModelImport.ModelStore.Load(fs) != null; }
            catch (Exception) { return false; }
        }
    }
}
