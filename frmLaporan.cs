using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalVispro
{
    public partial class frmLaporan : Form
    {
        public frmLaporan()
        {
            InitializeComponent();
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {
            
            frmMenu frmMenu = new frmMenu();
            frmMenu.ShowDialog();
            this.Hide();
        }

        private void chartLaporan_Click(object sender, EventArgs e)
        {

        }

        private void btnCekLaporan_Click(object sender, EventArgs e)
        {

        }
    }
}
