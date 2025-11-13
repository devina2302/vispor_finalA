namespace FinalVispro
{
    partial class frmCekTransaksi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label15 = new System.Windows.Forms.Label();
            this.groupBoxCektransaksi = new System.Windows.Forms.GroupBox();
            this.btnCari = new System.Windows.Forms.Button();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.dtpSampai = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.dtpDari = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvTransaksi = new System.Windows.Forms.DataGridView();
            this.Tanggal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Kategori = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tipe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Jumlah = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBoxCektransaksi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransaksi)).BeginInit();
            this.SuspendLayout();
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(12, 9);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(210, 37);
            this.label15.TabIndex = 40;
            this.label15.Text = "Cek Transaksi";
            // 
            // groupBoxCektransaksi
            // 
            this.groupBoxCektransaksi.Controls.Add(this.btnCari);
            this.groupBoxCektransaksi.Controls.Add(this.cmbKategori);
            this.groupBoxCektransaksi.Controls.Add(this.label12);
            this.groupBoxCektransaksi.Controls.Add(this.label17);
            this.groupBoxCektransaksi.Controls.Add(this.label16);
            this.groupBoxCektransaksi.Controls.Add(this.dtpSampai);
            this.groupBoxCektransaksi.Controls.Add(this.label9);
            this.groupBoxCektransaksi.Controls.Add(this.label10);
            this.groupBoxCektransaksi.Controls.Add(this.label11);
            this.groupBoxCektransaksi.Controls.Add(this.dtpDari);
            this.groupBoxCektransaksi.Location = new System.Drawing.Point(19, 37);
            this.groupBoxCektransaksi.Name = "groupBoxCektransaksi";
            this.groupBoxCektransaksi.Size = new System.Drawing.Size(615, 225);
            this.groupBoxCektransaksi.TabIndex = 39;
            this.groupBoxCektransaksi.TabStop = false;
            // 
            // btnCari
            // 
            this.btnCari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnCari.Location = new System.Drawing.Point(482, 165);
            this.btnCari.Name = "btnCari";
            this.btnCari.Size = new System.Drawing.Size(101, 41);
            this.btnCari.TabIndex = 33;
            this.btnCari.Text = "Cek";
            this.btnCari.UseVisualStyleBackColor = false;
            // 
            // cmbKategori
            // 
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Items.AddRange(new object[] {
            "Pemasukkan",
            "Pengeluaran"});
            this.cmbKategori.Location = new System.Drawing.Point(218, 108);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(314, 32);
            this.cmbKategori.TabIndex = 33;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(6, 111);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(191, 25);
            this.label12.TabIndex = 36;
            this.label12.Text = " Kategori                   :\r\n";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(179, 71);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(18, 25);
            this.label17.TabIndex = 35;
            this.label17.Text = ":";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(179, 25);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(18, 25);
            this.label16.TabIndex = 34;
            this.label16.Text = ":";
            // 
            // dtpSampai
            // 
            this.dtpSampai.Location = new System.Drawing.Point(218, 71);
            this.dtpSampai.Name = "dtpSampai";
            this.dtpSampai.Size = new System.Drawing.Size(314, 29);
            this.dtpSampai.TabIndex = 33;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(6, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 25);
            this.label9.TabIndex = 23;
            this.label9.Text = "Dari ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(81, 133);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(22, 25);
            this.label10.TabIndex = 22;
            this.label10.Text = "  ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(6, 71);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(84, 25);
            this.label11.TabIndex = 20;
            this.label11.Text = "Sampai ";
            // 
            // dtpDari
            // 
            this.dtpDari.Location = new System.Drawing.Point(218, 28);
            this.dtpDari.Name = "dtpDari";
            this.dtpDari.Size = new System.Drawing.Size(314, 29);
            this.dtpDari.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(68, 246);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(17, 25);
            this.label6.TabIndex = 38;
            this.label6.Text = " ";
            // 
            // dgvTransaksi
            // 
            this.dgvTransaksi.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvTransaksi.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvTransaksi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransaksi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Tanggal,
            this.Kategori,
            this.Tipe,
            this.Jumlah});
            this.dgvTransaksi.Location = new System.Drawing.Point(19, 274);
            this.dgvTransaksi.Name = "dgvTransaksi";
            this.dgvTransaksi.RowHeadersWidth = 72;
            this.dgvTransaksi.RowTemplate.Height = 31;
            this.dgvTransaksi.Size = new System.Drawing.Size(719, 306);
            this.dgvTransaksi.TabIndex = 41;
            // 
            // Tanggal
            // 
            this.Tanggal.HeaderText = "Tanggal";
            this.Tanggal.MinimumWidth = 9;
            this.Tanggal.Name = "Tanggal";
            this.Tanggal.Width = 175;
            // 
            // Kategori
            // 
            this.Kategori.HeaderText = "Kategori";
            this.Kategori.MinimumWidth = 9;
            this.Kategori.Name = "Kategori";
            this.Kategori.Width = 175;
            // 
            // Tipe
            // 
            this.Tipe.HeaderText = "Tipe";
            this.Tipe.MinimumWidth = 9;
            this.Tipe.Name = "Tipe";
            this.Tipe.Width = 175;
            // 
            // Jumlah
            // 
            this.Jumlah.HeaderText = "Jumlah";
            this.Jumlah.MinimumWidth = 9;
            this.Jumlah.Name = "Jumlah";
            this.Jumlah.Width = 175;
            // 
            // frmCekTransaksi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 601);
            this.Controls.Add(this.dgvTransaksi);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.groupBoxCektransaksi);
            this.Controls.Add(this.label6);
            this.MaximizeBox = false;
            this.Name = "frmCekTransaksi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCekTransaksi";
            this.groupBoxCektransaksi.ResumeLayout(false);
            this.groupBoxCektransaksi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransaksi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.GroupBox groupBoxCektransaksi;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DateTimePicker dtpSampai;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker dtpDari;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvTransaksi;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tanggal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Kategori;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tipe;
        private System.Windows.Forms.DataGridViewTextBoxColumn Jumlah;
    }
}