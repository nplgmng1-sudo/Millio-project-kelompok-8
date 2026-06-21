namespace Millio.Views.Admin
{
    partial class FormTambahEditUser
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtUsername = new System.Windows.Forms.TextBox();
            txtNama = new System.Windows.Forms.TextBox();
            txtPassword = new System.Windows.Forms.TextBox();
            cmbRole = new System.Windows.Forms.ComboBox();
            txtTelp = new System.Windows.Forms.TextBox();
            btnSimpan = new System.Windows.Forms.Button();
            lblUsername = new System.Windows.Forms.Label();
            lblNama = new System.Windows.Forms.Label();
            lblPassword = new System.Windows.Forms.Label();
            lblRole = new System.Windows.Forms.Label();
            lblTelp = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new System.Drawing.Point(140, 40);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(256, 23);
            txtUsername.MaxLength = 50;
            txtUsername.TabIndex = 1;
            // 
            // txtNama
            // 
            txtNama.Location = new System.Drawing.Point(140, 74);
            txtNama.Name = "txtNama";
            txtNama.Size = new System.Drawing.Size(256, 23);
            txtNama.MaxLength = 50;
            txtNama.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new System.Drawing.Point(140, 109);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(256, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] { "Admin", "Operator" });
            cmbRole.Location = new System.Drawing.Point(140, 143);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new System.Drawing.Size(256, 23);
            cmbRole.TabIndex = 4;
            // 
            // txtTelp
            // 
            txtTelp.Location = new System.Drawing.Point(140, 178);
            txtTelp.Name = "txtTelp";
            txtTelp.Size = new System.Drawing.Size(256, 23);
            txtTelp.MaxLength = 15;
            txtTelp.TabIndex = 5;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = System.Drawing.Color.SteelBlue;
            btnSimpan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            btnSimpan.ForeColor = System.Drawing.Color.White;
            btnSimpan.Location = new System.Drawing.Point(279, 220);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new System.Drawing.Size(117, 40);
            btnSimpan.TabIndex = 6;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += BtnSimpan_Click;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new System.Drawing.Point(18, 43);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(60, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new System.Drawing.Point(18, 78);
            lblNama.Name = "lblNama";
            lblNama.Size = new System.Drawing.Size(87, 15);
            lblNama.TabIndex = 0;
            lblNama.Text = "Nama Lengkap";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(18, 112);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(57, 15);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Password";
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new System.Drawing.Point(18, 147);
            lblRole.Name = "lblRole";
            lblRole.Size = new System.Drawing.Size(30, 15);
            lblRole.TabIndex = 0;
            lblRole.Text = "Role";
            // 
            // lblTelp
            // 
            lblTelp.AutoSize = true;
            lblTelp.Location = new System.Drawing.Point(18, 182);
            lblTelp.Name = "lblTelp";
            lblTelp.Size = new System.Drawing.Size(51, 15);
            lblTelp.TabIndex = 0;
            lblTelp.Text = "No. Telp";
            // 
            // FormTambahEditUser
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(420, 285);
            Controls.Add(btnSimpan);
            Controls.Add(txtTelp);
            Controls.Add(lblTelp);
            Controls.Add(cmbRole);
            Controls.Add(lblRole);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtNama);
            Controls.Add(lblNama);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormTambahEditUser";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Tambah User";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.TextBox txtTelp;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblTelp;
    }
}
