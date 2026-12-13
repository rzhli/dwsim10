//    The documents of one plant system: its diagrams, data sheets and drawings, and a simulation file of its own.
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
using System.IO;
using System.Linq;
using DWSIM.Interfaces;
using DWSIM.Interfaces.Enums.GraphicObjects;
using DWSIM.Localization;
using DWSIM.SharedClasses.PlantSystems;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>
    /// The documents of one plant system, in a folder of their own beside the other drawings ("CWS - Cooling water"):
    /// the PFD and the P&amp;ID of the system, with off-page connectors where its lines cross into another system,
    /// the data sheets and general arrangement drawings of its equipment, the isometrics of its lines, and the system
    /// as a simulation file of its own. Drawing numbers carry the system's code.
    /// </summary>
    public static class SystemDocuments
    {
        /// <summary>Which documents to make.</summary>
        public class Options
        {
            public bool Lists = true, Pfd = true, Pid = true, PlotPlan = true, DataSheets = true, EquipmentDrawings = true, Isometrics = false, SimulationFile = true;
        }

        public class Result
        {
            public string Folder;
            public List<string> Files = new List<string>();
            public List<string> Errors = new List<string>();
        }

        /// <summary>The folder of a system's documents.</summary>
        public static string FolderOf(IFlowsheet fs, PlantSystem system)
        {
            var safe = new string((system.DisplayCode + " - " + system.DisplayName).Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c).ToArray());
            return Path.Combine(ProcessFlowDiagramExtender.DrawingsFolder(fs), safe);
        }

        /// <summary>The tags of the equipment of a system (its unit operations, without logical blocks and streams).</summary>
        public static List<string> EquipmentTags(IFlowsheet fs, string systemId)
        {
            var set = PlantSystemSet.Load(fs);
            return set.Members(fs, systemId).Where(o => o.GraphicObject.ObjectType != ObjectType.MaterialStream && o.GraphicObject.ObjectType != ObjectType.EnergyStream)
                .Select(o => o.GraphicObject.Tag).Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
        }

        /// <summary>The tags of the material streams of a system.</summary>
        public static List<string> LineTags(IFlowsheet fs, string systemId)
        {
            var set = PlantSystemSet.Load(fs);
            return set.Members(fs, systemId).Where(o => o.GraphicObject.ObjectType == ObjectType.MaterialStream)
                .Select(o => o.GraphicObject.Tag).Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
        }

        /// <summary>
        /// Makes the documents of the system with the id. The drawings need CADCraft (its folder in
        /// <paramref name="cadcraftFolder"/>); without it only the simulation file is written.
        /// </summary>
        public static Result Export(IFlowsheet fs, string systemId, string cadcraftFolder, Options options = null, string folder = null)
        {
            options = options ?? new Options();
            var set = PlantSystemSet.Load(fs);
            var system = set.Find(systemId) ?? throw new ArgumentException(L10n.T("The plant doesn't have a system with the id {0}.", systemId));
            var result = new Result { Folder = folder ?? FolderOf(fs, system) };
            Directory.CreateDirectory(result.Folder);
            var name = PlantModelExtender.ModelName(fs);

            if (options.SimulationFile)
            {
                try
                {
                    var file = Path.Combine(result.Folder, name + " - " + system.DisplayCode + ".dwxmz");
                    PlantSystemExport.ToFile(fs, system.Id, file);
                    result.Files.Add(file);
                }
                catch (Exception ex) { result.Errors.Add(L10n.T("Simulation file: {0}", ex.Message)); }
            }

            if (string.IsNullOrEmpty(cadcraftFolder))
            {
                if (options.Pfd || options.Pid || options.DataSheets || options.EquipmentDrawings || options.Isometrics)
                    result.Errors.Add(L10n.T("{0} was not found: download and install it from {1}, or choose its folder in a CAD Tools dialog.", "CADCraft", CadTools.DownloadPage));
                return result;
            }

            void Diagram(bool pid)
            {
                var r = ProcessFlowDiagramExtender.Export(fs, cadcraftFolder, false, result.Folder, pid, null, null, system.Id);
                if (r.Drawing == null) result.Errors.Add((pid ? "P&ID: " : "PFD: ") + r.Error);
                else result.Files.AddRange(new[] { r.Drawing, r.Dwg, r.Pdf }.Where(f => f != null));
            }
            if (options.Pfd) Diagram(false);
            if (options.Pid) Diagram(true);
            if (options.PlotPlan)
            {
                var r = PlotPlanExtender.Export(fs, cadcraftFolder, false, result.Folder, null, system.Id);
                if (r.Drawing == null) result.Errors.Add(L10n.T("Plot plan: {0}", r.Error));
                else result.Files.AddRange(new[] { r.Drawing, r.Pdf }.Where(f => f != null));
            }

            var equipment = EquipmentTags(fs, system.Id);
            if (options.DataSheets && equipment.Count > 0)
            {
                var r = DataSheetsExtender.Export(fs, cadcraftFolder, false, result.Folder, equipment);
                if (r.Error != null) result.Errors.Add(L10n.T("Data sheets: {0}", r.Error));
                result.Files.AddRange(r.Pdfs.Count > 0 ? r.Pdfs : r.Drawings);
            }
            if (options.EquipmentDrawings && equipment.Count > 0)
            {
                var r = EquipmentDrawingsExtender.Export(fs, cadcraftFolder, false, result.Folder, equipment);
                if (r.Error != null) result.Errors.Add(L10n.T("Equipment drawings: {0}", r.Error));
                result.Files.AddRange(r.Pdfs.Count > 0 ? r.Pdfs : r.Drawings);
            }
            var lines = LineTags(fs, system.Id);
            if (options.Lists)
            {
                // the equipment list from the simulation, and the line list of the 3D model's lines of the system
                try
                {
                    var objects = set.Members(fs, system.Id).Where(o => o.GraphicObject.ObjectType != ObjectType.MaterialStream && o.GraphicObject.ObjectType != ObjectType.EnergyStream).ToList();
                    var equipmentList = Path.Combine(result.Folder, name + " - " + system.DisplayCode + " - equipment list.csv");
                    LineReports.WriteEquipmentList(fs, objects, equipmentList, System.Globalization.CultureInfo.CurrentCulture);
                    result.Files.Add(equipmentList);
                    var model = PlantModelBuilder.Build(fs, name, PlantLayout.Load(fs), ExportOptions.Load());
                    var tags = new HashSet<string>(lines, StringComparer.OrdinalIgnoreCase);
                    var lineList = Path.Combine(result.Folder, name + " - " + system.DisplayCode + " - line list.csv");
                    LineReports.WriteLineList(model, lineList, System.Globalization.CultureInfo.CurrentCulture, r => r.Tag != null && tags.Contains(r.Tag));
                    result.Files.Add(lineList);
                }
                catch (Exception ex) { result.Errors.Add(L10n.T("Lists: {0}", ex.Message)); }
            }
            if (options.Isometrics && lines.Count > 0)
            {
                var r = PipingIsometricsExtender.Export(fs, cadcraftFolder, false, result.Folder, lines);
                if (r.Error != null) result.Errors.Add(L10n.T("Isometrics: {0}", r.Error));
                result.Files.AddRange(r.Pdfs.Count > 0 ? r.Pdfs : r.Drawings);
            }
            return result;
        }
    }
}
