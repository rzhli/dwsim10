//    The property packages that the New Simulation wizard recommends for a list of compounds.
//    Copyright 2026 Daniel Wagner Oliveira de Medeiros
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
using System.Text.RegularExpressions;
using DWSIM.Interfaces;
using DWSIM.Localization;

namespace DWSIM.Automation.DynamicRunner.Wizards
{
    /// <summary>A recommended property package, with the reason that the wizard shows on its tile.</summary>
    public sealed class PackageRecommendation
    {
        /// <summary>The name of the package as the flowsheet lists it in its available packages.</summary>
        public string Package { get; set; } = "";

        /// <summary>One sentence that says why the package fits the compounds. Empty for the general fallbacks.</summary>
        public string Reason { get; set; } = "";

        /// <summary>True when the package needs the three-phase flash (VLLE) for these compounds.</summary>
        public bool NeedsVlle { get; set; }
    }

    /// <summary>
    /// Simple local rules that recommend up to three property packages from the compounds of a simulation. The
    /// first rule that matches the compounds gives its packages in order; a package that isn't installed is skipped,
    /// and then Peng-Robinson and NRTL complete the list.
    /// </summary>
    public static class PackageRecommender
    {
        public const int MaxRecommendations = 3;

        private const string Water = "7732-18-5";
        private const string Ammonia = "7664-41-7";
        private const string HydrogenSulfide = "7783-06-4";
        private const string CarbonDioxide = "124-38-9";
        private const string Hydrogen = "1333-74-0";

        private static readonly HashSet<string> LightGases = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "7727-37-9", // nitrogen
            "7782-44-7", // oxygen
            CarbonDioxide,
            HydrogenSulfide,
            Hydrogen,
            "630-08-0", // carbon monoxide
            "7440-37-1", // argon
            "7440-59-7", // helium
        };

        /// <summary>The families of packages that the rules name, each with the ways that the package can be named.</summary>
        private static readonly Dictionary<string, string[]> Families = new Dictionary<string, string[]>
        {
            ["steam"] = new[] { "=Steam Tables (IAPWS-IF97)", "Steam Tables" },
            ["coolprop"] = new[] { "=CoolProp" },
            ["seawater"] = new[] { "=Seawater IAPWS-08", "Seawater" },
            ["enrtl"] = new[] { "Electrolyte NRTL", "eNRTL", "e-NRTL" },
            ["idealelec"] = new[] { "=Ideal Solution (Aqueous Electrolytes)" },
            ["liquac"] = new[] { "LIQUAC" },
            ["sourwater"] = new[] { "Sour Water" },
            ["pcsaft"] = new[] { "=PC-SAFT", "PC-SAFT" },
            ["gs"] = new[] { "=Grayson-Streed" },
            ["cs"] = new[] { "=Chao-Seader" },
            ["pr"] = new[] { "=Peng-Robinson (PR)" },
            ["lkp"] = new[] { "=Lee-Kesler-Plöcker" },
            ["srk"] = new[] { "=Soave-Redlich-Kwong (SRK)" },
            ["pr78"] = new[] { "=Peng-Robinson 1978 (PR78)" },
            ["cpa"] = new[] { "CPA" },
            ["nrtl"] = new[] { "=NRTL" },
            ["uniquac"] = new[] { "=UNIQUAC" },
            ["unifac"] = new[] { "=UNIFAC" },
        };

        /// <summary>
        /// The recommendations for a list of compounds. <paramref name="available"/> is the list of the packages
        /// that the flowsheet can create; <paramref name="binaryCoverage"/> counts, for "NRTL" and "UNIQUAC", the
        /// pairs of the compounds that have binary parameters (the wizard passes <see cref="CountBinaryPairs"/>).
        /// </summary>
        public static List<PackageRecommendation> Recommend(IList<ICompoundConstantProperties> compounds, IEnumerable<string> available,
                                                            Func<string, IList<ICompoundConstantProperties>, int> binaryCoverage = null)
        {
            var names = (available ?? Enumerable.Empty<string>()).ToList();
            var list = compounds?.Where(c => c != null).ToList() ?? new List<ICompoundConstantProperties>();
            var rule = Match(list, binaryCoverage);
            var result = new List<PackageRecommendation>();
            foreach (var family in rule.Families)
            {
                var name = Resolve(family, names);
                if (name == null || result.Any(r => r.Package == name)) continue;
                result.Add(new PackageRecommendation { Package = name, Reason = rule.Reason, NeedsVlle = rule.NeedsVlle && family == "pr" });
            }
            foreach (var family in new[] { "pr", "nrtl" })
            {
                var name = Resolve(family, names);
                if (name == null || result.Any(r => r.Package == name)) continue;
                result.Add(new PackageRecommendation { Package = name });
            }
            return result.Take(MaxRecommendations).ToList();
        }

