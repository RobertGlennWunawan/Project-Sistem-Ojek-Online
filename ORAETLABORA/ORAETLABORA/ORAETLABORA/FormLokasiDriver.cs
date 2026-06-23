using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ORAETLABORA_LIB;

namespace ORAETLABORA
{
    public partial class FormLokasiDriver : Form
    {
        public FormLokasiDriver()
        {
            InitializeComponent();
        }
        public Pesanan orderan;
        public Driver driver;

        private void FormLokasiDriver_Load(object sender, EventArgs e)
        {

        }

        private void buttonBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonKirim_Click_1(object sender, EventArgs e)
        {
            if (textBoxLokasi.Text != "")
            {
                Pesanan.UbahStatusPesanans(orderan.KodeBooking, "diterima", driver);
                Driver.UbahLokasi(driver, textBoxLokasi.Text);
                MessageBox.Show("Orderan diterima !");
                this.Close();
            }
            else
            {
                MessageBox.Show("Isi lokasi anda terlebih dahulu !");
            }
        }
    }
}
