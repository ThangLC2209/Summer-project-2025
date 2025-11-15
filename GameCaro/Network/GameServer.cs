using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace GameCaro.Network
{
    // NOTE: simple string protocol: COMMAND|payload...
    public class GameServer
    {
        private TcpListener? listener;
        // IDE0028: Đã sửa, sử dụng new()
        private readonly Dictionary<string, List<TcpClient>> rooms = new();
        // IDE0028: Đã sửa, sử dụng new()
        private readonly List<TcpClient> allClients = new();

        public bool IsRunning { get; private set; }

        public void Start(string ip, int port)
        {
            listener = new TcpListener(IPAddress.Parse(ip), port);
            listener.Start();
            IsRunning = true;
            Thread acceptThread = new(AcceptLoop) { IsBackground = true };
            acceptThread.Start();
        }

        private void AcceptLoop()
        {
            while (IsRunning && listener != null)
            {
                try
                {
                    var client = listener.AcceptTcpClient();
                    lock (allClients) allClients.Add(client);
                    Thread t = new(() => HandleClient(client)) { IsBackground = true };
                    t.Start();
                }
                catch { }
            }
        }

        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[4096];
            string? currentRoom = null;

            try
            {
                while (client.Connected)
                {
                    int read = stream.Read(buffer, 0, buffer.Length);
                    if (read == 0) break;
                    string raw = Encoding.UTF8.GetString(buffer, 0, read);
                    // support multiple messages? assume single per read
                    var parts = raw.Split('|', 2);
                    var cmd = parts[0];
                    var payload = parts.Length > 1 ? parts[1] : "";

                    switch (cmd)
                    {
                        case "JOIN": // payload = roomId
                            currentRoom = payload;
                            lock (rooms)
                            {
                                // IDE0028: Đã sửa, sử dụng new()
                                if (!rooms.ContainsKey(currentRoom)) rooms[currentRoom] = new();
                                rooms[currentRoom].Add(client);
                            }
                            // inform others in room about new join (optional)
                            BroadcastToRoom(currentRoom, $"SYSTEM|A player joined {currentRoom}");
                            break;

                        case "LEAVE":
                            if (currentRoom != null)
                                RemoveClientFromRoom(currentRoom, client);
                            break;

                        case "CHAT": // payload = message
                            if (currentRoom != null)
                                BroadcastToRoom(currentRoom, $"CHAT|{payload}");
                            break;

                        case "MOVE": // payload x;y;playerIndex e.g. "3;5;0"
                            if (currentRoom != null)
                                BroadcastToRoom(currentRoom, $"MOVE|{payload}");
                            break;

                        case "NAME": // payload = name
                            // could broadcast name update
                            if (currentRoom != null)
                                BroadcastToRoom(currentRoom, $"NAME|{payload}");
                            break;

                        default:
                            // unknown
                            break;
                    }
                }
            }
            catch { }
            finally
            {
                if (currentRoom != null) RemoveClientFromRoom(currentRoom, client);
                lock (allClients) allClients.Remove(client);
                try { client.Close(); } catch { }
            }
        }

        private void RemoveClientFromRoom(string roomId, TcpClient client)
        {
            lock (rooms)
            {
                // CA1854: Đã sửa, sử dụng TryGetValue để tránh tra cứu 2 lần
                if (rooms.TryGetValue(roomId, out var clientList))
                {
                    clientList.Remove(client);
                    if (clientList.Count == 0) rooms.Remove(roomId);
                    else BroadcastToRoom(roomId, $"SYSTEM|A player left {roomId}");
                }
            }
        }

        private void BroadcastToRoom(string roomId, string message)
        {
            List<TcpClient>? list;
            lock (rooms)
            {
                if (!rooms.TryGetValue(roomId, out list)) return;
                // Tạo bản sao để tránh lỗi đồng bộ hóa
                list = new List<TcpClient>(list);
            }

            byte[] data = Encoding.UTF8.GetBytes(message);
            foreach (var c in list)
            {
                try
                {
                    if (c.Connected)
                    {
                        var s = c.GetStream();
                        s.Write(data, 0, data.Length);
                    }
                }
                catch { /* ignore failed client */ }
            }
        }

        public void Stop()
        {
            IsRunning = false;
            try { listener?.Stop(); } catch { }
            lock (rooms)
            {
                foreach (var r in rooms.Values)
                {
                    foreach (var c in r) try { c.Close(); } catch { }
                }
                rooms.Clear();
            }
            lock (allClients)
            {
                foreach (var c in allClients) try { c.Close(); } catch { }
                allClients.Clear();
            }
        }
    }
}