namespace SafeA
{
    partial class ucAiSupport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblDisclaimer = new Label();
            btnClearChat = new Button();
            flpMessages = new FlowLayoutPanel();
            pnlInput = new Panel();
            txtMessage = new TextBox();
            btnSend = new Button();
            lblStatus = new Label();
            pnlHeader.SuspendLayout();
            pnlInput.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblDisclaimer);
            pnlHeader.Controls.Add(btnClearChat);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(980, 70);
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "AI Klinik Asistan";
            // 
            // lblDisclaimer
            // 
            lblDisclaimer.AutoSize = true;
            lblDisclaimer.Font = new Font("Segoe UI", 9F);
            lblDisclaimer.Location = new Point(22, 40);
            lblDisclaimer.Name = "lblDisclaimer";
            lblDisclaimer.Text = "Öneriler yalnızca bilgilendirme amaçlıdır; kesin tanı ve tedavi kararı hekime aittir.";
            // 
            // btnClearChat
            // 
            btnClearChat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearChat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearChat.Location = new Point(830, 18);
            btnClearChat.Name = "btnClearChat";
            btnClearChat.Size = new Size(130, 34);
            btnClearChat.Text = "Sohbeti Temizle";
            btnClearChat.Click += btnClearChat_Click;
            // 
            // flpMessages
            // 
            flpMessages.AutoScroll = true;
            flpMessages.Dock = DockStyle.Fill;
            flpMessages.FlowDirection = FlowDirection.TopDown;
            flpMessages.Name = "flpMessages";
            flpMessages.Padding = new Padding(15, 10, 15, 10);
            flpMessages.WrapContents = false;
            flpMessages.Resize += flpMessages_Resize;
            // 
            // pnlInput
            // 
            pnlInput.Controls.Add(txtMessage);
            pnlInput.Controls.Add(btnSend);
            pnlInput.Controls.Add(lblStatus);
            pnlInput.Dock = DockStyle.Bottom;
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(980, 95);
            // 
            // txtMessage
            // 
            txtMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.BorderStyle = BorderStyle.FixedSingle;
            txtMessage.Font = new Font("Segoe UI", 11F);
            txtMessage.Location = new Point(20, 15);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "Sorunuzu yazın... (Göndermek için Enter, yeni satır için Shift+Enter)";
            txtMessage.Size = new Size(800, 50);
            txtMessage.KeyDown += txtMessage_KeyDown;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSend.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSend.Location = new Point(830, 15);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(130, 50);
            btnSend.Text = "Gönder";
            btnSend.Click += btnSend_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 8.5F);
            lblStatus.Location = new Point(20, 70);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "";
            // 
            // ucAiSupport
            // 
            Controls.Add(flpMessages);
            Controls.Add(pnlInput);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            Name = "ucAiSupport";
            Size = new Size(980, 660);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblDisclaimer;
        private Button btnClearChat;
        private FlowLayoutPanel flpMessages;
        private Panel pnlInput;
        private TextBox txtMessage;
        private Button btnSend;
        private Label lblStatus;
    }
}
