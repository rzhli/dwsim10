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

namespace DWSIM.Reports
{
    /// <summary>
    /// The form that frames the pages of a document.
    /// <list type="bullet">
    /// <item>None: the DWSIM layout (cover, header and footer of <see cref="ReportDocument"/>).</item>
    /// <item>N381: the forms of Petrobras N-381 rev. M, Annex A: A.1 (first sheet with the revision index), A.2 and
    /// A.3 (following sheets, portrait and landscape), and A.4/A.5 (the legend of drawings of A3 and larger).</item>
    /// <item>ISO7200: the data fields of ISO 7200 as a document header on the first page and a short header on the others.</item>
    /// </list>
    /// </summary>
    public enum DocumentFormKind { None, N381, ISO7200 }

    /// <summary>One line of the revision index: the revision, what it changed, its date and its people.</summary>
    public sealed class FormRevision
    {
        public string Rev = "", Description = "", Date = "", By = "", Checked = "", Approved = "";
    }

    /// <summary>
    /// What a form shows. The numbers in brackets are the fields of N-381 (section 3.5.4); the ISO 7200 header
    /// takes the same data under its own names (legal owner, responsible department, technical reference).
    /// Empty fields stay blank, or get the horizontal dash that N-381 asks for in fields 2, 3, 4 and 17.
    /// </summary>
    public sealed class DocumentFormData
    {
        public DocumentFormKind Kind = DocumentFormKind.None;

        /// <summary>The brand (1) or the legal owner's logo, as PNG, JPEG or BMP bytes.</summary>
        public byte[] Logo;

        /// <summary>The company that owns the document: the brand text when there isn't a logo (1), and the ISO legal owner.</summary>
        public string Owner = "";

        public string Client = "";          // (2) internal client
        public string Program = "";         // (3) program, project or process; the ISO technical reference
        public string Area = "";            // (4) area of activity or unit
        public string Title = "";           // (5)
        public string Subtitle = "";        // second line of the title
        public string Department = "";      // (6) executing department; the ISO responsible department
        public string PreparedBy = "";      // (8)
        public string CheckedBy = "";       // (9)
        public string ApprovedBy = "";      // (10)
        public string Scale = "";           // (11)
        public string Category = "";        // (12) document category; the ISO document type
        public string Date = "";            // (13) date of this revision
        public string Number = "";          // (15)
        public string Revision = "0";       // (16)
        public string ChangeRequest = "";   // (17) study request, management of change
        public string Contractor = "";      // (18.1) contractor or consortium
        public string Contract = "";        // (18.2) contract number
        public string Responsible = "";     // (18.3) technical responsible
        public string Registration = "";    // (18.4) professional registration (CREA, CRQ)
        public string ContractorNumber = "";// (18.5) the contractor's own number
        public string Confidentiality = ""; // (27)
        public string Application = "DWSIM"; // (29) CAE application
        public string Free = "";            // (30) free field (project phase, legacy code)
        public string Status = "";          // ISO document status
        public string Language = "";        // ISO language code
        /// <summary>The footer of the first sheet (N-381 4.3.3). Empty gives <see cref="N381Footer"/>.</summary>
        public string Footer = "";

        /// <summary>The revisions, oldest first; the last one is the current revision. Empty gives one line from the fields above.</summary>
        public List<FormRevision> Revisions = new List<FormRevision>();

        /// <summary>The footer of N-381 4.3.3, example 1.</summary>
        public const string N381Footer = "DE ACORDO COM A DI-1PBR-00337, AS INFORMAÇÕES DESTE DOCUMENTO SÃO DE PROPRIEDADE DA PETROBRAS, " +
            "SENDO PROIBIDA A UTILIZAÇÃO FORA DA SUA FINALIDADE. FORMULÁRIO PERTENCENTE À PETROBRAS N-381 REV. M.";

        /// <summary>The revisions to show: the list, or one line made of the current revision when the list is empty.</summary>
        public List<FormRevision> AllRevisions()
        {
            if (Revisions != null && Revisions.Count > 0) return Revisions;
            return new List<FormRevision>
            {
                new FormRevision { Rev = string.IsNullOrWhiteSpace(Revision) ? "0" : Revision.Trim(), Date = Date, By = PreparedBy, Checked = CheckedBy, Approved = ApprovedBy,
                    Description = Kind == DocumentFormKind.N381 ? "EMISSÃO ORIGINAL" : "ORIGINAL ISSUE" }
            };
        }

        /// <summary>The current revision: the last of the list, or the field.</summary>
        public string CurrentRevision()
        {
            var all = AllRevisions();
            var r = all.Count > 0 ? all[all.Count - 1].Rev : Revision;
            return string.IsNullOrWhiteSpace(r) ? "0" : r.Trim();
        }

