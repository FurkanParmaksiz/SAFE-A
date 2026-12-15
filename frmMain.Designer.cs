namespace SafeA
{
    partial class frmMain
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
            pnlSidebar = new Panel();
            lblLogo = new Label();
            lblLogoSub = new Label();
            btnNewPatient = new Button();
            btnSearchPatient = new Button();
            btnAiSupport = new Button();
            btnExit = new Button();
            pnlTopBar = new Panel();
            lblPageTitle = new Label();
            btnMinimize = new Button();
            btnClose = new Button();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            pnlTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Controls.Add(lblLogoSub);
            pnlSidebar.Controls.Add(btnNewPatient);
            pnlSidebar.Controls.Add(btnSearchPatient);
            pnlSidebar.Controls.Add(btnAiSupport);
            pnlSidebar.Controls.Add(btnExit);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 720);
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLogo.Location = new Point(0, 25);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(220, 40);
            lblLogo.Text = "SAFE-A";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLogoSub
            // 
            lblLogoSub.Font = new Font("Segoe UI", 8.5F);
            lblLogoSub.Location = new Point(0, 65);
            lblLogoSub.Name = "lblLogoSub";
            lblLogoSub.Size = new Size(220, 20);
            lblLogoSub.Text = "Protez Planlama Asistanı";
            lblLogoSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNewPatient
            // 
            btnNewPatient.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNewPatient.Location = new Point(0, 130);
            btnNewPatient.Name = "btnNewPatient";
            btnNewPatient.Padding = new Padding(25, 0, 0, 0);
            btnNewPatient.Size = new Size(220, 50);
            btnNewPatient.Text = "Yeni Hasta";
            btnNewPatient.TextAlign = ContentAlignment.MiddleLeft;
            btnNewPatient.Click += btnNewPatient_Click;
            // 
            // btnSearchPatient
            // 
            btnSearchPatient.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSearchPatient.Location = new Point(0, 185);
            btnSearchPatient.Name = "btnSearchPatient";
            btnSearchPatient.Padding = new Padding(25, 0, 0, 0);
            btnSearchPatient.Size = new Size(220, 50);
            btnSearchPatient.Text = "Hasta Ara";
            btnSearchPatient.TextAlign = ContentAlignment.MiddleLeft;
            btnSearchPatient.Click += btnSearchPatient_Click;
            // 
            // btnAiSupport
            // 
            btnAiSupport.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAiSupport.Location = new Point(0, 240);
            btnAiSupport.Name = "btnAiSupport";
            btnAiSupport.Padding = new Padding(25, 0, 0, 0);
            btnAiSupport.Size = new Size(220, 50);
            btnAiSupport.Text = "AI Destek";
            btnAiSupport.TextAlign = ContentAlignment.MiddleLeft;
            btnAiSupport.Click += btnAiSupport_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnExit.Location = new Point(0, 295);
            btnExit.Name = "btnExit";
            btnExit.Padding = new Padding(25, 0, 0, 0);
            btnExit.Size = new Size(220, 50);
            btnExit.Text = "Çıkış";
            btnExit.TextAlign = ContentAlignment.MiddleLeft;
            btnExit.Click += btnExit_Click;
            // 
            // pnlTopBar
            // 
            pnlTopBar.Controls.Add(lblPageTitle);
            pnlTopBar.Controls.Add(btnMinimize);
            pnlTopBar.Controls.Add(btnClose);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(980, 60);
            // 
            // lblPageTitle
            // 
            lblPageTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPageTitle.Location = new Point(20, 12);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(500, 36);
            lblPageTitle.Text = "Yeni Hasta";
            // 
            // btnMinimize
            // 
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnMinimize.Location = new Point(890, 0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(45, 35);
            btnMinimize.TabStop = false;
            btnMinimize.Text = "—";
            btnMinimize.Click += btnMinimize_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClose.Location = new Point(935, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(45, 35);
            btnClose.TabStop = false;
            btnClose.Text = "✕";
            btnClose.Click += btnExit_Click;
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Name = "pnlContent";
            // 
            // frmMain
            // 
            ClientSize = new Size(1200, 720);
            Controls.Add(pnlContent);
            Controls.Add(pnlTopBar);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAFE-A Protez Tedavi Planlama Asistanı";
            pnlSidebar.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblLogo;
        private Label lblLogoSub;
        private Button btnNewPatient;
        private Button btnSearchPatient;
        private Button btnAiSupport;
        private Button btnExit;
        private Panel pnlTopBar;
        private Label lblPageTitle;
        private Button btnMinimize;
        private Button btnClose;
        private Panel pnlContent;
    }
}
