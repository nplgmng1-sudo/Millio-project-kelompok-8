namespace Millio.Views.Admin
{
    partial class FormKelolaUser
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnResetPassword;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            dgvUsers = new System.Windows.Forms.DataGridView();
            btnTambah = new System.Windows.Forms.Button();
            btnEdit = new System.Windows.Forms.Button();
            btnHapus = new System.Windows.Forms.Button();
            btnResetPassword = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(111, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Kelola User";
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.Location = new System.Drawing.Point(20, 117);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new System.Drawing.Size(1160, 520);
            dgvUsers.TabIndex = 1;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = System.Drawing.Color.DarkGreen;
            btnTambah.ForeColor = System.Drawing.Color.White;
            btnTambah.Location = new System.Drawing.Point(20, 60);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new System.Drawing.Size(150, 40);
            btnTambah.TabIndex = 2;
            btnTambah.Text = "Tambah User";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += BtnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new System.Drawing.Point(237, 60);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new System.Drawing.Size(132, 40);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit User";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new System.Drawing.Point(394, 60);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new System.Drawing.Size(119, 40);
            btnHapus.TabIndex = 4;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += BtnHapus_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.Location = new System.Drawing.Point(532, 60);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new System.Drawing.Size(126, 40);
            btnResetPassword.TabIndex = 5;
            btnResetPassword.Text = "Reset Password";
            btnResetPassword.UseVisualStyleBackColor = true;
            btnResetPassword.Click += BtnResetPassword_Click;
            // 
            // FormKelolaUser
            // 
            ClientSize = new System.Drawing.Size(1200, 650);
            Controls.Add(lblTitle);
            Controls.Add(dgvUsers);
            Controls.Add(btnTambah);
            Controls.Add(btnEdit);
            Controls.Add(btnHapus);
            Controls.Add(btnResetPassword);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormKelolaUser";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Kelola User";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
