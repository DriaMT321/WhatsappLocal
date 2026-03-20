namespace WhatsAppLocal
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Sockets;
    using System.Text;
    using System.Threading;
    using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

    public class ChatServer
    {
        private TcpListener _listener;
        private List<TcpClient> _clients = new List<TcpClient>();
        private object _lock = new object();
        public event Action<Message> OnMessageReceived;
        public event Action<string> OnLog;
        private bool _running;

        public void Start(int port = 9000)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            OnLog?.Invoke($"Servidor iniciado en puerto {port}");

            Thread t = new Thread(AcceptClients);
            t.IsBackground = true;
            t.Start();
            _running = true;
        }

        private void AcceptClients()
        {
            while (true)
            {
                try
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    lock (_lock) _clients.Add(client);
                    OnLog?.Invoke("Nuevo cliente conectado");

                    Thread t = new Thread(() => HandleClient(client));
                    t.IsBackground = true;
                    t.Start();
                }
                catch { break; }
            }
           
        }

        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[4096];

            while (true)
            {
                try
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string raw = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Message msg = Message.Deserialize(raw);
                    if (msg != null)
                    {
                        // 🔥 Detectar unión
                        if (msg.Type == "system" && msg.Text == "se ha unido al chat")
                        {
                            var joinMsg = new Message
                            {
                                Sender = "Sistema",
                                Text = $"{msg.Sender} se unió al chat",
                                Time = DateTime.Now.ToString("HH:mm"),
                                Type = "system"
                            };

                            Broadcast(joinMsg.Serialize());
                            OnMessageReceived?.Invoke(joinMsg);
                            continue;
                        }

                        OnMessageReceived?.Invoke(msg);
                        Broadcast(raw, client);
                    }
                }
                catch { break; }
            }

            lock (_lock) _clients.Remove(client);
            client.Close();
            OnLog?.Invoke("Cliente desconectado");
        }

        public void Broadcast(string raw, TcpClient except = null)
        {
            byte[] data = Encoding.UTF8.GetBytes(raw);
            lock (_lock)
            {
                foreach (var c in _clients)
                {
                    if (c == except) continue;
                    try { c.GetStream().Write(data, 0, data.Length); }
                    catch { }
                }
            }
        }

        public void Stop()
        {
            _running = false;

            try
            {
                _listener?.Stop(); // 🔴 Esto rompe el AcceptTcpClient()
            }
            catch { }
        }
    }
}