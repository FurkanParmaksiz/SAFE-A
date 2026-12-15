namespace SafeA
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlLogin = new Panel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            lblInfo = new Label();
            btnClose = new Button();
            btnMinimize = new Button();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 50);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(900, 45);
            lblTitle.Text = "SAFE-A Protez Girişine Hoşgeldiniz";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.Location = new Point(0, 95);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(900, 25);
            lblSubtitle.Text = "Protez Tedavi Planlama Asistanı";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlLogin
            // 
            pnlLogin.Controls.Add(lblUsername);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblInfo);
            pnlLogin.Location = new Point(285, 150);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(330, 300);
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.Location = new Point(30, 30);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Kullanıcı Adı";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.Location = new Point(30, 55);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Kullanıcı adınızı girin";
            txtUsername.Size = new Size(270, 29);
            txtUsername.TabIndex = 0;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.Location = new Point(30, 100);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Şifre";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(30, 125);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Şifrenizi girin";
            txtPassword.Size = new Size(270, 29);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.Location = new Point(30, 185);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(270, 45);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Giriş";
            btnLogin.Click += btnLogin_Click;
            // 
            // lblInfo
            // 
            lblInfo.Font = new Font("Segoe UI", 8.5F);
            lblInfo.Location = new Point(30, 245);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(270, 35);
            lblInfo.Text = "Test girişi: admin / 1234";
            lblInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClose.Location = new Point(855, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(45, 35);
            btnClose.TabStop = false;
            btnClose.Text = "✕";
            btnClose.Click += btnClose_Click;
            // 
            // btnMinimize
            // 
            btnMinimize.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMinimize.Location = new Point(810, 0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(45, 35);
            btnMinimize.TabStop = false;
            btnMinimize.Text = "—";
            btnMinimize.Click += btnMinimize_Click;
            // 
            // frmLogin
            // 
            AcceptButton = btnLogin;
            ClientSize = new Size(900, 500);
            Controls.Add(btnMinimize);
            Controls.Add(btnClose);
            Controls.Add(pnlLogin);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAFE-A Giriş";
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlLogin;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label lblInfo;
        private Button btnClose;
        private Button btnMinimize;
    }
}