        /// <summary>A date as N-381 writes it (dd/mm/yyyy), from yyyy-mm-dd or the computer's own format; other texts stay as they are.</summary>
        public static string BrazilianDate(string date, bool shortYear = false)
        {
            if (string.IsNullOrWhiteSpace(date)) return "";
            var formats = new[] { "yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss", "dd/MM/yyyy", "dd/MM/yy" };
            if (DateTime.TryParseExact(date.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                || DateTime.TryParse(date.Trim(), CultureInfo.CurrentCulture, DateTimeStyles.None, out d))
                return d.ToString(shortYear ? "dd/MM/yy" : "dd/MM/yyyy", CultureInfo.InvariantCulture);
            return date.Trim();
        }

        /// <summary>The text of a field, or a horizontal dash when it is empty (N-381 fields 2, 3, 4 and 17).</summary>
        internal static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

        /// <summary>The five lines of field 18, with the labels of N-381; empty when the document isn't a contractor's.</summary>
        public List<string> ContractorLines()
        {
            var lines = new List<string>();
            if (!string.IsNullOrWhiteSpace(Contractor)) lines.Add(Contractor.Trim());
            if (!string.IsNullOrWhiteSpace(Contract)) lines.Add("CONTRATO (ICJ): " + Contract.Trim());
            if (!string.IsNullOrWhiteSpace(Responsible)) lines.Add("RESPONSÁVEL TÉCNICO: " + Responsible.Trim());
            if (!string.IsNullOrWhiteSpace(Registration)) lines.Add("REGISTRO: " + Registration.Trim());
            if (!string.IsNullOrWhiteSpace(ContractorNumber)) lines.Add("Nº CONTRATADA: " + ContractorNumber.Trim());
            return lines;
        }
    }

    /// <summary>A line of a form, in millimetres. A thick line is a frame; the others are the cell borders.</summary>
    public struct FormLine
    {
        public double X1, Y1, X2, Y2;
        public bool Thick;
    }

    /// <summary>
    /// A text of a form, in millimetres: a fixed label (<see cref="Text"/>) or a field named by <see cref="Tag"/>,
    /// whose value comes with the data. <see cref="Height"/> is the height of the capital letters, as in CAD.
    /// <see cref="Align"/> is L, C or R, with B, M or T in front (as "MC"). A field shrinks, then is cut, to stay in <see cref="Width"/>.
    /// </summary>
    public sealed class FormText
    {
        public double X, Y, Height, Width;
        public string Text, Tag, Align = "BL";
        public bool Bold;
    }

    /// <summary>A box that holds a picture: the logo (field 1) or the QR code (field 31).</summary>
    public sealed class FormBox
    {
        public string Kind;
        public double X0, Y0, X1, Y1;
    }

    /// <summary>
    /// A form as lines, texts and boxes in millimetres, with y upwards (as in CAD). A page form starts at the
    /// lower left corner of the sheet; the legend of drawings ends at its lower right corner (x up to 0).
    /// <see cref="Body"/> is the area that the content of the page may use.
    /// </summary>
    public sealed class FormSheet
    {
        public double Width, Height;
        public List<FormLine> Lines = new List<FormLine>();
        public List<FormText> Texts = new List<FormText>();
        public List<FormBox> Boxes = new List<FormBox>();
        /// <summary>The area for the content: left, bottom, right, top.</summary>
        public double BodyX0, BodyY0, BodyX1, BodyY1;

        internal void Line(double x1, double y1, double x2, double y2, bool thick = false)
            => Lines.Add(new FormLine { X1 = x1, Y1 = y1, X2 = x2, Y2 = y2, Thick = thick });

        internal void Rect(double x0, double y0, double x1, double y1, bool thick = false)
        {
            Line(x0, y0, x1, y0, thick); Line(x1, y0, x1, y1, thick); Line(x1, y1, x0, y1, thick); Line(x0, y1, x0, y0, thick);
        }

        internal void Label(double x, double y, string text, double h = 2.0, string align = "BL", bool bold = false)
            => Texts.Add(new FormText { X = x, Y = y, Text = text, Height = h, Align = align, Bold = bold });

        internal void Field(string tag, double x, double y, double width, double h = 2.5, string align = "BL", bool bold = false)
            => Texts.Add(new FormText { X = x, Y = y, Tag = tag, Height = h, Width = width, Align = align, Bold = bold });

        internal void Box(string kind, double x0, double y0, double x1, double y1)
            => Boxes.Add(new FormBox { Kind = kind, X0 = x0, Y0 = y0, X1 = x1, Y1 = y1 });
    }

