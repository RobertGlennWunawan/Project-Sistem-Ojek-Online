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
    public partial class FormSignUp : Form
    {
        public FormSignUp()
        {
            InitializeComponent();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormSignUp_Load(object sender, EventArgs e)
        {
            FormLogin formLogin = (FormLogin)this.Owner;
            groupBox1.Visible = false;
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            string nama = textBoxNama.Text;
            string alamat = textBoxAlamat.Text;
            string notelp = textBoxNotlp.Text;
            string email = textBoxEmail.Text;
            string password = textBoxPassword.Text;
            string plat = textBoxNokendaraan.Text;
            double saldo = 0;
            FotoProfil foto = new FotoProfil();
            Admin admin = new Admin();

            if (checkBoxDriver.Checked)
            {
                Driver driver = new Driver(email, nama, alamat, notelp, password, saldo, admin, "", plat, foto);
                Driver.TambahData(driver);

                MessageBox.Show("Pembuatan akun berhasil ! \nAkun anda sedang dalam proses verifikasi, tunggu hingga 1x24 jam");
                this.Close();
            }
            else
            {
                Customer customer = new Customer(email, nama, alamat, notelp, password, saldo, foto, admin);

                Customer.TambahData(customer);

                MessageBox.Show("Pembuatan akun  berhasil ! \nAkun anda sedang dalam proses verifikasi, tunggu hingga 1x24 jam");
                this.Close();
            }

            this.Owner.Visible = true;
            this.Close();
        }

        private void buttonTutup_Click(object sender, EventArgs e)
        {
          this.Close();
 
        }

        private void checkBoxDriver_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Visible = checkBoxDriver.Checked;
        }
    }
}
