namespace Millio.Views.Operator
{
    partial class FormKelolaMesin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblNama = new System.Windows.Forms.Label();
            lblKapasitas = new System.Windows.Forms.Label();
            lblStatus = new System.Windows.Forms.Label();
            txtNama = new System.Windows.Forms.TextBox();
            txtKapasitas = new System.Windows.Forms.TextBox();
            cmbStatus = new System.Windows.Forms.ComboBox();
            btnTambah = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnHapus = new System.Windows.Forms.Button();
            dgvMesin = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvMesin).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(23, 17);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(182, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kelola Mesin Giling";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new System.Drawing.Point(23, 63);
            lblNama.Name = "lblNama";
            lblNama.Size = new System.Drawing.Size(77, 15);
            lblNama.TabIndex = 1;
            lblNama.Text = "Nama Mesin:";
            // 
            // lblKapasitas
            // 
            lblKapasitas.AutoSize = true;
            lblKapasitas.Location = new System.Drawing.Point(23, 104);
            lblKapasitas.Name = "lblKapasitas";
            lblKapasitas.Size = new System.Drawing.Size(93, 15);
            lblKapasitas.TabIndex = 3;
            lblKapasitas.Text = "Kapasitas (Kg):";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(23, 145);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(42, 15);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status:";
            // 
            // txtNama
            // 
            txtNama.Location = new System.Drawing.Point(152, 60);
            txtNama.Name = "txtNama";
            txtNama.Size = new System.Drawing.Size(291, 23);
            txtNama.MaxLength = 50;
            txtNama.TabIndex = 2;
            // 
            // txtKapasitas
            // 
            txtKapasitas.Location = new System.Drawing.Point(152, 100);
            txtKapasitas.Name = "txtKapasitas";
            txtKapasitas.Size = new System.Drawing.Size(291, 23);
            txtKapasitas.TabIndex = 4;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Aktif", "Perawatan", "Rusak" });
            cmbStatus.Location = new System.Drawing.Point(152, 141);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new System.Drawing.Size(291, 23);
            cmbStatus.TabIndex = 6;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = System.Drawing.Color.DarkGreen;
            btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnTambah.ForeColor = System.Drawing.Color.White;
            btnTambah.Location = new System.Drawing.Point(152, 185);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new System.Drawing.Size(128, 40);
            btnTambah.TabIndex = 7;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += BtnTambah_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdate.Location = new System.Drawing.Point(286, 185);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(128, 40);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += BtnUpdate_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = System.Drawing.Color.IndianRed;
            btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnHapus.ForeColor = System.Drawing.Color.White;
            btnHapus.Location = new System.Drawing.Point(420, 185);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new System.Drawing.Size(128, 40);
            btnHapus.TabIndex = 9;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += BtnHapus_Click;
            // 
            // dgvMesin
            // 
            dgvMesin.AllowUserToAddRows = false;
            dgvMesin.AllowUserToDeleteRows = false;
            dgvMesin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvMesin.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvMesin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMesin.Location = new System.Drawing.Point(23, 240);
            dgvMesin.Name = "dgvMesin";
            dgvMesin.ReadOnly = true;
            dgvMesin.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvMesin.Size = new System.Drawing.Size(935, 370);
            dgvMesin.TabIndex = 10;
            dgvMesin.SelectionChanged += dgvMesin_SelectionChanged;
            // 
            // FormKelolaMesin
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(980, 630);
            Controls.Add(lblTitle);
            Controls.Add(lblNama);
            Controls.Add(txtNama);
            Controls.Add(lblKapasitas);
            Controls.Add(txtKapasitas);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(btnTambah);
            Controls.Add(btnUpdate);
            Controls.Add(btnHapus);
            Controls.Add(dgvMesin);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormKelolaMesin";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Kelola Mesin Giling";
            ((System.ComponentModel.ISupportInitialize)dgvMesin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Label lblKapasitas;
        private System.Windows.Forms.TextBox txtKapasitas;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.DataGridView dgvMesin;
    }
}
