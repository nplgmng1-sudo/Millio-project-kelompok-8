namespace Millio.Views.Operator
{
    partial class FormLihatHarga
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
            dgvHarga = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHarga).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(23, 17);
            lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(334, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Harga Pasar dan Biaya Giling Terkini";
            // 
            // dgvHarga
            // 
            dgvHarga.AllowUserToAddRows = false;
            dgvHarga.AllowUserToDeleteRows = false;
            dgvHarga.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvHarga.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvHarga.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHarga.Location = new System.Drawing.Point(23, 58);
            dgvHarga.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            dgvHarga.Name = "dgvHarga";
            dgvHarga.ReadOnly = true;
            dgvHarga.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvHarga.Size = new System.Drawing.Size(1154, 580);
            dgvHarga.TabIndex = 1;
            // 
            // FormLihatHarga
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 650);
            Controls.Add(lblTitle);
            Controls.Add(dgvHarga);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "FormLihatHarga";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Harga Pasar & Biaya Giling Terkini";
            ((System.ComponentModel.ISupportInitialize)dgvHarga).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvHarga;
    }
}
