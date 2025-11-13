namespace FinalVispro
{
    partial class frmLaporan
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartLaporan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.Items = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlLogout = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.dtpSampai = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.dtpDari = new System.Windows.Forms.DateTimePicker();
            this.btnCekLaporan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartLaporan)).BeginInit();
            this.Items.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlLogout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // chartLaporan
            // 
            chartArea1.Name = "ChartArea1";
            this.chartLaporan.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartLaporan.Legends.Add(legend1);
            this.chartLaporan.Location = new System.Drawing.Point(299, 147);
            this.chartLaporan.Name = "chartLaporan";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartLaporan.Series.Add(series1);
            this.chartLaporan.Size = new System.Drawing.Size(679, 372);
            this.chartLaporan.TabIndex = 0;
            this.chartLaporan.Text = "chart1";
            this.chartLaporan.Click += new System.EventHandler(this.chartLaporan_Click);
            // 
            // Items
            // 
            this.Items.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.Items.Controls.Add(this.label3);
            this.Items.Controls.Add(this.pictureBox1);
            this.Items.Controls.Add(this.pnlLogout);
            this.Items.Dock = System.Windows.Forms.DockStyle.Left;
            this.Items.Location = new System.Drawing.Point(0, 0);
            this.Items.Name = "Items";
            this.Items.Size = new System.Drawing.Size(275, 601);
            this.Items.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(259, 37);
            this.label3.TabIndex = 15;
            this.label3.Text = "SMART FINANCE";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::FinalVispro.Properties.Resources.WhatsApp_Image_2025_11_12_at_23_58_20_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(70, 49);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(120, 99);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // pnlLogout
            // 
            this.pnlLogout.Controls.Add(this.pictureBox4);
            this.pnlLogout.Controls.Add(this.lblPassword);
            this.pnlLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlLogout.Location = new System.Drawing.Point(3, 491);
            this.pnlLogout.Name = "pnlLogout";
            this.pnlLogout.Size = new System.Drawing.Size(292, 65);
            this.pnlLogout.TabIndex = 12;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::FinalVispro.Properties.Resources.WhatsApp_Image_2025_11_13_at_13_10_50_removebg_preview;
            this.pictureBox4.Location = new System.Drawing.Point(17, 0);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(69, 59);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 18;
            this.pictureBox4.TabStop = false;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPassword.Location = new System.Drawing.Point(113, 13);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(125, 32);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Kembali";
            this.lblPassword.Click += new System.EventHandler(this.lblPassword_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(490, 59);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(18, 25);
            this.label17.TabIndex = 41;
            this.label17.Text = ":";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(490, 13);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(18, 25);
            this.label16.TabIndex = 40;
            this.label16.Text = ":";
            // 
            // dtpSampai
            // 
            this.dtpSampai.Location = new System.Drawing.Point(529, 59);
            this.dtpSampai.Name = "dtpSampai";
            this.dtpSampai.Size = new System.Drawing.Size(314, 29);
            this.dtpSampai.TabIndex = 39;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(317, 13);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 25);
            this.label9.TabIndex = 38;
            this.label9.Text = "Dari ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.142858F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(317, 59);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(84, 25);
            this.label11.TabIndex = 37;
            this.label11.Text = "Sampai ";
            // 
            // dtpDari
            // 
            this.dtpDari.Location = new System.Drawing.Point(529, 16);
            this.dtpDari.Name = "dtpDari";
            this.dtpDari.Size = new System.Drawing.Size(314, 29);
            this.dtpDari.TabIndex = 36;
            // 
            // btnCekLaporan
            // 
            this.btnCekLaporan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnCekLaporan.Location = new System.Drawing.Point(807, 94);
            this.btnCekLaporan.Name = "btnCekLaporan";
            this.btnCekLaporan.Size = new System.Drawing.Size(162, 41);
            this.btnCekLaporan.TabIndex = 34;
            this.btnCekLaporan.Text = "Cek Laporan";
            this.btnCekLaporan.UseVisualStyleBackColor = false;
            this.btnCekLaporan.Click += new System.EventHandler(this.btnCekLaporan_Click);
            // 
            // frmLaporan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(990, 601);
            this.Controls.Add(this.btnCekLaporan);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.dtpSampai);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.dtpDari);
            this.Controls.Add(this.Items);
            this.Controls.Add(this.chartLaporan);
            this.MaximizeBox = false;
            this.Name = "frmLaporan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "l";
            ((System.ComponentModel.ISupportInitialize)(this.chartLaporan)).EndInit();
            this.Items.ResumeLayout(false);
            this.Items.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlLogout.ResumeLayout(false);
            this.pnlLogout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartLaporan;
        private System.Windows.Forms.Panel Items;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel pnlLogout;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DateTimePicker dtpSampai;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.DateTimePicker dtpDari;
        private System.Windows.Forms.Button btnCekLaporan;
    }
}