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
    public partial class frmPengguna : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTabungan_wika.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmPengguna()
        {
            koneksi.Close();
            InitializeComponent();
            nonaktif();
            tampilkandata();
        }

        private void nonaktif()
        {
            txtId.Enabled = false;
            txtNama.Enabled = false;
            txtSandi.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
            btnBatal.Enabled = false;
            btnKeluar.Enabled = true;

        }

        private void aktif()
        {
            txtNama.Enabled = true;
            txtSandi.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnHapus.Enabled = true;
            btnBatal.Enabled = true;
            btnKeluar.Enabled = true;
        }

        private void kosong()
        {
            txtId.Text = "";
            txtNama.Text = "";
            txtSandi.Text = "";
        }

        private void kodeOtomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_pengguna order by id_pengguna desc",koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if(rs.HasRows)
            {
                String kode = rs["id_pengguna"].ToString();
                int valuekode = int.Parse(kode.Substring(2,3));
                String kodefix = (valuekode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtId.Text = "PG00" + kodefix;
                } else if (kodefix.Length == 2) 
                {
                    txtId.Text = "PG0" + kodefix;
                } else if(kodefix.Length == 3)
                {
                    txtId.Text = "PG" + kodefix;
                } 

            }
            else
            {
                txtId.Text = "PG001";
            }
            rs.Close();
            cmd.Dispose();
            txtNama.Focus();
            koneksi.Close();
        }

        private void cari()
        {
            String sql;
            if(cmbCari.Text == "ID Pengguna")
            {
                sql = "select * from t_pengguna where id_pengguna like '%" + txtCari.Text + "%'";
            } else if(cmbCari.Text == "Nama Pengguna")
            {
                sql = "select * from t_pengguna where nama_pengguna like '%" + txtCari.Text + "%'";
            } else
            {
                sql = "select * from t_pengguna where sandi like '%" + txtCari.Text + "%'";
            }
            SqlDataAdapter DA = new SqlDataAdapter(sql,koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void ambildata()
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            txtId.Text = dgvTampil.Rows[row].Cells[0].Value.ToString();
            txtNama.Text = dgvTampil.Rows[row].Cells[1].Value.ToString();
            txtSandi.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from t_pengguna",koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void simpan()
        {
            koneksi.Open();
            cmd = new SqlCommand("insert into t_pengguna values ('" + txtId.Text + "','" + txtNama.Text + "','" +
                                txtSandi.Text + "')",koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil disimpan","Simpan data",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void ubah()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_pengguna set " +
                                  "nama_pengguna = '" + txtNama.Text +
                                  "', sandi = '" + txtSandi.Text +
                                  "' where id_pengguna '" + txtId.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil diubah", "Ubah data", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_pengguna where id_pengguna = '" + txtId.Text + "'",koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil dihapus", "Hapus data", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            aktif();
            btnHapus.Enabled = false;
            btnUbah.Enabled = false;
            kodeOtomatis();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu", "ID Pengguna mohon diisi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else if (txtNama.Text == "")
            {
                MessageBox.Show("Nama pengguna mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else if (txtSandi.Text == "")
            {
                MessageBox.Show("Sandi mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                DialogResult tanya = MessageBox.Show("Anda yakin ingin menambahkan data", "Input data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (tanya == DialogResult.Yes)
                {
                    simpan();
                    kosong();
                    nonaktif();
                }
                tampilkandata();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {

            koneksi.Open();
            cmd = new SqlCommand("select * from t_pengguna where nama_pengguna ='" + txtNama.Text + "'", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                MessageBox.Show("Nama sudah digunakan silahkan menggunakan nama lain", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtNama.Clear();
                txtNama.Focus();
            }else
            {
                DialogResult tanya = MessageBox.Show("Yakin data akan diubah", "Ubah data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (tanya == DialogResult.Yes)
                {
                    ubah();
                    kosong();
                    nonaktif();
                }
                tampilkandata();
            }
            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            kosong();
            nonaktif();
            tampilkandata();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            cari();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Apakah anda yakin ingin menghapus data","Hapus data",MessageBoxButtons.YesNo,MessageBoxIcon.Information);
            if(tanya == DialogResult.Yes)
            {
                hapus();
                kosong();
                nonaktif();
            }
            tampilkandata();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ambildata();
            aktif();
            btnSimpan.Enabled = false;
        }
    }
}
