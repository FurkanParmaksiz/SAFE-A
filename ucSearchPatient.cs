using SafeA.Data;

namespace SafeA
{
    public partial class ucSearchPatient : UserControl
    {
        public ucSearchPatient()
        {
            InitializeComponent();
            ApplyTheme();
            StyleGrid();

            cmbStatus.SelectedIndex = 0;
            LoadPatients(PatientService.GetAllPatients);
        }

        private void ApplyTheme()
        {
            BackColor = UiHelper.Background;
            pnlFilter.BackColor = UiHelper.Card;
            UiHelper.AddBorder(pnlFilter);

            lblSearchId.ForeColor = UiHelper.TextDark;
            lblSearchLastName.ForeColor = UiHelper.TextDark;
            lblStatus.ForeColor = UiHelper.TextDark;

            UiHelper.StyleButton(btnSearch, UiHelper.Primary, UiHelper.PrimaryHover, Color.White);
            UiHelper.StyleButton(btnListAll, UiHelper.Border, ColorTranslator.FromHtml("#CBD5E1"), UiHelper.TextDark);
        }

        // DataGridView'e sade ve modern bir görünüm verir
        private void StyleGrid()
        {
            dgvPatients.BackgroundColor = Color.White;
            dgvPatients.BorderStyle = BorderStyle.None;
            dgvPatients.GridColor = UiHelper.Border;
            dgvPatients.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPatients.RowHeadersVisible = false;
            dgvPatients.AllowUserToAddRows = false;
            dgvPatients.AllowUserToDeleteRows = false;
            dgvPatients.AllowUserToResizeRows = false;
            dgvPatients.ReadOnly = true;
            dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPatients.RowTemplate.Height = 36;

            // Başlık
            dgvPatients.EnableHeadersVisualStyles = false;
            dgvPatients.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPatients.ColumnHeadersHeight = 42;
            dgvPatients.ColumnHeadersDefaultCellStyle.BackColor = UiHelper.Sidebar;
            dgvPatients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPatients.ColumnHeadersDefaultCellStyle.SelectionBackColor = UiHelper.Sidebar;
            dgvPatients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvPatients.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            // Satırlar
            dgvPatients.DefaultCellStyle.ForeColor = UiHelper.TextDark;
            dgvPatients.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#CCFBF1");
            dgvPatients.DefaultCellStyle.SelectionForeColor = UiHelper.TextDark;
            dgvPatients.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvPatients.AlternatingRowsDefaultCellStyle.BackColor = UiHelper.Background;
        }

        // Verilen listeyi tabloya Türkçe sütun başlıklarıyla basar
        private void ShowPatients(List<Patient> patients)
        {
            dgvPatients.DataSource = patients.Select(p => new
            {
                TC = p.NationalId,
                Ad = p.FirstName,
                Soyad = p.LastName,
                Cinsiyet = p.Gender,
                Yaş = p.Age,
                Durum = p.Status,
                Tedavi = p.Treatment
            }).ToList();
        }

        // Veritabanı sorgusunu güvenli şekilde çalıştırıp sonucu tabloya basar
        private List<Patient> LoadPatients(Func<List<Patient>> query)
        {
            try
            {
                List<Patient> patients = query();
                ShowPatients(patients);
                return patients;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hasta listesi yüklenemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Patient>();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            List<Patient> result = LoadPatients(() =>
                PatientService.SearchPatients(txtSearchId.Text, txtSearchLastName.Text, cmbStatus.Text));

            if (result.Count == 0)
                MessageBox.Show("Aranan kriterlere uygun hasta bulunamadı.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnListAll_Click(object sender, EventArgs e)
        {
            txtSearchId.Clear();
            txtSearchLastName.Clear();
            cmbStatus.SelectedIndex = 0;
            LoadPatients(PatientService.GetAllPatients);
        }
    }
}
