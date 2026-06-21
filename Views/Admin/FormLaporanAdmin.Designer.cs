namespace Millio.Views.Admin
{
    partial class FormLaporanAdmin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.DataGridView dgvLaporan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblInfo = new System.Windows.Forms.Label();
            btnEdit = new System.Windows.Forms.Button();
            btnHapus = new System.Windows.Forms.Button();
            dgvLaporan = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvLaporan).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(336, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Laporan Transaksi";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblInfo.Location = new System.Drawing.Point(20, 45);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new System.Drawing.Size(0, 20);
            lblInfo.TabIndex = 1;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = System.Drawing.Color.SteelBlue;
            btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEdit.ForeColor = System.Drawing.Color.White;
            btnEdit.Location = new System.Drawing.Point(20, 75);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new System.Drawing.Size(100, 32);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = System.Drawing.Color.IndianRed;
            btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnHapus.ForeColor = System.Drawing.Color.White;
            btnHapus.Location = new System.Drawing.Point(127, 75);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new System.Drawing.Size(100, 32);
            btnHapus.TabIndex = 4;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += BtnHapus_Click;
            // 
            // dgvLaporan
            // 
            dgvLaporan.AllowUserToAddRows = false;
            dgvLaporan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvLaporan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvLaporan.Location = new System.Drawing.Point(20, 115);
            dgvLaporan.Name = "dgvLaporan";
            dgvLaporan.ReadOnly = true;
            dgvLaporan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvLaporan.Size = new System.Drawing.Size(1160, 520);
            dgvLaporan.TabIndex = 2;
            // 
            // FormLaporanAdmin
            // 
            ClientSize = new System.Drawing.Size(1200, 650);
            Controls.Add(lblTitle);
            Controls.Add(lblInfo);
            Controls.Add(btnEdit);
            Controls.Add(btnHapus);
            Controls.Add(dgvLaporan);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLaporanAdmin";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Laporan Transaksi";
            ((System.ComponentModel.ISupportInitialize)dgvLaporan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
