using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace GameCaro.Network
{
    public class GameClient
    {
        private TcpClient? client;
        private NetworkStream? stream;
        private Thread? receiveThread;

        public bool IsConnected => client != null && client.Connected;
        public event Action<string>? MessageReceived;

        public void Connect(string ip, int port)
        {
            client = new TcpClient();
            client.Connect(IPAddress.Parse(ip), port);
            stream = client.GetStream();
            receiveThread = new Thread(ReceiveLoop) { IsBackground = true };
            receiveThread.Start();
        }

        private void ReceiveLoop()
        {
            if (stream == null) return;
            byte[] buffer = new byte[4096];
            try
            {
                while (client != null && stream.CanRead)
                {
                    if (stream.DataAvailable)
                    {
                        int read = stream.Read(buffer, 0, buffer.Length);
                        if (read == 0) break;
                        string raw = Encoding.UTF8.GetString(buffer, 0, read);
                        MessageReceived?.Invoke(raw);
                    }
                    else
                    {
                        Thread.Sleep(10);
                    }
                }
            }
            catch { }
            finally { Disconnect(); }
        }

        public void SendRaw(string raw)
        {
            if (stream == null) return;
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(raw);
                stream.Write(data, 0, data.Length);
            }
            catch { }
        }

        public void SendJoin(string roomId) => SendRaw($"JOIN|{roomId}");
        public void SendLeave(string roomId) => SendRaw($"LEAVE|{roomId}");
        public void SendChat(string message, string roomId) => SendRaw($"CHAT|{message}");
        public void SendMove(int x, int y, int playerIndex) => SendRaw($"MOVE|{x};{y};{playerIndex}");
        public void SendName(string name) => SendRaw($"NAME|{name}");

        public void Disconnect()
        {
            try { stream?.Close(); } catch { }
            try { client?.Close(); } catch { }
            stream = null;
            client = null;
            // Đã xóa Thread.Abort()
        }
    }
}