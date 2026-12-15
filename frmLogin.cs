namespace SafeA
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            ApplyTheme();

            // Formu başlık alanından sürükleyebilmek için
            UiHelper.MakeDraggable(this, this);
            UiHelper.MakeDraggable(lblTitle, this);
            UiHelper.MakeDraggable(lblSubtitle, this);
        }

        private void ApplyTheme()
        {
            BackColor = UiHelper.Background;
            lblTitle.ForeColor = UiHelper.TextDark;
            lblSubtitle.ForeColor = UiHelper.TextMuted;
            lblInfo.ForeColor = UiHelper.TextMuted;

            pnlLogin.BackColor = UiHelper.Card;
            UiHelper.AddBorder(pnlLogin);

            UiHelper.StyleButton(btnLogin, UiHelper.Primary, UiHelper.PrimaryHover, Color.White);
            UiHelper.StyleButton(btnClose, UiHelper.Background, UiHelper.Danger, UiHelper.TextMuted);
            UiHelper.StyleButton(btnMinimize, UiHelper.Background, UiHelper.Border, UiHelper.TextMuted);
        }

        // AcceptButton = btnLogin olduğu için Enter tuşu da burayı çalıştırır
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            bool isAdmin = username == "admin" && password == "1234";
            bool isFilled = username != "" && password != "";

            if (isAdmin || isFilled)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
    }
}
