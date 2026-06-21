namespace Millio.Views.Operator
{
    partial class FormLaporanOperator
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblInfo = new System.Windows.Forms.Label();
            btnEdit = new System.Windows.Forms.Button();
            btnHapus = new System.Windows.Forms.Button();

            dgvRiwayat = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvRiwayat).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(23, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(252, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Laporan & Riwayat Transaksi";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblInfo.Location = new System.Drawing.Point(23, 45);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new System.Drawing.Size(305, 20);
            lblInfo.TabIndex = 1;
            lblInfo.Text = "Total Transaksi: 0 | Total Pendapatan: Rp 0";
            // 
            // btnEdit
            // 
            btnEdit.BackColor = System.Drawing.Color.SteelBlue;
            btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEdit.ForeColor = System.Drawing.Color.White;
            btnEdit.Location = new System.Drawing.Point(23, 75);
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
            btnHapus.Location = new System.Drawing.Point(130, 75);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new System.Drawing.Size(100, 32);
            btnHapus.TabIndex = 4;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += BtnHapus_Click;

            // 
            // dgvRiwayat
            // 
            dgvRiwayat.AllowUserToAddRows = false;
            dgvRiwayat.AllowUserToDeleteRows = false;
            dgvRiwayat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvRiwayat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvRiwayat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRiwayat.Location = new System.Drawing.Point(23, 115);
            dgvRiwayat.Name = "dgvRiwayat";
            dgvRiwayat.ReadOnly = true;
            dgvRiwayat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvRiwayat.Size = new System.Drawing.Size(1154, 520);
            dgvRiwayat.TabIndex = 2;
            // 
            // FormLaporanOperator
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 650);
            Controls.Add(lblTitle);
            Controls.Add(lblInfo);
            Controls.Add(btnEdit);
            Controls.Add(btnHapus);
            Controls.Add(dgvRiwayat);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLaporanOperator";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Laporan & Riwayat Transaksi";
            ((System.ComponentModel.ISupportInitialize)dgvRiwayat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.DataGridView dgvRiwayat;
    }
}
