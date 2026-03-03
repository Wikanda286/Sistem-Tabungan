using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemTabungan_wika
{
    public partial class frmTabungan : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTabungan_wika.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmTabungan()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkandata();
            nonaktif();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("Select * from t_tabungan", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void nonaktif()
        {
            txtNotab.Enabled = false;
            txtSaldo.Enabled = false;
            txtBunga.Enabled = false;
            cmbNIK.Enabled = false;
            cmbTglBuka.Enabled = false;
            cmbStatus.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
            btnBatal.Enabled = false;
            btnKeluar.Enabled = true;
        }

        private void aktif()
        {
            txtNotab.Enabled = false;
            txtSaldo.Enabled = true;
            txtBunga.Enabled = true;
            cmbNIK.Enabled = true;
            cmbTglBuka.Enabled = true;
            cmbStatus.Enabled = true;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnHapus.Enabled = true;
            btnBatal.Enabled = true;
            btnKeluar.Enabled = true;
        }

        private void kosong()
        {
            txtNotab.Text = "";
            txtSaldo.Text = "";
            txtBunga.Text = "";
            cmbTglBuka.Value = DateTime.Today;
        }

        private void listNIK()
        {
            SqlCommand cmd = new SqlCommand("select * from t_dataDiri", koneksi);
            koneksi.Open();
            SqlDataReader rs = cmd.ExecuteReader();
            if (rs.HasRows)
            {
                while (rs.Read())
                {
                    cmbNIK.Items.Add(rs["nik"].ToString() + " - " + rs["nama"].ToString());
                }
            }
            rs.Close();
            koneksi.Close();
        }

        

        private void kodeotomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_tabungan order by notab desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();
            if(rs.HasRows)
            {
                String kode = rs["notab"].ToString();
                int valuekode = int.Parse(kode.Substring(13,3));
                String kodefix = (valuekode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtNotab.Text = "TAB" + Convert.ToDateTime(cmbTglBuka.Text).ToString("yyyyMMdd") + ".000" + kodefix ;
                } else if (kodefix.Length == 2)
                {
                    txtNotab.Text = "TAB" + Convert.ToDateTime(cmbTglBuka.Text).ToString("yyyyMMdd") + ".00" + kodefix;
                } else if (kodefix.Length == 3)
                {
                    txtNotab.Text = "TAB" + Convert.ToDateTime(cmbTglBuka.Text).ToString("yyyyMMdd") + ".0" + kodefix;
                } 
            }
            else
            {
                txtNotab.Text = "TAB" + Convert.ToDateTime(cmbTglBuka.Text).ToString("yyyyMMdd") + ".0001";
            }
            rs.Close();
            cmd.Dispose();
            txtSaldo.Focus();
            koneksi.Close();
        }

        private void ambildata()
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            txtNotab.Text = dgvTampil.Rows[row].Cells[0].Value.ToString();
            cmbNIK.Text = dgvTampil.Rows[row].Cells[1].Value.ToString();
            cmbTglBuka.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            txtBunga.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            cmbStatus.Text = dgvTampil.Rows[row].Cells[4].Value.ToString();
            txtSaldo.Text = dgvTampil.Rows[row].Cells[5].Value.ToString();
        }

        private void cari()
        {
            String sql;
            if(cmbCari.Text == "NO Tabungan")
            {
                sql = "select * from t_tabungan where notab like '%" + txtCari.Text + "%'";
            } 
            else if (cmbCari.Text == "NIK"){
                sql = "select * from t_tabungan where nik like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Tanggal Buka")
            {
                sql = "select * from t_tabungan where tgl_buka like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Suku Bunga")
            {
                sql = "select * from t_tabungan where suku_bunga like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Status Tabungan")
            {
                sql = "select * from t_tabungan where status_tab like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select * from t_tabungan where saldo like '%" + txtCari.Text + "%'";
            }
            SqlDataAdapter DA = new SqlDataAdapter(sql,koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];

        }

        private void simpan()
        {
            koneksi.Open();
            cmd = new SqlCommand("insert into t_tabungan values ('" + txtNotab.Text + "','" + cmbNIK.Text.ToString().Substring(0,16) + "','" 
                                 + Convert.ToDateTime(cmbTglBuka.Text).ToString("yyyy-MM-dd") + "','" + txtBunga.Text +
                                 "','" + cmbStatus.Text + "','" + txtSaldo.Text + "')",koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil disimpan","Informasi",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ubah()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_tabungan set nik = '" + cmbNIK.Text +
                                 "', tgl_buka = '" + Convert.ToDateTime(cmbTglBuka.Text).ToString("yyyy-MM-dd") +
                                 "', suku_bunga = '" + txtBunga.Text +
                                 "', status_tab = '" + cmbStatus.Text +
                                 "', saldo = '" + txtSaldo.Text +
                                 "' where notab = '" + txtNotab.Text + "'", koneksi);
            cmd.ExecuteNonQuery() ;
            koneksi.Close() ;
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_tabungan where notab = '" + txtNotab.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void frmTabungan_Load(object sender, EventArgs e)
        {
            listNIK();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            kodeotomatis();
            aktif();
            btnTambah.Enabled = false;
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtNotab.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtBunga.Text == "")
            {
                MessageBox.Show("Suku Bunga mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtSaldo.Text == "")
            {
                MessageBox.Show("Saldo mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                DialogResult tanya = MessageBox.Show("Yakin akan menambahkan data", "Tambah data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (tanya == DialogResult.Yes)
                {
                    simpan();
                    kosong();
                    nonaktif();
                }
                tampilkandata();
            }
        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ambildata();
            aktif();
            btnSimpan.Enabled = false;
            btnTambah.Enabled = false;
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Yakin data akah diubah ?","Ubah data",MessageBoxButtons.YesNo,MessageBoxIcon.Information);
            if(tanya == DialogResult.Yes) {
                ubah();
                kosong();
                nonaktif();
            }
            tampilkandata();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            kosong();
            nonaktif();
            tampilkandata();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Yakin data akan dihapus", "Hapus data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if(tanya == DialogResult.Yes)
            {
                hapus();
                kosong();
                nonaktif();
            }
            tampilkandata();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            cari();
        }

        private void txtSaldo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSaldo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf(".") > -1))
            {
                e.Handled = true;
            }
        }

        private void txtBunga_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf(".") > -1))
            {
                e.Handled = true;
            }
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
