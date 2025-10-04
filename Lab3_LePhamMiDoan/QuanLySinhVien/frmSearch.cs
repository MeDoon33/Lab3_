using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class frmSearch : Form
    {
        public string TieuChiTimKiem { get; private set; }
        public string TuKhoa { get; private set; }

        public frmSearch()
        {
            InitializeComponent();
        }

        private void frmSearch_Load(object sender, EventArgs e)
        {
            cboTieuChi.Items.Add("MSSV");
            cboTieuChi.Items.Add("Tên");
            cboTieuChi.Items.Add("Lớp");
            cboTieuChi.SelectedIndex = 0;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTuKhoa.Text))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo");
                return;
            }

            this.TieuChiTimKiem = cboTieuChi.SelectedItem.ToString();
            this.TuKhoa = txtTuKhoa.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
