using SafeA.Data;
using SafeA.Services;

namespace SafeA
{
    public partial class ucNewPatient : UserControl
    {
        private readonly OllamaClient ollama = new OllamaClient();

        public ucNewPatient()
        {
            InitializeComponent();
            ApplyTheme();
            ResetForm();
        }

        private void ApplyTheme()
        {
            BackColor = UiHelper.Background;

            pnlPatientInfo.BackColor = UiHelper.Card;
            pnlSummary.BackColor = UiHelper.Card;
            UiHelper.AddBorder(pnlPatientInfo);
            UiHelper.AddBorder(pnlSummary);

            lblInfoTitle.ForeColor = UiHelper.Primary;
            lblNotes.ForeColor = UiHelper.Primary;
            lblTreatment.ForeColor = UiHelper.TextDark;
            txtTreatmentResult.ForeColor = UiHelper.Primary;
            txtTreatmentResult.BackColor = ColorTranslator.FromHtml("#F0FDFA");
            txtTreatmentResult.Multiline = true;
            txtTreatmentResult.ScrollBars = ScrollBars.Vertical;
            txtTreatmentResult.TextAlign = HorizontalAlignment.Left;

            foreach (Control c in pnlPatientInfo.Controls)
            {
                if (c is ComboBox cmb)
                {
                    cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.Cursor = Cursors.Hand;
                }
                else if (c is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is Label lbl && lbl != lblInfoTitle)
                {
                    lbl.ForeColor = UiHelper.TextDark;
                }
            }

            UiHelper.StyleButton(btnSaveAndShow, UiHelper.Primary, UiHelper.PrimaryHover, Color.White);
        }

        private void ResetForm()
        {
            foreach (Control c in pnlPatientInfo.Controls)
            {
                if (c is ComboBox cmb) cmb.SelectedIndex = 0;
                if (c is TextBox txt) txt.Clear();
            }
        }

        private void OnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private async void btnSaveAndShow_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen ad ve soyad giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNationalId.Text.Length != 11)
            {
                MessageBox.Show("TC Kimlik No 11 haneli olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Lütfen geçerli bir yaş giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Patient patient = new Patient
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                NationalId = txtNationalId.Text,
                Gender = cmbGender.Text,
                Age = age,
                MedicalHistory = cmbMedicalHistory.Text,
                Allergy = cmbAllergy.Text,
                JawClass = cmbJawClass.Text,
                Anomalies = cmbAnomalies.Text,
                Asymmetry = cmbAsymmetry.Text,
                Diastema = cmbDiastema.Text,
                OralHygiene = cmbOralHygiene.Text,
                SocialHistory = cmbSocialHistory.Text,
                ImpactedTooth = cmbImpactedTooth.Text,
                TmjDysfunction = cmbTmjDysfunction.Text,
                Notes = txtNotes.Text,
                Status = "Planlama Aşamasında"
            };

            string baseTreatment = PatientRepository.SuggestTreatment(patient);
            patient.Treatment = baseTreatment;

            bool wasExisting;
            try
            {
                wasExisting = PatientService.SavePatient(patient);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında bir hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnSaveAndShow.Enabled = false;
            txtTreatmentResult.Text = $"Önerilen Tedavi: {baseTreatment}\r\n\r\nKlinik gerekçe hazırlanıyor, lütfen bekleyin...";

            try
            {
                string systemPrompt =
                    "Sen SAFE-A diş hekimliği klinik karar destek asistanısın. " +
                    "KESİN KURAL: Yanıtının tamamı %100 akıcı Türkçe olmalıdır, kesinlikle İngilizce kelime kullanma. " +
                    "Sana verilen hasta bilgilerini ve sistemin önerdiği tedaviyi değerlendir. Sadece tedavi adını yazıp bırakma; " +
                    "bu tedavinin hastanın yaşı, tıbbi geçmişi, çene sınıfı, ağız hijyeni, sosyal alışkanlıkları ve klinik notlarına göre " +
                    "neden uygun olduğunu 3-4 cümleyle gerekçelendirerek yorumla. Varsa dikkat edilmesi gereken riskleri belirt.";

                string userPrompt =
                    $"Önerilen Tedavi: {baseTreatment}\n" +
                    $"Yaş: {patient.Age}, Cinsiyet: {patient.Gender}\n" +
                    $"Tıbbi Geçmiş: {patient.MedicalHistory}, Alerji: {patient.Allergy}\n" +
                    $"Çene Sınıfı: {patient.JawClass}, Anomaliler: {patient.Anomalies}, Asimetri: {patient.Asymmetry}, Diastema: {patient.Diastema}\n" +
                    $"Ağız Hijyeni: {patient.OralHygiene}, Sosyal Alışkanlıklar: {patient.SocialHistory}\n" +
                    $"Gömülü Diş: {patient.ImpactedTooth}, TME Disfonksiyonu: {patient.TmjDysfunction}\n" +
                    $"Klinik Notlar: {patient.Notes}";

                string comment = await ollama.AskSingleAsync(systemPrompt, userPrompt);
                txtTreatmentResult.Text = $"Önerilen Tedavi: {baseTreatment}\r\n\r\nKlinik Değerlendirme:\r\n{comment}";
            }
            catch
            {
                txtTreatmentResult.Text = $"Önerilen Tedavi: {baseTreatment}\r\n(Not: AI yorumu için Ollama servisinin açık olduğundan emin olun.)";
            }
            finally
            {
                btnSaveAndShow.Enabled = true;
            }

            string message = wasExisting
                ? "Bu TC ile kayıtlı hasta bulundu. Bilgileri güncellendi ve yeni muayene kaydı eklendi."
                : patient.FirstName + " " + patient.LastName + " başarıyla kaydedildi.";
            MessageBox.Show(message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}