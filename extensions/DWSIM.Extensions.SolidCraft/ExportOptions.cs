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
using System.IO;
using System.Linq;
using DWSIM.Reports;
using Newtonsoft.Json;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>
    /// What the 3D export draws, set in the settings (Other > SolidCraft) of both interfaces and kept
    /// as one JSON text in GlobalSettings.Settings.SolidCraftOptions. A setting left out keeps its default.
    /// </summary>
    public class ExportOptions
    {
        public bool Labels = true;
        public bool FlowAnimation = true;
        public bool Insulation = true;
        public bool Platforms = true;
        public bool Instruments = true;

        /// <summary>Replay the last dynamic run (its monitored variables) on gauges in the model.</summary>
        public bool DynamicReplay = true;

        /// <summary>A photorealistic picture (path tracing under a sky) next to the model.</summary>
        public bool Render = true;

        /// <summary>
        /// The model as binary glTF (.glb) for other viewers and programs (Blender, game engines, the
        /// Windows 3D viewer). Off by default: SolidCraft meshes the curves finely, so the file runs
        /// to some 100 MB for a small plant.
        /// </summary>
        public bool Gltf = false;

        /// <summary>A general arrangement drawing (plan and elevation) made from the 3D model in SolidCraft.</summary>
        public bool Arrangement = true;

        /// <summary>
        /// The site built in the DWSIM 3D window (buildings, large utilities, walls, roads and paving)
        /// as simple solids in the 3D model. A flowsheet without a site exports as before.
        /// </summary>
        public bool Site = true;

        /// <summary>Top of the pipe rack steel, m.</summary>
        public double RackHeight = 6;

        /// <summary>Smallest gap kept between neighbouring items when the drawing is scaled to the plot plan, m.</summary>
        public double ItemGap = 2;

        /// <summary>The plant layout of the 3D model: Compact, Medium or Sparse (see <see cref="PlantLayoutKind"/>).</summary>
        public string PlantLayout = "Compact";

        [JsonIgnore]
        public PlantLayoutKind LayoutKind => Enum.TryParse<PlantLayoutKind>(PlantLayout, true, out var k) ? k : PlantLayoutKind.Compact;

        /// <summary>The conventions of the CADCraft drawings: ISO, ASME or Petrobras (see <see cref="SolidCraft.DrawingStyle"/>).</summary>
        public string DrawingStandard = "ISO";

        /// <summary>The company in the title block of the drawings (legal owner, client).</summary>
        public string DrawingOwner = "";

        /// <summary>The space the PFD and P&amp;ID lines keep from the items and from each other, mm on the sheet.</summary>
        public double LineClearance = 4;

        /// <summary>The folder that holds cadcraft-cli, when the user chose one; empty to search for it.</summary>
        public string CADCraftPath = "";

        /// <summary>The size of the photorealistic picture, pixels.</summary>
        public int RenderWidth = 1600;
        public int RenderHeight = 1000;

        /// <summary>Path tracing samples per pixel of the picture; 0 leaves SolidCraft's own.</summary>
        public int RenderSamples = 0;

        /// <summary>The files saved next to each drawing's DXF, which is always saved.</summary>
        public bool SaveDwg = true, SavePdf = true, SavePng = true;

        /// <summary>Export All Drawings also binds the PDFs into one drawing set with a drawing list.</summary>
        public bool DrawingSet = true;

        /// <summary>
        /// The title block of the drawings: the project number (put before each document number), the
        /// revision and its description, the document status, the people (an empty Prepared by leaves
        /// the simulation's author), the department and area, and a logo (a DXF or DWG drawing, or a PNG, JPEG or BMP picture; the 3D general arrangement takes only a picture).
        /// </summary>
        public string ProjectNumber = "", Revision = "0", RevisionText = "ORIGINAL ISSUE", Status = "PRELIMINARY",
            PreparedBy = "", CheckedBy = "", ApprovedBy = "", Department = "", Area = "", Logo = "";

        /// <summary>
        /// The fields of the Petrobras N-381 legend that the other standards don't have: the client (2), the program
        /// (3), the change request (17), the contractor's field 18 (company, contract, technical responsible, its
        /// registration and the contractor's own number), the confidentiality (27), the free field (30) and the footer
        /// of 4.3.3 (empty gives the text of the standard). ISO 7200 uses the program as its technical reference.
        /// </summary>
        public string Client = "", Program = "", ChangeRequest = "", Contractor = "", Contract = "", Responsible = "", Registration = "",
            ContractorNumber = "", Confidentiality = "", FreeField = "", Footer = "";

        /// <summary>The earlier revisions of the documents, oldest first; the current one is <see cref="Revision"/>.</summary>
        public List<FormRevision> EarlierRevisions = new List<FormRevision>();

        /// <summary>
        /// The form of the reports (HAZOP, LOPA, management of change): None (the DWSIM layout), N381 or ISO7200
        /// (see <see cref="DocumentFormKind"/>).
        /// </summary>
        public string ReportForm = "None";

        [JsonIgnore]
        public DocumentFormKind ReportFormKind => Enum.TryParse<DocumentFormKind>(ReportForm, true, out var k) ? k : DocumentFormKind.None;

        /// <summary>
        /// The data of a form of the given kind, from these settings: the document's own title, number and category,
        /// with the people, the revisions and the fields of the project of the settings. The logo comes only when it is a picture.
        /// </summary>
        public DocumentFormData FormData(DocumentFormKind kind, string title, string subtitle, string number, string category, string date, string author = "")
        {
            string Or(string a, string b) => string.IsNullOrWhiteSpace(a) ? (b ?? "") : a.Trim();
            var d = new DocumentFormData
            {
                Kind = kind,
                Owner = DrawingOwner ?? "",
                Client = Or(Client, kind == DocumentFormKind.N381 ? "" : DrawingOwner),
                Program = Program ?? "",
                Area = Area ?? "",
                Title = title ?? "",
                Subtitle = subtitle ?? "",
                Department = Department ?? "",
                PreparedBy = Or(PreparedBy, author),
                CheckedBy = CheckedBy ?? "",
                ApprovedBy = ApprovedBy ?? "",
                Category = category ?? "",
                Date = date ?? "",
                Number = string.IsNullOrWhiteSpace(ProjectNumber) ? number ?? "" : ProjectNumber.Trim() + (string.IsNullOrWhiteSpace(number) ? "" : "-" + number),
                Revision = Or(Revision, "0"),
                ChangeRequest = ChangeRequest ?? "",
                Contractor = Contractor ?? "",
                Contract = Contract ?? "",
                Responsible = Responsible ?? "",
                Registration = Registration ?? "",
                ContractorNumber = ContractorNumber ?? "",
                Confidentiality = Confidentiality ?? "",
                Free = FreeField ?? "",
                Status = Status ?? "",
                Footer = Footer ?? ""
            };
            if (!string.IsNullOrWhiteSpace(Logo) && DrawingSheets.IsPicture(Logo) && File.Exists(Logo.Trim()))
                try { d.Logo = File.ReadAllBytes(Logo.Trim()); } catch (Exception) { }
            d.Revisions = Revisions(d.Revision, RevisionText, date, d.PreparedBy, d.CheckedBy, d.ApprovedBy, kind);
            return d;
        }

        /// <summary>The earlier revisions of the settings followed by the current one, which takes the given date and people.</summary>
        public List<FormRevision> Revisions(string revision, string text, string date, string by, string chk, string app, DocumentFormKind kind)
        {
            var current = string.IsNullOrWhiteSpace(revision) ? "0" : revision.Trim();
            var list = (EarlierRevisions ?? new List<FormRevision>()).Where(r => r != null && !string.Equals((r.Rev ?? "").Trim(), current, StringComparison.OrdinalIgnoreCase)).ToList();
            var description = string.IsNullOrWhiteSpace(text) ? "" : text.Trim();
            // the default description of the first issue in the language of the form
            if (kind == DocumentFormKind.N381 && (description.Length == 0 || description == "ORIGINAL ISSUE") && current == "0") description = "EMISSÃO ORIGINAL";
            list.Add(new FormRevision { Rev = current, Description = description, Date = date ?? "", By = by ?? "", Checked = chk ?? "", Approved = app ?? "" });
            return list;
        }

        /// <summary>The view of the photorealistic picture (see <see cref="CadTools.RenderViews"/>).</summary>
        public string RenderView = "iso";

        [JsonIgnore]
        public DrawingStyle Style => Enum.TryParse<DrawingStyle>(DrawingStandard, true, out var s) ? s : DrawingStyle.ISO;

        public static ExportOptions Load()
        {
            var text = GlobalSettings.Settings.SolidCraftOptions;
            if (string.IsNullOrWhiteSpace(text)) return new ExportOptions();
            try
            {
                var o = JsonConvert.DeserializeObject<ExportOptions>(text) ?? new ExportOptions();
                o.RackHeight = Math.Max(2.5, Math.Min(30, o.RackHeight));
                o.ItemGap = Math.Max(0.5, Math.Min(20, o.ItemGap));
                o.LineClearance = Math.Max(1, Math.Min(15, o.LineClearance));
                o.RenderWidth = Math.Max(320, Math.Min(7680, o.RenderWidth));
                o.RenderHeight = Math.Max(200, Math.Min(4320, o.RenderHeight));
                o.RenderSamples = Math.Max(0, Math.Min(16384, o.RenderSamples));
                // the old "64 (draft)" entry is SolidCraft's own count
                if (o.RenderSamples == CadTools.DefaultRenderSamples) o.RenderSamples = 0;
                return o;
            }
            catch (Exception)
            {
                return new ExportOptions();
            }
        }

        public string ToJson() => JsonConvert.SerializeObject(this);
    }

    /// <summary>How the 3D model places the items on the plot plan.</summary>
    public enum PlantLayoutKind
    {
        /// <summary>The flowsheet's columns and rows in the same order, each as wide as its largest item plus the item gap.</summary>
        Compact,
        /// <summary>As compact, with three times the item gap plus 3 m between the columns and rows, for access.</summary>
        Medium,
        /// <summary>The flowsheet drawing scaled up until no two items are closer than the item gap.</summary>
        Sparse
    }
}