    /// <summary>
    /// The geometry of the forms (N-381 rev. M Annex A, ISO 7200) and the values of their fields. The same
    /// geometry goes into the PDF pages (<see cref="FormPainter"/>) and into the DXF of the drawings (SolidCraft).
    /// </summary>
    public static class DocumentForms
    {
        public const double A4W = 210, A4H = 297;

        /// <summary>The width of the N-381 legend of drawings (Figure A.5).</summary>
        public const double N381LegendWidth = 110;

        /// <summary>The characters of a line of the footer: of the legend of drawings, and of the first sheet of A4 documents.</summary>
        public const int LegendFooterChars = 72, CoverFooterChars = 108;

        /// <summary>The height of a line of the revision table of drawings (Figure A.5).</summary>
        public const double N381RevisionRow = 5;

        /// <summary>
        /// The legend of N-381 Figure A.5 for drawings of A3 and larger, from its lower right corner at (0, 0) to the
        /// left and up: the legend itself (78 mm), field 18 with the QR code (20 mm), the footer (10 mm), the head of
        /// the revision table (5 mm) and <paramref name="revisionRows"/> lines of revisions above it, the first
        /// issue at the bottom. Fields: NUMBER, CONFIDENTIALITY, FREE, SCALE, SHEET, APPLICATION, DOCUMENTTYPE,
        /// CHANGEREF, TITLE, SUBTITLE, AREA, PROGRAM, CLIENT, DEPARTMENT, CONTRACTOR1..5, FOOTER1..3 and, for each
        /// line i of the revision table, REV_i, REVTEXT_i, REVDATE_i, REVBY_i, REVCHK_i, REVAPP_i.
        /// </summary>
        public static FormSheet N381Legend(int revisionRows)
        {
            var f = new FormSheet();
            const double w = N381LegendWidth, x0 = -w;
            revisionRows = Math.Max(1, revisionRows);
            double top = 113 + N381RevisionRow * revisionRows;
            f.Width = w; f.Height = top;

            // the frame of the legend and its rows (Figure A.5, from the bottom)
            f.Rect(x0, 0, 0, top, true);
            foreach (var y in new[] { 8.0, 13, 18, 23, 37.5, 46, 54.5, 63 }) f.Line(x0, y, 0, y);
            f.Line(x0, 78, 0, 78, true);
            f.Line(x0, 98, 0, 98);
            f.Line(x0, 108, 0, 108, true);
            f.Line(x0, 113, 0, 113);

            // (15) number
            f.Label(x0 + 1, 7, "Nº", 2.0, "TL");
            f.Field("NUMBER", x0 + 58, 2.2, w - 16, 3.5, "BC", true);
            // (27) confidentiality, in the left half
            f.Line(x0 + 55, 8, x0 + 55, 13);
            f.Field("CONFIDENTIALITY", x0 + 27.5, 10.5, 53, 2.5, "MC");
            // (30) free, (11) scale, (14) sheet
            f.Line(x0 + 40, 13, x0 + 40, 23); f.Line(x0 + 75, 13, x0 + 75, 23);
            f.Field("FREE", x0 + 20, 15.5, 38, 2.0, "MC");
            f.Label(x0 + 41, 15.5, "ESCALA", 2.0, "ML");
            f.Field("SCALE", x0 + 64.5, 15.5, 20, 2.0, "MC");
            f.Label(x0 + 76, 15.5, "FOLHA", 2.0, "ML");
            f.Field("SHEET", x0 + 99, 15.5, 20, 2.0, "MC");
            // (29) application, (12) category, (17) change request
            f.Field("APPLICATION", x0 + 20, 20.5, 38, 2.0, "MC");
            f.Field("DOCUMENTTYPE", x0 + 57.5, 20.5, 33, 2.0, "MC");
            f.Field("CHANGEREF", x0 + 92.5, 20.5, 33, 2.0, "MC");
            // (5) title on two lines
            f.Label(x0 + 1, 36.5, "TÍTULO:", 2.0, "TL");
            f.Field("TITLE", x0 + 55, 30.5, w - 4, 3.5, "MC", true);
            f.Field("SUBTITLE", x0 + 55, 25.5, w - 4, 2.5, "MC");
            // (4) area, (3) program, (2) client
            f.Label(x0 + 1, 45, "ÁREA:", 2.0, "TL");
            f.Field("AREA", x0 + 55, 39.3, w - 4, 2.5, "BC");
            f.Label(x0 + 1, 53.5, "PROGRAMA:", 2.0, "TL");
            f.Field("PROGRAM", x0 + 55, 47.8, w - 4, 2.5, "BC");
            f.Label(x0 + 1, 62, "CLIENTE:", 2.0, "TL");
            f.Field("CLIENT", x0 + 55, 56.3, w - 4, 2.5, "BC");
            // (1) brand and (6) executing department
            f.Line(x0 + 80, 63, x0 + 80, 78);
            f.Box("LOGO", x0 + 2, 64.5, x0 + 78, 76.5);
            f.Field("BRAND", x0 + 40, 70.5, 74, 4.0, "MC", true);
            f.Field("DEPARTMENT", x0 + 95, 70.5, 28, 2.5, "MC");

            // (18) contractor and (31) QR code
            f.Line(x0 + 90, 78, x0 + 90, 98);
            for (var i = 0; i < 5; i++) f.Field("CONTRACTOR" + (i + 1), x0 + 1.5, 94.5 - 3.7 * i, 86, 2.0, "BL");
            f.Box("QR", x0 + 91, 79, -1, 97);

            // the footer of N-381 4.3.3
            for (var i = 0; i < 3; i++) f.Field("FOOTER" + (i + 1), x0 + 1.5, 105.4 - 2.9 * i, w - 3, 1.6, "BL");

            // the revision table: the head, then the revisions above it
            double[] col = { 0, 10, 60, 72.5, 85, 97.5, 110 };
            string[] head = { "REV.", "DESCRIÇÃO", "DATA", "EXEC.", "VERIF.", "APROV." };
            string[] tags = { "REV_", "REVTEXT_", "REVDATE_", "REVBY_", "REVCHK_", "REVAPP_" };
            for (var c = 1; c < col.Length - 1; c++) f.Line(x0 + col[c], 108, x0 + col[c], top);
            for (var c = 0; c < head.Length; c++) f.Label(x0 + (col[c] + col[c + 1]) / 2, 110.5, head[c], 2.0, "MC");
            for (var r = 0; r < revisionRows; r++)
            {
                var y = 113 + N381RevisionRow * r;
                if (r > 0) f.Line(x0, y, 0, y);
                for (var c = 0; c < tags.Length; c++)
                {
                    var cw = col[c + 1] - col[c];
                    if (c == 1) f.Field(tags[c] + r, x0 + col[c] + 1, y + 2.5, cw - 2, 2.0, "ML");
                    else f.Field(tags[c] + r, x0 + (col[c] + col[c + 1]) / 2, y + 2.5, cw - 1, 2.0, "MC");
                }
            }
            f.BodyX0 = x0; f.BodyX1 = 0; f.BodyY0 = top; f.BodyY1 = top;
            return f;
        }

