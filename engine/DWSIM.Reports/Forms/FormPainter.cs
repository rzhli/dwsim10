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
using SkiaSharp;

namespace DWSIM.Reports
{
    /// <summary>
    /// Draws a <see cref="FormSheet"/> into a Skia canvas: lines, labels, the values of the fields and the logo.
    /// The form is in millimetres with y upwards; the canvas is in points with y downwards.
    /// </summary>
    public static class FormPainter
    {
        /// <summary>Points in a millimetre.</summary>
        public const float Mm = 72f / 25.4f;

        /// <summary>
        /// Draws the form with its origin at (<paramref name="originX"/>, <paramref name="originY"/>) mm from the lower
        /// left corner of a page <paramref name="pageHeight"/> mm high. The text is in the helvetica family (Arial),
        /// as N-381 3.3.2 asks for, and N-381 3.4.3 asks for black only.
        /// </summary>
        public static void Draw(SKCanvas canvas, FormSheet form, IDictionary<string, string> values, byte[] logo,
            double pageHeight, double originX = 0, double originY = 0)
        {
            float X(double x) => (float)((x + originX) * Mm);
            float Y(double y) => (float)((pageHeight - y - originY) * Mm);

            using (var regular = PageRenderer.Face(SKFontStyle.Normal, "Arial"))
            using (var bold = PageRenderer.Face(SKFontStyle.Bold, "Arial"))
            using (var thin = new SKPaint { Color = SKColors.Black, IsStroke = true, StrokeWidth = 0.25f * Mm, IsAntialias = true, StrokeCap = SKStrokeCap.Square })
            using (var thick = new SKPaint { Color = SKColors.Black, IsStroke = true, StrokeWidth = 0.5f * Mm, IsAntialias = true, StrokeCap = SKStrokeCap.Square })
            using (var ink = new SKPaint { Color = SKColors.Black, IsAntialias = true })
            {
                foreach (var l in form.Lines) canvas.DrawLine(X(l.X1), Y(l.Y1), X(l.X2), Y(l.Y2), l.Thick ? thick : thin);

                foreach (var b in form.Boxes)
                {
                    if (b.Kind != "LOGO" || logo == null || logo.Length == 0) continue;
                    using (var img = SKImage.FromEncodedData(logo))
                    {
                        if (img == null) continue;
                        float bx0 = X(b.X0), bx1 = X(b.X1), by0 = Y(b.Y1), by1 = Y(b.Y0);
                        var s = Math.Min((bx1 - bx0) / img.Width, (by1 - by0) / img.Height);
                        float w = img.Width * s, h = img.Height * s, x = (bx0 + bx1 - w) / 2, y = (by0 + by1 - h) / 2;
                        using (var p = new SKPaint { FilterQuality = SKFilterQuality.High, IsAntialias = true })
                            canvas.DrawImage(img, new SKRect(x, y, x + w, y + h), p);
                    }
                }

                foreach (var t in form.Texts)
                {
                    string text;
                    if (t.Tag == null) text = t.Text;
                    else if (values == null || !values.TryGetValue(t.Tag, out text)) text = "";
                    if (string.IsNullOrEmpty(text)) continue;
                    var face = t.Bold ? bold : regular;
                    // the font size whose capital letters are as high as the text
                    using (var font = new SKFont(face, 10f))
                    {
                        var cap = font.Metrics.CapHeight > 0 ? font.Metrics.CapHeight / 10f : 0.716f;
                        font.Size = (float)(t.Height * Mm / cap);
                        var width = PageRenderer.Measure(font, text);
                        if (t.Width > 0)
                        {
                            var room = (float)(t.Width * Mm);
                            if (width > room)
                            {
                                // a field shrinks to 70 % of its height, and is then cut
                                var shrink = Math.Max(0.7f, room / width);
                                font.Size *= shrink;
                                width = PageRenderer.Measure(font, text);
                                if (width > room)
                                {
                                    while (text.Length > 1 && PageRenderer.Measure(font, text + ".") > room) text = text.Substring(0, text.Length - 1);
                                    text += ".";
                                    width = PageRenderer.Measure(font, text);
                                }
                            }
                        }
                        var capH = font.Size * cap;
                        var align = t.Align ?? "BL";
                        var h = align[align.Length - 1];
                        var vChar = align.Length == 2 ? align[0] : 'B';
                        var x = X(t.X) - (h == 'C' ? width / 2 : h == 'R' ? width : 0);
                        var y = Y(t.Y) + (vChar == 'M' ? capH / 2 : vChar == 'T' ? capH : 0);
                        canvas.DrawText(text, x, y, font, ink);
                    }
                }
            }
        }

        /// <summary>A form drawn alone on a page of its size, as a PNG (for the previews and the checks).</summary>
        public static byte[] ToPng(FormSheet form, IDictionary<string, string> values, byte[] logo, float pixelsPerMm = 6f)
        {
            var info = new SKImageInfo((int)Math.Ceiling(form.Width * pixelsPerMm), (int)Math.Ceiling(form.Height * pixelsPerMm));
            using (var surface = SKSurface.Create(info))
            {
                surface.Canvas.Clear(SKColors.White);
                surface.Canvas.Scale(pixelsPerMm / Mm);
                Draw(surface.Canvas, form, values, logo, form.Height);
                using (var image = surface.Snapshot())
                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                    return data.ToArray();
            }
        }
    }
}
