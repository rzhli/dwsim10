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
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DWSIM.Drawing.SkiaSharp;
using DWSIM.Drawing.SkiaSharp.GraphicObjects;
using DWSIM.Interfaces;
using DWSIM.Localization;
using Newtonsoft.Json.Linq;
using SkiaSharp;
using ObjectType = DWSIM.Interfaces.Enums.GraphicObjects.ObjectType;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>What a monitor of the control room shows: drawn on the interface thread, at the size the window asks for.</summary>
    public interface IScreenSource
    {
        /// <summary>Draws the screen on a canvas of w x h pixels (on the interface thread).</summary>
        void Draw(SKCanvas canvas, int w, int h);

        /// <summary>
        /// The mouse on the screen, in its pixels (on the interface thread): "down", "move", "up",
        /// "wheel" (delta: notches, up positive) or "dblclick", with the button (1 left, 2 right, 3 middle).
        /// </summary>
        void Pointer(string kind, float x, float y, int button, float delta, int w, int h);

        /// <summary>A key on the screen (on the interface thread): "home", "plus", "minus" and the arrows.</summary>
        void Key(string key, int w, int h);
    }

    /// <summary>
    /// A screen that looks the same to every window that shows it at a size: its key says what it shows
    /// (the area, the view, the selection), so that the monitors of several consoles cost one drawing.
    /// </summary>
    public interface ISharedScreen
    {
        /// <summary>What the screen shows at w x h (on the interface thread, before it draws); null when it is the window's own.</summary>
        string ShareKey(int w, int h);
    }

    /// <summary>
    /// The frames drawn lately, by flowsheet, key and size: a host that needs a screen another host drew a
    /// moment ago takes its pixels instead of drawing it again.
    /// </summary>
    public static class SharedFrames
    {
        sealed class Entry { public byte[] Pixels; public DateTime At; }
        static readonly Dictionary<string, Entry> Frames = new Dictionary<string, Entry>();

        /// <summary>The screens drawn since the start (each one rasterized), for the checks.</summary>
        public static long Draws;

        static string Key(IFlowsheet fs, string key, int w, int h) =>
            System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(fs).ToString(CultureInfo.InvariantCulture) + "|" + w + "x" + h + "|" + key;

        public static byte[] Get(IFlowsheet fs, string key, int w, int h, double maxAgeSeconds)
        {
            lock (Frames)
                return Frames.TryGetValue(Key(fs, key, w, h), out var e) && (DateTime.UtcNow - e.At).TotalSeconds <= maxAgeSeconds ? e.Pixels : null;
        }

        public static void Put(IFlowsheet fs, string key, int w, int h, byte[] pixels)
        {
            var now = DateTime.UtcNow;
            lock (Frames)
            {
                Frames[Key(fs, key, w, h)] = new Entry { Pixels = pixels, At = now };
                if (Frames.Count > 64)
                    foreach (var old in Frames.Where(kv => (now - kv.Value.At).TotalSeconds > 10).Select(kv => kv.Key).ToList())
                        Frames.Remove(old);
            }
        }
    }

    /// <summary>
    /// The monitors of the control room for one window. The window subscribes the monitors it sees
    /// (<see cref="SceneProtocol.ScreenSubscribe"/>: id, source, size in pixels, frames per second);
    /// the host draws each one on the interface thread into a picture (a list of drawing commands,
    /// which is quick), rasterizes and compares it with the last frame on the thread pool, and sends
    /// the tiles of 64 px that changed as PNG (<see cref="SceneProtocol.ScreenFrame"/>), or the whole
    /// frame when more than half changed. A screen that did not change sends nothing.
    /// </summary>
    public sealed class ScreenHost : IDisposable
    {
        public const int Tile = 64;
        public const int MaxSide = 3840;

        readonly IFlowsheet fs;
        readonly Action<JObject> send;
        readonly Action<Action> onUi;
        readonly TrendStore trends;
        readonly Dictionary<string, Screen> screens = new Dictionary<string, Screen>();
        readonly object gate = new object();
        readonly AutoResetEvent wake = new AutoResetEvent(false);
        readonly Thread thread;
        volatile bool running = true;

        /// <summary>An object clicked on a screen: DWSIM selects it.</summary>
        public Action<string> Selected;

        /// <summary>An object double-clicked on a screen: DWSIM opens its editor (false when it can't).</summary>
        public Func<string, bool> Edit;

        /// <summary>Frames sent and bytes in them, since the start (for the checks).</summary>
        public long FramesSent, BytesSent;

        /// <summary>
        /// The desk the window acts from, while a source runs the mouse, a key or a faceplate of a
        /// monitor of that desk (its name, as <see cref="ControlRoomHooks.DeskName"/> gives it); null otherwise.
        /// </summary>
        [ThreadStatic] public static string Who;

        /// <summary>
        /// For a console on another computer: the only desk whose monitors it may work (its own; -1 for the
        /// window of this computer, which works any; -2 for a console that stands, which works none), and the
        /// trainee's name that goes into <see cref="Who"/>.
        /// </summary>
        public int OnlyDesk = -1;
        public string Person;

        sealed class Faceplate
        {
            public Func<JObject> Snapshot;
            public Action<int, double> Apply;
        }

        readonly Dictionary<string, Faceplate> faceplates = new Dictionary<string, Faceplate>();
        DateTime nextFaceplates = DateTime.MinValue;

        sealed class Screen
        {
            public string Id, Src;
            public int W, H;
            public double Fps = 1;
            public IScreenSource Source;
            public byte[] Last;
            public long Seq;
            public DateTime Next = DateTime.MinValue;
            public int HookVersion;
        }

        public ScreenHost(IFlowsheet flowsheet, Action<JObject> sender, Action<Action> uiThread, TrendStore trendStore)
        {
            fs = flowsheet;
            send = sender;
            onUi = uiThread;
            trends = trendStore;
            thread = new Thread(Loop) { IsBackground = true, Name = "DWSIM 3D screens" };
            thread.Start();
        }

        public void Dispose()
        {
            running = false;
            wake.Set();
        }

        /// <summary>The source of a screen once it was drawn (for the checks).</summary>
        public IScreenSource SourceOf(string id)
        {
            lock (gate) return screens.TryGetValue(id ?? "", out var s) ? s.Source : null;
        }

        /// <summary>The screens subscribed now (for the checks).</summary>
        public int Count { get { lock (gate) return screens.Count; } }

        /// <summary>
        /// The window sees these monitors now: {id, src, w, h, fps, fresh} each. Screens left out stop; a
        /// screen of a new size or source, or marked fresh, starts again with a whole frame.
        /// </summary>
        public void Subscribe(JArray items)
        {
            lock (gate)
            {
                var keep = new HashSet<string>();
                foreach (var it in (items ?? new JArray()).OfType<JObject>())
                {
                    var id = (string)it["id"];
                    var src = (string)it["src"] ?? "flowsheet";
                    if (string.IsNullOrEmpty(id)) continue;
                    int w = Clamp((int?)it["w"] ?? 960), h = Clamp((int?)it["h"] ?? 540);
                    var fps = Math.Max(0.2, Math.Min(15.0, (double?)it["fps"] ?? 1.0));
                    keep.Add(id);
                    Screen s;
                    if (!screens.TryGetValue(id, out s) || s.Src != src)
                    {
                        s = new Screen { Id = id, Src = src, W = w, H = h, Fps = fps };
                        screens[id] = s;
                    }
                    else if (s.W != w || s.H != h)
                    {
                        s.W = w;
                        s.H = h;
                        s.Last = null;
                    }
                    s.Fps = fps;
                    s.Next = DateTime.MinValue;
                    // the window lost what it had (its monitors were drawn again): a whole frame
                    if ((bool?)it["fresh"] == true) s.Last = null;
                }
                foreach (var gone in screens.Keys.Where(k => !keep.Contains(k)).ToList())
                {
                    screens.Remove(gone);
                    faceplates.Remove(gone);
                }
            }
            wake.Set();
        }

        static int Clamp(int v) => Math.Max(16, Math.Min(MaxSide, v));

        /// <summary>The mouse or a key on a screen, from the window: {id, kind, x, y, button, delta, key}.</summary>
        public void Input(JObject m)
        {
            Screen s;
            lock (gate)
                if (!screens.TryGetValue((string)m["id"] ?? "", out s)) return;
            // a console works the monitors of its own desk only
            if (OnlyDesk != -1 && ControlRoomHooks.DeskOf(s.Id) != OnlyDesk) return;
            var kind = (string)m["kind"] ?? "";
            onUi(() => As(s.Id, () =>
            {
                var src = SourceOf(s);
                if (kind == "key") src.Key((string)m["key"] ?? "", s.W, s.H);
                else src.Pointer(kind, (float?)m["x"] ?? 0f, (float?)m["y"] ?? 0f, (int?)m["button"] ?? 1, (float?)m["delta"] ?? 0f, s.W, s.H);
            }));
            // the screen answers the hand at once
            lock (gate) s.Next = DateTime.MinValue;
            wake.Set();
        }

        /// <summary>Runs an action as the desk of a monitor (see <see cref="Who"/>).</summary>
        void As(string screenId, Action act)
        {
            var desk = ControlRoomHooks.DeskOf(screenId);
            var before = Who;
            Who = desk >= 0 ? ControlRoomHooks.WhoAt(fs, desk, Person) : null;
            try { act(); }
            finally { Who = before; }
        }

        /// <summary>The source of a screen, made on first use (on the interface thread).</summary>
        IScreenSource SourceOf(Screen s)
        {
            if (s.Source != null && s.HookVersion == ControlRoomHooks.Version) return s.Source;
            s.HookVersion = ControlRoomHooks.Version;
            s.Source = null;
            var hook = ControlRoomHooks.Screen;
            if (hook != null)
            {
                IScreenSource ext = null;
                try { ext = hook(fs, s.Src, s.Id, this); } catch (Exception) { }
                if (ext != null) return s.Source = ext;
            }
            var parts = s.Src.Split(':');
            var areas = ControlRoomAreas.Of(fs, ControlRoomLayout.Load(fs));
            int i = -1;
            var area = parts.Length > 1 && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out i) && i >= 0 && i < areas.Count ? areas[i] : null;
            var title = area == null ? "" : (area.Name.Length > 0 ? area.Name : L10n.T("Area {0}", i + 1));
            if (parts[0] == "trend")
                s.Source = new TrendScreen(fs, trends, area?.Ids ?? new List<string>(), title);
            else
                s.Source = new FlowsheetScreen(fs, parts[0] == "area" || parts[0] == "area2" ? area : null, title, this);
            return s.Source;
        }

        void Loop()
        {
            while (running)
            {
                wake.WaitOne(50);
                if (!running) break;
                List<Screen> due;
                var now = DateTime.UtcNow;
                lock (gate)
                {
                    due = screens.Values.Where(s => now >= s.Next).ToList();
                    foreach (var s in due) s.Next = now.AddSeconds(1.0 / s.Fps);
                }
                if (now >= nextFaceplates)
                {
                    nextFaceplates = now.AddSeconds(0.5);
                    try { SendFaceplates(); } catch (Exception) { }
                }
                if (due.Count == 0) continue;
                try { Render(due); }
                catch (Exception) { }
            }
        }

        sealed class Job
        {
            public Screen Screen;
            public int W, H;
            public string Key;
            public SKPicture Picture;
            public byte[] Pixels;
        }

        void Render(List<Screen> due)
        {
            var jobs = new List<Job>();
            onUi(() =>
            {
                foreach (var s in due)
                {
                    var src = SourceOf(s);
                    var job = new Job { Screen = s, W = s.W, H = s.H };
                    // a screen another window drew at this size a moment ago is taken as it is
                    try { job.Key = (src as ISharedScreen)?.ShareKey(job.W, job.H); } catch (Exception) { job.Key = null; }
                    if (job.Key != null) job.Pixels = SharedFrames.Get(fs, job.Key, job.W, job.H, 0.9 / Math.Max(0.1, s.Fps));
                    if (job.Pixels == null)
                        using (var rec = new SKPictureRecorder())
                        {
                            var c = rec.BeginRecording(new SKRect(0, 0, job.W, job.H));
                            try { src.Draw(c, job.W, job.H); } catch (Exception) { }
                            job.Picture = rec.EndRecording();
                        }
                    jobs.Add(job);
                }
            });
            Parallel.ForEach(jobs, j =>
            {
                if (j.Pixels == null)
                    using (j.Picture)
                    {
                        j.Pixels = Rasterize(j.Picture, j.W, j.H);
                        if (j.Key != null) SharedFrames.Put(fs, j.Key, j.W, j.H, j.Pixels);
                    }
                var msg = Frame(j.Screen, j.Pixels, j.W, j.H);
                if (msg != null) send(msg);
            });
        }

        static byte[] Rasterize(SKPicture pic, int w, int h)
        {
            Interlocked.Increment(ref SharedFrames.Draws);
            var info = new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Premul);
            using (var surf = SKSurface.Create(info))
            {
                surf.Canvas.DrawPicture(pic);
                surf.Canvas.Flush();
                using (var img = surf.Snapshot())
                {
                    var pixels = new byte[w * h * 4];
                    var handle = System.Runtime.InteropServices.GCHandle.Alloc(pixels, System.Runtime.InteropServices.GCHandleType.Pinned);
                    try { img.ReadPixels(info, handle.AddrOfPinnedObject(), w * 4, 0, 0); }
                    finally { handle.Free(); }
                    return pixels;
                }
            }
        }

        /// <summary>The message of a frame: the whole PNG, the tiles that changed, or null when nothing did.</summary>
        JObject Frame(Screen s, byte[] pixels, int w, int h)
        {
            var info = new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Premul);
            {
                using (var img = SKImage.FromPixelCopy(info, pixels))
                {
                    byte[] last;
                    lock (gate) last = s.W == w && s.H == h ? s.Last : null;
                    var changed = new List<SKRectI>();
                    var total = 0;
                    for (var ty = 0; ty < h; ty += Tile)
                        for (var tx = 0; tx < w; tx += Tile)
                        {
                            total++;
                            int tw = Math.Min(Tile, w - tx), th = Math.Min(Tile, h - ty);
                            var diff = last == null;
                            for (var y = ty; !diff && y < ty + th; y++)
                            {
                                var a = (y * w + tx) * 4;
                                for (var k = 0; k < tw * 4; k++)
                                    if (pixels[a + k] != last[a + k]) { diff = true; break; }
                            }
                            if (diff) changed.Add(new SKRectI(tx, ty, tx + tw, ty + th));
                        }
                    long seq;
                    lock (gate)
                    {
                        if (s.W != w || s.H != h) return null;
                        s.Last = pixels;
                        if (changed.Count == 0) return null;
                        seq = ++s.Seq;
                    }
                    var m = SceneProtocol.Message(SceneProtocol.ScreenFrame);
                    m["id"] = s.Id;
                    m["seq"] = seq;
                    m["w"] = w;
                    m["h"] = h;
                    long bytes = 0;
                    if (last == null || changed.Count * 2 > total)
                    {
                        using (var d = img.Encode(SKEncodedImageFormat.Png, 100))
                        {
                            var b = d.ToArray();
                            bytes += b.Length;
                            m["full"] = Convert.ToBase64String(b);
                        }
                    }
                    else
                    {
                        var tiles = new JArray();
                        foreach (var r in changed)
                            using (var sub = img.Subset(r))
                            using (var d = sub.Encode(SKEncodedImageFormat.Png, 100))
                            {
                                var b = d.ToArray();
                                bytes += b.Length;
                                tiles.Add(new JObject { ["x"] = r.Left, ["y"] = r.Top, ["w"] = r.Width, ["h"] = r.Height, ["png"] = Convert.ToBase64String(b) });
                            }
                        m["tiles"] = tiles;
                    }
                    Interlocked.Increment(ref FramesSent);
                    Interlocked.Add(ref BytesSent, bytes);
                    return m;
                }
            }
        }

        /// <summary>
        /// Shows a faceplate over a monitor in the window (<see cref="SceneProtocol.ScreenFaceplate"/>):
        /// the snapshot (title, rows, alarmed) goes now and every half second while it is open; the
        /// window's entries and buttons come back as (row, value) through <paramref name="apply"/>, run as
        /// the desk of the monitor.
        /// </summary>
        public void OpenFaceplate(string screenId, Func<JObject> snapshot, Action<int, double> apply)
        {
            lock (gate) faceplates[screenId] = new Faceplate { Snapshot = snapshot, Apply = apply };
            nextFaceplates = DateTime.MinValue;
            wake.Set();
        }

        /// <summary>Closes the faceplate of a monitor; the window hears of it.</summary>
        public void CloseFaceplate(string screenId)
        {
            bool had;
            lock (gate) had = faceplates.Remove(screenId);
            if (!had) return;
            var m = SceneProtocol.Message(SceneProtocol.ScreenFaceplate);
            m["id"] = screenId;
            m["closed"] = true;
            send(m);
        }

        /// <summary>A row of the faceplate of a monitor was used in the window: an entry's number or a button (value ignored).</summary>
        public void FaceplateRow(string screenId, int row, double value)
        {
            Faceplate f;
            lock (gate) if (!faceplates.TryGetValue(screenId ?? "", out f)) return;
            onUi(() => As(screenId, () => f.Apply?.Invoke(row, value)));
            nextFaceplates = DateTime.MinValue;
            wake.Set();
        }

        /// <summary>The faceplates open now (for the checks).</summary>
        public int FaceplateCount { get { lock (gate) return faceplates.Count; } }

        void SendFaceplates()
        {
            List<KeyValuePair<string, Faceplate>> open;
            lock (gate) open = faceplates.ToList();
            if (open.Count == 0) return;
            var snaps = new List<KeyValuePair<string, JObject>>();
            onUi(() =>
            {
                foreach (var kv in open)
                {
                    JObject snap = null;
                    try { snap = kv.Value.Snapshot(); } catch (Exception) { }
                    if (snap != null) snaps.Add(new KeyValuePair<string, JObject>(kv.Key, snap));
                }
            });
            foreach (var kv in snaps)
            {
                var m = SceneProtocol.Message(SceneProtocol.ScreenFaceplate);
                m["id"] = kv.Key;
                foreach (var p in kv.Value.Properties()) m[p.Name] = p.Value;
                send(m);
            }
        }

        internal void Clicked(string id)
        {
            try { Selected?.Invoke(id); } catch (Exception) { }
        }

        internal bool DoubleClicked(string id)
        {
            try { return Edit != null && Edit(id); } catch (Exception) { return false; }
        }
    }

    /// <summary>
    /// The flowsheet drawing on a monitor, with its own pan and zoom: the whole of it, or the area of
    /// a desk. A click selects the object under the pointer, a double click opens its editor, a drag
    /// pans, the wheel zooms about the pointer, Home frames it again.
    /// </summary>
    public sealed class FlowsheetScreen : IScreenSource, ISharedScreen
    {
        readonly IFlowsheet fs;
        readonly ControlRoomArea area;
        readonly string title;
        readonly ScreenHost host;
        readonly GraphicsSurface surface = new GraphicsSurface();
        float zoom = 1f, tx, ty;
        int fitW, fitH;
        bool dragging, moved;
        float lastX, lastY, downX, downY;

        public FlowsheetScreen(IFlowsheet flowsheet, ControlRoomArea areaOrNull, string titleText, ScreenHost owner)
        {
            fs = flowsheet;
            area = areaOrNull;
            title = titleText ?? "";
            host = owner;
            surface.Flowsheet = fs;
            surface.OptionsProvider = () => fs.FlowsheetOptions;
            var main = fs.GetSurface() as GraphicsSurface;
            if (main != null) surface.DrawingObjects = main.DrawingObjects;
        }

        /// <summary>The view: zoom and translation, for the checks.</summary>
        public float Zoom => zoom;

        /// <summary>Where a point of the flowsheet drawing is on the screen, in its pixels.</summary>
        public SKPoint ToScreen(float x, float y) => new SKPoint(x * zoom + tx, y * zoom + ty);

        void Fit(int w, int h)
        {
            float x0, y0, x1, y1;
            if (area != null)
            {
                x0 = area.X; y0 = area.Y; x1 = area.X + area.W; y1 = area.Y + area.H;
            }
            else
            {
                var objs = surface.DrawingObjects.Where(o => o.ObjectType != ObjectType.Nenhum).ToList();
                if (objs.Count == 0) { zoom = 1; tx = ty = 0; fitW = w; fitH = h; return; }
                x0 = objs.Min(o => (float)o.X) - 40; y0 = objs.Min(o => (float)o.Y) - 40;
                x1 = objs.Max(o => (float)(o.X + o.Width)) + 40; y1 = objs.Max(o => (float)(o.Y + o.Height)) + 70;
            }
            var top = h * 0.07f;
            zoom = Math.Min(w / Math.Max(1f, x1 - x0), (h - top) / Math.Max(1f, y1 - y0));
            tx = (w - (x1 - x0) * zoom) / 2f - x0 * zoom;
            ty = top + (h - top - (y1 - y0) * zoom) / 2f - y0 * zoom;
            fitW = w;
            fitH = h;
        }

        void Size(int w, int h)
        {
            if (fitW == w && fitH == h) return;
            if (fitW == 0) Fit(w, h);
            else
            {
                // a new size keeps what the screen shows, scaled
                var k = Math.Min(w / (float)fitW, h / (float)fitH);
                zoom *= k; tx *= k; ty *= k; fitW = w; fitH = h;
            }
        }

        /// <summary>The area, the view and the selection: two windows with the same key see the same picture.</summary>
        public string ShareKey(int w, int h)
        {
            Size(w, h);
            var sel = FlowsheetLink.Selection.Get(fs).FirstOrDefault() ?? "";
            var where = area == null ? "all" : string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", area.X, area.Y, area.W, area.H);
            return string.Format(CultureInfo.InvariantCulture, "flowsheet|{0}|{1}|{2:F5}|{3:F1}|{4:F1}|{5}", where, title, zoom, tx, ty, sel);
        }

        public void Draw(SKCanvas c, int w, int h)
        {
            Size(w, h);
            var sel = FlowsheetLink.Selection.Get(fs).FirstOrDefault();
            surface.SelectedObject = sel != null && fs.GraphicObjects.ContainsKey(sel) ? (GraphicObject)fs.GraphicObjects[sel] : null;
            c.Save();
            c.Translate(tx, ty);
            surface.Zoom = zoom;
            surface.UpdateCanvas(c);
            c.Restore();
            if (title.Length > 0)
            {
                using (var band = new SKPaint { Color = new SKColor(20, 40, 70, 225) })
                    c.DrawRect(0, 0, w, h * 0.06f, band);
                using (var text = new SKPaint { Color = SKColors.White, IsAntialias = true, TextSize = h * 0.038f, Typeface = SKTypeface.FromFamilyName(null, SKFontStyle.Bold) })
                    c.DrawText(title, h * 0.02f, h * 0.045f, text);
            }
        }

        public void Pointer(string kind, float x, float y, int button, float delta, int w, int h)
        {
            switch (kind)
            {
                case "down":
                    dragging = button == 1;
                    moved = false;
                    lastX = downX = x; lastY = downY = y;
                    break;
                case "move":
                    if (!dragging) return;
                    if (Math.Abs(x - downX) + Math.Abs(y - downY) > 4) moved = true;
                    if (moved) { tx += x - lastX; ty += y - lastY; }
                    lastX = x; lastY = y;
                    break;
                case "up":
                    if (dragging && !moved)
                    {
                        var hit = surface.FindObjectAtPointAbsolute(new SKPoint((x - tx) / zoom, (y - ty) / zoom));
                        host.Clicked(hit?.Name);
                    }
                    dragging = false;
                    break;
                case "wheel":
                    var k = delta > 0 ? 1.15f : 1f / 1.15f;
                    // the point under the pointer stays where it is
                    tx = x - (x - tx) * k;
                    ty = y - (y - ty) * k;
                    zoom *= k;
                    break;
                case "dblclick":
                    {
                        var hit = surface.FindObjectAtPointAbsolute(new SKPoint((x - tx) / zoom, (y - ty) / zoom));
                        if (hit != null) host.DoubleClicked(hit.Name);
                    }
                    break;
            }
        }

        public void Key(string key, int w, int h)
        {
            var step = Math.Min(w, h) * 0.1f;
            switch (key)
            {
                case "home": Fit(w, h); break;
                case "plus": Pointer("wheel", w / 2f, h / 2f, 0, 1, w, h); break;
                case "minus": Pointer("wheel", w / 2f, h / 2f, 0, -1, w, h); break;
                case "left": tx += step; break;
                case "right": tx -= step; break;
                case "up": ty += step; break;
                case "down": ty -= step; break;
            }
        }
    }

    /// <summary>
    /// The trends of an area on a monitor: up to four of the numbers DWSIM sent the window for its
    /// units, the ones that moved most first, each on its own scale over the last minutes, with a
    /// legend that gives the last value.
    /// </summary>
    public sealed class TrendScreen : IScreenSource
    {
        static readonly SKColor[] Pens = { new SKColor(80, 200, 255), new SKColor(255, 170, 40), new SKColor(120, 230, 120), new SKColor(240, 100, 160) };
        readonly IFlowsheet fs;
        readonly TrendStore trends;
        readonly List<string> ids;
        readonly string title;

        public TrendScreen(IFlowsheet flowsheet, TrendStore store, List<string> areaIds, string titleText)
        {
            fs = flowsheet;
            trends = store;
            ids = areaIds;
            title = titleText ?? "";
        }

        public void Draw(SKCanvas c, int w, int h)
        {
            c.Clear(new SKColor(22, 25, 30));
            var series = new List<Tuple<string, List<double[]>>>();
            foreach (var id in ids.Count > 0 ? ids : fs.SimulationObjects.Keys.ToList())
            {
                var tag = fs.SimulationObjects.TryGetValue(id, out var o) ? o?.GraphicObject?.Tag ?? id : id;
                foreach (var p in trends.Get(id).Properties())
                {
                    var pts = (p.Value as JArray)?.OfType<JArray>().Select(a => new[] { (double)a[0], (double)a[1] }).ToList();
                    if (pts != null && pts.Count > 1) series.Add(Tuple.Create(string.Format(CultureInfo.InvariantCulture, "{0}  {1}", tag, p.Name), pts));
                }
            }
            // the series that moved most, relative to their size, come first
            var shown = series.OrderByDescending(s =>
            {
                var v = s.Item2.Select(a => a[1]).ToList();
                return (v.Max() - v.Min()) / Math.Max(1e-9, Math.Abs(v.Average()));
            }).Take(4).ToList();
            float pad = h * 0.04f, top = h * 0.1f, bottom = h * 0.78f, left = w * 0.04f, right = w * 0.97f;
            using (var text = new SKPaint { Color = SKColors.White, IsAntialias = true, TextSize = h * 0.045f, Typeface = SKTypeface.FromFamilyName(null, SKFontStyle.Bold) })
                c.DrawText(L10n.T("Trends: {0}", title.Length > 0 ? title : L10n.T("whole plant")), left, top - pad * 0.6f, text);
            using (var grid = new SKPaint { Color = new SKColor(60, 66, 76), StrokeWidth = 1 })
            {
                for (var k = 0; k <= 4; k++)
                {
                    var y = top + (bottom - top) * k / 4f;
                    c.DrawLine(left, y, right, y, grid);
                }
                for (var k = 0; k <= 6; k++)
                {
                    var x = left + (right - left) * k / 6f;
                    c.DrawLine(x, top, x, bottom, grid);
                }
            }
            using (var small = new SKPaint { Color = new SKColor(200, 205, 215), IsAntialias = true, TextSize = h * 0.035f })
            {
                if (shown.Count == 0)
                {
                    c.DrawText(L10n.T("The trends start when the plant sends its values."), left, (top + bottom) / 2f, small);
                    return;
                }
                var t1 = shown.Max(s => s.Item2[s.Item2.Count - 1][0]);
                var t0 = Math.Max(shown.Min(s => s.Item2[0][0]), t1 - 900);
                for (var i = 0; i < shown.Count; i++)
                {
                    var pts = shown[i].Item2.Where(a => a[0] >= t0).ToList();
                    if (pts.Count < 2) continue;
                    double lo = pts.Min(a => a[1]), hi = pts.Max(a => a[1]);
                    if (hi - lo < 1e-9 * Math.Max(1, Math.Abs(hi))) { lo -= 1; hi += 1; }
                    using (var pen = new SKPaint { Color = Pens[i], StrokeWidth = Math.Max(1.5f, h * 0.005f), IsAntialias = true, Style = SKPaintStyle.Stroke })
                    using (var path = new SKPath())
                    {
                        for (var k = 0; k < pts.Count; k++)
                        {
                            var x = left + (float)((pts[k][0] - t0) / Math.Max(1e-6, t1 - t0)) * (right - left);
                            var y = bottom - (float)((pts[k][1] - lo) / (hi - lo)) * (bottom - top) * 0.9f - (bottom - top) * 0.05f;
                            if (k == 0) path.MoveTo(x, y); else path.LineTo(x, y);
                        }
                        c.DrawPath(path, pen);
                    }
                    // the legend: the colour, the name and the last value
                    var ly = bottom + pad + (h - bottom - pad) * i / 4f + small.TextSize;
                    using (var swatch = new SKPaint { Color = Pens[i] })
                        c.DrawRect(left, ly - small.TextSize * 0.7f, small.TextSize * 1.2f, small.TextSize * 0.6f, swatch);
                    var last = pts[pts.Count - 1][1].ToString("G5", CultureInfo.InvariantCulture);
                    c.DrawText(string.Format(CultureInfo.InvariantCulture, "{0}:  {1}", shown[i].Item1, last), left + small.TextSize * 1.8f, ly, small);
                }
            }
        }

        public void Pointer(string kind, float x, float y, int button, float delta, int w, int h) { }

        public void Key(string key, int w, int h) { }
    }
}
