namespace SafeA
{
    partial class ucSearchPatient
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
            pnlFilter = new Panel();
            lblSearchId = new Label();
            txtSearchId = new TextBox();
            lblSearchLastName = new Label();
            txtSearchLastName = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            btnSearch = new Button();
            btnListAll = new Button();
            dgvPatients = new DataGridView();
            pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
            SuspendLayout();
            // 
            // pnlFilter
            // 
            pnlFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilter.Controls.Add(lblSearchId);
            pnlFilter.Controls.Add(txtSearchId);
            pnlFilter.Controls.Add(lblSearchLastName);
            pnlFilter.Controls.Add(txtSearchLastName);
            pnlFilter.Controls.Add(lblStatus);
            pnlFilter.Controls.Add(cmbStatus);
            pnlFilter.Controls.Add(btnSearch);
            pnlFilter.Controls.Add(btnListAll);
            pnlFilter.Location = new Point(20, 10);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(940, 100);
            // 
            // lblSearchId
            // 
            lblSearchId.AutoSize = true;
            lblSearchId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSearchId.Location = new Point(20, 15);
            lblSearchId.Name = "lblSearchId";
            lblSearchId.Text = "TC";
            // 
            // txtSearchId
            // 
            txtSearchId.BorderStyle = BorderStyle.FixedSingle;
            txtSearchId.Location = new Point(20, 45);
            txtSearchId.MaxLength = 11;
            txtSearchId.Name = "txtSearchId";
            txtSearchId.Size = new Size(190, 25);
            // 
            // lblSearchLastName
            // 
            lblSearchLastName.AutoSize = true;
            lblSearchLastName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSearchLastName.Location = new Point(230, 15);
            lblSearchLastName.Name = "lblSearchLastName";
            lblSearchLastName.Text = "Soyad";
            // 
            // txtSearchLastName
            // 
            txtSearchLastName.BorderStyle = BorderStyle.FixedSingle;
            txtSearchLastName.Location = new Point(230, 45);
            txtSearchLastName.Name = "txtSearchLastName";
            txtSearchLastName.Size = new Size(190, 25);
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.Location = new Point(440, 15);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Durum";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Items.AddRange(new object[] { "Tümü", "Planlama Aşamasında", "Tedavide", "Tamamlandı" });
            cmbStatus.Location = new Point(440, 45);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(190, 25);
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.Location = new Point(650, 38);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 38);
            btnSearch.Text = "Bul";
            btnSearch.Click += btnSearch_Click;
            // 
            // btnListAll
            // 
            btnListAll.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnListAll.Location = new Point(760, 38);
            btnListAll.Name = "btnListAll";
            btnListAll.Size = new Size(160, 38);
            btnListAll.Text = "Tüm Hastaları Listele";
            btnListAll.Click += btnListAll_Click;
            // 
            // dgvPatients
            // 
            dgvPatients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPatients.Location = new Point(20, 125);
            dgvPatients.Name = "dgvPatients";
            dgvPatients.Size = new Size(940, 515);
            // 
            // ucSearchPatient
            // 
            Controls.Add(pnlFilter);
            Controls.Add(dgvPatients);
            Font = new Font("Segoe UI", 10F);
            Name = "ucSearchPatient";
            Size = new Size(980, 660);
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFilter;
        private Label lblSearchId;
        private TextBox txtSearchId;
        private Label lblSearchLastName;
        private TextBox txtSearchLastName;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Button btnSearch;
        private Button btnListAll;
        private DataGridView dgvPatients;
    }
}
