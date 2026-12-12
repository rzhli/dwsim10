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

namespace DWSIM.Extensions.SolidCraft
{
    // The treatment plant units of the wastewater extension. They live in a library this one
    // doesn't reference, so their settings (the number of tanks, the volume and the aeration of
    // each, the clarifier, the channels of a separator) are read by the names of their properties.
    // When a property isn't there, the unit falls back to its family's shape.
    public static partial class PlantModelBuilder
    {
        static object Setting(ISimulationObject obj, string name)
        {
            try { return obj.GetType().GetProperty(name)?.GetValue(obj); }
            catch { return null; }
        }

        static double SettingValue(ISimulationObject obj, string name, double fallback)
        {
            var v = Setting(obj, name);
            if (v == null) return fallback;
            try
            {
                var x = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                return double.IsNaN(x) || double.IsInfinity(x) ? fallback : x;
            }
            catch { return fallback; }
        }

        static double[] SettingList(ISimulationObject obj, string name)
        {
            var text = Setting(obj, name) as string;
            if (string.IsNullOrWhiteSpace(text)) return new double[0];
            return text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(t => double.TryParse(t.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var x) ? x : double.NaN)
                .ToArray();
        }

        static double At(double[] list, int i, double fallback)
        {
            if (list.Length == 0) return fallback;
            var x = list[Math.Min(i, list.Length - 1)];
            return double.IsNaN(x) ? fallback : x;
        }

