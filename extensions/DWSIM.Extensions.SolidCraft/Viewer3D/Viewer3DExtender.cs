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

using DWSIM.Interfaces;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>
    /// CAD Tools > 3D Designer/Viewer: opens the flowsheet in the DWSIM 3D window, which shows the plant model
    /// and follows every change of the flowsheet. It needs neither SolidCraft nor CADCraft.
    /// </summary>
    public class Viewer3DExtender : IExtender, IExtender3, IExtender6
    {
        IFlowsheet Flowsheet;
        object FlowsheetGui;

        public Viewer3DExtender()
        {
            // the spacing of the 3D plant joins the Flowsheet Check
            SpacingCheck.Register();
            // the "View in 3D" button of the flowsheet views opens the window through these
            DWSIM.GlobalSettings.Settings.Open3DView = (fs, gui) =>
            {
                if (fs is IFlowsheet f) Viewer3DSession.Open(f, gui ?? Viewer3DSession.GuiOf(f));
            };
            DWSIM.GlobalSettings.Settings.Is3DViewOpen = fs => fs is IFlowsheet f && Viewer3DSession.IsOpen(f);
        }

        public string ID => "3c8f1d27-6a4e-4b9c-a2d5-7e1f0b9c4d83";

        public string DisplayText => "3D Designer/Viewer";

        public byte[] DisplayImage => PlantModelExtender.Icon();

        public int InsertAtPosition => -1;

        public void SetMainWindow(object mainwindow) { }

        public void SetFlowsheet(IFlowsheet form)
        {
            Flowsheet = form;
            Remember();
        }

        public void SetFlowsheetGUI(object FlowsheetGUI)
        {
            FlowsheetGui = FlowsheetGUI;
            Remember();
        }

        /// <summary>The GUI object, when it shows this flowsheet (the cross-platform view), or null.</summary>
        object OwnGui()
        {
            var gui = FlowsheetGui;
            var shown = gui?.GetType().GetProperty("FlowsheetObject")?.GetValue(gui);
            return shown == null || ReferenceEquals(shown, Flowsheet) ? gui : null;
        }

        void Remember()
        {
            if (Flowsheet != null && FlowsheetGui != null) Viewer3DSession.RememberGui(Flowsheet, OwnGui());
        }

        public void ReleaseResources()
        {
            Flowsheet = null;
            FlowsheetGui = null;
        }

        public void Run()
        {
            var fs = Flowsheet;
            if (fs == null) return;
            // the GUI object belongs to the flowsheet only when it shows it (the cross-platform view)
            Viewer3DSession.Open(fs, OwnGui());
        }
    }

    /// <summary>
    /// CAD Tools > Record 3D Flyby Video: a video of the plant in the DWSIM 3D window, flying over
    /// it and closing in on each unit in process order with a card of its main values. It is
    /// saved in the folder of the 3D model next to the simulation (MP4 when ffmpeg is on the PATH,
    /// AVI otherwise).
    /// </summary>
    public class Viewer3DFlybyExtender : IExtender, IExtender3
    {
        IFlowsheet Flowsheet;

        public string ID => "7d2e5b91-4c3a-4f08-9e61-2b8a5c0d7f14";

        public string DisplayText => "Record 3D Flyby Video (DWSIM 3D)";

        public byte[] DisplayImage => PlantModelExtender.Icon();

        public int InsertAtPosition => -1;

        public void SetMainWindow(object mainwindow) { }

        public void SetFlowsheet(IFlowsheet form) => Flowsheet = form;

        public void ReleaseResources() => Flowsheet = null;

        public void Run()
        {
            var fs = Flowsheet;
            if (fs == null) return;
            try
            {
                var avi = FlybyRecorder.Record(fs, null, file => Report(fs, file == null
                    ? "The 3D flyby video could not be recorded."
                    : "The 3D flyby video is ready: " + file, file == null ? IFlowsheet.MessageType.GeneralError : IFlowsheet.MessageType.Information));
                Report(fs, "Recording the 3D flyby video (the DWSIM 3D window closes when it is done): " + avi, IFlowsheet.MessageType.Information);
            }
            catch (System.Exception ex)
            {
                Report(fs, "Could not record the 3D flyby video: " + ex.Message, IFlowsheet.MessageType.GeneralError);
            }
        }

        static void Report(IFlowsheet fs, string text, IFlowsheet.MessageType type)
        {
            try { fs.RunCodeOnUIThread(() => { try { fs.ShowMessage(text, type); } catch (System.Exception) { } }); }
            catch (System.Exception) { }
        }
    }

    /// <summary>
    /// Opens the 3D window in virtual reality (OpenXR on a PC headset): the person walks the plant as the field operator
    /// at real scale, turns the valves and reads the dials with the controllers.
    /// </summary>
    public class Viewer3DVRExtender : IExtender, IExtender3
    {
        IFlowsheet Flowsheet;

        public string ID => "5e9b2c47-8d31-4f6a-b0e8-3c7d1a9f2e64";

        public string DisplayText => "Walk the Plant in VR (DWSIM 3D)";

        public byte[] DisplayImage => PlantModelExtender.Icon();

        public int InsertAtPosition => -1;

        public void SetMainWindow(object mainwindow) { }

        public void SetFlowsheet(IFlowsheet form) => Flowsheet = form;

        public void ReleaseResources() => Flowsheet = null;

        public void Run()
        {
            if (Flowsheet == null) return;
            var s = Viewer3DSession.OpenVR(Flowsheet);
            if (s != null)
                Flowsheet.ShowMessage(DWSIM.Localization.L10n.T("DWSIM 3D opens in virtual reality: put the headset on. The left stick walks, the right stick turns and teleports, A uses a valve, a dial or a ladder, and the menu button opens the tablet."), IFlowsheet.MessageType.Information);
        }
    }

    /// <summary>
    /// Writes the 3D plant as a glTF model, an IFC 4 model or a web page from the CAD Tools menu, through the DWSIM 3D
    /// window started on its own without a window on the screen, the same as "Export the plant" in the window.
    /// </summary>
    public class Plant3DExportExtender : IExtender, IExtender3
    {
        IFlowsheet Flowsheet;

        public string ID => "c4a81f3e-6b25-4d97-8e0a-2f5b7d913c68";

        public string DisplayText => "Export 3D Plant (GLB, IFC, Web Page)...";

        public byte[] DisplayImage => PlantModelExtender.Icon();

        public int InsertAtPosition => -1;

        public void SetMainWindow(object mainwindow) { }

        public void SetFlowsheet(IFlowsheet form) => Flowsheet = form;

        public void ReleaseResources() => Flowsheet = null;

        public void Run()
        {
            if (Flowsheet != null) Plant3DExportPrompt.Show(Flowsheet);
        }

        /// <summary>A choice of the save dialog: its text, its extension and whether the trees and vehicles go out too.</summary>
        internal sealed class FileType
        {
            internal string Text;
            internal string Extension;
            internal bool Surroundings;
        }

        /// <summary>The choices of the save dialog, in the order they show.</summary>
        internal static System.Collections.Generic.List<FileType> FileTypes() => new System.Collections.Generic.List<FileType>
        {
            new FileType { Text = DWSIM.Localization.L10n.T("3D model (glTF), plant only"), Extension = "glb" },
            new FileType { Text = DWSIM.Localization.L10n.T("3D model (glTF), with the trees, vehicles and people around the plant"), Extension = "glb", Surroundings = true },
            new FileType { Text = DWSIM.Localization.L10n.T("IFC 4 model"), Extension = "ifc" },
            new FileType { Text = DWSIM.Localization.L10n.T("Web page for any browser, plant only"), Extension = "html" },
            new FileType { Text = DWSIM.Localization.L10n.T("Web page for any browser, with the trees, vehicles and people around the plant"), Extension = "html", Surroundings = true },
        };

        internal static string SuggestedName(IFlowsheet fs) => PlantModelExtender.ModelName(fs) + ".glb";

        /// <summary>The path with the extension of the chosen format, when the user typed another one or none.</summary>
        internal static string WithExtension(string path, string extension)
        {
            var current = (System.IO.Path.GetExtension(path) ?? "").TrimStart('.').ToLowerInvariant();
            if (current == extension || (extension == "html" && current == "htm")) return path;
            return path + "." + extension;
        }

        /// <summary>Writes the plant in the background and tells the flowsheet's log when the file is ready.</summary>
        internal static void Export(IFlowsheet fs, string file, bool surroundings)
        {
            Report(fs, DWSIM.Localization.L10n.T("Exporting the 3D plant to {0}...", file), IFlowsheet.MessageType.Information);
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    var full = Fluent.Plant3D.Of(fs).Export(file, 900, surroundings);
                    Report(fs, DWSIM.Localization.L10n.T("The 3D plant was saved to {0}.", full), IFlowsheet.MessageType.Information);
                }
                catch (System.Exception ex)
                {
                    Report(fs, DWSIM.Localization.L10n.T("The 3D plant could not be exported: {0}", ex.GetBaseException().Message), IFlowsheet.MessageType.GeneralError);
                }
            });
        }

        static void Report(IFlowsheet fs, string text, IFlowsheet.MessageType type)
        {
            try { fs.RunCodeOnUIThread(() => { try { fs.ShowMessage(text, type); } catch (System.Exception) { } }); }
            catch (System.Exception) { }
        }
    }
}
