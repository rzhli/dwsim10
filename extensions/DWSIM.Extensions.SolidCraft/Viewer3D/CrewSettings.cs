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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>A person of the plant's crew: who walks the rounds and the inspections in the DWSIM 3D window.</summary>
    public class CrewMember
    {
        [JsonProperty("id")] public string Id;
        [JsonProperty("name")] public string Name;
        /// <summary>"operator", "mechanic" or "engineer".</summary>
        [JsonProperty("role")] public string Role = "operator";
        /// <summary>The realistic character the person is drawn as ("operator-a" to "operator-d"), or "" for any.</summary>
        [JsonProperty("model")] public string Model = "";
        /// <summary>The colour of the coverall (a name of the window's list, such as "orange" or "navy"), or "" for one of the role's.</summary>
        [JsonProperty("cloth")] public string Cloth = "";
    }

    /// <summary>
    /// The crew of the plant, saved with the flowsheet: the people the rounds and the inspections of the DWSIM 3D window
    /// send out, by name. A flowsheet without a crew of its own has the four realistic characters of the window, each
    /// with a name.
    /// </summary>
    public class CrewSettings
    {
        public const string Key = "Plant3DCrew";
        public static readonly string[] Roles = { "operator", "mechanic", "engineer" };
        public static readonly string[] Models = { "operator-a", "operator-b", "operator-c", "operator-d" };
        public static readonly string[] Cloths = { "orange", "red", "royal blue", "navy", "grey", "green", "khaki" };

        [JsonProperty("v")] public int Version = 1;
        [JsonProperty("members")] public List<CrewMember> Members = new List<CrewMember>();

        /// <summary>The crew a flowsheet starts with.</summary>
        public static CrewSettings Default() => new CrewSettings
        {
            Members = new List<CrewMember>
            {
                new CrewMember { Id = "crew-1", Name = "Carlos Lima", Role = "operator", Model = "operator-a" },
                new CrewMember { Id = "crew-2", Name = "Ana Ribeiro", Role = "operator", Model = "operator-b" },
                new CrewMember { Id = "crew-3", Name = "Daniel Wagner", Role = "engineer", Model = "operator-c" },
                new CrewMember { Id = "crew-4", Name = "Nicolas Spogis", Role = "operator", Model = "operator-d" }
            }
        };

        static IDictionary<string, object> Props(IFlowsheet fs) => fs?.ExtraProperties as IDictionary<string, object>;

        public static CrewSettings Load(IFlowsheet fs)
        {
            var props = Props(fs);
            object value;
            if (props == null || !props.TryGetValue(Key, out value) || value == null) return Default();
            try
            {
                var s = JsonConvert.DeserializeObject<CrewSettings>(value.ToString()) ?? Default();
                if (s.Members == null) s.Members = new List<CrewMember>();
                s.Members.RemoveAll(m => m == null || string.IsNullOrWhiteSpace(m.Id));
                return s;
            }
            catch (Exception) { return Default(); }
        }

        public static void Save(IFlowsheet fs, CrewSettings s)
        {
            var props = Props(fs);
            if (props == null) return;
            if (s == null) props.Remove(Key);
            else props[Key] = JsonConvert.SerializeObject(s);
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
            if (text == null) props.Remove(Key);
            else props[Key] = text;
        }

        /// <summary>The member with an id, or with a name (case ignored), or null.</summary>
        public CrewMember Find(string idOrName)
        {
            if (string.IsNullOrWhiteSpace(idOrName)) return null;
            return Members.FirstOrDefault(m => m.Id == idOrName)
                ?? Members.FirstOrDefault(m => string.Equals((m.Name ?? "").Trim(), idOrName.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>A new member: its id is the first "crew-n" that is free.</summary>
        public CrewMember Add(string name, string role = "operator", string model = "", string cloth = "")
        {
            var n = 1;
            while (Members.Any(m => m.Id == "crew-" + n)) n++;
            var member = new CrewMember { Id = "crew-" + n, Name = name, Role = role, Model = model ?? "", Cloth = cloth ?? "" };
            Check(member);
            Members.Add(member);
            return member;
        }

        /// <summary>Refuses a member with an empty name, a role, a character or a colour the window doesn't know.</summary>
        public static void Check(CrewMember m)
        {
            if (string.IsNullOrWhiteSpace(m.Name)) throw new ArgumentException(L10n.T("A member of the crew needs a name."));
            if (!Roles.Contains(m.Role)) throw new ArgumentException(L10n.T("The role is one of {0}.", string.Join(", ", Roles)));
            if (!string.IsNullOrEmpty(m.Model) && !Models.Contains(m.Model)) throw new ArgumentException(L10n.T("The character is one of {0}, or empty.", string.Join(", ", Models)));
            if (!string.IsNullOrEmpty(m.Cloth) && !Cloths.Contains(m.Cloth)) throw new ArgumentException(L10n.T("The colour of the coverall is one of {0}, or empty.", string.Join(", ", Cloths)));
        }

        /// <summary>The crew as the scene carries it ("crew").</summary>
        public JArray ToJson() => new JArray(Members.Select(m => new JObject
        {
            ["id"] = m.Id, ["name"] = m.Name, ["role"] = m.Role, ["model"] = m.Model ?? "", ["cloth"] = m.Cloth ?? ""
        }));
    }
}
