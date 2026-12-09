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
using System.Text;
using SkiaSharp;

namespace DWSIM.Reports
{
    /// <summary>
    /// The forms of <see cref="DocumentForms"/> as Word tables: the first sheet of N-381 (Figure A.1) in the body of
    /// the first page, the header of Figure A.2 on portrait pages, the legend of Figure A.3 in the footer of landscape
    /// pages, and the ISO 7200 block and strip. The sheet number is a Word field (PAGE of NUMPAGES), so it stays right
    /// when the document is edited.
    /// </summary>
    static class DocxForms
    {
        /// <summary>Twentieths of a point in a millimetre.</summary>
        const double Tw = 1440 / 25.4;

        /// <summary>One cell of a form table: its left and right edges (mm), a label, a value and how the value is set.</summary>
        internal sealed class FCell
        {
            public double X0, X1;
            public string Label, Value;
            /// <summary>The value is "{page} de {pages}" or "{page}/{pages}", written with Word fields.</summary>
            public bool Sheet;
            public bool Bold, Logo, Left;
            /// <summary>The height of the capital letters of the value, mm (as in the forms).</summary>
            public double Size = 2.5;
            /// <summary>Label and value on one line (a low cell), or the label above the value.</summary>
            public bool Inline;
            /// <summary>The cell continues the one above (merged), or starts a merge.</summary>
            public bool Continue, Restart;
            /// <summary>More lines of small text under the value (field 18).</summary>
            public List<string> Lines;
        }

        internal sealed class FRow
        {
            public double Height;
            public bool AtLeast;
            public List<FCell> Cells = new List<FCell>();
            public FRow(double h, params FCell[] cells) { Height = h; Cells.AddRange(cells); }
        }

        static FCell C(double x0, double x1, string label, string value, double size = 2.5, bool bold = false, bool inline = true)
            => new FCell { X0 = x0, X1 = x1, Label = label, Value = value, Size = size, Bold = bold, Inline = inline };

        /// <summary>The font size in half points whose capital letters are <paramref name="mm"/> high (Arial).</summary>
        static int Half(double mm) => (int)Math.Round(mm / 0.716 / 25.4 * 72 * 2);

        static string E(string s) => System.Security.SecurityElement.Escape(s ?? "") ?? "";

        static string Run(string text, int half, bool bold = false) =>
            "<w:r><w:rPr><w:rFonts w:ascii=\"Arial\" w:hAnsi=\"Arial\" w:cs=\"Arial\"/>" + (bold ? "<w:b/>" : "") + "<w:color w:val=\"000000\"/><w:sz w:val=\"" + half + "\"/><w:szCs w:val=\"" + half + "\"/></w:rPr>"
            + "<w:t xml:space=\"preserve\">" + E(text) + "</w:t></w:r>";

        static string FieldRun(string instruction, string shown, int half, bool bold) =>
            "<w:r><w:fldChar w:fldCharType=\"begin\"/></w:r><w:r><w:instrText xml:space=\"preserve\"> " + instruction + " </w:instrText></w:r>"
            + "<w:r><w:fldChar w:fldCharType=\"separate\"/></w:r>" + Run(shown, half, bold) + "<w:r><w:fldChar w:fldCharType=\"end\"/></w:r>";

        const string Tight = "<w:spacing w:before=\"0\" w:after=\"0\" w:line=\"240\" w:lineRule=\"auto\"/>";

