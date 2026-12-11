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
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using DWSIM.Interfaces;
using Newtonsoft.Json.Linq;

namespace DWSIM.Extensions.SolidCraft.Viewer3D
{
    /// <summary>
    /// The consoles of the control room: one port on the network where trainees connect with a 3D window
    /// each and a password, as many as the limit, each served by a link of its own (role "console"). A
    /// console sits at one desk of the room, which no other console takes; it works the monitors, the
    /// faceplates and the buttons of that desk, as the desk with the trainee's name, and nothing it sends
    /// edits the flowsheet or the room. Every window hears where the consoles sit (room.occupants).
    /// Optionally over TLS. It runs until it is stopped, whether the 3D window of this computer is open or not.
    /// </summary>
    public static class ConsoleHost
    {
        public const int DefaultPort = 4853;

        sealed class Seat
        {
            public FlowsheetLink Link;
            public int Desk = -1;
            public long LastBytes;
            public DateTime LastAt = DateTime.UtcNow;
            public double Kbps;
        }

        sealed class Host
        {
            public TcpListener Listener;
            public readonly List<Seat> Seats = new List<Seat>();
            public string Password;
            public bool Tls;
            public int Max;
            public int Port;
            public volatile bool Running;
        }

        static readonly Dictionary<IFlowsheet, Host> Hosts = new Dictionary<IFlowsheet, Host>();

        /// <summary>Raised when the consoles start or stop, or a console comes, goes or changes desk.</summary>
        public static event Action<IFlowsheet> Changed;

        /// <summary>A line for the log of whoever started the consoles.</summary>
        public static event Action<IFlowsheet, string> Log;

        static void Raise(IFlowsheet fs)
        {
            try { Changed?.Invoke(fs); } catch (Exception) { }
        }

        static void Say(IFlowsheet fs, string text)
        {
            try { Log?.Invoke(fs, text); } catch (Exception) { }
        }

