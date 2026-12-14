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
using System.Diagnostics;
using System.Threading;
using DWSIM.Interfaces;
using DWSIM.Localization;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>
    /// One DWSIM 3D window per flowsheet: the link and the window's process. The session ends when
    /// the window closes, and it closes the window when the flowsheet closes (the Windows form is
    /// disposed, or the cross-platform view is unloaded or holds another flowsheet), or when
    /// DWSIM exits, which drops the connection.
    /// </summary>
    public sealed class Viewer3DSession
    {
        static readonly object sessionsLock = new object();
        static readonly List<Viewer3DSession> sessions = new List<Viewer3DSession>();

        readonly IFlowsheet fs;
        readonly object gui;
        Timer watch;
        bool closed, closedByDwsim, guiWasLoaded;

        public FlowsheetLink Link { get; private set; }
        public Process Window { get; private set; }

        Viewer3DSession(IFlowsheet flowsheet, object flowsheetGui)
        {
            fs = flowsheet;
            gui = flowsheetGui;
        }

        /// <summary>Opens the 3D window of a flowsheet, or says it is open already. Returns null when it could not start.</summary>
        public static Viewer3DSession Open(IFlowsheet fs, object flowsheetGui = null, bool compatibilityRenderer = false)
            => Open(fs, flowsheetGui, compatibilityRenderer, "");

        /// <summary>Opens the 3D window with options of its own (after "--", such as "--mute" or "--time=20").</summary>
        public static Viewer3DSession Open(IFlowsheet fs, object flowsheetGui, bool compatibilityRenderer, string windowOptions)
            => Open(fs, flowsheetGui, compatibilityRenderer, windowOptions, "");

        /// <summary>
        /// Opens the 3D window in virtual reality: the field operator in an OpenXR headset (SteamVR, the Meta Quest Link app
        /// or Windows Mixed Reality as the runtime). OpenXR starts with the window, so a window that is already open for the
        /// flowsheet closes first.
        /// </summary>
        public static Viewer3DSession OpenVR(IFlowsheet fs, object flowsheetGui = null)
        {
            if (fs == null) return null;
            Viewer3DSession open;
            lock (sessionsLock) open = sessions.Find(s => s.fs == fs);
            open?.Close();
            return Open(fs, flowsheetGui, false, "--vr", "--xr-mode on");
        }

        static Viewer3DSession Open(IFlowsheet fs, object flowsheetGui, bool compatibilityRenderer, string windowOptions, string godotOptions)
        {
            if (fs == null) return null;
            compatibilityRenderer |= DWSIM.GlobalSettings.Settings.Viewer3DCompatibilityRenderer;
            lock (sessionsLock)
            {
                var open = sessions.Find(s => s.fs == fs);
                if (open != null && open.Window != null && !open.Window.HasExited)
                {
                    open.Raise();
                    return open;
                }
                open?.Close();
            }

            var session = new Viewer3DSession(fs, flowsheetGui);
            try
            {
                session.Link = new FlowsheetLink(fs);
                session.Link.Log += text => Report(fs, text, IFlowsheet.MessageType.Warning);
                session.Link.EditHandler = id => EditorHost.Open(fs, flowsheetGui, id);
                // the AI Assistant extension sets this when it loads; the window shows its button then
                session.Link.AskAvailable = () => DWSIM.GlobalSettings.Settings.AskAssistant != null;
                session.Link.AskHandler = (id, text) =>
                {
                    var ask = DWSIM.GlobalSettings.Settings.AskAssistant;
                    if (ask == null) return false;
                    ask(fs, id, text);
                    return true;
                };
                // the window's own chat with the assistant: the extension starts it and gives its address
                if (DWSIM.GlobalSettings.Settings.AssistantEndpoint != null)
                    session.Link.AssistantEndpoint = () =>
                    {
                        var url = DWSIM.GlobalSettings.Settings.AssistantEndpoint(fs);
                        var culture = DWSIM.GlobalSettings.Settings.UILanguage ?? "en";
                        return new Newtonsoft.Json.Linq.JObject { ["url"] = url, ["language"] = culture.Length >= 2 ? culture.Substring(0, 2).ToLowerInvariant() : "en" };
                    };
                session.Link.Start();
                session.Window = ViewerLauncher.Start(session.Link, compatibilityRenderer, null, godotOptions ?? "", windowOptions ?? "");
                session.started = DateTime.UtcNow;
                session.Window.EnableRaisingEvents = true;
                session.Window.Exited += (s, e) =>
                {
                    var crashed = session.CrashedAtStart(compatibilityRenderer);
                    session.Close();
                    if (crashed) ReopenWithOpenGL(fs, flowsheetGui, windowOptions);
                };
            }
            catch (Exception ex)
            {
                session.Close();
                Report(fs, "Could not open the 3D view: " + ex.Message, IFlowsheet.MessageType.GeneralError);
                return null;
            }

            session.watch = new Timer(_ => session.Check(), null, 2000, 2000);
            lock (sessionsLock) sessions.Add(session);
            Report(fs, "Opened the 3D view of the flowsheet (DWSIM 3D).", IFlowsheet.MessageType.Information);
            return session;
        }

        DateTime started;

        /// <summary>How long after it starts a crash of the window counts as a crash of the graphics driver.</summary>
        static readonly TimeSpan StartPeriod = TimeSpan.FromSeconds(90);

        /// <summary>
        /// Whether the window, started with the default renderer, crashed soon after it started: some graphics
        /// drivers crash in Vulkan or Direct3D 12, and Godot doesn't fall back to OpenGL when the driver crashes.
        /// A window that the user closed exits with code 0, and one that DWSIM closed was still running when the session closed.
        /// </summary>
        bool CrashedAtStart(bool compatibilityRenderer)
        {
            if (compatibilityRenderer || closedByDwsim) return false;
            try { return Window.ExitCode != 0 && DateTime.UtcNow - started < StartPeriod; }
            catch (Exception) { return false; }
        }

        /// <summary>Opens the window again with OpenGL, and keeps OpenGL for the next times.</summary>
        static void ReopenWithOpenGL(IFlowsheet fs, object flowsheetGui, string windowOptions)
        {
            DWSIM.GlobalSettings.Settings.Viewer3DCompatibilityRenderer = true;
            try { DWSIM.GlobalSettings.Settings.SettingChanged?.Invoke(nameof(DWSIM.GlobalSettings.Settings.Viewer3DCompatibilityRenderer)); }
            catch (Exception) { }
            Report(fs, L10n.T("DWSIM 3D closed unexpectedly with Vulkan or Direct3D, which happens with some graphics drivers. It opens again with OpenGL, and DWSIM will use OpenGL for DWSIM 3D from now on. You can change this in the settings."), IFlowsheet.MessageType.Warning);
            Open(fs, flowsheetGui, true, windowOptions);
        }

        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IFlowsheet, object> guis =
            new System.Runtime.CompilerServices.ConditionalWeakTable<IFlowsheet, object>();

        /// <summary>
        /// Keeps the GUI object of a flowsheet (the one the 3D view menu item gets), so a window opened
        /// from elsewhere, by the assistant say, still opens the editors the way the menu does.
        /// </summary>
        public static void RememberGui(IFlowsheet fs, object flowsheetGui)
        {
            if (fs == null || flowsheetGui == null) return;
            lock (guis)
            {
                guis.Remove(fs);
                guis.Add(fs, flowsheetGui);
            }
        }

        /// <summary>The GUI object remembered for a flowsheet, or null.</summary>
        public static object GuiOf(IFlowsheet fs)
        {
            if (fs == null) return null;
            object gui;
            lock (guis) return guis.TryGetValue(fs, out gui) ? gui : null;
        }

        /// <summary>The session of a flowsheet, when its window is open.</summary>
        public static Viewer3DSession Of(IFlowsheet fs)
        {
            lock (sessionsLock) return sessions.Find(s => s.fs == fs);
        }

        /// <summary>Whether the 3D window of a flowsheet is open.</summary>
        public static bool IsOpen(IFlowsheet fs)
        {
            var open = Of(fs);
            try { return open != null && open.Window != null && !open.Window.HasExited; }
            catch (Exception) { return false; }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool SetForegroundWindow(IntPtr hWnd);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool IsIconic(IntPtr hWnd);

        /// <summary>
        /// Brings the window to the front. On Windows, DWSIM does it itself, because the click of the user
        /// made DWSIM the program in the foreground, and Windows lets that program hand the foreground over.
        /// On the other systems, the window gets a "raise" message and moves itself to the front.
        /// </summary>
        public void Raise()
        {
            try
            {
                if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows) && Window != null && !Window.HasExited)
                {
                    Window.Refresh();
                    var h = Window.MainWindowHandle;
                    if (h != IntPtr.Zero)
                    {
                        if (IsIconic(h)) ShowWindow(h, 9);
                        SetForegroundWindow(h);
                        return;
                    }
                }
            }
            catch (Exception) { }
            try { Link?.Send(new Newtonsoft.Json.Linq.JObject { ["type"] = "raise" }); }
            catch (Exception) { }
        }

        /// <summary>Closes the window and the link.</summary>
        public void Close()
        {
            lock (this)
            {
                if (closed) return;
                closed = true;
                try { closedByDwsim = Window != null && !Window.HasExited; } catch (Exception) { }
            }
            try { watch?.Dispose(); } catch (Exception) { }
            try { Link?.Stop(); } catch (Exception) { }
            try
            {
                // the window quits by itself when the link says bye; a stuck one is stopped
                if (Window != null && !Window.HasExited && !Window.WaitForExit(3000)) Window.Kill();
            }
            catch (Exception) { }
            lock (sessionsLock) sessions.Remove(this);
        }

        void Check()
        {
            if (closed) return;
            try
            {
                if (Window != null && Window.HasExited) { Close(); return; }
                if (FlowsheetClosed()) Close();
            }
            catch (Exception) { }
        }

        /// <summary>
        /// Whether the flowsheet's window closed: a disposed Windows form, or a cross-platform view
        /// that was loaded and is not any more, or that now shows another flowsheet.
        /// </summary>
        bool FlowsheetClosed()
        {
            var disposed = fs.GetType().GetProperty("IsDisposed")?.GetValue(fs) as bool?;
            if (disposed == true) return true;
            if (gui == null) return false;
            var type = gui.GetType();
            var shown = type.GetProperty("FlowsheetObject")?.GetValue(gui);
            if (shown != null && !ReferenceEquals(shown, fs)) return true;
            var loaded = type.GetProperty("IsLoaded")?.GetValue(gui) as bool?;
            if (loaded == true) guiWasLoaded = true;
            return loaded == false && guiWasLoaded;
        }

        static void Report(IFlowsheet fs, string text, IFlowsheet.MessageType type)
        {
            try { fs.RunCodeOnUIThread(() => { try { fs.ShowMessage(text, type); } catch (Exception) { } }); }
            catch (Exception) { }
        }
    }
}