        /// <summary>A table of a form from its rows, on the union of the edges of its cells, with black borders.</summary>
        internal static string Table(List<FRow> rows, string logoXml, double indentMm = 0, bool n381 = true)
        {
            var edges = rows.SelectMany(r => r.Cells.SelectMany(c => new[] { c.X0, c.X1 })).Select(x => Math.Round(x, 2)).Distinct().OrderBy(x => x).ToList();
            var x0 = edges[0];
            var sb = new StringBuilder("<w:tbl><w:tblPr><w:tblW w:w=\"" + (int)Math.Round((edges[edges.Count - 1] - x0) * Tw) + "\" w:type=\"dxa\"/>"
                + (indentMm > 0 ? "<w:tblInd w:w=\"" + (int)Math.Round(indentMm * Tw) + "\" w:type=\"dxa\"/>" : "")
                + "<w:tblLayout w:type=\"fixed\"/><w:tblBorders>"
                + "<w:top w:val=\"single\" w:sz=\"12\" w:color=\"000000\"/><w:left w:val=\"single\" w:sz=\"12\" w:color=\"000000\"/><w:bottom w:val=\"single\" w:sz=\"12\" w:color=\"000000\"/>"
                + "<w:right w:val=\"single\" w:sz=\"12\" w:color=\"000000\"/><w:insideH w:val=\"single\" w:sz=\"4\" w:color=\"000000\"/><w:insideV w:val=\"single\" w:sz=\"4\" w:color=\"000000\"/></w:tblBorders>"
                + "<w:tblCellMar><w:top w:w=\"0\" w:type=\"dxa\"/><w:left w:w=\"40\" w:type=\"dxa\"/><w:bottom w:w=\"0\" w:type=\"dxa\"/><w:right w:w=\"40\" w:type=\"dxa\"/></w:tblCellMar></w:tblPr><w:tblGrid>");
            for (var i = 0; i + 1 < edges.Count; i++) sb.Append("<w:gridCol w:w=\"" + (int)Math.Round((edges[i + 1] - edges[i]) * Tw) + "\"/>");
            sb.Append("</w:tblGrid>");
            var label = Half(2.0);
            foreach (var r in rows)
            {
                sb.Append("<w:tr><w:trPr><w:cantSplit/><w:trHeight w:val=\"" + (int)Math.Round(r.Height * Tw) + "\" w:hRule=\"" + (r.AtLeast ? "atLeast" : "exact") + "\"/></w:trPr>");
                foreach (var c in r.Cells)
                {
                    var a = edges.IndexOf(Math.Round(c.X0, 2));
                    var b = edges.IndexOf(Math.Round(c.X1, 2));
                    var w = (int)Math.Round((c.X1 - c.X0) * Tw);
                    sb.Append("<w:tc><w:tcPr><w:tcW w:w=\"" + w + "\" w:type=\"dxa\"/>" + (b - a > 1 ? "<w:gridSpan w:val=\"" + (b - a) + "\"/>" : "")
                        + (c.Restart ? "<w:vMerge w:val=\"restart\"/>" : c.Continue ? "<w:vMerge/>" : "")
                        + "<w:vAlign w:val=\"" + (c.Inline || c.Continue ? "center" : "top") + "\"/></w:tcPr>");
                    if (c.Continue) { sb.Append("<w:p><w:pPr>" + Tight + "</w:pPr></w:p></w:tc>"); continue; }
                    var half = Half(c.Size);
                    var mid = (int)Math.Round((c.X1 - c.X0) * Tw / 2) - 40;
                    string ValueRuns()
                    {
                        if (c.Logo && logoXml.Length > 0) return "<w:r>" + logoXml + "</w:r>";
                        if (c.Sheet)
                            return FieldRun("PAGE", "1", half, c.Bold) + Run(n381 ? " de " : "/", half, c.Bold) + FieldRun("NUMPAGES", "1", half, c.Bold);
                        return string.IsNullOrEmpty(c.Value) ? "" : Run(c.Value, half, c.Bold);
                    }
                    if (c.Inline)
                    {
                        // the label at the left and the value centred, on one line
                        var hasLabel = !string.IsNullOrEmpty(c.Label);
                        var jc = !hasLabel && !c.Left ? "<w:jc w:val=\"center\"/>" : "";
                        var tabs = hasLabel && !c.Left ? "<w:tabs><w:tab w:val=\"center\" w:pos=\"" + mid + "\"/></w:tabs>" : "";
                        sb.Append("<w:p><w:pPr>" + tabs + Tight + jc + "</w:pPr>" + (hasLabel ? Run(c.Label, label) + (c.Left ? Run(" ", label) : "<w:r><w:tab/></w:r>") : "") + ValueRuns() + "</w:p>");
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(c.Label)) sb.Append("<w:p><w:pPr>" + Tight + "</w:pPr>" + Run(c.Label, label) + "</w:p>");
                        sb.Append("<w:p><w:pPr>" + Tight + (c.Left ? "" : "<w:jc w:val=\"center\"/>") + "</w:pPr>" + ValueRuns() + "</w:p>");
                        if (c.Lines != null) foreach (var l in c.Lines) sb.Append("<w:p><w:pPr>" + Tight + "</w:pPr>" + Run(l, Half(1.8)) + "</w:p>");
                    }
                    sb.Append("</w:tc>");
                }
                sb.Append("</w:tr>");
            }
            sb.Append("</w:tbl>");
            return sb.ToString();
        }

