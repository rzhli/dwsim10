// Copyright 2026 Daniel Wagner O. de Medeiros
//
// This file is part of DWSIM.
//
// DWSIM is free software: you can redistribute it and/or modify it under the terms of the GNU
// General Public License as published by the Free Software Foundation, either version 3 of the
// License, or (at your option) any later version.
//
// DWSIM is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even
// the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General
// Public License for more details.
//
// You should have received a copy of the GNU General Public License along with DWSIM. If not, see
// <http://www.gnu.org/licenses/>.

using System.Windows.Forms;
using DWSIM.Interfaces;
using DWSIM.Localization;
using DWSIM.Extensions.SolidCraft.Viewer3D;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>Asks where the 3D plant goes and in which format, in the Windows interface, and writes it.</summary>
    internal static class Plant3DExportPrompt
    {
        internal static void Show(IFlowsheet fs)
        {
            var types = Plant3DExportExtender.FileTypes();
            var filter = string.Join("|", types.ConvertAll(t => t.Text + " (*." + t.Extension + ")|*." + t.Extension));
            using (var d = new SaveFileDialog { Title = L10n.T("Export the 3D plant"), Filter = filter, FileName = Plant3DExportExtender.SuggestedName(fs), AddExtension = true })
            {
                if (d.ShowDialog(Form.ActiveForm) != DialogResult.OK) return;
                var type = types[System.Math.Max(0, System.Math.Min(types.Count - 1, d.FilterIndex - 1))];
                Plant3DExportExtender.Export(fs, Plant3DExportExtender.WithExtension(d.FileName, type.Extension), type.Surroundings);
            }
        }
    }
}
