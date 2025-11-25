using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using visprofix;

namespace visprofix
{
    public partial class FrmBuatAkun : Form
    {
        public FrmBuatAkun()
        {
           
        }

       
          private void btnDaftar_Click(object sender, EventArgs e)
        {
            // Cek apakah username dan password diisi
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Username dan Password harus diisi!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-UBUO6H2;Initial Catalog=VisproFinalFix;Integrated Security=True"))
            {
                conn.Open();

                // 1. CEK APAKAH USERNAME SUDAH TERDAFTAR
                SqlCommand cekUsername = new SqlCommand("SELECT COUNT(*) FROM BuatAkun WHERE Username = @Username", conn);
                cekUsername.Parameters.AddWithValue("@Username", txtUsername.Text);

                int count = (int)cekUsername.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Username sudah digunakan, silakan pilih username lain!");
                    return;
                }

                // 2. SIMPAN DATA USER BARU
                SqlCommand insertCmd = new SqlCommand("INSERT INTO BuatAkun (Username, Password) VALUES (@Username, @Password)", conn);
                insertCmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                insertCmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                insertCmd.ExecuteNonQuery();

                MessageBox.Show("Akun berhasil dibuat!");
            }
        }


        private void lblSudahPunyaAkun_Click(object sender, EventArgs e)
        {
           
        }

        private void FrmBuatAkun_Load(object sender, EventArgs e)
        {

        }
    }

}