        /// <summary>
        /// N-381 Figure A.1 as the body of the first page: the header, field 18 with the QR box, the revision index, the
        /// table of the first issue and of the five latest revisions, and the footer.
        /// </summary>
        internal static string N381Cover(DocumentFormData d, string logoXml)
        {
            var v = DocumentForms.Values(d, 1, 0, DocumentForms.CoverFooterChars);
            var logo = !string.IsNullOrEmpty(logoXml);
            var rows = new List<FRow>
            {
                new FRow(7, new FCell { X0 = 20, X1 = 50, Restart = true, Logo = logo, Value = logo ? "" : v["BRAND"], Bold = true, Inline = true },
                    C(50, 110, null, v["DOCUMENTTYPE"]), Lft(C(110, 200, "Nº:", v["NUMBER"], NumberSize(v["NUMBER"], 90), true))),
                new FRow(6, new FCell { X0 = 20, X1 = 50, Continue = true }, C(50, 165, "CLIENTE:", v["CLIENT"]), new FCell { X0 = 165, X1 = 200, Label = "FOLHA:", Sheet = true, Inline = true }),
                new FRow(6, new FCell { X0 = 20, X1 = 50, Continue = true }, C(50, 165, "PROGRAMA:", v["PROGRAM"]), C(165, 200, null, v["CHANGEREF"], 2.2)),
                new FRow(6, new FCell { X0 = 20, X1 = 50, Continue = true }, C(50, 165, "ÁREA:", v["AREA"]), C(165, 200, null, v["FREE"], 2.2)),
                new FRow(6, new FCell { X0 = 20, X1 = 50, Restart = true, Value = v["APPLICATION"], Size = 2.0, Inline = true },
                    new FCell { X0 = 50, X1 = 165, Restart = true, Label = "TÍTULO:", Value = Join(v["TITLE"], v["SUBTITLE"]), Size = 3.0, Bold = true }, C(165, 200, null, v["DEPARTMENT"], 2.2)),
                new FRow(6, new FCell { X0 = 20, X1 = 50, Continue = true }, new FCell { X0 = 50, X1 = 165, Continue = true }, C(165, 200, null, v["CONFIDENTIALITY"], 2.2)),
                new FRow(20, new FCell { X0 = 20, X1 = 180, Left = true, Size = 2.0, Lines = Enumerable.Range(1, 5).Select(i => v["CONTRACTOR" + i]).Where(s => s.Length > 0).ToList() },
                    new FCell { X0 = 180, X1 = 200 }),
                new FRow(10, new FCell { X0 = 20, X1 = 200, Value = "ÍNDICE DE REVISÕES", Size = 3.0, Bold = true, Inline = true }),
                new FRow(10, C(20, 35, null, "REV."), C(35, 200, null, "DESCRIÇÃO E/OU FOLHAS ATINGIDAS")),
            };
            // the revision index: a line of 5 mm for each line of description, then the rest of its 167 mm
            var room = 167.0;
            foreach (var r in d.AllRevisions())
            {
                var lines = DocumentForms.WrapChars(r.Description ?? "", 72);
                var h = 5.0 * lines.Count + 1;
                if (room - h < 5) break;
                room -= h;
                rows.Add(new FRow(h, C(20, 35, null, r.Rev), new FCell { X0 = 35, X1 = 200, Value = string.Join(" ", lines), Left = true, Inline = true }));
            }
            rows.Add(new FRow(room, new FCell { X0 = 20, X1 = 35 }, new FCell { X0 = 35, X1 = 200 }));

            // the first issue and the five latest revisions (N-381 field 25, note 2)
            var all = d.AllRevisions();
            var shown = new List<FormRevision>();
            if (all.Count > 0) shown.Add(all[0]);
            shown.AddRange(all.Skip(Math.Max(1, all.Count - 5)));
            string[] letters = { "REV. 0", "REV. A", "REV. B", "REV. C", "REV. D", "REV. E" };
            var head = new FRow(4, new FCell { X0 = 20, X1 = 50 });
            for (var i = 0; i < 6; i++) head.Cells.Add(C(50 + 25 * i, 75 + 25 * i, null, i < shown.Count ? "REV. " + shown[i].Rev : letters[i], 2.0));
            rows.Add(head);
            string[] names = { "DATA", "EXECUÇÃO", "VERIFICAÇÃO", "APROVAÇÃO" };
            for (var k = 0; k < 4; k++)
            {
                var row = new FRow(4, new FCell { X0 = 20, X1 = 50, Value = names[k], Size = 2.0, Left = true, Inline = true });
                for (var i = 0; i < 6; i++)
                {
                    var r = i < shown.Count ? shown[i] : null;
                    var text = r == null ? "" : k == 0 ? DocumentFormData.BrazilianDate(r.Date) : k == 1 ? r.By : k == 2 ? r.Checked : r.Approved;
                    row.Cells.Add(C(50 + 25 * i, 75 + 25 * i, null, DocumentForms.Fit(text, 14), 2.0));
                }
                rows.Add(row);
            }
            rows.Add(new FRow(8, new FCell { X0 = 20, X1 = 200, Value = string.IsNullOrWhiteSpace(d.Footer) ? DocumentFormData.N381Footer : d.Footer.Trim(), Size = 1.6, Left = true, Inline = true }));
            return Table(rows, logoXml);
        }

