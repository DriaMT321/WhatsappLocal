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
        public event Action<byte[]> OnRawData;
        private string _secretKey;
        private int _maxClients = 0;

        public bool Start(int port, string secretKey, int maxClients = 0)
        {
            try
            {
                _maxClients = maxClients;
                _secretKey = secretKey;
                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();
                OnLog?.Invoke($"Escuchando en puerto {port}");

                Thread t = new Thread(AcceptClients);
                t.IsBackground = true;
                t.Start();
                _running = true;
                return true;
            }
            catch (Exception ex)
            {
                OnLog?.Invoke($"Error al iniciar escucha: {ex.Message}");
                return false;
            }
        }

        private void AcceptClients()
        {
            while (true)
            {
                try
                {
                    TcpClient client = _listener.AcceptTcpClient();

                    lock (_lock) 
                    {
                        if (_maxClients > 0 && _clients.Count >= _maxClients)
                        {
                            var rejectMsg = new Message
                            {
                                Sender = "Sistema",
                                Text = "⚠️ ALERTA: No has podido entrar. Este chat privado ya está ocupado (Límite 1 persona).",
                                Time = DateTime.Now.ToString("HH:mm"),
                                Type = "system",
                                Id = Guid.NewGuid().ToString(),
                                SenderId = "system"
                            };

                            string serialized = rejectMsg.Serialize() + "<EOF>";
                            byte[] data = CryptoHelper.Encrypt(serialized, _secretKey);
                            try 
                            { 
                                client.GetStream().Write(data, 0, data.Length); 
                                Thread.Sleep(300);
                            } 
                            catch { }

                            client.Close();
                            continue;
                        }
                        _clients.Add(client);
                    }
                    OnLog?.Invoke("Nuevo cliente conectado");

                    Thread t = new Thread(() => HandleClient(client));
                    t.IsBackground = true;
                    t.Start();
                }
                catch { 
                    break; 
                }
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

                    byte[] receivedData = new byte[bytesRead];
                    Array.Copy(buffer, receivedData, bytesRead);

                    OnRawData?.Invoke(receivedData);

                    string raw = CryptoHelper.Decrypt(receivedData, _secretKey);
                    if (!string.IsNullOrEmpty(raw))
                    {
                        string[] msgs = raw.Split(new[] { "<EOF>" }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var m in msgs)
                        {
                            Message msg = Message.Deserialize(m);
                            if (msg != null)
                            {
                                if (msg.Type == "system" && msg.Text == "__JOIN__")
                                {
                                    var joinMsg = new Message
                                    {
                                        Sender = "Sistema",
                                        Text = $"{msg.Sender} se unió al chat",
                                        Time = DateTime.Now.ToString("HH:mm"),
                                        Type = "system",
                                        Id = Guid.NewGuid().ToString(),
                                        SenderId = "system"
                                    };

                                    Broadcast(joinMsg);
                                    OnMessageReceived?.Invoke(joinMsg);
                                    continue;
                                }

                                OnMessageReceived?.Invoke(msg);
                                Broadcast(msg, client);
                            }
                        }
                    }
                }
                catch { 
                    break; 
                }
            }

            lock (_lock) _clients.Remove(client);
            client.Close();
            OnLog?.Invoke("Cliente desconectado");
        }

        public void Broadcast(Message msgObj, TcpClient except = null)
        {
            string serialized = msgObj.Serialize() + "<EOF>";
            byte[] data = CryptoHelper.Encrypt(serialized, _secretKey);
            lock (_lock)
            {
                foreach (var c in _clients)
                {
                    if (c == except) continue;
                    
                    try { 
                        c.GetStream().Write(data, 0, data.Length); 
                    }
                    catch { 
                    }
                }
            }
        }

        public void Stop()
        {
            _running = false;

            try
            {
                _listener?.Stop(); 
            }
            catch { }
        }
    }
}