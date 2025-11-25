using SmartFinance;
using System;
using System.Windows.Forms;

namespace vispro_final_fix
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            // Kosong, sesuai event lama
        }

        private void lblSemuatransaksi_Click(object sender, EventArgs e)
        {
            // Buka form Semua Transaksi
            frmSemuaTransaksi frmSemuaTransaksi = new frmSemuaTransaksi();
            frmSemuaTransaksi.ShowDialog();
            this.Hide(); // sembunyikan frmMenu
        }

        private void lblKeluar_Click(object sender, EventArgs e)
        {
            // Kembali ke form Login
            frmLogin loginForm = new frmLogin();
            loginForm.ShowDialog();
            this.Hide();
        }
    }
}