        /// <summary>N-381 Figures A.2 (header of portrait pages) and A.3 (footer of landscape pages, at the right).</summary>
        internal static string N381Strip(DocumentFormData d, string logoXml, bool landscape, double indentMm)
        {
            var v = DocumentForms.Values(d, 1, 0);
            double x0 = 0, c1 = 30, c2 = c1 + (landscape ? 60 : 65), c3 = c2 + 70, x1 = c3 + 15, cr = x1 - 35;
            var logo = !string.IsNullOrEmpty(logoXml);
            var rows = new List<FRow>
            {
                new FRow(7, new FCell { X0 = x0, X1 = c1, Restart = true, Logo = logo, Value = logo ? "" : v["BRAND"], Bold = true, Inline = true },
                    C(c1, c2, null, v["DOCUMENTTYPE"]), Lft(C(c2, c3, "Nº:", v["NUMBER"], NumberSize(v["NUMBER"], c3 - c2), true)), C(c3, x1, "REV.", v["REVISION"], 2.5, true)),
                new FRow(6, new FCell { X0 = x0, X1 = c1, Continue = true }, C(c1, cr, null, v["PROGRAMORCLIENT"]), new FCell { X0 = cr, X1 = x1, Label = "FOLHA:", Sheet = true, Inline = true }),
                new FRow(6, new FCell { X0 = x0, X1 = c1, Continue = true }, new FCell { X0 = c1, X1 = cr, Restart = true, Label = "TÍTULO:", Value = v["TITLE"], Size = 3.0, Bold = true },
                    C(cr, x1, null, v["DEPARTMENT"], 2.2)),
                new FRow(6, new FCell { X0 = x0, X1 = c1, Continue = true }, new FCell { X0 = c1, X1 = cr, Continue = true }, C(cr, x1, null, v["CONFIDENTIALITY"], 2.2)),
            };
            return Table(rows, logoXml, indentMm);
        }

