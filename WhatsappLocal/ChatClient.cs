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

        public event Action<byte[]> OnRawData;
        private string _secretKey;

        public bool Connect(string ip, string username, string secretKey, int port)
        {
            _secretKey = secretKey;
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
                                OnMessageReceived?.Invoke(msg);
                        }
                    }
                }
                catch { break; }
            }
            OnLog?.Invoke("Desconectado");
        }

        public void Send(Message msg)
        {
            if (!Connected) return;
            string serialized = msg.Serialize() + "<EOF>";
            byte[] data = CryptoHelper.Encrypt(serialized, _secretKey);
            OnRawData?.Invoke(data);
            _stream.Write(data, 0, data.Length);
        }

        public void Disconnect() => _client?.Close();
    }
}