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

using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using DWSIM.Interfaces;
using DWSIM.Localization;
using DWSIM.Extensions.SolidCraft.Viewer3D;

namespace DWSIM.Extensions.SolidCraft
{
    /// <summary>Asks where the 3D plant goes and in which format, in the cross-platform interface, and writes it.</summary>
    internal static class Plant3DExportPrompt
    {
        internal static async void Show(IFlowsheet fs)
        {
            try
            {
                var desktop = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
                var owner = desktop?.Windows.FirstOrDefault(w => w.IsActive) ?? desktop?.MainWindow;
                if (owner == null) return;
                var types = Plant3DExportExtender.FileTypes();
                var choices = types.Select(t => new FilePickerFileType(t.Text) { Patterns = new[] { "*." + t.Extension } }).ToList();
                var picked = await owner.StorageProvider.SaveFilePickerWithResultAsync(new FilePickerSaveOptions
                {
                    Title = L10n.T("Export the 3D plant"),
                    SuggestedFileName = Plant3DExportExtender.SuggestedName(fs),
                    DefaultExtension = "glb",
                    FileTypeChoices = choices
                });
                var path = picked.File?.TryGetLocalPath();
                if (path == null) return;
                var index = picked.SelectedFileType == null ? -1 : choices.IndexOf(picked.SelectedFileType);
                var ext = System.IO.Path.GetExtension(path).TrimStart('.').ToLowerInvariant();
                var type = index >= 0 ? types[index] : types.FirstOrDefault(t => t.Extension == ext) ?? types[0];
                Plant3DExportExtender.Export(fs, Plant3DExportExtender.WithExtension(path, type.Extension), type.Surroundings);
            }
            catch (Exception ex)
            {
                try { fs.ShowMessage(L10n.T("The 3D plant could not be exported: {0}", ex.GetBaseException().Message), IFlowsheet.MessageType.GeneralError); } catch { }
            }
        }
    }
}
