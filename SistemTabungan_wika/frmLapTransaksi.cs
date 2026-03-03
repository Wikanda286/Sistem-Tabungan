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
    public partial class frmLapTransaksi : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemTabungan_wika.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmLapTransaksi()
        {
            InitializeComponent();
        }

        private void kosong()
        {
            txtCari.Clear();
            cmbCari.Text = "ID";
            cmbTglAwal.Value = DateTime.Today;
            cmbTglAkhir.Value = DateTime.Today;
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from v_lapTrans order by id asc", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID")
            {
                sql = "select * from v_lapTrans where tarik is not null and tgl_transaksi between '" + Convert.ToDateTime(cmbTglAwal.Text).ToString("yyyy-MM-dd") +
                                                   "' and '" + Convert.ToDateTime(cmbTglAkhir.Text).ToString("yyyy-MM-dd") + "' and id like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "NIK")
            {
                sql = "select * from v_lapTrans where tarik is not null and tgl_transaksi between '" + Convert.ToDateTime(cmbTglAwal.Text).ToString("yyyy-MM-dd") +
                                                   "' and '" + Convert.ToDateTime(cmbTglAkhir.Text).ToString("yyyy-MM-dd") + "' and nik like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Nama")
            {
                sql = "select * from v_lapTrans where tarik is not null and tgl_transaksi between '" + Convert.ToDateTime(cmbTglAwal.Text).ToString("yyyy-MM-dd") +
                                                   "' and '" + Convert.ToDateTime(cmbTglAkhir.Text).ToString("yyyy-MM-dd") + "' and nama like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "No Transaksi")
            {
                sql = "select * from v_lapTrans where tarik is not null and tgl_transaksi between '" + Convert.ToDateTime(cmbTglAwal.Text).ToString("yyyy-MM-dd") +
                                                   "' and '" + Convert.ToDateTime(cmbTglAkhir.Text).ToString("yyyy-MM-dd") + "' and notrans like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "No Tabungan")
            {
                sql = "select * from v_lapTrans where tarik is not null and tgl_transaksi between '" + Convert.ToDateTime(cmbTglAwal.Text).ToString("yyyy-MM-dd") +
                                                   "' and '" + Convert.ToDateTime(cmbTglAkhir.Text).ToString("yyyy-MM-dd") + "' and notab like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Tanggal Transaksi")
            {
                sql = "select * from v_lapTrans where tarik is not null and tgl_transaksi between '" + Convert.ToDateTime(cmbTglAwal.Text).ToString("yyyy-MM-dd") +
                                                   "' and '" + Convert.ToDateTime(cmbTglAkhir.Text).ToString("yyyy-MM-dd") + "' and tgl_transaksi like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Setor")
            {
                sql = "select * from v_lapTrans where tarik is not null and tgl_transaksi between '" + Convert.ToDateTime(cmbTglAwal.Text).ToString("yyyy-MM-dd") +
                                                   "' and '" + Convert.ToDateTime(cmbTglAkhir.Text).ToString("yyyy-MM-dd") + "' and setor like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select * from v_lapTrans where tarik is not null and tgl_transaksi between '" + Convert.ToDateTime(cmbTglAwal.Text).ToString("yyyy-MM-dd") +
                                                   "' and '" + Convert.ToDateTime(cmbTglAkhir.Text).ToString("yyyy-MM-dd") + "' and tarik like '%" + txtCari.Text + "%'";
            }
            SqlDataAdapter DA = new SqlDataAdapter(sql, koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmLapTransaksi_Load(object sender, EventArgs e)
        {
            tampilkandata();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {
            cari();
        }
    }
}
