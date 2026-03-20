namespace WhatsAppLocal
{
    using System;
    using System.Net.Sockets;
    using System.Text;
    using System.Threading;

    public class ChatClient
    {
        private TcpClient _client;
        private NetworkStream _stream;
        public event Action<Message> OnMessageReceived;
        public event Action<string> OnLog;
        public bool Connected => _client?.Connected ?? false;

        public bool Connect(string ip, string username, int port = 9000)
        {
            try
            {
                _client = new TcpClient();
                _client.Connect(ip, port);
                _stream = _client.GetStream();
                OnLog?.Invoke($"Conectado a {ip}:{port}");

                Send(new Message
                {
                    Sender = username,
                    Text = "__JOIN__",
                    Time = DateTime.Now.ToString("HH:mm"),
                    Type = "system"
                });

                Thread t = new Thread(Listen);
                t.IsBackground = true;
                t.Start();
                return true;
            }
            catch (Exception ex)
            {
                OnLog?.Invoke($"Error al conectar: {ex.Message}");
                return false;
            }
        }

        private void Listen()
        {
            byte[] buffer = new byte[4096];
            while (true)
            {
                try
                {
                    int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string raw = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Message msg = Message.Deserialize(raw);
                    if (msg != null)
                        OnMessageReceived?.Invoke(msg);
                }
                catch { break; }
            }
            OnLog?.Invoke("Desconectado del servidor");
        }

        public void Send(Message msg)
        {
            if (!Connected) return;
            byte[] data = Encoding.UTF8.GetBytes(msg.Serialize());
            _stream.Write(data, 0, data.Length);
        }

        public void Disconnect() => _client?.Close();
    }
}