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
    public partial class frmDataDiri : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTabungan_wika.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmDataDiri()
        {
            koneksi.Close();
            InitializeComponent();
            nonaktif();
            tampilkandata();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from t_dataDiri", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }
        private void nonaktif()
        {
            txtNIK.Enabled = false;
            txtNama.Enabled = false;
            txtAlamat.Enabled = false;
            txtTelepon.Enabled = false;
            txtEmail.Enabled = false;
            txtBeratB.Enabled = false;
            txtTinggiB.Enabled = false;
            txtTempatL.Enabled = false;
            txtPekerjaan.Enabled = false;
            cmbAgama.Enabled = false;
            cmbStatus.Enabled = false;
            cmbTglL.Enabled = false;
            rbLaki.Enabled = false;
            rbPerempuan.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnBatal.Enabled = false;
            btnHapus.Enabled = false;
            btnKeluar.Enabled = true;
        }

        private void aktif()
        {
            txtNIK.Enabled = true;
            txtNama.Enabled = true;
            txtAlamat.Enabled = true;
            txtTelepon.Enabled = true;
            txtEmail.Enabled = true;
            txtBeratB.Enabled = true;
            txtTinggiB.Enabled = true;
            txtTempatL.Enabled = true;
            txtPekerjaan.Enabled = true;
            cmbAgama.Enabled = true;
            cmbStatus.Enabled = true;
            cmbTglL.Enabled = true;
            rbLaki.Enabled = true;
            rbPerempuan.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnBatal.Enabled = true;
            btnHapus.Enabled = true;
            btnKeluar.Enabled = true;
        }

        private void kosong()
        {
            txtNIK.Clear();
            txtNama.Clear();
            txtAlamat.Clear();
            txtTempatL.Clear();
            txtTelepon.Clear();
            txtEmail.Clear();
            txtBeratB.Clear();
            txtTinggiB.Clear();
            txtPekerjaan.Clear();
            cmbAgama.Text = "Islam";
            cmbStatus.Text = "Perjaka";
            rbLaki.Checked = false;
            rbPerempuan.Checked = false;
            cmbTglL.Value = DateTime.Today;
        }


        String Kode_Agama;
        private void ambildata()
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            txtNIK.Text = dgvTampil.Rows[row].Cells[0].Value.ToString();
            txtNama.Text = dgvTampil.Rows[row].Cells[1].Value.ToString();
            txtTempatL.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            cmbTglL.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            if (dgvTampil.Rows[row].Cells[4].Value.Equals("L"))
            {
                rbLaki.Checked = true;
            }
            else
            {
                rbPerempuan.Checked = true;
            }
            cmbAgama.Text = dgvTampil.Rows[row].Cells[5].Value.ToString();
            txtAlamat.Text = dgvTampil.Rows[row].Cells[6].Value.ToString();
            txtTelepon.Text = dgvTampil.Rows[row].Cells[7].Value.ToString();
            txtTinggiB.Text = dgvTampil.Rows[row].Cells[8].Value.ToString();
            txtBeratB.Text = dgvTampil.Rows[row].Cells[9].Value.ToString();
            txtEmail.Text = dgvTampil.Rows[row].Cells[10].Value.ToString();
            cmbStatus.Text = dgvTampil.Rows[row].Cells[11].Value.ToString();
            txtPekerjaan.Text = dgvTampil.Rows[row].Cells[12].Value.ToString();
        }

        String kodeAgama;
        private void listAgama()
        {
            koneksi.Close();
            koneksi.Open();
            SqlDataAdapter DA = new SqlDataAdapter("select * from t_agama order by kode_agama asc", koneksi);
            DataTable DT = new DataTable();
            DA.Fill(DT);

            try
            {
                cmbAgama.DataSource = DT;
                cmbAgama.ValueMember = "kode_agama";
                cmbAgama.DisplayMember = "nama_agama";
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            koneksi.Close();
        }

        String NamaAgama;
        private void getAgama()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_agama where kode_agama ='" + kodeAgama + "'", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();

            if (rs.HasRows)
            {
                NamaAgama = rs["nama_agama"].ToString();
                cmbAgama.Text = NamaAgama;
            }
            rs.Close();
            cmd.Dispose();
            koneksi.Close();
        }


        private void cari()
        {
            String sql;
            if (cmbCari.Text == "NIK")
            {
                sql = "select * from t_dataDiri where nik like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Nama")
            {
                sql = "select * from t_dataDiri where nama like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Email")
            {
                sql = "select * from t_dataDiri where email like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Alamat")
            {
                sql = "select * from t_dataDiri where alamat like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Tempat Lahir")
            {
                sql = "select * from t_dataDiri where tempat_lahir like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Telepon")
            {
                sql = "select * from t_dataDiri where telepon like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Tinggi Badan")
            {
                sql = "select * from t_dataDiri where tinggi_badan like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Berat Badan")
            {
                sql = "select * from t_dataDiri where berat_badan like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select * from t_dataDiri where pekerjaan like '%" + txtCari.Text + "%'";
            }
            SqlDataAdapter DA = new SqlDataAdapter(sql, koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        String jk = "";
        private void simpan()
        {
            koneksi.Open();
            String jk = "";
            if (rbLaki.Checked)
            {
                jk = "L";
            } else
            {
                jk = "P";
            }
            cmd = new SqlCommand("insert into t_dataDiri values ('" + txtNIK.Text + "','" + txtNama.Text + "','" + txtTempatL.Text + "','" +
                Convert.ToDateTime(cmbTglL.Text).ToString("MM-dd-yyyy") + "','" + jk + "','" + cmbAgama.SelectedValue + "','" + txtAlamat.Text + "','" +
                txtTelepon.Text + "','" + txtTinggiB.Text + "','" + txtBeratB.Text + "','" + txtEmail.Text + "','" + cmbStatus.Text + "','" + txtPekerjaan.Text + "')",koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ubah()
        {
            koneksi.Open();
            if (rbLaki.Checked)
            {
                jk = "L";
            }
            else
            {
                jk = "P";
            }
            cmd = new SqlCommand("update t_dataDiri set nama = '" + txtNama.Text +
                                 "', tempat_lahir = '" + txtTempatL.Text +
                                 "', tgl_lahir = '" + Convert.ToDateTime(cmbTglL.Text).ToString("MM-dd-yyyy") +
                                 "', jenis_kelamin = '" + jk +
                                 "', agama = '" + cmbAgama.SelectedValue +
                                 "', alamat = '" + txtAlamat.Text +
                                 "', telepon = '" + txtTelepon.Text +
                                 "', tinggi_badan = '" + txtTinggiB.Text +
                                 "', berat_badan = '" + txtBeratB.Text +
                                 "', email = '" + txtEmail.Text +
                                 "', status = '" + cmbStatus.Text +
                                 "', pekerjaan = '" + txtPekerjaan.Text +
                                 "' where nik = '" + txtNIK.Text + "'"
                                 , koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_dataDiri where nik = '" + txtNIK.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void frmDataDiri_Load(object sender, EventArgs e)
        {
            listAgama();
            cmbStatus.Text = "Perjaka";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            kosong();
            nonaktif();
            tampilkandata();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Apakah anda yakin akan menghapus data ?", "Hapus Data",
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if(tanya == DialogResult.Yes)
            {
                hapus();
                kosong();
                nonaktif();
            }
            tampilkandata();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            aktif();
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
            txtNIK.Focus();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if(txtNIK.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu","NIK mohon diisi",MessageBoxButtons.OK,MessageBoxIcon.Exclamation );
            } else if (txtNama.Text == "")
            {
                MessageBox.Show("Nama mohon diisi","Warning",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
            } else if(txtTempatL.Text == "")
            {
                MessageBox.Show("Tempat lahir mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else if(txtTelepon.Text == "")
            {
                MessageBox.Show("No Telepon mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else if(txtEmail.Text == "")
            {
                MessageBox.Show("Email mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else if(txtBeratB.Text == "")
            {
                MessageBox.Show("Berat Badan mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else if (txtTinggiB.Text == "")
            {
                MessageBox.Show("Berat Badan mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else if (txtPekerjaan.Text == "")
            {
                MessageBox.Show("Pekerjaan mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else
            {
              DialogResult tanya = MessageBox.Show("Apakah anda yakin ingin menyimpan data ?","Input data",MessageBoxButtons.YesNo,
                  MessageBoxIcon.Information);
                if(tanya == DialogResult.Yes)
                {
                    simpan();
                    listAgama();
                    kosong();
                    nonaktif();
                }
                tampilkandata();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Apakah anda yakin ingin mengubah data","Ubah data",MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);
            if(tanya==DialogResult.Yes)
            {
                ubah();
                kosong();
                nonaktif();
            }
            tampilkandata();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            cari();
        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ambildata();
            aktif();
            btnSimpan.Enabled = true;
        }

        private void txtNIK_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNIK_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar !='.'))
            {
                e.Handled = true;
            }

            if((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf(".") > -1))
            {
                e.Handled= true;
            }
        }

        private void txtTelepon_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtBeratB_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtTinggiB_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