        /// <summary>
        /// N-381 Figure A.1: the first sheet of a text document (A4 portrait), with the revision index. The index
        /// lines and the table of the first six revisions are drawn from <paramref name="data"/>; the other fields
        /// are tags, as in <see cref="N381Legend"/>, with SHEET filled in by the page.
        /// </summary>
        public static FormSheet N381Cover(DocumentFormData data)
        {
            var f = new FormSheet { Width = A4W, Height = A4H };
            const double x0 = 20, x1 = 200, c1 = 50, c2 = 110, c3 = 165;
            const double top = 287, hb = 250;
            f.Rect(x0, 15, x1, top, true);

            // the header: 7 mm, then five lines of 6 mm
            f.Line(x0, 280, x1, 280);
            foreach (var yy in new[] { 274.0, 268 }) f.Line(c1, yy, x1, yy);
            f.Line(x0, 262, x1, 262);
            f.Line(c3, 256, x1, 256);
            f.Line(x0, hb, x1, hb, true);
            f.Line(c1, hb, c1, top);
            f.Line(c2, 280, c2, top);
            f.Line(c3, hb, c3, 280);
            f.Box("LOGO", x0 + 1.5, 263.5, c1 - 1.5, 285.5);
            f.Field("BRAND", (x0 + c1) / 2, 274, 27, 2.5, "MC", true);
            f.Field("APPLICATION", (x0 + c1) / 2, 256, 28, 2.0, "MC");
            f.Field("DOCUMENTTYPE", (c1 + c2) / 2, 283.5, 58, 2.5, "MC");
            f.Label(c2 + 1, 286.2, "Nº:", 2.0, "TL");
            f.Field("NUMBER", (c2 + x1) / 2 + 3, 283.3, 80, 3.0, "MC", true);
            f.Label(c1 + 1, 277, "CLIENTE:", 2.0, "ML");
            f.Field("CLIENT", (c1 + c3) / 2 + 8, 277, 96, 2.5, "MC");
            f.Label(c1 + 1, 271, "PROGRAMA:", 2.0, "ML");
            f.Field("PROGRAM", (c1 + c3) / 2 + 8, 271, 96, 2.5, "MC");
            f.Label(c1 + 1, 265, "ÁREA:", 2.0, "ML");
            f.Field("AREA", (c1 + c3) / 2 + 8, 265, 96, 2.5, "MC");
            f.Label(c1 + 1, 261.2, "TÍTULO:", 2.0, "TL");
            f.Field("TITLE", (c1 + c3) / 2, 256.5, 112, 3.0, "MC", true);
            f.Field("SUBTITLE", (c1 + c3) / 2, 252.3, 112, 2.2, "MC");
            f.Label(c3 + 1, 277, "FOLHA:", 2.0, "ML");
            f.Field("SHEET", (c3 + x1) / 2 + 4, 277, 22, 2.5, "MC");
            f.Field("CHANGEREF", (c3 + x1) / 2, 271, 33, 2.2, "MC");
            f.Field("FREE", (c3 + x1) / 2, 265, 33, 2.2, "MC");
            f.Field("DEPARTMENT", (c3 + x1) / 2, 259, 33, 2.2, "MC");
            f.Field("CONFIDENTIALITY", (c3 + x1) / 2, 253, 33, 2.2, "MC");

            // (18) and (31)
            f.Line(x0, 230, x1, 230);
            f.Line(180, 230, 180, hb);
            for (var i = 0; i < 5; i++) f.Field("CONTRACTOR" + (i + 1), x0 + 1.5, 246 - 3.7 * i, 156, 2.0, "BL");
            f.Box("QR", 181, 231, 199, 249);

            // the revision index
            f.Line(x0, 220, x1, 220);
            f.Label((x0 + x1) / 2, 225, "ÍNDICE DE REVISÕES", 3.0, "MC", true);
            f.Line(x0, 210, x1, 210);
            f.Line(35, 43, 35, 220);
            f.Label(27.5, 215, "REV.", 2.5, "MC");
            f.Label((35 + x1) / 2, 215, "DESCRIÇÃO E/OU FOLHAS ATINGIDAS", 2.5, "MC");
            var revisions = data?.AllRevisions() ?? new List<FormRevision>();
            var y = 210 - 5.0;
            foreach (var r in revisions)
            {
                var lines = WrapChars(r.Description ?? "", 72);
                if (y - 5 * lines.Count < 44) break;
                f.Label(27.5, y + 1.0, r.Rev ?? "", 2.5, "BC");
                foreach (var l in lines)
                {
                    f.Texts.Add(new FormText { X = 37, Y = y + 1.0, Text = l, Height = 2.5, Width = 161, Align = "BL" });
                    y -= 5;
                }
                y -= 1;
            }

            // the table of the first issue and of the five latest revisions (N-381 field 25, note 2)
            f.Line(x0, 43, x1, 43, true);
            for (var i = 1; i < 5; i++) f.Line(x0, 43 - 4 * i, x1, 43 - 4 * i);
            for (var i = 0; i < 6; i++) f.Line(50 + 25 * i, 23, 50 + 25 * i, 43);
            string[] rows = { "DATA", "EXECUÇÃO", "VERIFICAÇÃO", "APROVAÇÃO" };
            for (var i = 0; i < rows.Length; i++) f.Label(x0 + 1, 37 - 4 * i, rows[i], 2.0, "ML");
            var shown = new List<FormRevision>();
            if (revisions.Count > 0) shown.Add(revisions[0]);
            shown.AddRange(revisions.Skip(Math.Max(1, revisions.Count - 5)));
            string[] letters = { "REV. 0", "REV. A", "REV. B", "REV. C", "REV. D", "REV. E" };
            for (var i = 0; i < 6; i++)
            {
                var cx = 50 + 25 * i + 12.5;
                var r = i < shown.Count ? shown[i] : null;
                f.Label(cx, 41, r != null ? "REV. " + r.Rev : letters[i], 2.0, "MC");
                if (r == null) continue;
                f.Label(cx, 37, DocumentFormData.BrazilianDate(r.Date), 2.0, "MC");
                f.Label(cx, 33, Fit(r.By, 14), 2.0, "MC");
                f.Label(cx, 29, Fit(r.Checked, 14), 2.0, "MC");
                f.Label(cx, 25, Fit(r.Approved, 14), 2.0, "MC");
            }

            // the footer of N-381 4.3.3
            f.Field("FOOTER1", x0 + 1.5, 19.6, 177, 1.8, "BL");
            f.Field("FOOTER2", x0 + 1.5, 16.6, 177, 1.8, "BL");
            f.BodyX0 = x0; f.BodyX1 = x1; f.BodyY0 = 43; f.BodyY1 = 210;
            return f;
        }

