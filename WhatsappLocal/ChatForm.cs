namespace WhatsAppLocal
{
    using System;
    using System.Windows.Forms;

    public partial class ChatForm : Form
    {
        private int _chatCounter = 1;

        public ChatForm()
        {
            InitializeComponent();
            AddChatTab("👥 Chat Grupal", true);
        }

        private void btnAddChat_Click(object sender, EventArgs e)
        {
            _chatCounter++;
            AddChatTab($"👤 Chat Privado {_chatCounter}", false);
        }

        private void AddChatTab(string title, bool isGroup)
        {
            TabPage page = new TabPage(title);            
            ChatRoomControl chatRoom = new ChatRoomControl();
            chatRoom.IsGroupChat = isGroup;
            chatRoom.Dock = DockStyle.Fill;
            page.Controls.Add(chatRoom);
            tabControl.TabPages.Add(page);
            tabControl.SelectedTab = page;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            foreach (TabPage page in tabControl.TabPages)
            {
                if (page.Controls.Count > 0 && page.Controls[0] is ChatRoomControl room)
                {
                    room.CloseConnections();
                }
            }
            base.OnFormClosing(e);
        }
    }
}