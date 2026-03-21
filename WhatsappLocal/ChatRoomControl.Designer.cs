namespace WhatsAppLocal
{
    partial class ChatRoomControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.header = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.pnlConexion = new System.Windows.Forms.Panel();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblIP = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.btnServidor = new System.Windows.Forms.Button();
            this.btnConectar = new System.Windows.Forms.Button();
            this.lblIPLocal = new System.Windows.Forms.Label();
            this.lblLocalPort = new System.Windows.Forms.Label();
            this.txtLocalPort = new System.Windows.Forms.TextBox();
            this.lblRemotePort = new System.Windows.Forms.Label();
            this.txtRemotePort = new System.Windows.Forms.TextBox();
            this.lblKey = new System.Windows.Forms.Label();
            this.txtKey = new System.Windows.Forms.TextBox();
            this.pnlLog = new System.Windows.Forms.Panel();
            this.lblLogTitle = new System.Windows.Forms.Label();
            this.txtLogRaw = new System.Windows.Forms.TextBox();

            this.pnlMessages = new System.Windows.Forms.FlowLayoutPanel();
            this.inputBar = new System.Windows.Forms.Panel();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.header.SuspendLayout();
            this.pnlConexion.SuspendLayout();
            this.inputBar.SuspendLayout();
            this.pnlLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(94)))), ((int)(((byte)(84)))));
            this.header.Controls.Add(this.lblEstado);
            this.header.Controls.Add(this.lblTitle);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(404, 55);
            this.header.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(188, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "💬 WhatsApp Local";
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblEstado.Location = new System.Drawing.Point(15, 35);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(95, 13);
            this.lblEstado.TabIndex = 1;
            this.lblEstado.Text = "⚫ Desconectado";
            // 
            // pnlConexion
            // 
            this.pnlConexion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.pnlConexion.Controls.Add(this.lblIPLocal);
            this.pnlConexion.Controls.Add(this.btnConectar);
            this.pnlConexion.Controls.Add(this.btnServidor);
            this.pnlConexion.Controls.Add(this.txtIP);
            this.pnlConexion.Controls.Add(this.lblIP);
            this.pnlConexion.Controls.Add(this.txtNombre);
            this.pnlConexion.Controls.Add(this.lblNombre);
            this.pnlConexion.Controls.Add(this.lblLocalPort);
            this.pnlConexion.Controls.Add(this.txtLocalPort);
            this.pnlConexion.Controls.Add(this.lblRemotePort);
            this.pnlConexion.Controls.Add(this.txtRemotePort);
            this.pnlConexion.Controls.Add(this.lblKey);
            this.pnlConexion.Controls.Add(this.txtKey);
            this.pnlConexion.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlConexion.Location = new System.Drawing.Point(0, 55);
            this.pnlConexion.Name = "pnlConexion";
            this.pnlConexion.Padding = new System.Windows.Forms.Padding(10);
            this.pnlConexion.Size = new System.Drawing.Size(404, 150);
            this.pnlConexion.TabIndex = 1;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(10, 10);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(69, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Tu Nombre:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtNombre.Location = new System.Drawing.Point(10, 28);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(120, 25);
            this.txtNombre.TabIndex = 1;
            this.txtNombre.Text = "Usuario";
            // 
            // lblKey
            // 
            this.lblKey.AutoSize = true;
            this.lblKey.Location = new System.Drawing.Point(140, 10);
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(125, 15);
            this.lblKey.TabIndex = 11;
            this.lblKey.Text = "Clave Secreta/Cifrado:";
            // 
            // txtKey
            // 
            this.txtKey.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtKey.Location = new System.Drawing.Point(140, 28);
            this.txtKey.Name = "txtKey";
            this.txtKey.Size = new System.Drawing.Size(150, 25);
            this.txtKey.TabIndex = 12;
            this.txtKey.Text = "MiClaveSuperSecreta123";
            // 
            // lblIPLocal
            // 
            this.lblIPLocal.AutoSize = true;
            this.lblIPLocal.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblIPLocal.ForeColor = System.Drawing.Color.Gray;
            this.lblIPLocal.Location = new System.Drawing.Point(300, 34);
            this.lblIPLocal.Name = "lblIPLocal";
            this.lblIPLocal.Size = new System.Drawing.Size(37, 13);
            this.lblIPLocal.TabIndex = 6;
            this.lblIPLocal.Text = "Tu IP: ";
            // 
            // lblLocalPort
            // 
            this.lblLocalPort.AutoSize = true;
            this.lblLocalPort.Location = new System.Drawing.Point(10, 65);
            this.lblLocalPort.Name = "lblLocalPort";
            this.lblLocalPort.Size = new System.Drawing.Size(80, 15);
            this.lblLocalPort.TabIndex = 7;
            this.lblLocalPort.Text = "Pto. Local:";
            // 
            // txtLocalPort
            // 
            this.txtLocalPort.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLocalPort.Location = new System.Drawing.Point(10, 83);
            this.txtLocalPort.Name = "txtLocalPort";
            this.txtLocalPort.Size = new System.Drawing.Size(80, 25);
            this.txtLocalPort.TabIndex = 8;
            this.txtLocalPort.Text = "9000";
            // 
            // btnServidor
            // 
            this.btnServidor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(94)))), ((int)(((byte)(84)))));
            this.btnServidor.FlatAppearance.BorderSize = 0;
            this.btnServidor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServidor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnServidor.ForeColor = System.Drawing.Color.White;
            this.btnServidor.Location = new System.Drawing.Point(10, 112);
            this.btnServidor.Name = "btnServidor";
            this.btnServidor.Size = new System.Drawing.Size(120, 30);
            this.btnServidor.TabIndex = 4;
            this.btnServidor.Text = "🖥 Iniciar Escucha";
            this.btnServidor.UseVisualStyleBackColor = false;
            this.btnServidor.Click += new System.EventHandler(this.BtnServidor_Click);
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.Location = new System.Drawing.Point(160, 65);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(83, 15);
            this.lblIP.TabIndex = 2;
            this.lblIP.Text = "IP Destino:";
            // 
            // txtIP
            // 
            this.txtIP.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtIP.Location = new System.Drawing.Point(160, 83);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(120, 25);
            this.txtIP.TabIndex = 3;
            // 
            // lblRemotePort
            // 
            this.lblRemotePort.AutoSize = true;
            this.lblRemotePort.Location = new System.Drawing.Point(290, 65);
            this.lblRemotePort.Name = "lblRemotePort";
            this.lblRemotePort.Size = new System.Drawing.Size(75, 15);
            this.lblRemotePort.TabIndex = 9;
            this.lblRemotePort.Text = "Pto. Destino:";
            // 
            // txtRemotePort
            // 
            this.txtRemotePort.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtRemotePort.Location = new System.Drawing.Point(290, 83);
            this.txtRemotePort.Name = "txtRemotePort";
            this.txtRemotePort.Size = new System.Drawing.Size(80, 25);
            this.txtRemotePort.TabIndex = 10;
            this.txtRemotePort.Text = "9000";
            // 
            // btnConectar
            // 
            this.btnConectar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(211)))), ((int)(((byte)(102)))));
            this.btnConectar.FlatAppearance.BorderSize = 0;
            this.btnConectar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConectar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnConectar.ForeColor = System.Drawing.Color.White;
            this.btnConectar.Location = new System.Drawing.Point(160, 112);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(210, 30);
            this.btnConectar.TabIndex = 5;
            this.btnConectar.Text = "📱 Conectar a Destino";
            this.btnConectar.UseVisualStyleBackColor = false;
            this.btnConectar.Click += new System.EventHandler(this.BtnConectar_Click);
            // 
            // pnlLog
            // 
            this.pnlLog.BackColor = System.Drawing.Color.White;
            this.pnlLog.Controls.Add(this.txtLogRaw);
            this.pnlLog.Controls.Add(this.lblLogTitle);
            this.pnlLog.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlLog.Location = new System.Drawing.Point(404, 0);
            this.pnlLog.Name = "pnlLog";
            this.pnlLog.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLog.Size = new System.Drawing.Size(350, 661);
            this.pnlLog.TabIndex = 5;
            // 
            // lblLogTitle
            // 
            this.lblLogTitle.AutoSize = true;
            this.lblLogTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLogTitle.Location = new System.Drawing.Point(10, 10);
            this.lblLogTitle.Name = "lblLogTitle";
            this.lblLogTitle.Size = new System.Drawing.Size(264, 19);
            this.lblLogTitle.TabIndex = 0;
            this.lblLogTitle.Text = "Technical Log (Raw Encrypted Bytes):";
            // 
            // txtLogRaw
            // 
            this.txtLogRaw.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLogRaw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtLogRaw.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtLogRaw.ForeColor = System.Drawing.Color.LimeGreen;
            this.txtLogRaw.Location = new System.Drawing.Point(10, 35);
            this.txtLogRaw.Multiline = true;
            this.txtLogRaw.Name = "txtLogRaw";
            this.txtLogRaw.ReadOnly = true;
            this.txtLogRaw.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLogRaw.Size = new System.Drawing.Size(330, 616);
            this.txtLogRaw.TabIndex = 1;
            // 
            // pnlMessages
            // 
            this.pnlMessages.AutoScroll = true;
            this.pnlMessages.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(229)))), ((int)(((byte)(221)))));
            this.pnlMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMessages.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlMessages.Location = new System.Drawing.Point(0, 205);
            this.pnlMessages.Name = "pnlMessages";
            this.pnlMessages.Padding = new System.Windows.Forms.Padding(8);
            this.pnlMessages.Size = new System.Drawing.Size(404, 401);
            this.pnlMessages.TabIndex = 2;
            this.pnlMessages.WrapContents = false;
            // 
            // inputBar
            // 
            this.inputBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.inputBar.Controls.Add(this.btnSend);
            this.inputBar.Controls.Add(this.txtInput);
            this.inputBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.inputBar.Location = new System.Drawing.Point(0, 606);
            this.inputBar.Name = "inputBar";
            this.inputBar.Size = new System.Drawing.Size(404, 55);
            this.inputBar.TabIndex = 3;
            // 
            // txtInput
            // 
            this.txtInput.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInput.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtInput.Location = new System.Drawing.Point(10, 12);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(305, 27);
            this.txtInput.TabIndex = 0;
            this.txtInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInput_KeyDown);
            // 
            // btnSend
            // 
            this.btnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(94)))), ((int)(((byte)(84)))));
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(322, 10);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(75, 35);
            this.btnSend.TabIndex = 1;
            this.btnSend.Text = "➤";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // ChatForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(229)))), ((int)(((byte)(221)))));
            this.Controls.Add(this.pnlMessages);
            this.Controls.Add(this.inputBar);
            this.Controls.Add(this.pnlConexion);
            this.Controls.Add(this.header);
            this.Controls.Add(this.pnlLog);
            this.MinimumSize = new System.Drawing.Size(754, 600);
            this.Name = "ChatRoomControl";
            this.Size = new System.Drawing.Size(754, 661);
            this.Load += new System.EventHandler(this.ChatRoomControl_Load);
            this.Resize += new System.EventHandler(this.ChatRoomControl_Resize);
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.pnlConexion.ResumeLayout(false);
            this.pnlConexion.PerformLayout();
            this.inputBar.ResumeLayout(false);
            this.inputBar.PerformLayout();
            this.pnlLog.ResumeLayout(false);
            this.pnlLog.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblLocalPort;
        private System.Windows.Forms.TextBox txtLocalPort;
        private System.Windows.Forms.Label lblRemotePort;
        private System.Windows.Forms.TextBox txtRemotePort;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Panel pnlLog;
        private System.Windows.Forms.Label lblLogTitle;
        private System.Windows.Forms.TextBox txtLogRaw;

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Panel pnlConexion;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Button btnServidor;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Label lblIPLocal;
        private System.Windows.Forms.FlowLayoutPanel pnlMessages;
        private System.Windows.Forms.Panel inputBar;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnSend;
    }
}