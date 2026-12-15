namespace SafeA
{
    partial class ucNewPatient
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
            pnlPatientInfo = new Panel();
            lblInfoTitle = new Label();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblNationalId = new Label();
            txtNationalId = new TextBox();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblAge = new Label();
            txtAge = new TextBox();
            lblMedicalHistory = new Label();
            cmbMedicalHistory = new ComboBox();
            lblAllergy = new Label();
            cmbAllergy = new ComboBox();
            lblJawClass = new Label();
            cmbJawClass = new ComboBox();
            lblAnomalies = new Label();
            cmbAnomalies = new ComboBox();
            lblAsymmetry = new Label();
            cmbAsymmetry = new ComboBox();
            lblDiastema = new Label();
            cmbDiastema = new ComboBox();
            lblOralHygiene = new Label();
            cmbOralHygiene = new ComboBox();
            lblSocialHistory = new Label();
            cmbSocialHistory = new ComboBox();
            lblImpactedTooth = new Label();
            cmbImpactedTooth = new ComboBox();
            lblTmjDysfunction = new Label();
            cmbTmjDysfunction = new ComboBox();
            pnlSummary = new Panel();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnSaveAndShow = new Button();
            lblTreatment = new Label();
            txtTreatmentResult = new TextBox();
            pnlPatientInfo.SuspendLayout();
            pnlSummary.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPatientInfo
            // 
            pnlPatientInfo.Controls.Add(lblInfoTitle);
            pnlPatientInfo.Controls.Add(lblFirstName);
            pnlPatientInfo.Controls.Add(txtFirstName);
            pnlPatientInfo.Controls.Add(lblLastName);
            pnlPatientInfo.Controls.Add(txtLastName);
            pnlPatientInfo.Controls.Add(lblNationalId);
            pnlPatientInfo.Controls.Add(txtNationalId);
            pnlPatientInfo.Controls.Add(lblGender);
            pnlPatientInfo.Controls.Add(cmbGender);
            pnlPatientInfo.Controls.Add(lblAge);
            pnlPatientInfo.Controls.Add(txtAge);
            pnlPatientInfo.Controls.Add(lblMedicalHistory);
            pnlPatientInfo.Controls.Add(cmbMedicalHistory);
            pnlPatientInfo.Controls.Add(lblAllergy);
            pnlPatientInfo.Controls.Add(cmbAllergy);
            pnlPatientInfo.Controls.Add(lblJawClass);
            pnlPatientInfo.Controls.Add(cmbJawClass);
            pnlPatientInfo.Controls.Add(lblAnomalies);
            pnlPatientInfo.Controls.Add(cmbAnomalies);
            pnlPatientInfo.Controls.Add(lblAsymmetry);
            pnlPatientInfo.Controls.Add(cmbAsymmetry);
            pnlPatientInfo.Controls.Add(lblDiastema);
            pnlPatientInfo.Controls.Add(cmbDiastema);
            pnlPatientInfo.Controls.Add(lblOralHygiene);
            pnlPatientInfo.Controls.Add(cmbOralHygiene);
            pnlPatientInfo.Controls.Add(lblSocialHistory);
            pnlPatientInfo.Controls.Add(cmbSocialHistory);
            pnlPatientInfo.Controls.Add(lblImpactedTooth);
            pnlPatientInfo.Controls.Add(cmbImpactedTooth);
            pnlPatientInfo.Controls.Add(lblTmjDysfunction);
            pnlPatientInfo.Controls.Add(cmbTmjDysfunction);
            pnlPatientInfo.Location = new Point(20, 10);
            pnlPatientInfo.Name = "pnlPatientInfo";
            pnlPatientInfo.Size = new Size(470, 700);
            pnlPatientInfo.TabIndex = 0;
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.AutoSize = true;
            lblInfoTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblInfoTitle.Location = new Point(20, 15);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Size = new Size(204, 25);
            lblInfoTitle.TabIndex = 0;
            lblInfoTitle.Text = "Hasta ve Klinik Bilgiler";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(20, 63);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(33, 19);
            lblFirstName.TabIndex = 1;
            lblFirstName.Text = "Ad :";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(180, 60);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(260, 25);
            txtFirstName.TabIndex = 2;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(20, 105);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(53, 19);
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Soyad :";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(180, 102);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(260, 25);
            txtLastName.TabIndex = 4;
            // 
            // lblNationalId
            // 
            lblNationalId.AutoSize = true;
            lblNationalId.Location = new Point(20, 147);
            lblNationalId.Name = "lblNationalId";
            lblNationalId.Size = new Size(31, 19);
            lblNationalId.TabIndex = 5;
            lblNationalId.Text = "TC :";
            // 
            // txtNationalId
            // 
            txtNationalId.Location = new Point(180, 144);
            txtNationalId.MaxLength = 11;
            txtNationalId.Name = "txtNationalId";
            txtNationalId.Size = new Size(260, 25);
            txtNationalId.TabIndex = 6;
            txtNationalId.KeyPress += OnlyDigits_KeyPress;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(20, 189);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(64, 19);
            lblGender.TabIndex = 7;
            lblGender.Text = "Cinsiyet :";
            // 
            // cmbGender
            // 
            cmbGender.Items.AddRange(new object[] { "Kadın", "Erkek" });
            cmbGender.Location = new Point(180, 186);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(260, 25);
            cmbGender.TabIndex = 8;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(20, 231);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(36, 19);
            lblAge.TabIndex = 9;
            lblAge.Text = "Yaş :";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(180, 228);
            txtAge.MaxLength = 3;
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(260, 25);
            txtAge.TabIndex = 10;
            txtAge.KeyPress += OnlyDigits_KeyPress;
            // 
            // lblMedicalHistory
            // 
            lblMedicalHistory.AutoSize = true;
            lblMedicalHistory.Location = new Point(20, 273);
            lblMedicalHistory.Name = "lblMedicalHistory";
            lblMedicalHistory.Size = new Size(93, 19);
            lblMedicalHistory.TabIndex = 11;
            lblMedicalHistory.Text = "Tıbbi Geçmiş :";
            // 
            // cmbMedicalHistory
            // 
            cmbMedicalHistory.Items.AddRange(new object[] { "Yok", "Diyabet", "Hipertansiyon", "Kalp Rahatsızlığı", "Diğer" });
            cmbMedicalHistory.Location = new Point(180, 270);
            cmbMedicalHistory.Name = "cmbMedicalHistory";
            cmbMedicalHistory.Size = new Size(260, 25);
            cmbMedicalHistory.TabIndex = 12;
            // 
            // lblAllergy
            // 
            lblAllergy.AutoSize = true;
            lblAllergy.Location = new Point(20, 315);
            lblAllergy.Name = "lblAllergy";
            lblAllergy.Size = new Size(46, 19);
            lblAllergy.TabIndex = 13;
            lblAllergy.Text = "Alerji :";
            // 
            // cmbAllergy
            // 
            cmbAllergy.Items.AddRange(new object[] { "Yok", "Penisilin", "Lateks", "Metal/Akrilik", "Diğer" });
            cmbAllergy.Location = new Point(180, 312);
            cmbAllergy.Name = "cmbAllergy";
            cmbAllergy.Size = new Size(260, 25);
            cmbAllergy.TabIndex = 14;
            // 
            // lblJawClass
            // 
            lblJawClass.AutoSize = true;
            lblJawClass.Location = new Point(20, 357);
            lblJawClass.Name = "lblJawClass";
            lblJawClass.Size = new Size(79, 19);
            lblJawClass.TabIndex = 15;
            lblJawClass.Text = "Çene Sınıfı :";
            // 
            // cmbJawClass
            // 
            cmbJawClass.Items.AddRange(new object[] { "Sınıf I", "Sınıf II", "Sınıf III" });
            cmbJawClass.Location = new Point(180, 354);
            cmbJawClass.Name = "cmbJawClass";
            cmbJawClass.Size = new Size(260, 25);
            cmbJawClass.TabIndex = 16;
            // 
            // lblAnomalies
            // 
            lblAnomalies.AutoSize = true;
            lblAnomalies.Location = new Point(20, 399);
            lblAnomalies.Name = "lblAnomalies";
            lblAnomalies.Size = new Size(81, 19);
            lblAnomalies.TabIndex = 17;
            lblAnomalies.Text = "Anomaliler :";
            // 
            // cmbAnomalies
            // 
            cmbAnomalies.Items.AddRange(new object[] { "Yok", "Çapraşıklık", "Hipodonti", "Diğer" });
            cmbAnomalies.Location = new Point(180, 396);
            cmbAnomalies.Name = "cmbAnomalies";
            cmbAnomalies.Size = new Size(260, 25);
            cmbAnomalies.TabIndex = 18;
            // 
            // lblAsymmetry
            // 
            lblAsymmetry.AutoSize = true;
            lblAsymmetry.Location = new Point(20, 441);
            lblAsymmetry.Name = "lblAsymmetry";
            lblAsymmetry.Size = new Size(121, 19);
            lblAsymmetry.TabIndex = 19;
            lblAsymmetry.Text = "Asimetri Durumu :";
            // 
            // cmbAsymmetry
            // 
            cmbAsymmetry.Items.AddRange(new object[] { "Yok", "Hafif", "Belirgin" });
            cmbAsymmetry.Location = new Point(180, 438);
            cmbAsymmetry.Name = "cmbAsymmetry";
            cmbAsymmetry.Size = new Size(260, 25);
            cmbAsymmetry.TabIndex = 20;
            // 
            // lblDiastema
            // 
            lblDiastema.AutoSize = true;
            lblDiastema.Location = new Point(20, 483);
            lblDiastema.Name = "lblDiastema";
            lblDiastema.Size = new Size(128, 19);
            lblDiastema.TabIndex = 21;
            lblDiastema.Text = "Diastema/Anomali :";
            // 
            // cmbDiastema
            // 
            cmbDiastema.Items.AddRange(new object[] { "Yok", "Var" });
            cmbDiastema.Location = new Point(180, 480);
            cmbDiastema.Name = "cmbDiastema";
            cmbDiastema.Size = new Size(260, 25);
            cmbDiastema.TabIndex = 22;
            // 
            // lblOralHygiene
            // 
            lblOralHygiene.AutoSize = true;
            lblOralHygiene.Location = new Point(20, 525);
            lblOralHygiene.Name = "lblOralHygiene";
            lblOralHygiene.Size = new Size(84, 19);
            lblOralHygiene.TabIndex = 23;
            lblOralHygiene.Text = "Oral Hijyen :";
            // 
            // cmbOralHygiene
            // 
            cmbOralHygiene.Items.AddRange(new object[] { "İyi", "Orta", "Kötü" });
            cmbOralHygiene.Location = new Point(180, 522);
            cmbOralHygiene.Name = "cmbOralHygiene";
            cmbOralHygiene.Size = new Size(260, 25);
            cmbOralHygiene.TabIndex = 24;
            // 
            // lblSocialHistory
            // 
            lblSocialHistory.AutoSize = true;
            lblSocialHistory.Location = new Point(20, 567);
            lblSocialHistory.Name = "lblSocialHistory";
            lblSocialHistory.Size = new Size(115, 19);
            lblSocialHistory.TabIndex = 25;
            lblSocialHistory.Text = "Sosyal Anamnez :";
            // 
            // cmbSocialHistory
            // 
            cmbSocialHistory.Items.AddRange(new object[] { "Yok", "Sigara", "Alkol", "Her İkisi" });
            cmbSocialHistory.Location = new Point(180, 564);
            cmbSocialHistory.Name = "cmbSocialHistory";
            cmbSocialHistory.Size = new Size(260, 25);
            cmbSocialHistory.TabIndex = 26;
            // 
            // lblImpactedTooth
            // 
            lblImpactedTooth.AutoSize = true;
            lblImpactedTooth.Location = new Point(20, 609);
            lblImpactedTooth.Name = "lblImpactedTooth";
            lblImpactedTooth.Size = new Size(88, 19);
            lblImpactedTooth.TabIndex = 27;
            lblImpactedTooth.Text = "Gömülü Diş :";
            // 
            // cmbImpactedTooth
            // 
            cmbImpactedTooth.Items.AddRange(new object[] { "Yok", "Var" });
            cmbImpactedTooth.Location = new Point(180, 606);
            cmbImpactedTooth.Name = "cmbImpactedTooth";
            cmbImpactedTooth.Size = new Size(260, 25);
            cmbImpactedTooth.TabIndex = 28;
            // 
            // lblTmjDysfunction
            // 
            lblTmjDysfunction.AutoSize = true;
            lblTmjDysfunction.Location = new Point(20, 651);
            lblTmjDysfunction.Name = "lblTmjDysfunction";
            lblTmjDysfunction.Size = new Size(143, 19);
            lblTmjDysfunction.TabIndex = 29;
            lblTmjDysfunction.Text = "TME Disfonksiyonları :";
            // 
            // cmbTmjDysfunction
            // 
            cmbTmjDysfunction.Items.AddRange(new object[] { "Yok", "Klik Sesi", "Ağrı", "Kısıtlılık" });
            cmbTmjDysfunction.Location = new Point(180, 648);
            cmbTmjDysfunction.Name = "cmbTmjDysfunction";
            cmbTmjDysfunction.Size = new Size(260, 25);
            cmbTmjDysfunction.TabIndex = 30;
            // 
            // pnlSummary
            // 
            pnlSummary.Controls.Add(lblNotes);
            pnlSummary.Controls.Add(txtNotes);
            pnlSummary.Controls.Add(btnSaveAndShow);
            pnlSummary.Controls.Add(lblTreatment);
            pnlSummary.Controls.Add(txtTreatmentResult);
            pnlSummary.Location = new Point(510, 10);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(430, 700);
            pnlSummary.TabIndex = 1;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblNotes.Location = new Point(20, 15);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(236, 25);
            lblNotes.TabIndex = 0;
            lblNotes.Text = "Klinik Notlar / Hasta Özeti";
            // 
            // txtNotes
            // 
            txtNotes.BorderStyle = BorderStyle.FixedSingle;
            txtNotes.Location = new Point(20, 60);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.PlaceholderText = "Hasta ile ilgili notlarınızı buraya yazabilirsiniz...";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(390, 339);
            txtNotes.TabIndex = 1;
            // 
            // btnSaveAndShow
            // 
            btnSaveAndShow.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSaveAndShow.Location = new Point(20, 405);
            btnSaveAndShow.Name = "btnSaveAndShow";
            btnSaveAndShow.Size = new Size(390, 55);
            btnSaveAndShow.TabIndex = 2;
            btnSaveAndShow.Text = "Kaydet ve Sonucu Gör";
            btnSaveAndShow.Click += btnSaveAndShow_Click;
            // 
            // lblTreatment
            // 
            lblTreatment.AutoSize = true;
            lblTreatment.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTreatment.Location = new Point(20, 463);
            lblTreatment.Name = "lblTreatment";
            lblTreatment.Size = new Size(62, 20);
            lblTreatment.TabIndex = 3;
            lblTreatment.Text = "Tedavi :";
            // 
            // txtTreatmentResult
            // 
            txtTreatmentResult.BorderStyle = BorderStyle.FixedSingle;
            txtTreatmentResult.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtTreatmentResult.Location = new Point(20, 486);
            txtTreatmentResult.Multiline = true;
            txtTreatmentResult.Name = "txtTreatmentResult";
            txtTreatmentResult.ReadOnly = true;
            txtTreatmentResult.Size = new Size(390, 159);
            txtTreatmentResult.TabIndex = 4;
            txtTreatmentResult.TextAlign = HorizontalAlignment.Center;
            // 
            // ucNewPatient
            // 
            AutoScroll = true;
            Controls.Add(pnlPatientInfo);
            Controls.Add(pnlSummary);
            Font = new Font("Segoe UI", 10F);
            Name = "ucNewPatient";
            Size = new Size(963, 660);
            pnlPatientInfo.ResumeLayout(false);
            pnlPatientInfo.PerformLayout();
            pnlSummary.ResumeLayout(false);
            pnlSummary.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPatientInfo;
        private Label lblInfoTitle;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblNationalId;
        private TextBox txtNationalId;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblAge;
        private TextBox txtAge;
        private Label lblMedicalHistory;
        private ComboBox cmbMedicalHistory;
        private Label lblAllergy;
        private ComboBox cmbAllergy;
        private Label lblJawClass;
        private ComboBox cmbJawClass;
        private Label lblAnomalies;
        private ComboBox cmbAnomalies;
        private Label lblAsymmetry;
        private ComboBox cmbAsymmetry;
        private Label lblDiastema;
        private ComboBox cmbDiastema;
        private Label lblOralHygiene;
        private ComboBox cmbOralHygiene;
        private Label lblSocialHistory;
        private ComboBox cmbSocialHistory;
        private Label lblImpactedTooth;
        private ComboBox cmbImpactedTooth;
        private Label lblTmjDysfunction;
        private ComboBox cmbTmjDysfunction;
        private Panel pnlSummary;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnSaveAndShow;
        private Label lblTreatment;
        private TextBox txtTreatmentResult;
    }
}
