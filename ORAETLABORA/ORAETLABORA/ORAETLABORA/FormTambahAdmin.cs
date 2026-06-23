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
    public partial class FormTambahAdmin : Form
    {
        public FormTambahAdmin()
        {
            InitializeComponent();
        }

        FormUtama formUtama;
        private void FormTambahAdmin_Load(object sender, EventArgs e)
        {
            formUtama = (FormUtama)this.MdiParent;
        }

        private void buttonBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonAdd_Click_1(object sender, EventArgs e)
        {
            Admin admin = new Admin(textBoxUsername.Text, textBoxPassword.Text);
            Admin.TambahData(admin);
            MessageBox.Show("Berhasil Tambah Admin");
            this.Close();
        }
    }
}