        /// <summary>
        /// N-381 Figures A.2 (portrait, the header at the top) and A.3 (landscape, the legend at the bottom right):
        /// the second and following sheets of an A4 document.
        /// </summary>
        public static FormSheet N381Following(bool landscape)
        {
            var f = landscape ? new FormSheet { Width = A4H, Height = A4W } : new FormSheet { Width = A4W, Height = A4H };
            double x0, y0, c2w;
            if (landscape)
            {
                // Figure A.3: a frame 10 mm from the edges (20 mm at the top), the legend in its lower right corner
                f.Rect(10, 10, 287, 190, true);
                x0 = 112; y0 = 10; c2w = 60;
                f.BodyX0 = 13; f.BodyX1 = 284; f.BodyY0 = 38; f.BodyY1 = 187;
            }
            else
            {
                // Figure A.2: the header 10 mm from the top, the useful area of 180 x 252 mm below it
                x0 = 20; y0 = 262; c2w = 65;
                f.BodyX0 = 20; f.BodyX1 = 200; f.BodyY0 = 10; f.BodyY1 = 258;
            }
            Strip(f, x0, y0, c2w);
            return f;
        }

        /// <summary>The 25 mm header of Figures A.2 and A.3 from its lower left corner: brand, category, number, revision, sheet, title.</summary>
        static void Strip(FormSheet f, double x0, double y0, double c2w)
        {
            double c1 = x0 + 30, c2 = c1 + c2w, c3 = c2 + 70, x1 = c3 + 15, cr = x1 - 35, top = y0 + 25;
            f.Rect(x0, y0, x1, top, true);
            f.Line(c1, y0, c1, top);
            f.Line(c1, top - 7, x1, top - 7);
            f.Line(c2, top - 7, c2, top);
            f.Line(c3, top - 7, c3, top);
            f.Line(c1, top - 13, x1, top - 13);
            f.Line(cr, y0, cr, top - 7);
            f.Line(cr, y0 + 6, x1, y0 + 6);
            f.Box("LOGO", x0 + 1.5, y0 + 1.5, c1 - 1.5, top - 1.5);
            f.Field("BRAND", (x0 + c1) / 2, y0 + 12.5, 27, 2.5, "MC", true);
            f.Field("DOCUMENTTYPE", (c1 + c2) / 2, top - 3.5, c2w - 2, 2.5, "MC");
            f.Label(c2 + 1, top - 0.8, "Nº:", 2.0, "TL");
            f.Field("NUMBER", (c2 + c3) / 2 + 3, top - 3.7, 62, 3.0, "MC", true);
            f.Label(c3 + 1, top - 0.8, "REV.", 1.6, "TL");
            f.Field("REVISION", (c3 + x1) / 2, top - 4.6, 13, 2.5, "MC", true);
            f.Field("PROGRAMORCLIENT", (c1 + cr) / 2, top - 10, cr - c1 - 2, 2.5, "MC");
            f.Label(cr + 1, top - 10, "FOLHA:", 2.0, "ML");
            f.Field("SHEET", (cr + x1) / 2 + 4, top - 10, 22, 2.5, "MC");
            f.Label(c1 + 1, top - 13.8, "TÍTULO:", 2.0, "TL");
            f.Field("TITLE", (c1 + cr) / 2, y0 + 5.5, cr - c1 - 4, 3.0, "MC", true);
            f.Field("DEPARTMENT", (cr + x1) / 2, y0 + 9, 33, 2.2, "MC");
            f.Field("CONFIDENTIALITY", (cr + x1) / 2, y0 + 3, 33, 2.2, "MC");
        }

