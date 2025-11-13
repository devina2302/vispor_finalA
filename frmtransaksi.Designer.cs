namespace FinalVispro
{
    partial class frmtransaksi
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
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.dtpTanggalTransaksi = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.txtJumlah = new System.Windows.Forms.TextBox();
            this.cmbSumberDana = new System.Windows.Forms.ComboBox();
            this.cmbJenis = new System.Windows.Forms.ComboBox();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.grpInputTransaksi = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Items = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlLogout = new System.Windows.Forms.Panel();
            this.lblPassword = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grpInputTransaksi.SuspendLayout();
            this.Items.SuspendLayout();
            this.pnlLogout.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbKategori
            // 
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Items.AddRange(new object[] {
            "Pemasukkan",
            "Pengeluaran"});
            this.cmbKategori.Location = new System.Drawing.Point(218, 67);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(314, 32);
            this.cmbKategori.TabIndex = 21;
            this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // dtpTanggalTransaksi
            // 
            this.dtpTanggalTransaksi.Location = new System.Drawing.Point(218, 28);
            this.dtpTanggalTransaksi.Name = "dtpTanggalTransaksi";
            this.dtpTanggalTransaksi.Size = new System.Drawing.Size(314, 29);
            this.dtpTanggalTransaksi.TabIndex = 3;
            this.dtpTanggalTransaksi.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(412, 577);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(17, 25);
            this.label6.TabIndex = 24;
            this.label6.Text = " ";
            // 
            // txtJumlah
            // 
            this.txtJumlah.Location = new System.Drawing.Point(218, 158);
            this.txtJumlah.Name = "txtJumlah";
            this.txtJumlah.Size = new System.Drawing.Size(314, 29);
            this.txtJumlah.TabIndex = 27;
            // 
            // cmbSumberDana
            // 
            this.cmbSumberDana.FormattingEnabled = true;
            this.cmbSumberDana.Items.AddRange(new object[] {
            "Tunai",
            "E-Wallet",
            "Rekening Bank"});
            this.cmbSumberDana.Location = new System.Drawing.Point(218, 204);
            this.cmbSumberDana.Name = "cmbSumberDana";
            this.cmbSumberDana.Size = new System.Drawing.Size(314, 32);
            this.cmbSumberDana.TabIndex = 30;
            // 
            // cmbJenis
            // 
            this.cmbJenis.FormattingEnabled = true;
            this.cmbJenis.Items.AddRange(new object[] {
            "Makanan",
            "Transportasi",
            "Belanja",
            "Gaji",
            "Tabungan"});
            this.cmbJenis.Location = new System.Drawing.Point(218, 115);
            this.cmbJenis.Name = "cmbJenis";
            this.cmbJenis.Size = new System.Drawing.Size(314, 32);
            this.cmbJenis.TabIndex = 31;
            // 
            // btnSimpan
            // 
            this.btnSimpan.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnSimpan.Location = new System.Drawing.Point(482, 251);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(101, 41);
            this.btnSimpan.TabIndex = 32;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = false;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // grpInputTransaksi
            // 
            this.grpInputTransaksi.Controls.Add(this.label5);
            this.grpInputTransaksi.Controls.Add(this.label4);
            this.grpInputTransaksi.Controls.Add(this.btnSimpan);
            this.grpInputTransaksi.Controls.Add(this.label2);
            this.grpInputTransaksi.Controls.Add(this.cmbJenis);
            this.grpInputTransaksi.Controls.Add(this.label1);
            this.grpInputTransaksi.Controls.Add(this.cmbSumberDana);
            this.grpInputTransaksi.Controls.Add(this.label7);
            this.grpInputTransaksi.Controls.Add(this.txtJumlah);
            this.grpInputTransaksi.Controls.Add(this.label8);
            this.grpInputTransaksi.Controls.Add(this.cmbKategori);
            this.grpInputTransaksi.Controls.Add(this.dtpTanggalTransaksi);
            this.grpInputTransaksi.Location = new System.Drawing.Point(363, 42);
            this.grpInputTransaksi.Name = "grpInputTransaksi";
            this.grpInputTransaksi.Size = new System.Drawing.Size(615, 306);
            this.grpInputTransaksi.TabIndex = 34;
            this.grpInputTransaksi.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(356, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(307, 37);
            this.label3.TabIndex = 15;
            this.label3.Text = "Input Transaksi Baru";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // Items
            // 
            this.Items.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.Items.Controls.Add(this.panel1);
            this.Items.Controls.Add(this.label13);
            this.Items.Controls.Add(this.pnlLogout);
            this.Items.Controls.Add(this.pictureBox1);
            this.Items.Dock = System.Windows.Forms.DockStyle.Left;
            this.Items.Location = new System.Drawing.Point(0, 0);
            this.Items.Name = "Items";
            this.Items.Size = new System.Drawing.Size(326, 601);
            this.Items.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(10, 204);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(189, 25);
            this.label8.TabIndex = 28;
            this.label8.Text = "Sumber Dana          :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(191, 25);
            this.label5.TabIndex = 23;
            this.label5.Text = "Tanggal Transaksi  :";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(191, 25);
            this.label2.TabIndex = 20;
            this.label2.Text = " Kategori                   :\r\n";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 115);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 25);
            this.label1.TabIndex = 18;
            this.label1.Text = "Jenis                        :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(10, 158);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(187, 25);
            this.label7.TabIndex = 26;
            this.label7.Text = "Jumlah                     :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(81, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(22, 25);
            this.label4.TabIndex = 22;
            this.label4.Text = "  ";
            // 
            // pnlLogout
            // 
            this.pnlLogout.Controls.Add(this.pictureBox4);
            this.pnlLogout.Controls.Add(this.lblPassword);
            this.pnlLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlLogout.Location = new System.Drawing.Point(12, 533);
            this.pnlLogout.Name = "pnlLogout";
            this.pnlLogout.Size = new System.Drawing.Size(281, 65);
            this.pnlLogout.TabIndex = 16;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPassword.Location = new System.Drawing.Point(128, 13);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(120, 32);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "kembali";
            this.lblPassword.Click += new System.EventHandler(this.lblPassword_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(34, 9);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(259, 37);
            this.label13.TabIndex = 17;
            this.label13.Text = "SMART FINANCE";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(12, 213);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(281, 65);
            this.panel1.TabIndex = 19;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label14.Location = new System.Drawing.Point(103, 18);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(163, 25);
            this.label14.TabIndex = 3;
            this.label14.Text = "Cek Transaksi";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::FinalVispro.Properties.Resources.WhatsApp_Image_2025_11_13_at_13_52_09_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(13, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(69, 59);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 18;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::FinalVispro.Properties.Resources.WhatsApp_Image_2025_11_13_at_13_10_50_removebg_preview;
            this.pictureBox4.Location = new System.Drawing.Point(41, 0);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(69, 59);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 18;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::FinalVispro.Properties.Resources.WhatsApp_Image_2025_11_12_at_23_58_20_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(95, 58);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(120, 99);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // frmtransaksi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(990, 601);
            this.Controls.Add(this.grpInputTransaksi);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Items);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmtransaksi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmtransaksi";
            this.Load += new System.EventHandler(this.frmtransaksi_Load);
            this.grpInputTransaksi.ResumeLayout(false);
            this.grpInputTransaksi.PerformLayout();
            this.Items.ResumeLayout(false);
            this.Items.PerformLayout();
            this.pnlLogout.ResumeLayout(false);
            this.pnlLogout.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DateTimePicker dtpTanggalTransaksi;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtJumlah;
        private System.Windows.Forms.ComboBox cmbSumberDana;
        private System.Windows.Forms.ComboBox cmbJenis;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.GroupBox grpInputTransaksi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel Items;
        private System.Windows.Forms.Panel pnlLogout;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label14;
    }
}