        /// <summary>
        /// The drawing of a wastewater unit from its own settings, or null when the unit isn't one of
        /// them. The item draws all its tanks or reactors, so the caller doesn't repeat it as a train.
        /// </summary>
        static EquipmentItem WastewaterUnit(ISimulationObject obj, Sizing s, string tag)
        {
            EquipmentItem item;
            switch (obj.GetType().Name)
            {
                case "ActivatedSludgeUnitOperation":
                case "MovingBedBiofilmReactorUnitOperation":
                case "MembraneAeratedBiofilmReactorUnitOperation":
                    item = ActivatedSludgeItem(obj, s);
                    break;

                case "DeammonificationUnitOperation":
                    {
                        // a two-stage carrier reactor sized for the nitrogen load it publishes, or for a day
                        var v = VolumeOf(s, 86400, 50, 20000, out var est);
                        item = EquipmentTemplates.AerationTank(new[]
                        {
                            new EquipmentTemplates.Zone(v / 2, EquipmentTemplates.ZoneKind.Carriers),
                            new EquipmentTemplates.Zone(v / 2, EquipmentTemplates.ZoneKind.Carriers),
                        }, 5000);
                        Describe(item, "Volume (m3)", v, est);
                        break;
                    }

                case "SequencingBatchReactorUnitOperation":
                    {
                        var n = (int)Clamp(SettingValue(obj, "Reactors", 2), 1, 8);
                        var v = Clamp(SettingValue(obj, "MaxVolume", 3000), 20, 50000);
                        var depth = Clamp(SettingValue(obj, "Depth", 5), 2, 10) * 1000;
                        item = EquipmentTemplates.SequencingBatchReactors(n, v, depth);
                        item.Properties["Reactors"] = n.ToString(CultureInfo.InvariantCulture);
                        Describe(item, "Volume of each reactor (m3)", v, false);
                        Describe(item, "Water depth (m)", depth / 1000, false);
                        break;
                    }

                case "FlotationUnitOperation":
                    {
                        var load = Clamp(SettingValue(obj, "SurfaceLoading", 6), 1, 30);   // m/h
                        var area = Clamp(s.Q * 3600 / load, 5, 400);
                        item = EquipmentTemplates.Flotation(area);
                        Describe(item, "Surface area (m2)", area, true);
                        break;
                    }

                case "OilWaterSeparatorUnitOperation":
                    {
                        var n = (int)Clamp(SettingValue(obj, "Channels", 1), 1, 6);
                        var w = SettingValue(obj, "ChannelWidth", 3.33) * 1000;
                        var d = SettingValue(obj, "ChannelDepth", 1.67) * 1000;
                        var l = SettingValue(obj, "ChannelLength", 29.1) * 1000;
                        var covered = SettingValue(obj, "Covered", 1) > 0.5;
                        item = EquipmentTemplates.OilSeparator(n, w, d, l, covered);
                        item.Properties["Channels"] = n.ToString(CultureInfo.InvariantCulture);
                        Describe(item, "Channel length (m)", l / 1000, false);
                        break;
                    }

                case "TertiaryFilterUnitOperation":
                    {
                        var rate = Clamp(SettingValue(obj, "FiltrationRate", 10), 2, 30);   // m/h
                        var area = Clamp(s.Q * 3600 / rate, 10, 3000);
                        var cells = (int)Clamp(Math.Ceiling(area / 60), 2, 24);
                        item = EquipmentTemplates.SandFilters(cells, area / cells);
                        item.Properties["Filter cells"] = cells.ToString(CultureInfo.InvariantCulture);
                        Describe(item, "Filter area (m2)", area, true);
                        break;
                    }

                case "ChlorineContactUnitOperation":
                    {
                        var v = Clamp(SettingValue(obj, "Volume", s.V > 0 ? s.V : 500), 10, 20000);
                        item = EquipmentTemplates.ContactChannel(v);
                        Describe(item, "Volume (m3)", v, false);
                        break;
                    }

                case "UvDisinfectionUnitOperation":
                    {
                        // one channel for about 0.25 m3/s, 1.5 m wide
                        var n = (int)Clamp(Math.Ceiling(s.Q / 0.25), 1, 6);
                        var w = Clamp(s.Q / n / (0.3 * 1.5) * 1000, 600, 2500);
                        item = EquipmentTemplates.UvChannels(n, w);
                        item.Properties["Channels"] = n.ToString(CultureInfo.InvariantCulture);
                        break;
                    }

                case "StabilizationPondUnitOperation":
                    {
                        var area = Clamp(SettingValue(obj, "Area", 10000), 100, 500000);
                        var ratio = Clamp(SettingValue(obj, "LengthToWidth", 3), 1, 8);
                        var maturation = SettingValue(obj, "PondType", 0) > 0.5;
                        item = EquipmentTemplates.Pond(area, ratio, maturation);
                        Describe(item, "Area (m2)", area, false);
                        break;
                    }

                case "UasbReactorUnitOperation":
                    {
                        var v = Clamp(SettingValue(obj, "Volume", s.V > 0 ? s.V : 1000), 20, 50000);
                        var h = Clamp(SettingValue(obj, "ReactorHeight", 4.5), 3, 9) * 1000;
                        item = EquipmentTemplates.Uasb(v, h);
                        Describe(item, "Volume (m3)", v, false);
                        Describe(item, "Height (mm)", h, false);
                        break;
                    }

                case "InfluentCharacterizationUnitOperation":
                    {
                        // the raw sewage arrives at the inlet works; a small feed named for a carbon
                        // source or a chemical is a dosing station
                        var name = ((tag ?? "") + " " + (obj.GraphicObject?.Description ?? "")).ToLowerInvariant();
                        var q = 0.0;
                        try
                        {
                            var o = OutletStream(obj.GraphicObject, 0);
                            if (o != null) q = Finite(o.GetVolumetricFlow());
                        }
                        catch { }
                        var dosing = new[] { "carb", "methanol", "acetate", "ethanol", "glycerol", "dos", "chemical", "reagent", "fecl", "alum" }.Any(name.Contains)
                            || (q > 0 && q < 0.002);
                        if (dosing)
                        {
                            item = EquipmentTemplates.StorageTank(2400, 3000);
                            EquipmentTemplates.Attach(item, EquipmentTemplates.Pump(0.6), new Vec3(2500, 0, 0), "dosing pump");
                            item.Properties["Drawn as"] = "dosing station";
                            return item;
                        }
                        item = EquipmentTemplates.Headworks(q > 0 ? q : 0.25);
                        item.Properties["Drawn as"] = "inlet works";
                        if (q > 0) Describe(item, "Flow (m3/s)", q, false);
                        return item;
                    }

                default:
                    return null;
            }
            return item;
        }

