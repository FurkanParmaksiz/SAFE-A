namespace SafeA
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            ApplyTheme();

            UiHelper.MakeDraggable(pnlTopBar, this);
            UiHelper.MakeDraggable(lblPageTitle, this);
            UiHelper.MakeDraggable(lblLogo, this);

            // Açılışta Yeni Hasta ekranı gelsin
            OpenPage(new ucNewPatient(), btnNewPatient);
        }

        private void ApplyTheme()
        {
            BackColor = UiHelper.Background;
            pnlContent.BackColor = UiHelper.Background;
            pnlTopBar.BackColor = UiHelper.Background;
            lblPageTitle.ForeColor = UiHelper.TextDark;

            pnlSidebar.BackColor = UiHelper.Sidebar;
            lblLogo.ForeColor = Color.White;
            lblLogoSub.ForeColor = Color.Silver;

            UiHelper.StyleButton(btnNewPatient, UiHelper.Sidebar, UiHelper.SidebarHover, Color.White);
            UiHelper.StyleButton(btnSearchPatient, UiHelper.Sidebar, UiHelper.SidebarHover, Color.White);
            UiHelper.StyleButton(btnAiSupport, UiHelper.Sidebar, UiHelper.SidebarHover, Color.White);
            UiHelper.StyleButton(btnExit, UiHelper.Sidebar, UiHelper.Danger, Color.White);

            UiHelper.StyleButton(btnClose, UiHelper.Background, UiHelper.Danger, UiHelper.TextMuted);
            UiHelper.StyleButton(btnMinimize, UiHelper.Background, UiHelper.Border, UiHelper.TextMuted);
        }

        // İçerik panelini temizleyip yeni UserControl'ü yükler
        private void OpenPage(UserControl page, Button activeButton)
        {
            foreach (Control c in pnlContent.Controls) c.Dispose();
            pnlContent.Controls.Clear();

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);

            lblPageTitle.Text = activeButton.Text;
            SetActiveButton(activeButton);
        }

        // Aktif menü butonunu turkuaz yapar, diğerlerini eski haline getirir
        private void SetActiveButton(Button activeButton)
        {
            Button[] menuButtons = { btnNewPatient, btnSearchPatient, btnAiSupport };
            foreach (Button btn in menuButtons)
            {
                bool isActive = btn == activeButton;
                btn.BackColor = isActive ? UiHelper.Primary : UiHelper.Sidebar;
                btn.FlatAppearance.MouseOverBackColor = isActive ? UiHelper.PrimaryHover : UiHelper.SidebarHover;
            }
        }

        private void btnNewPatient_Click(object sender, EventArgs e)
        {
            OpenPage(new ucNewPatient(), btnNewPatient);
        }

        private void btnSearchPatient_Click(object sender, EventArgs e)
        {
            OpenPage(new ucSearchPatient(), btnSearchPatient);
        }

        private void btnAiSupport_Click(object sender, EventArgs e)
        {
            OpenPage(new ucAiSupport(), btnAiSupport);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Uygulamadan çıkmak istediğinize emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
                Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
    }
}
