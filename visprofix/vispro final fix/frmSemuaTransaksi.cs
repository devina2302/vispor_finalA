using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace SmartFinance

{
    public partial class frmSemuaTransaksi : Form
    {
        // ==========================
        // KONEKSI DATABASE
        // ==========================
        string connectionString = "Server=localhost;Database=smartfinance_db;Uid=root;Pwd=;";


        public frmSemuaTransaksi()
        {
            InitializeComponent();
            this.Load += frmSemuaTransaksi_Load;
        }

        // ==========================
        // LOAD DATA KE DATAGRID
        // ==========================
        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT kategori, jumlah, tanggal_transaksi, deskripsi, user_id FROM transaksi ORDER BY tanggal_transaksi DESC";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvTransaksi.DataSource = dt;
            }
        }

        // ==========================
        // FORM LOAD EVENT
        // ==========================
        private void frmSemuaTransaksi_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // ==========================
        // CLEAR FORM
        // ==========================
        private void ClearForm()
        {
            cmbKategori.SelectedIndex = -1;
            txtNominal.Clear();
            txtKet.Clear();
            dtpTanggaltransaksi.Value = DateTime.Now;
        }

        // ==========================
        // INPUT (INSERT DATA)
        // ==========================
        private void btnInput_Click(object sender, EventArgs e)
        {
            if (cmbKategori.Text == "" || txtNominal.Text == "")
            {
                MessageBox.Show("Kategori dan nominal harus diisi!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO transaksi (kategori, jumlah, tanggal_transaksi, deskripsi, user_id) " +
                               "VALUES (@kategori, @jumlah, @tanggal, @deskripsi, @user_id)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kategori", cmbKategori.Text);
                cmd.Parameters.AddWithValue("@jumlah", txtNominal.Text);
                cmd.Parameters.AddWithValue("@tanggal", dtpTanggaltransaksi.Value);
                cmd.Parameters.AddWithValue("@deskripsi", txtKet.Text);
                cmd.Parameters.AddWithValue("@user_id", 1); // ganti jika pakai login

                cmd.ExecuteNonQuery();
            }

            LoadData();
            ClearForm();
            MessageBox.Show("Transaksi berhasil ditambahkan!");
        }

        // ==========================
        // AMBIL DATA DARI DATAGRID
        // ==========================
        private void dgvTransaksi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                cmbKategori.Text = dgvTransaksi.Rows[e.RowIndex].Cells["kategori"].Value.ToString();
                txtNominal.Text = dgvTransaksi.Rows[e.RowIndex].Cells["jumlah"].Value.ToString();
                dtpTanggaltransaksi.Value = Convert.ToDateTime(dgvTransaksi.Rows[e.RowIndex].Cells["tanggal_transaksi"].Value);
                txtKet.Text = dgvTransaksi.Rows[e.RowIndex].Cells["deskripsi"].Value.ToString();
            }
        }

        // ==========================
        // EDIT (UPDATE DATA)
        // ==========================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (cmbKategori.Text == "" || txtNominal.Text == "")
            {
                MessageBox.Show("Pilih data yang mau diedit!");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE transaksi SET jumlah=@jumlah, tanggal_transaksi=@tanggal, deskripsi=@deskripsi " +
                               "WHERE kategori=@kategori AND tanggal_transaksi=@tanggal";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kategori", cmbKategori.Text);
                cmd.Parameters.AddWithValue("@jumlah", txtNominal.Text);
                cmd.Parameters.AddWithValue("@tanggal", dtpTanggaltransaksi.Value);
                cmd.Parameters.AddWithValue("@deskripsi", txtKet.Text);

                cmd.ExecuteNonQuery();
            }

            LoadData();
            ClearForm();
            MessageBox.Show("Transaksi berhasil diupdate!");
        }

        // ==========================
        // HAPUS (DELETE DATA)
        // ==========================
        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (cmbKategori.Text == "")
            {
                MessageBox.Show("Pilih data yang mau dihapus!");
                return;
            }

            if (MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM transaksi WHERE kategori=@kategori AND tanggal_transaksi=@tanggal";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@kategori", cmbKategori.Text);
                    cmd.Parameters.AddWithValue("@tanggal", dtpTanggaltransaksi.Value);

                    cmd.ExecuteNonQuery();
                }

                LoadData();
                ClearForm();
                MessageBox.Show("Transaksi berhasil dihapus!");
            }
        }
    }
}
