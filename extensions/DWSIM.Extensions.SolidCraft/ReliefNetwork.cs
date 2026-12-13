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
using System.Reflection;
using DWSIM.Interfaces;
using DWSIM.Localization;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>
    /// The relief system as a flare network the flowsheet calculates: the Pipe Network of DWSIM Premium+ builds it from
    /// the relief the user generated in the plant model (the valves, the laterals and the header with their lengths and
    /// rises, the knock-out drum and the flare). DWSIM open doesn't have the Pipe Network, so this class finds its builder
    /// by name among the loaded assemblies: a static class <see cref="TypeName"/> with <c>string Status(IFlowsheet)</c>
    /// and <c>string Build(IFlowsheet)</c>, both answering JSON.
    /// </summary>
    public static class ReliefNetwork
    {
        public const string TypeName = "DWSIM.UnitOperations.PipeNetwork.Relief.PlantReliefNetwork";

        static Type Builder()
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    var t = asm.GetType(TypeName, false);
                    if (t != null) return t;
                }
                catch (Exception) { }
            }
            return null;
        }

        static JObject Call(string method, IFlowsheet fs)
        {
            var t = Builder();
            var m = t?.GetMethod(method, BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(IFlowsheet) }, null);
            if (m == null) return null;
            try { return JObject.Parse((string)m.Invoke(null, new object[] { fs })); }
            catch (TargetInvocationException ex) { return new JObject { ["success"] = false, ["message"] = ex.InnerException?.Message ?? ex.Message }; }
        }

        /// <summary>
        /// Whether this DWSIM can build the network: {available (the Pipe Network is there), licensed (the subscription
        /// covers it), network (the tag of the network built before, or null)}.
        /// </summary>
        public static JObject Status(IFlowsheet fs)
        {
            var s = Call("Status", fs) ?? new JObject();
            s["available"] = Builder() != null;
            if (s["licensed"] == null) s["licensed"] = false;
            return s;
        }

        /// <summary>Builds the network: {success, message, tag}.</summary>
        public static JObject Build(IFlowsheet fs)
        {
            return Call("Build", fs) ?? new JObject
            {
                ["success"] = false,
                ["message"] = L10n.T("The flare network that the flowsheet calculates comes with the Pipe Network of DWSIM Premium+.")
            };
        }
    }
}