        private sealed class Rule
        {
            public string[] Families = new string[0];
            public string Reason = "";
            public bool NeedsVlle;
            public Rule(string reason, params string[] families) { Reason = reason; Families = families; }
        }

        private static Rule Match(List<ICompoundConstantProperties> c, Func<string, IList<ICompoundConstantProperties>, int> binaryCoverage)
        {
            if (c.Count == 0) return new Rule("", "pr", "nrtl");
            bool hasWater = c.Any(IsWater);
            var others = c.Where(x => !IsWater(x)).ToList();

            if (hasWater && others.Count == 0)
                return new Rule(L10n.T("Water and steam alone are best described by the IAPWS tables."), "steam", "coolprop");
            if (c.Any(x => string.Equals(x.Name, "Salt", StringComparison.OrdinalIgnoreCase)))
                return new Rule(L10n.T("Seawater needs the IAPWS-08 model for its salinity."), "seawater", "steam");
            if (hasWater && c.Any(IsIonOrSalt))
                return new Rule(L10n.T("The mixture has dissolved salts or ions in water."), "enrtl", "idealelec", "liquac");
            if (hasWater && others.Any(IsSourGas) && others.All(x => IsSourGas(x) || IsNonPolarHydrocarbonOrGas(x)))
                return new Rule(L10n.T("Water with ammonia, hydrogen sulfide or carbon dioxide behaves like sour water."), "sourwater", "enrtl", "pr");
            if (c.Any(IsPolymer))
                return new Rule(L10n.T("Polymers need an equation of state built for chain molecules."), "pcsaft", "pr");
            if (c.Any(x => Cas(x) == Hydrogen) && c.Any(x => IsPseudo(x) || IsHeavyHydrocarbon(x)))
                return new Rule(L10n.T("Hydrogen-rich mixtures of heavy hydrocarbons suit the Grayson-Streed correlation."), "gs", "cs", "pr");
            if (c.Any(IsPseudo))
                return new Rule(L10n.T("Petroleum fractions are well described by a cubic equation of state."), "pr", "lkp", "srk");
            if (c.All(IsNonPolarHydrocarbonOrGas))
                return new Rule(L10n.T("Hydrocarbons and light gases are well described by a cubic equation of state."), "pr", "srk", "pr78");
            if (hasWater && others.All(IsNonPolarHydrocarbonOrGas))
                return new Rule(L10n.T("Hydrocarbons with water need a model that predicts two liquid phases."), "pr", "cpa", "srk") { NeedsVlle = true };
            if (others.Any(IsPolar))
            {
                var nrtl = binaryCoverage?.Invoke("NRTL", c) ?? 0;
                var uniquac = binaryCoverage?.Invoke("UNIQUAC", c) ?? 0;
                var pairs = c.Count * (c.Count - 1) / 2;
                if (binaryCoverage != null && pairs > 0 && Math.Max(nrtl, uniquac) * 2 < pairs)
                    return new Rule(L10n.T("Polar compounds need an activity coefficient model, and most pairs of these compounds don't have binary parameters, so UNIFAC predicts them."), "unifac", "nrtl", "uniquac");
                var reason = L10n.T("Polar compounds need an activity coefficient model.");
                return uniquac > nrtl ? new Rule(reason, "uniquac", "nrtl", "unifac") : new Rule(reason, "nrtl", "uniquac", "unifac");
            }
            return new Rule("", "pr", "nrtl");
        }

        /// <summary>The name of a package of a family in the list of the available packages, or Nothing.</summary>
        private static string Resolve(string family, List<string> available)
        {
            if (!Families.TryGetValue(family, out var patterns)) return null;
            foreach (var p in patterns)
            {
                string hit;
                if (p.StartsWith("="))
                    hit = available.FirstOrDefault(a => string.Equals(a, p.Substring(1), StringComparison.OrdinalIgnoreCase));
                else
                    hit = available.FirstOrDefault(a => a.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0);
                if (hit != null) return hit;
            }
            return null;
        }

