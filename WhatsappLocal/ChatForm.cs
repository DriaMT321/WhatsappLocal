namespace WhatsAppLocal
{
    using System;
    using System.Drawing;
    using System.Net;
    using System.Windows.Forms;

    public class ChatForm : Form
    {
        private string _username;
        private ChatServer _server;
        private ChatClient _client;

        private FlowLayoutPanel pnlMessages;
        private TextBox txtInput;
        private Button btnSend;
        private TextBox txtIP;
        private TextBox txtNombre;
        private Button btnConectar;
        private Button btnServidor;
        private Label lblEstado;
        private Panel pnlConexion;

        public ChatForm()
        {
            InitUI();
        }

        private void InitUI()
        {
            this.Text = "WhatsApp Local";
            this.Size = new Size(420, 700);
            this.BackColor = Color.FromArgb(236, 229, 221);
            this.MinimumSize = new Size(420, 600);

            // ── Header ──
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 55;
            header.BackColor = Color.FromArgb(7, 94, 84);

            Label lblTitle = new Label();
            lblTitle.Text = "💬 WhatsApp Local";
            lblTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 15);
            lblTitle.AutoSize = true;
            header.Controls.Add(lblTitle);

            lblEstado = new Label();
            lblEstado.Text = "⚫ Desconectado";
            lblEstado.Font = new Font("Segoe UI", 8);
            lblEstado.ForeColor = Color.FromArgb(200, 200, 200);
            lblEstado.Location = new Point(15, 35);
            lblEstado.AutoSize = true;
            header.Controls.Add(lblEstado);

            // ── Panel conexión ──
            pnlConexion = new Panel();
            pnlConexion.Dock = DockStyle.Top;
            pnlConexion.Height = 130;
            pnlConexion.BackColor = Color.FromArgb(240, 240, 240);
            pnlConexion.Padding = new Padding(10);

            Label lblNombre = new Label();
            lblNombre.Text = "Tu nombre:";
            lblNombre.Location = new Point(10, 10);
            lblNombre.AutoSize = true;

            txtNombre = new TextBox();
            txtNombre.Location = new Point(10, 28);
            txtNombre.Size = new Size(180, 28);
            txtNombre.Font = new Font("Segoe UI", 10);
            txtNombre.Text = "Usuario";

            Label lblIP = new Label();
            lblIP.Text = "IP del servidor:";
            lblIP.Location = new Point(200, 10);
            lblIP.AutoSize = true;

            txtIP = new TextBox();
            txtIP.Location = new Point(200, 28);
            txtIP.Size = new Size(190, 28);
            txtIP.Font = new Font("Segoe UI", 10);
            txtIP.Text = "127.0.0.1";

            btnServidor = new Button();
            btnServidor.Text = "🖥 Iniciar Servidor";
            btnServidor.Location = new Point(10, 68);
            btnServidor.Size = new Size(175, 35);
            btnServidor.BackColor = Color.FromArgb(7, 94, 84);
            btnServidor.ForeColor = Color.White;
            btnServidor.FlatStyle = FlatStyle.Flat;
            btnServidor.FlatAppearance.BorderSize = 0;
            btnServidor.Font = new Font("Segoe UI", 9);
            btnServidor.Click += BtnServidor_Click;

            btnConectar = new Button();
            btnConectar.Text = "📱 Conectar";
            btnConectar.Location = new Point(200, 68);
            btnConectar.Size = new Size(175, 35);
            btnConectar.BackColor = Color.FromArgb(37, 211, 102);
            btnConectar.ForeColor = Color.White;
            btnConectar.FlatStyle = FlatStyle.Flat;
            btnConectar.FlatAppearance.BorderSize = 0;
            btnConectar.Font = new Font("Segoe UI", 9);
            btnConectar.Click += BtnConectar_Click;

            // IP local
            Label lblIPLocal = new Label();
            lblIPLocal.Text = $"Tu IP: {GetLocalIP()}";
            lblIPLocal.Location = new Point(10, 110);
            lblIPLocal.AutoSize = true;
            lblIPLocal.ForeColor = Color.Gray;
            lblIPLocal.Font = new Font("Segoe UI", 8);

            pnlConexion.Controls.Add(lblNombre);
            pnlConexion.Controls.Add(txtNombre);
            pnlConexion.Controls.Add(lblIP);
            pnlConexion.Controls.Add(txtIP);
            pnlConexion.Controls.Add(btnServidor);
            pnlConexion.Controls.Add(btnConectar);
            pnlConexion.Controls.Add(lblIPLocal);

            // ── Área de mensajes ── REEMPLAZA el Panel pnlMessages por esto:
            pnlMessages = new FlowLayoutPanel();
            pnlMessages.Dock = DockStyle.Fill;
            pnlMessages.AutoScroll = true;
            pnlMessages.BackColor = Color.FromArgb(236, 229, 221);
            pnlMessages.Padding = new Padding(8);
            pnlMessages.FlowDirection = FlowDirection.TopDown;
            pnlMessages.WrapContents = false;

            // ── Barra de entrada ──
            Panel inputBar = new Panel();
            inputBar.Dock = DockStyle.Bottom;
            inputBar.Height = 55;
            inputBar.BackColor = Color.FromArgb(240, 240, 240);

            txtInput = new TextBox();
            txtInput.Location = new Point(10, 12);
            txtInput.Size = new Size(305, 32);
            txtInput.Font = new Font("Segoe UI", 11);
            txtInput.BorderStyle = BorderStyle.FixedSingle;
            txtInput.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SendMessage(); };

            btnSend = new Button();
            btnSend.Text = "➤";
            btnSend.Location = new Point(322, 10);
            btnSend.Size = new Size(75, 35);
            btnSend.Font = new Font("Segoe UI", 12);
            btnSend.BackColor = Color.FromArgb(7, 94, 84);
            btnSend.ForeColor = Color.White;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += (s, e) => SendMessage();

            inputBar.Controls.Add(txtInput);
            inputBar.Controls.Add(btnSend);

            this.Controls.Add(pnlMessages);
            this.Controls.Add(inputBar);
            this.Controls.Add(pnlConexion);
            this.Controls.Add(header);

            this.Resize += (s, e) =>
            {
                foreach (Control c in pnlMessages.Controls)
                {
                    c.Width = pnlMessages.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 16;
                    // Re-alinear burbujas al nuevo ancho
                    if (c.Controls.Count > 0)
                    {
                        Panel bubble = (Panel)c.Controls[0];
                        bool isRight = bubble.Left > c.Width / 2;
                        if (isRight) bubble.Left = c.Width - bubble.Width - 10;
                    }
                }
            };
        }

        private void BtnServidor_Click(object sender, EventArgs e)
        {
            _username = txtNombre.Text.Trim();
            if (string.IsNullOrEmpty(_username)) { MessageBox.Show("Escribe tu nombre."); return; }

            _server = new ChatServer();
            _server.OnMessageReceived += msg =>
            {
                if (this.IsDisposed || !this.IsHandleCreated) return;

                try
                {
                    this.Invoke(new Action(() =>
                    {
                        if (!this.IsDisposed && msg.Sender != _username)
                            AddBubble(msg, false);
                    }));
                }
                catch { }
            };
            _server.OnLog += log =>
            {
                if (this.IsDisposed || !this.IsHandleCreated) return;

                try
                {
                    this.Invoke(new Action(() =>
                    {
                        if (!this.IsDisposed)
                            lblEstado.Text = "🟢 " + log;
                    }));
                }
                catch { }
            };
            _server.Start();
            System.Threading.Thread.Sleep(300); // dar tiempo al listener
            MessageBox.Show($"Servidor escuchando en {GetLocalIP()}:9000");
            // El servidor también necesita un cliente para enviar mensajes
            _client = new ChatClient();
            _client.Connect("127.0.0.1", "Usuario");

            btnServidor.Enabled = false;
            btnConectar.Enabled = false;
            txtNombre.Enabled = false;
            txtIP.Enabled = false;
            lblEstado.Text = $"🟢 Servidor activo — IP: {GetLocalIP()}:9000";
        }

        private void BtnConectar_Click(object sender, EventArgs e)
        {
            _username = txtNombre.Text.Trim();
            string ip = txtIP.Text.Trim();
            if (string.IsNullOrEmpty(_username)) { MessageBox.Show("Escribe tu nombre."); return; }
            if (string.IsNullOrEmpty(ip)) { MessageBox.Show("Escribe la IP del servidor."); return; }

            _client = new ChatClient();
            _client.OnMessageReceived += msg =>
            {
                this.Invoke(new Action(() =>
                {
                    if (msg.Sender != _username)
                        AddBubble(msg, false);
                }));
            }; _client.OnLog += log => this.Invoke(new Action(() => lblEstado.Text = "🟢 " + log));

            if (_client.Connect(ip, _username))
            {
                btnServidor.Enabled = false;
                btnConectar.Enabled = false;
                txtNombre.Enabled = false;
                txtIP.Enabled = false;
                lblEstado.Text = $"🟢 Conectado como {_username}";
            }
            else
            {
                MessageBox.Show("No se pudo conectar. Verifica la IP y que el servidor esté activo.");
            }
        }

        private void SendMessage()
        {
            if (string.IsNullOrWhiteSpace(txtInput.Text)) return;
            if (_client == null || !_client.Connected)
            {
                MessageBox.Show("No estás conectado.");
                return;
            }

            var msg = new Message
            {
                Sender = _username,
                Text = txtInput.Text.Trim(),
                Time = DateTime.Now.ToString("HH:mm")
            };

            txtInput.Clear();
            AddBubble(msg, true);  // mostrar en mi ventana
            _client.Send(msg);     // enviar a los demás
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

        protected override void OnFormClosing(FormClosingEventArgs e)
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

            base.OnFormClosing(e);
        }
    }
}