        /// <summary>The ISO 7200 block of the first page (180 x 45 mm) or the strip of the other pages, at the right of the text.</summary>
        internal static string IsoHeader(DocumentFormData d, string logoXml, bool first, double indentMm)
        {
            var v = DocumentForms.Values(d, 1, 0);
            var rows = new List<FRow>();
            if (first)
            {
                // the logo, when there is one, at the left of the legal owner
                var logo = !string.IsNullOrEmpty(logoXml);
                var top = new FRow(12, C(0, 45, "RESPONSIBLE DEPT.", v["DEPARTMENT"], 2.5, false, false), C(45, 90, "TECHNICAL REFERENCE", v["PROGRAM"], 2.5, false, false));
                if (logo) top.Cells.Add(new FCell { X0 = 90, X1 = 120, Logo = true, Inline = true });
                top.Cells.Add(new FCell { X0 = logo ? 120 : 90, X1 = 180, Label = "LEGAL OWNER", Value = v["OWNER"], Size = 3.0, Bold = true });
                rows.Add(top);
                rows.Add(new FRow(15, new FCell { X0 = 0, X1 = 180, Label = "TITLE, SUPPLEMENTARY TITLE", Value = Join(v["TITLE"], v["SUBTITLE"]), Size = 3.5, Bold = true }));
                rows.Add(new FRow(9, C(0, 45, "CREATED BY", v["PREPAREDBY"], 2.5, false, false), C(45, 90, "APPROVED BY", v["APPROVEDBY"], 2.5, false, false),
                    C(90, 135, "DOCUMENT TYPE", v["DOCUMENTTYPE"], 2.5, false, false), C(135, 180, "DOCUMENT STATUS", v["STATUS"], 2.5, false, false)));
                rows.Add(new FRow(9, C(0, 70, "IDENTIFICATION NUMBER", v["NUMBER"], 3.0, true, false), C(70, 100, "REV.", v["REVISION"], 3.0, true, false),
                    C(100, 145, "DATE OF ISSUE", v["DATE"], 2.5, false, false), C(145, 160, "LANG.", v["LANGUAGE"], 2.5, false, false),
                    new FCell { X0 = 160, X1 = 180, Label = "SHEET", Sheet = true }));
            }
            else
            {
                rows.Add(new FRow(10, C(0, 40, "LEGAL OWNER", v["OWNER"], 2.5, false, false), C(40, 113, "TITLE", v["TITLE"], 2.5, false, false),
                    C(113, 153, "IDENTIFICATION NUMBER", v["NUMBER"], 2.5, true, false), C(153, 164, "REV.", v["REVISION"], 2.5, false, false),
                    new FCell { X0 = 164, X1 = 180, Label = "SHEET", Sheet = true }));
            }
            // the ISO header leaves the label above its value: small labels
            return Table(rows, logoXml, indentMm, false);
        }

        /// <summary>The value right after its label, for long values such as the document number.</summary>
        static FCell Lft(FCell c) { c.Left = true; return c; }

        /// <summary>The height of the capitals of the document number, smaller when the number is long for its cell (bold Arial, about 0.75 of the height a character).</summary>
        static double NumberSize(string number, double cellMm) => Math.Max(2.0, Math.Min(3.0, (cellMm - 7) / Math.Max(1, (number ?? "").Length) / 0.75));

        static string Join(string a, string b, string sep = " - ") => string.IsNullOrEmpty(b) ? a ?? "" : string.IsNullOrEmpty(a) ? b : a + sep + b;

        /// <summary>The logo as PNG bytes (Word takes it as is), from PNG, JPEG or BMP; null when it cannot be read.</summary>
        internal static byte[] LogoPng(byte[] logo)
        {
            if (logo == null || logo.Length == 0) return null;
            if (DocxWriter.PngSize(logo, out _, out _)) return logo;
            try
            {
                using (var bmp = SKBitmap.Decode(logo))
                {
                    if (bmp == null) return null;
                    using (var img = SKImage.FromBitmap(bmp))
                    using (var data = img.Encode(SKEncodedImageFormat.Png, 100))
                        return data.ToArray();
                }
            }
            catch (Exception) { return null; }
        }

        /// <summary>The section margins of a page of a form, in twentieths of a point: top, right, bottom, left, header and footer distances.</summary>
        internal static int[] Margins(DocumentFormKind kind, bool landscape, bool cover)
        {
            int T(double mm) => (int)Math.Round(mm * Tw);
            if (kind == DocumentFormKind.N381)
            {
                if (cover) return new[] { T(10), T(10), T(8), T(20), T(5), T(5) };
                // A.3: the legend of 25 mm in the footer, 10 mm from the bottom; A.2: the header of 25 mm, 10 mm from the top
                return landscape ? new[] { T(20), T(10), T(38), T(10), T(10), T(10) } : new[] { T(38), T(10), T(10), T(20), T(10), T(5) };
            }
            // ISO 7200: the strip of 10 mm at the top
            return new[] { T(24), T(10), T(12), T(20), T(10), T(6) };
        }

        internal static string Mm(double mm) => ((int)Math.Round(mm * Tw)).ToString(CultureInfo.InvariantCulture);
    }
}
