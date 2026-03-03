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
    public partial class frmTarik : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTabungan_wika.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public String tariklama;
        public frmTarik()
        {   
            koneksi.Close();
            InitializeComponent();
            tampilkandata();
            nonaktif();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from v_tarik where tarik is not null", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];

        }

        private void ambildata()
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            txtID.Text = dgvTampil.Rows[row].Cells[0].Value.ToString();
            txtNoTrans.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            cmbNoTab.Text = dgvTampil.Rows[row].Cells[4].Value.ToString();
            cmbTglTrans.Text = dgvTampil.Rows[row].Cells[5].Value.ToString();
            txtTarik.Text = dgvTampil.Rows[row].Cells[6].Value.ToString();

            tariklama = dgvTampil.Rows[row].Cells[6].Value.ToString();
        }

        private void nonaktif()
        {
            txtID.Enabled = false;
            txtNoTrans.Enabled = false;
            cmbNoTab.Enabled = false;
            cmbTglTrans.Enabled = false;
            txtTarik.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnBatal.Enabled = false;
            btnHapus.Enabled = false;
            btnKeluar.Enabled = true;
        }

        private void aktif()
        {
            txtID.Enabled = false;
            txtNoTrans.Enabled = true;
            cmbNoTab.Enabled = true;
            cmbTglTrans.Enabled = true;
            txtTarik.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnBatal.Enabled = true;
            btnHapus.Enabled = true;
            btnKeluar.Enabled = true;
        }

        private void kosong()
        {
            txtID.Clear();
            txtNoTrans.Clear();
            txtTarik.Clear();
            cmbTglTrans.Value = DateTime.Today;
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID")
            {
                sql = "select * from v_tarik where id like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "No Transaksi")
            {
                sql = "select * from v_tarik where no_trans like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "No Tabungan")
            {
                sql = "select * from v_tarik where no_tab like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Tanggal Transaksi")
            {
                sql = "select * from v_tarik where tgl_transaksi like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select * from v_tarik where setor like '%" + txtCari.Text + "%'";
            }
            SqlDataAdapter DA = new SqlDataAdapter(sql, koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void listNoTab()
        {
            koneksi.Close();
            koneksi.Open();
            SqlDataAdapter DA = new SqlDataAdapter("select * from t_tabungan where status_tab != 1 order by notab asc", koneksi);
            DataTable DT = new DataTable();
            DA.Fill(DT);

            try
            {
                cmbNoTab.DataSource = DT;
                cmbNoTab.ValueMember = "notab";
                cmbNoTab.DisplayMember = "notab";
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            koneksi.Close();
        }

        private void kodeotomatisid()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_transaksi order by id desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();
            if (rs.HasRows)
            {
                String kode = rs["id"].ToString();
                int valuekode = int.Parse(kode);
                String kodefix = (valuekode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtID.Text = kodefix;
                }
                else if (kodefix.Length == 2)
                {
                    txtID.Text = kodefix;
                }
                else if (kodefix.Length == 3)
                {
                    txtID.Text = kodefix;
                }
            }
            else
            {
                txtID.Text = "1";
            }
            rs.Close();
            cmd.Dispose();
            txtTarik.Focus();
            koneksi.Close();
        }

        private void kodeotomatisnotrans()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_transaksi order by notrans desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();
            if (rs.HasRows)
            {
                String kode = rs["notrans"].ToString();
                int valuekode = int.Parse(kode.Substring(13, 3));
                String kodefix = (valuekode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtNoTrans.Text = "TRS" + Convert.ToDateTime(cmbTglTrans.Text).ToString("yyyyMMdd") + ".000" + kodefix;
                }
                else if (kodefix.Length == 2)
                {
                    txtNoTrans.Text = "TRS" + Convert.ToDateTime(cmbTglTrans.Text).ToString("yyyyMMdd") + ".00" + kodefix;
                }
                else if (kodefix.Length == 3)
                {
                    txtNoTrans.Text = "TRS" + Convert.ToDateTime(cmbTglTrans.Text).ToString("yyyyMMdd") + ".0" + kodefix;
                }
            }
            else
            {
                txtNoTrans.Text = "TRS" + Convert.ToDateTime(cmbTglTrans.Text).ToString("yyyyMMdd") + ".0001";
            }
            rs.Close();
            cmd.Dispose();
            txtTarik.Focus();
            koneksi.Close();
        }

        private void simpan()
        {
            koneksi.Open();
            cmd = new SqlCommand("insert into t_transaksi(id,notrans,notab,tgl_transaksi,tarik) values ('" + txtID.Text + "','" + txtNoTrans.Text +
                                 "','" + cmbNoTab.Text + "','" + Convert.ToDateTime(cmbTglTrans.Text).ToString("yyyy-MM-dd") +
                                 "','" + txtTarik.Text + "')", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ubah()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_transaksi set notrans = '" + txtNoTrans.Text +
                                 "', notab = '" + cmbNoTab.Text +
                                 "', tgl_transaksi = '" + Convert.ToDateTime(cmbTglTrans.Text).ToString("yyyy-MM-dd") +
                                 "', tarik = '" + txtTarik.Text +
                                 "' where id = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_transaksi where id = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
        }

        private void tarik()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_tabungan set saldo = saldo - '" + txtTarik.Text + "' where notab = '" +
                                 cmbNoTab.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
        }

        private void editTarik()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_tabungan set saldo = saldo + '" + tariklama + "' - '" + txtTarik.Text +
                                 "' where notab ='" + cmbNoTab.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
        }

        private void hapustarik()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_tabungan set saldo = saldo + '" + txtTarik.Text +
                                 "' where notab ='" + cmbNoTab.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
        }

        private void frmTarik_Load(object sender, EventArgs e)
        {
            listNoTab();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            aktif();
            kodeotomatisid();
            kodeotomatisnotrans();
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtNoTrans.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtTarik.Text == "")
            {
                MessageBox.Show("Setor diisi terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                DialogResult tanya = MessageBox.Show("Yakin ingin menambah data ?", "Tambah data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (tanya == DialogResult.Yes)
                {
                    simpan();
                    tarik();
                    kosong();
                    nonaktif();
                }
                tampilkandata();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Yakin data akan diubah ?", "Ubah data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (tanya == DialogResult.Yes)
            {
                ubah();
                editTarik();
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
            DialogResult tanya = MessageBox.Show("Yakin data akan dihapus ?", "Hapus data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (tanya == DialogResult.Yes)
            {
                hapus();
                hapustarik();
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

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            cari();
        }

        private void txtTarik_KeyPress(object sender, KeyPressEventArgs e)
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