        /// <summary>
        /// An activated sludge unit: its tanks as zones of one aeration tank (or an oxidation ditch),
        /// with the clarifier that the unit models inside it beside the tank.
        /// </summary>
        static EquipmentItem ActivatedSludgeItem(ISimulationObject obj, Sizing s)
        {
            var mbbr = obj.GetType().Name.StartsWith("MovingBed", StringComparison.Ordinal);
            var mabr = obj.GetType().Name.StartsWith("MembraneAerated", StringComparison.Ordinal);
            var tanks = (int)Clamp(SettingValue(obj, "Tanks", s.Sections > 0 ? s.Sections : 5), 1, 24);
            var volumes = SettingList(obj, "VolumesText");
            var modes = SettingList(obj, "ModesText");
            var biofilm = SettingList(obj, "BiofilmText");
            var clarifier = (int)Math.Round(SettingValue(obj, "Clarifier", 0));
            var depth = Clamp(SettingValue(obj, "Depth", 4), 2, 10) * 1000;
            var total = s.V > 0 ? s.V : 0;
            var fallbackVolume = total > 0 ? total / tanks : 1000;

            EquipmentItem item;
            if ((int)Math.Round(SettingValue(obj, "RecycleMode", 0)) == 2)
            {
                var v = Enumerable.Range(0, tanks).Sum(i => At(volumes, i, fallbackVolume));
                item = EquipmentTemplates.OxidationDitch(v, depth, SettingValue(obj, "ChannelWidth", 6) * 1000);
                Describe(item, "Volume (m3)", v, false);
            }
            else
            {
                var zones = new List<EquipmentTemplates.Zone>();
                for (var i = 0; i < tanks; i++)
                {
                    var v = At(volumes, i, fallbackVolume);
                    var b = (int)Math.Round(At(biofilm, i, mbbr ? 1 : mabr ? 2 : 0));
                    var m = (int)Math.Round(At(modes, i, i == 0 ? 0 : 1));
                    EquipmentTemplates.ZoneKind kind;
                    if (clarifier == 3 && i == tanks - 1) kind = EquipmentTemplates.ZoneKind.Membranes;
                    else if (b == 1) kind = EquipmentTemplates.ZoneKind.Carriers;
                    else if (b == 2) kind = EquipmentTemplates.ZoneKind.Mabr;
                    else kind = m == 0 ? EquipmentTemplates.ZoneKind.Anoxic : EquipmentTemplates.ZoneKind.Aerobic;
                    zones.Add(new EquipmentTemplates.Zone(v, kind));
                }
                item = EquipmentTemplates.AerationTank(zones, depth);
                Describe(item, "Volume (m3)", zones.Sum(z => z.Volume), false);
                item.Properties["Anoxic zones"] = zones.Count(z => z.Kind == EquipmentTemplates.ZoneKind.Anoxic).ToString(CultureInfo.InvariantCulture);
                item.Properties["Aerated zones"] = zones.Count(z => z.Kind != EquipmentTemplates.ZoneKind.Anoxic).ToString(CultureInfo.InvariantCulture);
            }
            Describe(item, "Water depth (m)", depth / 1000, false);

            if (clarifier == 1 || clarifier == 2)
            {
                // the secondary clarifier the unit models, beside the +X end of the tank
                var area = SettingValue(obj, "ClarifierArea", 0);
                if (!(area > 0)) area = Clamp(s.Q * 3600 / 1.0, 50, 6000);
                var height = Clamp(SettingValue(obj, "ClarifierHeight", 4), 2, 8) * 1000;
                var d = Clamp(Math.Sqrt(4 * area / Math.PI) * 1000, 6000, 80000);
                var c = EquipmentTemplates.Clarifier(d, height + 500);
                EquipmentTemplates.Attach(item, c, new Vec3(item.Envelope.HalfX + 5000 + d / 2, 0, 0), "secondary clarifier");
                Describe(item, "Clarifier diameter (mm)", d, !(SettingValue(obj, "ClarifierArea", 0) > 0));
            }
            return item;
        }
    }
}