        /// <summary>
        /// The ISO 7200 header of a text document: the full block (180 x 45 mm) at the top of the first page, and a
        /// strip of 10 mm with the owner, the title, the number, the revision and the sheet on the others. The block
        /// sits at the right of a landscape page, as on a drawing.
        /// </summary>
        public static FormSheet IsoHeader(bool first, bool landscape, bool logo = false)
        {
            var f = landscape ? new FormSheet { Width = A4H, Height = A4W } : new FormSheet { Width = A4W, Height = A4H };
            double x1 = f.Width - 10, x0 = x1 - 180, top = f.Height - 10;
            if (first)
            {
                var y0 = top - 45;
                f.Rect(x0, y0, x1, top, true);
                foreach (var y in new[] { 9.0, 18, 33 }) f.Line(x0, y0 + y, x1, y0 + y);
                foreach (var x in new[] { 70.0, 100, 145, 160 }) f.Line(x0 + x, y0, x0 + x, y0 + 9);
                foreach (var x in new[] { 45.0, 90, 135 }) f.Line(x0 + x, y0 + 9, x0 + x, y0 + 18);
                foreach (var x in new[] { 45.0, 90 }) f.Line(x0 + x, y0 + 33, x0 + x, top);
                void Cell(double x, double yTop, string label) => f.Label(x + 1, yTop - 0.8, label, 1.6, "TL");
                Cell(x0, y0 + 9, "IDENTIFICATION NUMBER"); f.Field("NUMBER", x0 + 35, y0 + 1.5, 66, 3.0, "BC", true);
                Cell(x0 + 70, y0 + 9, "REV."); f.Field("REVISION", x0 + 85, y0 + 1.5, 28, 3.0, "BC", true);
                Cell(x0 + 100, y0 + 9, "DATE OF ISSUE"); f.Field("DATE", x0 + 122.5, y0 + 1.5, 43, 2.5, "BC");
                Cell(x0 + 145, y0 + 9, "LANG."); f.Field("LANGUAGE", x0 + 152.5, y0 + 1.5, 14, 2.5, "BC");
                Cell(x0 + 160, y0 + 9, "SHEET"); f.Field("SHEET", x0 + 170, y0 + 1.5, 19, 2.5, "BC");
                Cell(x0, y0 + 18, "CREATED BY"); f.Field("PREPAREDBY", x0 + 22.5, y0 + 10.5, 43, 2.5, "BC");
                Cell(x0 + 45, y0 + 18, "APPROVED BY"); f.Field("APPROVEDBY", x0 + 67.5, y0 + 10.5, 43, 2.5, "BC");
                Cell(x0 + 90, y0 + 18, "DOCUMENT TYPE"); f.Field("DOCUMENTTYPE", x0 + 112.5, y0 + 10.5, 43, 2.5, "BC");
                Cell(x0 + 135, y0 + 18, "DOCUMENT STATUS"); f.Field("STATUS", x0 + 157.5, y0 + 10.5, 43, 2.5, "BC");
                Cell(x0, y0 + 33, "TITLE, SUPPLEMENTARY TITLE");
                f.Field("TITLE", x0 + 90, y0 + 26, 176, 3.5, "MC", true);
                f.Field("SUBTITLE", x0 + 90, y0 + 21.5, 176, 2.5, "MC");
                Cell(x0, top, "RESPONSIBLE DEPT."); f.Field("DEPARTMENT", x0 + 22.5, y0 + 34.5, 43, 2.5, "BC");
                Cell(x0 + 45, top, "TECHNICAL REFERENCE"); f.Field("PROGRAM", x0 + 67.5, y0 + 34.5, 43, 2.5, "BC");
                Cell(x0 + 90, top, "LEGAL OWNER");
                f.Box("LOGO", x0 + 91, y0 + 34, x0 + 120, y0 + 41.5);
                f.Field("OWNER", logo ? x0 + 150 : x0 + 135, y0 + 37, logo ? 58 : 86, 3.0, "MC", true);
                f.BodyY1 = y0 - 4;
            }
            else
            {
                var y0 = top - 10;
                f.Rect(x0, y0, x1, top, true);
                double[] cols = { 0, 45, 120, 160, 170, 180 };
                string[] labels = { "LEGAL OWNER", "TITLE", "IDENTIFICATION NUMBER", "REV.", "SHEET" };
                string[] tags = { "OWNER", "TITLE", "NUMBER", "REVISION", "SHEET" };
                for (var i = 1; i < cols.Length - 1; i++) f.Line(x0 + cols[i], y0, x0 + cols[i], top);
                for (var i = 0; i < labels.Length; i++)
                {
                    f.Label(x0 + cols[i] + 1, top - 0.8, labels[i], 1.6, "TL");
                    f.Field(tags[i], x0 + (cols[i] + cols[i + 1]) / 2, y0 + 1.5, cols[i + 1] - cols[i] - 2, 2.5, "BC", i == 2);
                }
                f.BodyY1 = y0 - 4;
            }
            f.BodyX0 = landscape ? 20 : 20; f.BodyX1 = x1; f.BodyY0 = 10;
            return f;
        }

