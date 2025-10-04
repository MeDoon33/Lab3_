using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace QuanLySinhVien
{
    public partial class MainForm : Form
    {
        private QLSV qlsv;
        private readonly string configFile = "config.json";

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadConfig();

            cboDataSource.Items.Clear();
            cboDataSource.Items.Add("File Text (*.txt)");
            cboDataSource.Items.Add("File XML (*.xml)");
            cboDataSource.Items.Add("File JSON (*.json)");

            cboDataSource.SelectedIndex = 0;
            dgvDanhSachSV.ClearSelection();

            SetupDataGridView();

            ClearForm();

            btnCapNhat.Enabled = false;
            btnThem.Enabled = true;
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void SetupDataGridView()
        {
            dgvDanhSachSV.AutoGenerateColumns = false;

            dgvDanhSachSV.Columns["MSSV"].HeaderText = "Mã số SV";
            dgvDanhSachSV.Columns["HoVaTenLot"].HeaderText = "Họ và tên lót";
            dgvDanhSachSV.Columns["Ten"].HeaderText = "Tên";
            dgvDanhSachSV.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvDanhSachSV.Columns["Lop"].HeaderText = "Lớp";
            dgvDanhSachSV.Columns["SoCMND"].HeaderText = "Số CMND";
            dgvDanhSachSV.Columns["SoDT"].HeaderText = "Số điện thoại";
            dgvDanhSachSV.Columns["DiaChi"].HeaderText = "Địa chỉ liên lạc";

            dgvDanhSachSV.Columns["MSSV"].DisplayIndex = 0;
            dgvDanhSachSV.Columns["HoVaTenLot"].DisplayIndex = 1;
            dgvDanhSachSV.Columns["Ten"].DisplayIndex = 2;
            dgvDanhSachSV.Columns["NgaySinh"].DisplayIndex = 3;
            dgvDanhSachSV.Columns["Lop"].DisplayIndex = 4;
            dgvDanhSachSV.Columns["SoCMND"].DisplayIndex = 5;
            dgvDanhSachSV.Columns["SoDT"].DisplayIndex = 6;
            dgvDanhSachSV.Columns["DiaChi"].DisplayIndex = 7;

            dgvDanhSachSV.Columns["GioiTinh"].Visible = false;
        }

        private void UpdateNgaySinhFormat()
        {
            if (dtpNgaySinh.Checked)
            {
                dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            }
            else
            {
                dtpNgaySinh.CustomFormat = " ";
            }
        }

        private void cboDataSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            IStudentDataSource dataSource;
            string filePath;

            switch (cboDataSource.SelectedIndex)
            {
                case 1:
                    filePath = "students.xml";
                    dataSource = new xmlStudentDataSource();
                    break;
                case 2:
                    filePath = "students.json";
                    dataSource = new jsonStudentDataSource();
                    break;
                default:
                    filePath = "students.txt";
                    dataSource = new txtStudentDataSource();
                    break;
            }
            qlsv = new QLSV(dataSource, filePath);

            HienThiDanhSach(qlsv.DanhSachSV);
            ClearForm();
            btnCapNhat.Enabled = false;
            btnThem.Enabled = true;

        }


        private void ClearForm()
        {
            txtMSSV.Clear();
            txtHoLot.Clear();
            txtTen.Clear();
            txtCMND.Clear();
            txtSoDT.Clear();
            txtDiaChi.Clear();

            txtMSSV.ReadOnly = false;

            dtpNgaySinh.Value = DateTime.Now;
            cboLop.SelectedIndex = -1;
            rbNam.Checked = false;
            rbNu.Checked = false;

            foreach (Control control in flowLayoutPanelMonHoc.Controls)
            {
                if (control is CheckBox chk)
                {
                    chk.Checked = false;
                }
            }

            dgvDanhSachSV.ClearSelection();
            dtpNgaySinh.Checked = false;
            UpdateNgaySinhFormat();
        }

        private void HienThiDanhSach(List<SinhVien> danhSach)
        {
            dgvDanhSachSV.DataSource = null;
            dgvDanhSachSV.DataSource = danhSach;
        }


        private void HienThiThongTinChiTiet(SinhVien sv)
        {
            txtMSSV.Text = sv.MSSV;
            txtHoLot.Text = sv.HoVaTenLot;
            txtTen.Text = sv.Ten;
            dtpNgaySinh.Value = sv.NgaySinh;
            txtCMND.Text = sv.SoCMND;
            txtSoDT.Text = sv.SoDT;
            txtDiaChi.Text = sv.DiaChi;
            cboLop.SelectedItem = sv.Lop;

            if (sv.GioiTinh == "Nam")
                rbNam.Checked = true;
            else
                rbNu.Checked = true;

            if (!string.IsNullOrEmpty(sv.Lop) && !cboLop.Items.Contains(sv.Lop))
            {
                cboLop.Items.Add(sv.Lop);
            }

            foreach (Control control in flowLayoutPanelMonHoc.Controls)
            {
                if (control is CheckBox chk)
                {
                    chk.Checked = sv.MonHocDangKy.Contains(chk.Text);
                }
            }
        }

        private SinhVien LayThongTinTuForm()
        {
            var sv = new SinhVien();

            sv.MSSV = txtMSSV.Text;
            sv.HoVaTenLot = txtHoLot.Text;
            sv.Ten = txtTen.Text;
            sv.NgaySinh = dtpNgaySinh.Value;
            sv.SoCMND = txtCMND.Text;
            sv.SoDT = txtSoDT.Text;
            sv.DiaChi = txtDiaChi.Text;
            sv.Lop = cboLop.SelectedItem.ToString();
            sv.GioiTinh = rbNam.Checked ? "Nam" : "Nữ";

            sv.MonHocDangKy.Clear();
            foreach (Control control in flowLayoutPanelMonHoc.Controls)
            {
                if (control is CheckBox chk && chk.Checked)
                {
                    sv.MonHocDangKy.Add(chk.Text);
                }
            }

            return sv;
        }

        private bool ValidateInput()
        {
            if ((txtMSSV.Text.Length !=7))
            {
                MessageBox.Show("Mã số sinh viên không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoLot.Text))
            {
                MessageBox.Show("Họ và tên lót không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoLot.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Tên không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTen.Focus();
                return false;
            }

            if (cboLop.SelectedItem == null)
            {
                MessageBox.Show("Bạn phải chọn một lớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLop.Focus();
                return false;
            }

            if (!rbNam.Checked && !rbNu.Checked)
            {
                MessageBox.Show("Bạn phải chọn giới tính!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if ((txtCMND.Text.Length != 9))
            {
                MessageBox.Show("Số chứng minh nhân dân không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCMND.Focus();
                return false;
            }

            if ((txtSoDT.Text.Length != 12))
            {
                MessageBox.Show("Số điện thoại không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoDT.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Địa chỉ không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus();
                return false;
            }
            return true;
        }


        private void dgvDanhSachSV_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhSachSV.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvDanhSachSV.SelectedRows[0];

                SinhVien selectedStudent = (SinhVien)selectedRow.DataBoundItem;

                if (selectedStudent != null)
                {
                    HienThiThongTinChiTiet(selectedStudent);
                }
                btnCapNhat.Enabled = true;
                btnThem.Enabled = false;
                txtMSSV.ReadOnly = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                var sv = LayThongTinTuForm();
                qlsv.Them(sv);
                HienThiDanhSach(qlsv.DanhSachSV);
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            var sv = LayThongTinTuForm();
            qlsv.CapNhat(sv);
            HienThiDanhSach(qlsv.DanhSachSV);
            MessageBox.Show("Cập nhật thành công!", "Thông báo");

            ClearForm();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var dr = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?",
                                     "Xác nhận",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void tsmiThemMonHoc_Click(object sender, EventArgs e)
        {
            string tenMonHoc = Interaction.InputBox("Nhập tên môn học mới:", "Thêm môn học", "");

            if (!string.IsNullOrWhiteSpace(tenMonHoc))
            {
                bool daTonTai = false;
                foreach (Control control in flowLayoutPanelMonHoc.Controls)
                {
                    if (control is CheckBox chk)
                    {
                        if (string.Equals(chk.Text, tenMonHoc, StringComparison.CurrentCultureIgnoreCase))
                        {
                            daTonTai = true;
                            break;
                        }
                    }
                }

                if (daTonTai)
                {
                    MessageBox.Show($"Môn học '{tenMonHoc}' đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CheckBox newCheckBox = new CheckBox();
                newCheckBox.Text = tenMonHoc;
                newCheckBox.AutoSize = true;
                newCheckBox.ContextMenuStrip = cmsSubjectActions;
                flowLayoutPanelMonHoc.Controls.Add(newCheckBox);

                MessageBox.Show($"Đã thêm môn '{tenMonHoc}'!", "Thông báo");
            }
            SaveConfig();
        }

        private void tsmiXoaMonHoc_Click(object sender, EventArgs e)
        {
            Control sourceControl = cmsSubjectActions.SourceControl;

            if (sourceControl is CheckBox)
            {
                CheckBox chkToDelete = (CheckBox)sourceControl;

                var dr = MessageBox.Show($"Bạn có chắc chắn muốn xóa môn '{chkToDelete.Text}'?",
                                         "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (dr == DialogResult.Yes)
                {
                    flowLayoutPanelMonHoc.Controls.Remove(chkToDelete);
                    chkToDelete.Dispose();
                }
            }
            SaveConfig();
        }

        private void tsmiXoaSinhVien_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachSV.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa.", "Thông báo");
                return;
            }

            var dr = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên đang chọn?",
                                     "Xác nhận xóa",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                string mssv = dgvDanhSachSV.SelectedRows[0].Cells["MSSV"].Value.ToString();
                qlsv.Xoa(mssv);
                HienThiDanhSach(qlsv.DanhSachSV);
                MessageBox.Show("Đã xóa sinh viên thành công!", "Thông báo");
            }
        }

        private void tsmiThemLop_Click(object sender, EventArgs e)
        {
            string tenLop = Interaction.InputBox("Nhập tên lớp mới:", "Thêm Lớp", "");

            if (!string.IsNullOrWhiteSpace(tenLop))
            {
                if (cboLop.Items.Contains(tenLop))
                {
                    MessageBox.Show("Lớp này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    cboLop.Items.Add(tenLop);
                    cboLop.SelectedItem = tenLop;
                }
            }
            SaveConfig();
        }

        private void tsmiXoaLop_Click(object sender, EventArgs e)
        {
            if (cboLop.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn một lớp để xóa.", "Thông báo");
                return;
            }

            string lopCanXoa = cboLop.SelectedItem.ToString();

            var dr = MessageBox.Show($"Bạn có chắc chắn muốn xóa lớp '{lopCanXoa}'?",
                                     "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                cboLop.Items.Remove(lopCanXoa);
            }
            SaveConfig();
        }

        private void btnQuanLyLop_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            System.Drawing.Point point = new System.Drawing.Point(0, btn.Height);

            cmsLopActions.Show(btn, point);
        }

        private void dtpNgaySinh_ValueChanged(object sender, EventArgs e)
        {
            UpdateNgaySinhFormat();
        }

        

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            frmSearch searchForm = new frmSearch();

            if (searchForm.ShowDialog() == DialogResult.OK)
            {
                string tieuChi = searchForm.TieuChiTimKiem;
                string tuKhoa = searchForm.TuKhoa;

                List<SinhVien> ketQua = qlsv.TimKiem(tuKhoa, tieuChi);

                HienThiDanhSach(ketQua);

                MessageBox.Show($"Tìm thấy {ketQua.Count} sinh viên.", "Kết quả tìm kiếm");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (qlsv != null)
            {
                HienThiDanhSach(qlsv.DanhSachSV);
            }
            ClearForm();
            btnCapNhat.Enabled = false;
            btnThem.Enabled = true;
        }



        private void SaveConfig()
        {
            var config = new AppConfig();

            foreach (var item in cboLop.Items)
            {
                config.DanhSachLop.Add(item.ToString());
            }

            foreach (Control control in flowLayoutPanelMonHoc.Controls)
            {
                if (control is CheckBox chk)
                {
                    config.DanhSachMonHoc.Add(chk.Text);
                }
            }

            string json = JsonConvert.SerializeObject(config, Formatting.Indented);
            File.WriteAllText(configFile, json);
        }

        private void LoadConfig()
        {
            if (File.Exists(configFile))
            {
                string json = File.ReadAllText(configFile);
                var config = JsonConvert.DeserializeObject<AppConfig>(json);

                cboLop.Items.Clear();
                flowLayoutPanelMonHoc.Controls.Clear();

                foreach (var lop in config.DanhSachLop)
                {
                    cboLop.Items.Add(lop);
                }

                foreach (var tenMonHoc in config.DanhSachMonHoc)
                {
                    CheckBox newCheckBox = new CheckBox();
                    newCheckBox.Text = tenMonHoc;
                    newCheckBox.AutoSize = true;
                    newCheckBox.ContextMenuStrip = cmsSubjectActions;
                    flowLayoutPanelMonHoc.Controls.Add(newCheckBox);
                }
            }
        }

        private void dgvDanhSachSV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtMSSV_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
