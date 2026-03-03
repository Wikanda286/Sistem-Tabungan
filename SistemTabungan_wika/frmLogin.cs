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

namespace SistemTabungan_wika
{
    public partial class frmLogin : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTabungan_wika.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void kosong()
        {
            txtNama.Clear();
            txtSandi.Clear();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            if(txtNama.Text == "" && txtSandi.Text == "")
            {
                MessageBox.Show("Mohon nama / sandi diisi terlebih dahulu","Warning",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            } else
            {
                SqlDataAdapter DA = new SqlDataAdapter("select * from t_pengguna where nama_pengguna ='" +
                    txtNama.Text + "'and sandi ='" + txtSandi.Text + "'", koneksi);
                DataTable DT = new DataTable();
                DA.Fill(DT);

                if (DT.Rows.Count > 0)
                {
                    frmMenu frm = new frmMenu();
                    frm.Show();
                    this.Hide();
                    koneksi.Close();
                }
                else
                {
                    MessageBox.Show("Kombinasi nama pengguna dan sandi salah silahkan coba kembali", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtNama.Clear();
                    txtSandi.Clear();
                    txtNama.Focus();
                }
                koneksi.Close();
            }
        }

        private void txtNama_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = (e.KeyChar == (char)Keys.Space);
        }
    }
}