        /// <summary>
        /// The values of the fields of a form, for a page (<paramref name="sheet"/> of <paramref name="sheets"/>).
        /// N-381 writes the sheet as "1 de 3", its dates as dd/mm/yyyy and a dash in the empty fields 2, 3, 4 and 17.
        /// </summary>
        public static Dictionary<string, string> Values(DocumentFormData d, int sheet, int sheets, int footerChars = 120)
        {
            var n381 = d.Kind == DocumentFormKind.N381;
            var v = new Dictionary<string, string>
            {
                ["BRAND"] = d.Logo != null && d.Logo.Length > 0 ? "" : d.Owner ?? "",
                ["OWNER"] = d.Owner ?? "",
                ["CLIENT"] = n381 ? DocumentFormData.Dash(d.Client) : d.Client ?? "",
                ["PROGRAM"] = n381 ? DocumentFormData.Dash(d.Program) : d.Program ?? "",
                ["AREA"] = n381 ? DocumentFormData.Dash(d.Area) : d.Area ?? "",
                ["PROGRAMORCLIENT"] = DocumentFormData.Dash(!string.IsNullOrWhiteSpace(d.Program) ? d.Program : !string.IsNullOrWhiteSpace(d.Client) ? d.Client : d.Area),
                ["TITLE"] = d.Title ?? "",
                ["SUBTITLE"] = d.Subtitle ?? "",
                ["DEPARTMENT"] = d.Department ?? "",
                ["PREPAREDBY"] = d.PreparedBy ?? "",
                ["CHECKEDBY"] = d.CheckedBy ?? "",
                ["APPROVEDBY"] = d.ApprovedBy ?? "",
                ["SCALE"] = string.IsNullOrWhiteSpace(d.Scale) ? (n381 ? "SEM ESCALA" : "") : d.Scale,
                ["DOCUMENTTYPE"] = d.Category ?? "",
                ["DATE"] = n381 ? DocumentFormData.BrazilianDate(d.Date) : d.Date ?? "",
                ["NUMBER"] = d.Number ?? "",
                ["REVISION"] = d.CurrentRevision(),
                ["CHANGEREF"] = n381 ? DocumentFormData.Dash(d.ChangeRequest) : d.ChangeRequest ?? "",
                ["CONFIDENTIALITY"] = d.Confidentiality ?? "",
                ["APPLICATION"] = d.Application ?? "",
                ["FREE"] = d.Free ?? "",
                ["STATUS"] = d.Status ?? "",
                ["LANGUAGE"] = d.Language ?? "",
                ["SHEET"] = sheets > 0 ? (n381 ? sheet + " de " + sheets : sheet + "/" + sheets) : "",
            };
            var contractor = d.ContractorLines();
            for (var i = 0; i < 5; i++) v["CONTRACTOR" + (i + 1)] = i < contractor.Count ? contractor[i] : "";
            var footer = n381 ? WrapChars(string.IsNullOrWhiteSpace(d.Footer) ? DocumentFormData.N381Footer : d.Footer.Trim(), footerChars) : new List<string>();
            for (var i = 0; i < 3; i++) v["FOOTER" + (i + 1)] = i < footer.Count ? footer[i] : "";
            return v;
        }