        /// <summary>The number of pairs of the compounds that have binary parameters in the NRTL or UNIQUAC databank.</summary>
        public static int CountBinaryPairs(string model, IList<ICompoundConstantProperties> compounds)
        {
            try
            {
                Func<string, string, bool> has;
                if (string.Equals(model, "NRTL", StringComparison.OrdinalIgnoreCase))
                {
                    var ip = new DWSIM.Thermodynamics.PropertyPackages.Auxiliary.NRTL().InteractionParameters;
                    has = (a, b) => (ip.ContainsKey(a) && ip[a].ContainsKey(b)) || (ip.ContainsKey(b) && ip[b].ContainsKey(a));
                }
                else
                {
                    var ip = new DWSIM.Thermodynamics.PropertyPackages.Auxiliary.UNIQUAC().InteractionParameters;
                    has = (a, b) => (ip.ContainsKey(a) && ip[a].ContainsKey(b)) || (ip.ContainsKey(b) && ip[b].ContainsKey(a));
                }
                var n = 0;
                for (int i = 0; i < compounds.Count; i++)
                    for (int j = i + 1; j < compounds.Count; j++)
                        if (has(compounds[i].Name, compounds[j].Name)) n++;
                return n;
            }
            catch
            {
                return 0;
            }
        }

        private static string Cas(ICompoundConstantProperties c) => (c.CAS_Number ?? "").Trim();

        private static bool IsWater(ICompoundConstantProperties c) => Cas(c) == Water || string.Equals(c.Name, "Water", StringComparison.OrdinalIgnoreCase);

        private static bool IsIonOrSalt(ICompoundConstantProperties c) => c.IsIon || c.IsSalt || c.IsHydratedSalt || c.Charge != 0;

        private static bool IsSourGas(ICompoundConstantProperties c) => Cas(c) == Ammonia || Cas(c) == HydrogenSulfide || Cas(c) == CarbonDioxide;

        private static bool IsPseudo(ICompoundConstantProperties c) => c.IsPF == 1 || c.IsHYPO == 1 || c.IsBlackOil;

        private static bool IsPolymer(ICompoundConstantProperties c)
        {
            try { return DWSIM.Thermodynamics.Polymers.PolymerCharacterization.IsPolymerPseudoCompound(c); }
            catch { return false; }
        }

        /// <summary>The atoms of a compound, from its elements or, when they are missing, from its formula.</summary>
        private static Dictionary<string, int> Atoms(ICompoundConstantProperties c)
        {
            var atoms = new Dictionary<string, int>();
            if (c.Elements != null && c.Elements.Count > 0)
            {
                foreach (System.Collections.DictionaryEntry e in c.Elements)
                {
                    int n;
                    try { n = Convert.ToInt32(e.Value); } catch { n = 1; }
                    atoms[e.Key.ToString()] = n;
                }
                return atoms;
            }
            foreach (Match m in Regex.Matches(c.Formula ?? "", @"([A-Z][a-z]?)(\d*)"))
            {
                var n = m.Groups[2].Value.Length > 0 ? int.Parse(m.Groups[2].Value) : 1;
                atoms[m.Groups[1].Value] = (atoms.TryGetValue(m.Groups[1].Value, out var k) ? k : 0) + n;
            }
            return atoms;
        }

        private static bool IsHydrocarbon(ICompoundConstantProperties c)
        {
            var a = Atoms(c);
            return a.ContainsKey("C") && a.ContainsKey("H") && a.Keys.All(k => k == "C" || k == "H");
        }

        private static bool IsHeavyHydrocarbon(ICompoundConstantProperties c) => IsHydrocarbon(c) && Atoms(c)["C"] >= 7;

        private static bool IsNonPolarHydrocarbonOrGas(ICompoundConstantProperties c) =>
            IsPseudo(c) || LightGases.Contains(Cas(c)) || IsHydrocarbon(c);

        /// <summary>
        /// A compound with a dipole moment above 1 debye. When the databank doesn't give the dipole moment, an organic
        /// compound with oxygen or nitrogen counts as polar.
        /// </summary>
        private static bool IsPolar(ICompoundConstantProperties c)
        {
            if (IsWater(c) || LightGases.Contains(Cas(c))) return false;
            var mu = c.Dipole_Moment;
            if (mu > 0)
            {
                // the databanks store the dipole moment in C.m; a value above 1e-20 is already in debye
                var debye = mu < 1e-20 ? mu / 3.33564e-30 : mu;
                return debye > 1.0;
            }
            var a = Atoms(c);
            return a.ContainsKey("C") && (a.ContainsKey("O") || a.ContainsKey("N"));
        }
    }
}
