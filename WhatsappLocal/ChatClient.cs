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

        // Método encargado de establecer la conexión inicial con el servidor
        // Recibe IP, nombre de usuario, clave secreta y puerto
        public bool Connect(string ip, string username, string secretKey, int port)
        {
            _secretKey = secretKey;
            try
            {
                // Inicializa el TcpClient y establece conexión con la IP y el puerto proporcionados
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

                // Inicia un nuevo hilo (Thread) en segundo plano dedicado exclusivamente a escuchar los mensajes del servidor
                Thread t = new Thread(Listen);
                t.IsBackground = true;
                t.Start();
                return true;
            }
            catch (Exception ex)
            {
                // Va enviar un OnLog si falla
                OnLog?.Invoke($"Error al conectar: {ex.Message}");
                return false;
            }
        }

        // Método ejecutado por un hilo en segundo plano que escucha de manera continua los datos
        // enviados por el servidor, los descifra y desencadena los eventos correspondientes.
        private void Listen()
        {
            byte[] buffer = new byte[4096];
            while (true)
            {
                try
                {
                    // Bloquea temporalmente el hilo hasta leer datos
                    int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    byte[] receivedData = new byte[bytesRead];
                    Array.Copy(buffer, receivedData, bytesRead);

                    OnRawData?.Invoke(receivedData);

                    // Descifra el mensaje utilizando AES y la clave cifrada en el CryptoHelper
                    string raw = CryptoHelper.Decrypt(receivedData, _secretKey);
                    if (!string.IsNullOrEmpty(raw))
                    {
                        // Los mensajes van acompañados del delimitador especial <EOF> para identificar dónde terminan
                        // Separarlos permite manejar correctamente cuándo se envían múltiples mensajes juntos 
                        string[] msgs = raw.Split(new[] { "<EOF>" }, StringSplitOptions.RemoveEmptyEntries);
                        
                        foreach (var m in msgs)
                        {
                            // Convierte el texto desencriptado en un objeto Message 
                            Message msg = Message.Deserialize(m);
                            
                            // Si se pudo deserializar correctamente, emite el evento para que la interfaz muestre el burbuja
                            if (msg != null)
                                OnMessageReceived?.Invoke(msg);
                        }
                    }
                }
                catch { 
                    break; 
                }
            }
            OnLog?.Invoke("Desconectado");
        }

        // Método encargado de enviar un mensaje serializado y encriptado al servidor
        public void Send(Message msg)
        {
            if (!Connected) return;

            try
            {
                // Convierte el objeto mensaje a un string con los campos separados por '|'
                // Y de forma imperativa añade un marcador de fin de archivo "<EOF>"
                string serialized = msg.Serialize() + "<EOF>";            
                byte[] data = CryptoHelper.Encrypt(serialized, _secretKey);
                OnRawData?.Invoke(data);
                _stream.Write(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                OnLog?.Invoke($"Error al enviar mensaje: {ex.Message}");
                Disconnect();
            }
        }

        public void Disconnect() => _client?.Close();
    }
}