        /// <summary>
        /// The values of the revision table of drawings: line 0 is the first issue, the last lines the latest
        /// revisions. When there are more revisions than lines, the first issue stays and the oldest of the others
        /// leave (N-381 field 25, note 2).
        /// </summary>
        public static void RevisionValues(DocumentFormData d, int rows, IDictionary<string, string> v)
        {
            var all = d.AllRevisions();
            var shown = new List<FormRevision>();
            if (all.Count <= rows) shown.AddRange(all);
            else { shown.Add(all[0]); shown.AddRange(all.Skip(all.Count - (rows - 1))); }
            for (var r = 0; r < rows; r++)
            {
                var x = r < shown.Count ? shown[r] : new FormRevision();
                v["REV_" + r] = x.Rev ?? "";
                v["REVTEXT_" + r] = Fit(x.Description, 34);
                v["REVDATE_" + r] = DocumentFormData.BrazilianDate(x.Date, true);
                v["REVBY_" + r] = Fit(x.By, 6);
                v["REVCHK_" + r] = Fit(x.Checked, 6);
                v["REVAPP_" + r] = Fit(x.Approved, 6);
            }
        }

        /// <summary>A text cut to <paramref name="n"/> characters, with a dot where it was cut.</summary>
        public static string Fit(string s, int n) => s == null || s.Length <= n ? s ?? "" : s.Substring(0, Math.Max(1, n - 1)) + ".";

        /// <summary>A text broken into lines of at most <paramref name="n"/> characters, at the spaces.</summary>
        public static List<string> WrapChars(string text, int n)
        {
            var lines = new List<string>();
            var line = "";
            foreach (var word in (text ?? "").Replace("\r", " ").Replace("\n", " ").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var trial = line.Length == 0 ? word : line + " " + word;
                if (trial.Length <= n || line.Length == 0) { line = trial; continue; }
                lines.Add(line);
                line = word;
            }
            if (line.Length > 0) lines.Add(line);
            if (lines.Count == 0) lines.Add("");
            return lines;
        }
    }
}