        /// <summary>Starts the consoles of a flowsheet (stopping the ones it had); throws when the port is taken.</summary>
        public static void Start(IFlowsheet fs, int port, string password, bool tls, int max = 10)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 4) throw new ArgumentException("the password of the consoles must have at least 4 characters");
            Stop(fs);
            if (tls) LinkTls.Certificate();
            var host = new Host { Password = password, Tls = tls, Max = Math.Max(1, max) };
            host.Listener = new TcpListener(IPAddress.Any, port);
            host.Listener.Start();
            host.Port = ((IPEndPoint)host.Listener.LocalEndpoint).Port;
            host.Running = true;
            lock (Hosts) Hosts[fs] = host;
            new Thread(() => Accept(fs, host)) { IsBackground = true, Name = "DWSIM 3D consoles" }.Start();
            Say(fs, "Consoles of the control room listening on port " + host.Port + (tls ? " over TLS" : ""));
            Raise(fs);
        }

        static void Accept(IFlowsheet fs, Host host)
        {
            while (host.Running)
            {
                TcpClient c;
                try { c = host.Listener.AcceptTcpClient(); }
                catch (Exception) { break; }
                lock (host.Seats)
                {
                    if (host.Seats.Count >= host.Max)
                    {
                        try { c.Close(); } catch (Exception) { }
                        Say(fs, "A console was turned away: " + host.Max + " are connected already");
                        continue;
                    }
                }
                var link = new FlowsheetLink(fs, host.Password, FlowsheetLink.RoleConsole, 0);
                if (host.Tls) link.Certificate = LinkTls.Certificate();
                var seat = new Seat { Link = link };
                link.Connected += (s, e) => { Say(fs, "Console '" + link.StationName + "' connected"); Raise(fs); };
                link.Disconnected += (s, e) =>
                {
                    lock (host.Seats) host.Seats.Remove(seat);
                    try { link.Stop(); } catch (Exception) { }
                    Say(fs, "Console '" + (link.StationName ?? "?") + "' left");
                    Raise(fs);
                };
                link.Log += text => Say(fs, text);
                lock (host.Seats) host.Seats.Add(seat);
                link.Adopt(c);
                // a window that never says hello right closes, and its link with it
                new Timer(_ =>
                {
                    if (link.IsConnected) return;
                    lock (host.Seats) { if (!host.Seats.Remove(seat)) return; }
                    try { link.Stop(); } catch (Exception) { }
                }, null, 15000, Timeout.Infinite);
            }
        }

        public static void Stop(IFlowsheet fs)
        {
            Host host;
            lock (Hosts)
            {
                if (!Hosts.TryGetValue(fs, out host)) return;
                Hosts.Remove(fs);
            }
            host.Running = false;
            try { host.Listener.Stop(); } catch (Exception) { }
            List<Seat> seats;
            lock (host.Seats) { seats = host.Seats.ToList(); host.Seats.Clear(); }
            foreach (var s in seats) { try { s.Link.Stop(); } catch (Exception) { } }
            Say(fs, "Consoles of the control room stopped");
            Raise(fs);
        }

        public static bool IsRunning(IFlowsheet fs)
        {
            lock (Hosts) return Hosts.ContainsKey(fs);
        }

        static Host HostOf(IFlowsheet fs)
        {
            lock (Hosts) return Hosts.TryGetValue(fs, out var h) ? h : null;
        }

        static Seat SeatOf(Host host, FlowsheetLink link)
        {
            lock (host.Seats) return host.Seats.FirstOrDefault(s => s.Link == link);
        }

        /// <summary>The desk a console sits at; -1 when it stands (or isn't a console).</summary>
        public static int DeskOf(FlowsheetLink link)
        {
            var host = link == null ? null : HostOf(link.Flowsheet);
            if (host == null) return -1;
            var seat = SeatOf(host, link);
            return seat?.Desk ?? -1;
        }

        /// <summary>
        /// A console takes a desk: the one it asks for when it is free, or the first free one (desk -1);
        /// the desk it sat at is freed. Returns the desk, or -1 when the desk is taken or the room is full.
        /// </summary>
        public static int Claim(FlowsheetLink link, int desk)
        {
            var fs = link.Flowsheet;
            var host = HostOf(fs);
            if (host == null) return -1;
            var count = ControlRoomLayout.Load(fs).Positions.Count;
            int got;
            lock (host.Seats)
            {
                var seat = host.Seats.FirstOrDefault(s => s.Link == link);
                if (seat == null) return -1;
                var taken = new HashSet<int>(host.Seats.Where(s => s != seat && s.Desk >= 0).Select(s => s.Desk));
                if (desk >= 0)
                    got = desk < count && !taken.Contains(desk) ? desk : -1;
                else
                {
                    got = -1;
                    for (var d = 0; d < count; d++) if (!taken.Contains(d)) { got = d; break; }
                }
                if (got < 0) return -1;
                seat.Desk = got;
            }
            Raise(fs);
            return got;
        }

        /// <summary>The console of a name, connected now; null when none has it.</summary>
        static Seat Named(Host host, string name)
        {
            lock (host.Seats) return host.Seats.FirstOrDefault(s => s.Link.IsConnected && s.Link.StationName == name);
        }

        /// <summary>The window of this computer sends a console away; false when none has the name.</summary>
        public static bool Kick(IFlowsheet fs, string name)
        {
            var host = HostOf(fs);
            var seat = host == null ? null : Named(host, name);
            if (seat == null) return false;
            lock (host.Seats) host.Seats.Remove(seat);
            try { seat.Link.Stop(); } catch (Exception) { }
            Say(fs, "Console '" + name + "' was sent away");
            Raise(fs);
            return true;
        }

        /// <summary>
        /// The window of this computer moves a console to a desk (free, or the console's own); the console
        /// hears of it (console.desk). False when the name or the desk doesn't fit.
        /// </summary>
        public static bool Move(IFlowsheet fs, string name, int desk)
        {
            var host = HostOf(fs);
            var seat = host == null ? null : Named(host, name);
            if (seat == null || desk < 0) return false;
            if (Claim(seat.Link, desk) != desk) return false;
            seat.Link.Send(DeskMessage(fs, desk));
            return true;
        }

        /// <summary>The message that tells a console its desk.</summary>
        public static JObject DeskMessage(IFlowsheet fs, int desk)
        {
            var m = SceneProtocol.Message(SceneProtocol.ConsoleDesk);
            m["desk"] = desk;
            m["desk_name"] = desk >= 0 ? ControlRoomHooks.DeskName(fs, desk) : "";
            return m;
        }

        /// <summary>{desks: [{desk, name}]}: where the consoles sit, for every window of the flowsheet.</summary>
        public static JObject Occupants(IFlowsheet fs)
        {
            var m = SceneProtocol.Message(SceneProtocol.RoomOccupants);
            var desks = new JArray();
            var host = HostOf(fs);
            if (host != null)
                lock (host.Seats)
                    foreach (var s in host.Seats.Where(s => s.Link.IsConnected && s.Desk >= 0).OrderBy(s => s.Desk))
                        desks.Add(new JObject { ["desk"] = s.Desk, ["name"] = s.Link.StationName ?? "" });
            m["desks"] = desks;
            return m;
        }

        /// <summary>{running, port, addresses, tls, fingerprint, max, consoles}: what the window of this computer shows.</summary>
        public static JObject Status(IFlowsheet fs)
        {
            var host = HostOf(fs);
            var m = SceneProtocol.Message(SceneProtocol.ConsoleStatus);
            m["running"] = host != null;
            if (host == null) return m;
            m["port"] = host.Port;
            m["addresses"] = new JArray(FieldStationHost.Addresses());
            m["tls"] = host.Tls;
            if (host.Tls) { m["fingerprint"] = LinkTls.Fingerprint(LinkTls.Certificate()); m["certificate"] = LinkTls.CertificateFile; }
            m["max"] = host.Max;
            var list = new JArray();
            var now = DateTime.UtcNow;
            lock (host.Seats)
                foreach (var s in host.Seats.Where(s => s.Link.IsConnected))
                {
                    // the traffic since the last status, kB/s
                    var bytes = s.Link.BytesSent;
                    var dt = (now - s.LastAt).TotalSeconds;
                    if (dt >= 1) { s.Kbps = (bytes - s.LastBytes) / 1024.0 / dt; s.LastBytes = bytes; s.LastAt = now; }
                    list.Add(new JObject
                    {
                        ["name"] = s.Link.StationName ?? "",
                        ["desk"] = s.Desk,
                        ["desk_name"] = s.Desk >= 0 ? ControlRoomHooks.DeskName(fs, s.Desk) : "",
                        ["kbps"] = Math.Round(s.Kbps, 1)
                    });
                }
            m["consoles"] = list;
            return m;
        }
    }
}
