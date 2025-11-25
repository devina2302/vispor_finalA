using BCrypt.Net;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;
using visprofix;

namespace vispro_final_fix
{
    public partial class frmLogin : Form
    {
        private readonly string connectionString =
            "Server=localhost; Database=smartfinance_db; Uid=root; Pwd=;";

        public frmLogin()
        {
            InitializeComponent();
        }

        private void lblDaftar_Click(object sender, EventArgs e)
        {
            FrmBuatAkun reg = new FrmBuatAkun();
            reg.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            // LOGIN MANUAL (admin/admin)
            if (user == "admin" && pass == "admin")
            {
                frmMenu menu = new frmMenu();
                menu.Show();
                this.Hide();
                return;
            }

            // Jika bukan admin → tampilkan pesan
            MessageBox.Show("Username atau password salah!",
                "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }



        private void btnDaftar_Click(object sender, EventArgs e)
        {
            FrmBuatAkun frmBuatAkun = new FrmBuatAkun();
            frmBuatAkun.Show();
            this.Hide();
        }
    }
}
