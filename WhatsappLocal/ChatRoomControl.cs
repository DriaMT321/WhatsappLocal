namespace WhatsAppLocal
{
    using System;
    using System.Drawing;
    using System.Net;
    using System.Windows.Forms;
    using System.ComponentModel;

    public partial class ChatRoomControl : UserControl
    {
        private string _username;
        private string _clientId = Guid.NewGuid().ToString();
        private ChatServer _server;
        private ChatClient _client;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsGroupChat { get; set; } = true;

        public ChatRoomControl()
        {
            InitializeComponent();
        }

        private void ChatRoomControl_Load(object sender, EventArgs e)
        {
            lblIPLocal.Text = $"Tu IP: {GetLocalIP()}";
            lblTitle.Text = IsGroupChat ? "👥 WhatsApp P2P - Chat Grupal" : "👤 WhatsApp P2P - Chat Privado";
        }

        private void ChatRoomControl_Resize(object sender, EventArgs e)
        {
            if (pnlMessages == null) return;

            pnlMessages.SuspendLayout();
            int targetWidth = pnlMessages.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 16;
            if (targetWidth <= 0) targetWidth = 100; // Safe fallback

            foreach (Control c in pnlMessages.Controls)
            {
                c.Width = targetWidth;

                // Re-alinear burbujas al nuevo ancho
                if (c.Controls.Count > 0 && c.Controls[0] is Panel bubble)
                {
                    // Determinar si era nuestro mensaje (alineado a la derecha) o entrante (alineado a la izquierda)
                    bool isRight = bubble.Tag != null && bubble.Tag.ToString() == "right";

                    if (isRight)
                    {
                        bubble.Left = c.Width - bubble.Width - 10;
                    }
                }
            }
            pnlMessages.ResumeLayout();
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true; // Evitar el sonido "ding"
                SendMessage();
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        private void BtnServidor_Click(object sender, EventArgs e)
        {
            _username = txtNombre.Text.Trim();
            string userKey = txtKey.Text.Trim();

            if (string.IsNullOrEmpty(_username)) { MessageBox.Show("Escribe tu nombre."); return; }
            if (string.IsNullOrEmpty(userKey)) { MessageBox.Show("Escribe la clave secreta."); return; }
            if (!int.TryParse(txtLocalPort.Text, out int localPort)) { MessageBox.Show("Puerto local inválido."); return; }
            if (!int.TryParse(txtRemotePort.Text, out int remotePort)) { MessageBox.Show("Puerto destino inválido."); return; }

            string key = (IsGroupChat ? "GROUP_" : "PRIV_") + userKey;

            _server = new ChatServer();
            _server.OnRawData += HandleRawData;
            _server.OnMessageReceived += msg =>
            {
                if (this.IsDisposed || !this.IsHandleCreated) return;
                this.Invoke(new Action(() =>
                {
                    if (!this.IsDisposed && msg.Id != _clientId)
                        AddBubble(msg, false);
                }));
            };
            _server.OnLog += log =>
            {
                if (this.IsDisposed || !this.IsHandleCreated) return;
                this.Invoke(new Action(() =>
                {
                    if (!this.IsDisposed) lblEstado.Text = "🟢 " + log;
                }));
            };
            
            int maxClients = IsGroupChat ? 0 : 1;
            if (!_server.Start(localPort, key, maxClients))
            {
                MessageBox.Show($"Error: El puerto local {localPort} ya está en uso. Intenta con otro.", "Error de Puerto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            System.Threading.Thread.Sleep(300);
            
            _client = new ChatClient();
            _client.OnRawData += HandleRawData;
            _client.OnMessageReceived += msg =>
            {
                if (this.IsDisposed || !this.IsHandleCreated) return;
                this.Invoke(new Action(() =>
                {
                    if (!this.IsDisposed && msg.Id != _clientId)
                        AddBubble(msg, false);
                }));
            };
            _client.OnLog += log => 
            {
                if (this.IsDisposed || !this.IsHandleCreated) return;
                this.Invoke(new Action(() => {
                    if (!this.IsDisposed) lblEstado.Text = "🟢 " + log; 
                }));
            };
            
            // Try initial connection
            _client.Connect(txtIP.Text.Trim(), _username, key, remotePort);

            DisableConnectionControls();
            string mode = IsGroupChat ? "Grupal" : "Privado (Máx 1 conexión)";
            MessageBox.Show($"Servidor ({mode}) iniciado correctamente en {GetLocalIP()}:{localPort}.");
            lblEstado.Text = $"🟢 Escuchando ({mode}) — {GetLocalIP()}:{localPort}";
        }

        private void BtnConectar_Click(object sender, EventArgs e)
        {
            _username = txtNombre.Text.Trim();
            string ip = txtIP.Text.Trim();
            string userKey = txtKey.Text.Trim();

            if (string.IsNullOrEmpty(_username)) { MessageBox.Show("Escribe tu nombre."); return; }
            if (string.IsNullOrEmpty(ip)) { MessageBox.Show("Escribe la IP del servidor."); return; }
            if (string.IsNullOrEmpty(userKey)) { MessageBox.Show("Escribe la clave secreta."); return; }
            if (!int.TryParse(txtRemotePort.Text, out int remotePort)) { MessageBox.Show("Puerto destino inválido."); return; }

            string key = (IsGroupChat ? "GROUP_" : "PRIV_") + userKey;

            // En "Conectar a Destino" actuamos estrictamente como cliente para enviar/recibir por esa conexión Tcp
            // (No abrimos puerto local de escucha)
            _client = new ChatClient();
            _client.OnRawData += HandleRawData;
            _client.OnMessageReceived += msg =>
            {
                if (this.IsDisposed || !this.IsHandleCreated) return;
                this.Invoke(new Action(() =>
                {
                    if (!this.IsDisposed && msg.Id != _clientId) AddBubble(msg, false);
                }));
            };
            _client.OnLog += log => 
            {
                if (this.IsDisposed || !this.IsHandleCreated) return;
                this.Invoke(new Action(() => { 
                    if (!this.IsDisposed) lblEstado.Text = "🟢 " + log; 
                }));
            };

            if (_client.Connect(ip, _username, key, remotePort))
            {
                DisableConnectionControls();
                lblEstado.Text = $"🟢 Conectado a {ip}:{remotePort} como {_username}";
            }
            else
            {
                MessageBox.Show("No se pudo conectar. Verifica la IP y que el destino esté escuchando en el puerto indicado.");
            }
        }

        private void DisableConnectionControls()
        {
            btnServidor.Enabled = false;
            btnConectar.Enabled = false;
            txtNombre.Enabled = false;
            txtIP.Enabled = false;
            txtLocalPort.Enabled = false;
            txtRemotePort.Enabled = false;
            txtKey.Enabled = false;
        }

        private void HandleRawData(byte[] data)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.Invoke(new Action(() =>
            {
                txtLogRaw.AppendText($"[{DateTime.Now:HH:mm:ss}] {BitConverter.ToString(data)}{Environment.NewLine}");
            }));
        }

        private void SendMessage()
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text)) return;

            string ip = txtIP.Text.Trim();
            string userKey = txtKey.Text.Trim();
            string key = (IsGroupChat ? "GROUP_" : "PRIV_") + userKey;

            int.TryParse(txtRemotePort.Text, out int remotePort);

            // Si no estaba conectado al inicio (porque el destino no estaba encendido), intenta conectar ahora
            if (_client == null || !_client.Connected)
            {
                if (_client == null)
                {
                    _client = new ChatClient();
                    _client.OnRawData += HandleRawData;
                    _client.OnMessageReceived += m =>
                    {
                        if (this.IsDisposed || !this.IsHandleCreated) return;
                        this.Invoke(new Action(() =>
                        {
                            if (!this.IsDisposed && m.Id != _clientId) AddBubble(m, false);
                        }));
                    };
                    _client.OnLog += log => 
                    {
                        if (this.IsDisposed || !this.IsHandleCreated) return;
                        this.Invoke(new Action(() => { if (!this.IsDisposed) lblEstado.Text = "🟢 " + log; }));
                    };
                }

                _client.Connect(ip, _username, key, remotePort);
            }

            var msg = new Message
            {
                Type = "user",
                Sender = _username,
                Text = txtInput.Text.Trim(),
                Time = DateTime.Now.ToString("HH:mm"),
                Id = _clientId
            };

            txtInput.Clear();
            AddBubble(msg, true);  // mostrar en mi ventana

            bool sent = false;
            // Primero intentamos enviar directo por nuestro cliente
            if (_client != null && _client.Connected)
            {
                _client.Send(msg);
                sent = true;
            }

            // Fallback P2P: Si nuestro cliente no pudo conectar, igual puede que el *otro* se haya conectado a nuestro servidor
            // En ese caso usamos nuestro _server para enviarlo por el socket inverso que él abrió hacia nosotros
            if (!sent && _server != null)
            {
                _server.Broadcast(msg);
                sent = true;
            }

            if (!sent)
            {
                MessageBox.Show("No se pudo enviar. Verifica que la otra app esté encendida conectada al mismo puerto.", "Error de conexión");
            }
        }

        private void AddBubble(Message msg, bool isMe)
        {

            if (msg.Type == "system")
            {
                Panel rowSys = new Panel();
                rowSys.Width = pnlMessages.ClientSize.Width;
                rowSys.Height = 30;
                rowSys.BackColor = Color.Transparent;

                Label lblSys = new Label();
                lblSys.Text = msg.Text;
                lblSys.ForeColor = Color.Gray;
                lblSys.Font = new Font("Segoe UI", 8, FontStyle.Italic);
                lblSys.AutoSize = true;

                // centrar
                lblSys.Left = (rowSys.Width - lblSys.Width) / 2;
                lblSys.Top = 5;

                rowSys.Controls.Add(lblSys);
                pnlMessages.Controls.Add(rowSys);
                pnlMessages.ScrollControlIntoView(rowSys);

                return;
            }
            // Wrapper que ocupa todo el ancho del panel
            Panel row = new Panel();
            row.Width = pnlMessages.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 16;
            row.BackColor = Color.Transparent;
            row.Margin = new Padding(0, 2, 0, 2);

            // Burbuja
            Panel bubble = new Panel();
            bubble.BackColor = isMe ? Color.FromArgb(220, 248, 198) : Color.White;
            bubble.Padding = new Padding(10, 6, 10, 6);

            Label lblSender = new Label();
            lblSender.Text = msg.Sender;
            lblSender.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblSender.ForeColor = Color.FromArgb(7, 94, 84);
            lblSender.AutoSize = true;
            lblSender.Location = new Point(10, 5);

            Label lblMsg = new Label();
            lblMsg.Text = msg.Text;
            lblMsg.Font = new Font("Segoe UI", 10);
            lblMsg.MaximumSize = new Size(250, 0);
            lblMsg.AutoSize = true;
            lblMsg.Location = new Point(10, 22);

            Label lblTime = new Label();
            lblTime.Text = msg.Time;
            lblTime.Font = new Font("Segoe UI", 7);
            lblTime.ForeColor = Color.Gray;
            lblTime.AutoSize = true;

            bubble.Controls.Add(lblSender);
            bubble.Controls.Add(lblMsg);
            bubble.Controls.Add(lblTime);

            // Calcular tamaño de burbuja
            const int leftPadding = 10, rightPadding = 10, bottomPadding = 8;
            int contentWidth = Math.Max(lblSender.Width, Math.Max(lblMsg.Width, lblTime.Width));
            int bubbleWidth = Math.Max(80, contentWidth + leftPadding + rightPadding);
            lblTime.Location = new Point(bubbleWidth - rightPadding - lblTime.Width, lblMsg.Bottom + 4);
            bubble.Size = new Size(bubbleWidth, lblTime.Bottom + bottomPadding);

            // Alinear burbuja dentro del row
            bubble.Top = 0;
            bubble.Left = isMe ? row.Width - bubbleWidth - 10 : 10;
            bubble.Tag = isMe ? "right" : "left";

            row.Height = bubble.Height + 4;
            row.Controls.Add(bubble);

            pnlMessages.Controls.Add(row);

            // Auto-scroll al último mensaje
            pnlMessages.ScrollControlIntoView(row);
        }
        private string GetLocalIP()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    return ip.ToString();
            return "127.0.0.1";
        }

        public void CloseConnections()
        {
            try
            {
                if (_client != null && _client.Connected)
                {
                    _client.Disconnect();
                }

                if (_server != null)
                {
                    _server.Stop();
                }
            }
            catch { }
        }
    }
}