namespace Millio.Views.Operator
{
    partial class FormEditTransaksi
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
            lblKomoditas = new System.Windows.Forms.Label();
            cmbKomoditas = new System.Windows.Forms.ComboBox();
            lblPelanggan = new System.Windows.Forms.Label();
            cmbPelanggan = new System.Windows.Forms.ComboBox();
            lblMesin = new System.Windows.Forms.Label();
            cmbMesin = new System.Windows.Forms.ComboBox();
            lblBerat = new System.Windows.Forms.Label();
            txtBerat = new System.Windows.Forms.TextBox();
            lblKeterangan = new System.Windows.Forms.Label();
            txtKeterangan = new System.Windows.Forms.TextBox();
            lblTotalBiaya = new System.Windows.Forms.Label();
            btnSimpan = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(150, 25);
            lblTitle.Text = "Edit Transaksi";
            // 
            // lblKomoditas
            // 
            lblKomoditas.AutoSize = true;
            lblKomoditas.Location = new System.Drawing.Point(20, 60);
            lblKomoditas.Text = "Komoditas:";
            // 
            // cmbKomoditas
            // 
            cmbKomoditas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbKomoditas.Location = new System.Drawing.Point(120, 57);
            cmbKomoditas.Size = new System.Drawing.Size(280, 23);
            cmbKomoditas.SelectedIndexChanged += cmbKomoditas_SelectedIndexChanged;
            // 
            // lblPelanggan
            // 
            lblPelanggan.AutoSize = true;
            lblPelanggan.Location = new System.Drawing.Point(20, 95);
            lblPelanggan.Text = "Pelanggan:";
            // 
            // cmbPelanggan
            // 
            cmbPelanggan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPelanggan.Location = new System.Drawing.Point(120, 92);
            cmbPelanggan.Size = new System.Drawing.Size(280, 23);
            // 
            // lblMesin
            // 
            lblMesin.AutoSize = true;
            lblMesin.Location = new System.Drawing.Point(20, 130);
            lblMesin.Text = "Mesin:";
            // 
            // cmbMesin
            // 
            cmbMesin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbMesin.Location = new System.Drawing.Point(120, 127);
            cmbMesin.Size = new System.Drawing.Size(280, 23);
            // 
            // lblBerat
            // 
            lblBerat.AutoSize = true;
            lblBerat.Location = new System.Drawing.Point(20, 165);
            lblBerat.Text = "Berat (Kg):";
            // 
            // txtBerat
            // 
            txtBerat.Location = new System.Drawing.Point(120, 162);
            txtBerat.Size = new System.Drawing.Size(280, 23);
            txtBerat.TextChanged += txtBerat_TextChanged;
            // 
            // lblKeterangan
            // 
            lblKeterangan.AutoSize = true;
            lblKeterangan.Location = new System.Drawing.Point(20, 200);
            lblKeterangan.Text = "Keterangan:";
            // 
            // txtKeterangan
            // 
            txtKeterangan.Location = new System.Drawing.Point(120, 197);
            txtKeterangan.Size = new System.Drawing.Size(280, 23);
            // 
            // lblTotalBiaya
            // 
            lblTotalBiaya.AutoSize = true;
            lblTotalBiaya.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblTotalBiaya.Location = new System.Drawing.Point(20, 240);
            lblTotalBiaya.Text = "Total: Rp 0";
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSimpan.ForeColor = System.Drawing.Color.White;
            btnSimpan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSimpan.Location = new System.Drawing.Point(270, 275);
            btnSimpan.Size = new System.Drawing.Size(130, 35);
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += BtnSimpan_Click;
            // 
            // FormEditTransaksi
            // 
            ClientSize = new System.Drawing.Size(420, 330);
            Controls.Add(lblTitle);
            Controls.Add(lblKomoditas);
            Controls.Add(cmbKomoditas);
            Controls.Add(lblPelanggan);
            Controls.Add(cmbPelanggan);
            Controls.Add(lblMesin);
            Controls.Add(cmbMesin);
            Controls.Add(lblBerat);
            Controls.Add(txtBerat);
            Controls.Add(lblKeterangan);
            Controls.Add(txtKeterangan);
            Controls.Add(lblTotalBiaya);
            Controls.Add(btnSimpan);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEditTransaksi";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Edit Transaksi";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblKomoditas;
        private System.Windows.Forms.ComboBox cmbKomoditas;
        private System.Windows.Forms.Label lblPelanggan;
        private System.Windows.Forms.ComboBox cmbPelanggan;
        private System.Windows.Forms.Label lblMesin;
        private System.Windows.Forms.ComboBox cmbMesin;
        private System.Windows.Forms.Label lblBerat;
        private System.Windows.Forms.TextBox txtBerat;
        private System.Windows.Forms.Label lblKeterangan;
        private System.Windows.Forms.TextBox txtKeterangan;
        private System.Windows.Forms.Label lblTotalBiaya;
        private System.Windows.Forms.Button btnSimpan;
    }
}
