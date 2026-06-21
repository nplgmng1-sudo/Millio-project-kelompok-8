namespace Millio.Views.Operator
{
    partial class FormInputTransaksi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblKomoditas = new System.Windows.Forms.Label();
            lblPelanggan = new System.Windows.Forms.Label();
            lblMesin = new System.Windows.Forms.Label();
            lblBeratLabel = new System.Windows.Forms.Label();
            lblKeteranganLabel = new System.Windows.Forms.Label();
            cmbKomoditas = new System.Windows.Forms.ComboBox();
            cmbPelanggan = new System.Windows.Forms.ComboBox();
            cmbMesin = new System.Windows.Forms.ComboBox();
            txtBerat = new System.Windows.Forms.TextBox();
            txtKeterangan = new System.Windows.Forms.TextBox();
            lblHargaPasar = new System.Windows.Forms.Label();
            lblBiayaGiling = new System.Windows.Forms.Label();
            lblTotalBiaya = new System.Windows.Forms.Label();
            btnSimpan = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 17);
            lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(271, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Input Transaksi Penggilingan";
            // 
            // lblKomoditas
            // 
            lblKomoditas.AutoSize = true;
            lblKomoditas.Location = new System.Drawing.Point(23, 67);
            lblKomoditas.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblKomoditas.Name = "lblKomoditas";
            lblKomoditas.Size = new System.Drawing.Size(67, 15);
            lblKomoditas.TabIndex = 1;
            lblKomoditas.Text = "Komoditas:";
            // 
            // lblPelanggan
            // 
            lblPelanggan.AutoSize = true;
            lblPelanggan.Location = new System.Drawing.Point(23, 113);
            lblPelanggan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblPelanggan.Name = "lblPelanggan";
            lblPelanggan.Size = new System.Drawing.Size(66, 15);
            lblPelanggan.TabIndex = 3;
            lblPelanggan.Text = "Pelanggan:";
            // 
            // lblMesin
            // 
            lblMesin.AutoSize = true;
            lblMesin.Location = new System.Drawing.Point(23, 159);
            lblMesin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblMesin.Name = "lblMesin";
            lblMesin.Size = new System.Drawing.Size(42, 15);
            lblMesin.TabIndex = 5;
            lblMesin.Text = "Mesin:";
            // 
            // lblBeratLabel
            // 
            lblBeratLabel.AutoSize = true;
            lblBeratLabel.Location = new System.Drawing.Point(23, 205);
            lblBeratLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblBeratLabel.Name = "lblBeratLabel";
            lblBeratLabel.Size = new System.Drawing.Size(62, 15);
            lblBeratLabel.TabIndex = 7;
            lblBeratLabel.Text = "Berat (Kg):";
            // 
            // lblKeteranganLabel
            // 
            lblKeteranganLabel.AutoSize = true;
            lblKeteranganLabel.Location = new System.Drawing.Point(23, 373);
            lblKeteranganLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblKeteranganLabel.Name = "lblKeteranganLabel";
            lblKeteranganLabel.Size = new System.Drawing.Size(70, 15);
            lblKeteranganLabel.TabIndex = 12;
            lblKeteranganLabel.Text = "Keterangan:";
            // 
            // cmbKomoditas
            // 
            cmbKomoditas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbKomoditas.FormattingEnabled = true;
            cmbKomoditas.Location = new System.Drawing.Point(198, 63);
            cmbKomoditas.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbKomoditas.Name = "cmbKomoditas";
            cmbKomoditas.Size = new System.Drawing.Size(349, 23);
            cmbKomoditas.TabIndex = 2;
            cmbKomoditas.SelectedIndexChanged += cmbKomoditas_SelectedIndexChanged;
            // 
            // cmbPelanggan
            // 
            cmbPelanggan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPelanggan.FormattingEnabled = true;
            cmbPelanggan.Location = new System.Drawing.Point(198, 110);
            cmbPelanggan.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbPelanggan.Name = "cmbPelanggan";
            cmbPelanggan.Size = new System.Drawing.Size(349, 23);
            cmbPelanggan.TabIndex = 4;
            // 
            // cmbMesin
            // 
            cmbMesin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMesin.FormattingEnabled = true;
            cmbMesin.Location = new System.Drawing.Point(198, 156);
            cmbMesin.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            cmbMesin.Name = "cmbMesin";
            cmbMesin.Size = new System.Drawing.Size(349, 23);
            cmbMesin.TabIndex = 6;
            // 
            // txtBerat
            // 
            txtBerat.Location = new System.Drawing.Point(198, 202);
            txtBerat.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtBerat.Name = "txtBerat";
            txtBerat.Size = new System.Drawing.Size(349, 23);
            txtBerat.TabIndex = 8;
            txtBerat.TextChanged += txtBerat_TextChanged;
            // 
            // txtKeterangan
            // 
            txtKeterangan.Location = new System.Drawing.Point(198, 369);
            txtKeterangan.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtKeterangan.Multiline = true;
            txtKeterangan.Name = "txtKeterangan";
            txtKeterangan.Size = new System.Drawing.Size(349, 41);
            txtKeterangan.TabIndex = 13;
            // 
            // lblHargaPasar
            // 
            lblHargaPasar.AutoSize = true;
            lblHargaPasar.Location = new System.Drawing.Point(23, 248);
            lblHargaPasar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblHargaPasar.Name = "lblHargaPasar";
            lblHargaPasar.Size = new System.Drawing.Size(81, 15);
            lblHargaPasar.TabIndex = 9;
            lblHargaPasar.Text = "Harga Pasar: -";
            // 
            // lblBiayaGiling
            // 
            lblBiayaGiling.AutoSize = true;
            lblBiayaGiling.Location = new System.Drawing.Point(23, 285);
            lblBiayaGiling.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblBiayaGiling.Name = "lblBiayaGiling";
            lblBiayaGiling.Size = new System.Drawing.Size(99, 15);
            lblBiayaGiling.TabIndex = 10;
            lblBiayaGiling.Text = "Biaya Giling/Kg: -";
            // 
            // lblTotalBiaya
            // 
            lblTotalBiaya.AutoSize = true;
            lblTotalBiaya.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTotalBiaya.ForeColor = System.Drawing.Color.DarkRed;
            lblTotalBiaya.Location = new System.Drawing.Point(21, 323);
            lblTotalBiaya.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTotalBiaya.Name = "lblTotalBiaya";
            lblTotalBiaya.Size = new System.Drawing.Size(177, 25);
            lblTotalBiaya.TabIndex = 11;
            lblTotalBiaya.Text = "TOTAL BIAYA: Rp 0";
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = System.Drawing.Color.DarkGreen;
            btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSimpan.ForeColor = System.Drawing.Color.White;
            btnSimpan.Location = new System.Drawing.Point(198, 438);
            btnSimpan.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new System.Drawing.Size(350, 38);
            btnSimpan.TabIndex = 14;
            btnSimpan.Text = "Simpan Transaksi";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += BtnSimpan_Click;
            // 
            // FormInputTransaksi
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1050, 635);
            Controls.Add(lblTitle);
            Controls.Add(lblKomoditas);
            Controls.Add(cmbKomoditas);
            Controls.Add(lblPelanggan);
            Controls.Add(cmbPelanggan);
            Controls.Add(lblMesin);
            Controls.Add(cmbMesin);
            Controls.Add(lblBeratLabel);
            Controls.Add(txtBerat);
            Controls.Add(lblHargaPasar);
            Controls.Add(lblBiayaGiling);
            Controls.Add(lblTotalBiaya);
            Controls.Add(lblKeteranganLabel);
            Controls.Add(txtKeterangan);
            Controls.Add(btnSimpan);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "FormInputTransaksi";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Input Transaksi Penggilingan";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblKomoditas;
        private System.Windows.Forms.ComboBox cmbKomoditas;
        private System.Windows.Forms.Label lblPelanggan;
        private System.Windows.Forms.ComboBox cmbPelanggan;
        private System.Windows.Forms.Label lblMesin;
        private System.Windows.Forms.ComboBox cmbMesin;
        private System.Windows.Forms.Label lblBeratLabel;
        private System.Windows.Forms.TextBox txtBerat;
        private System.Windows.Forms.Label lblHargaPasar;
        private System.Windows.Forms.Label lblBiayaGiling;
        private System.Windows.Forms.Label lblTotalBiaya;
        private System.Windows.Forms.Label lblKeteranganLabel;
        private System.Windows.Forms.TextBox txtKeterangan;
        private System.Windows.Forms.Button btnSimpan;
    }
}
