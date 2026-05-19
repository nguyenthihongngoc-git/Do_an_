using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI
{
    public partial class frmHocSinh : Form
    {
        private HocSinhBLL hocSinhBLL = new HocSinhBLL();
        private LopHocBLL lopHocBLL = new LopHocBLL();

        public frmHocSinh()
        {
            InitializeComponent();
        }

        private void frmHocSinh_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            LoadLopHoc();
            LoadDanhSachHocSinh();
            LamMoi();
           
        }

        private void KhoiTaoComboBox()
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Đang học");
            cboTrangThai.Items.Add("Tốt nghiệp");
            cboTrangThai.Items.Add("Ngừng học");

            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLop.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadLopHoc()
        {
            DataTable dtLop = lopHocBLL.LayDanhSach();

            cboLop.DataSource = dtLop.Copy();
            cboLop.DisplayMember = "ten_lop";
            cboLop.ValueMember = "ma_lop";

            DataTable dtLocLop = dtLop.Copy();

            DataRow row = dtLocLop.NewRow();
            row["ma_lop"] = 0;
            row["ten_lop"] = "Tất cả";
            row["khoi"] = 0;
            dtLocLop.Rows.InsertAt(row, 0);

            cboLocLop.DataSource = dtLocLop;
            cboLocLop.DisplayMember = "ten_lop";
            cboLocLop.ValueMember = "ma_lop";
        }

        private void LoadDanhSachHocSinh()
        {
            dgvHocSinh.DataSource = hocSinhBLL.LayDanhSach();
            DinhDangDataGridView();
        }

        private void DinhDangDataGridView()
        {
            if (dgvHocSinh.Columns.Count == 0)
            {
                return;
            }

            dgvHocSinh.Columns["ma_hoc_sinh"].HeaderText = "Mã HS";
            dgvHocSinh.Columns["ho_ten"].HeaderText = "Họ tên";
            dgvHocSinh.Columns["ngay_sinh"].HeaderText = "Ngày sinh";
            dgvHocSinh.Columns["gioi_tinh"].HeaderText = "Giới tính";
            dgvHocSinh.Columns["ten_lop"].HeaderText = "Lớp";
            dgvHocSinh.Columns["trang_thai"].HeaderText = "Trạng thái";

            dgvHocSinh.Columns["ma_lop"].Visible = false;

            dgvHocSinh.ReadOnly = true;
            dgvHocSinh.AllowUserToAddRows = false;
            dgvHocSinh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHocSinh.MultiSelect = false;
            dgvHocSinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private HocSinhDTO LayThongTinTuForm()
        {
            HocSinhDTO hs = new HocSinhDTO();

            if (!string.IsNullOrWhiteSpace(txtMaHocSinh.Text))
            {
                hs.MaHocSinh = Convert.ToInt32(txtMaHocSinh.Text);
            }

            hs.HoTen = txtHoTen.Text.Trim();
            hs.NgaySinh = dtpNgaySinh.Value.Date;
            hs.GioiTinh = cboGioiTinh.Text;
            hs.MaLop = Convert.ToInt32(cboLop.SelectedValue);
            hs.TrangThai = cboTrangThai.Text;

            return hs;
        }

        private void LamMoi()
        {
            txtMaHocSinh.Clear();
            txtHoTen.Clear();
            txtTimKiem.Clear();

            dtpNgaySinh.Value = DateTime.Now;

            if (cboGioiTinh.Items.Count > 0)
            {
                cboGioiTinh.SelectedIndex = 0;
            }

            if (cboTrangThai.Items.Count > 0)
            {
                cboTrangThai.SelectedIndex = 0;
            }

            if (cboLop.Items.Count > 0)
            {
                cboLop.SelectedIndex = 0;
            }

            if (cboLocLop.Items.Count > 0)
            {
                cboLocLop.SelectedIndex = 0;
            }

            txtHoTen.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            HocSinhDTO hs = LayThongTinTuForm();

            string ketQua = hocSinhBLL.Them(hs);

            if (ketQua == "OK")
            {
                MessageBox.Show("Thêm học sinh thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachHocSinh();
                LamMoi();
            }
            else
            {
                MessageBox.Show(ketQua, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            HocSinhDTO hs = LayThongTinTuForm();

            string ketQua = hocSinhBLL.Sua(hs);

            if (ketQua == "OK")
            {
                MessageBox.Show("Sửa học sinh thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachHocSinh();
                LamMoi();
            }
            else
            {
                MessageBox.Show(ketQua, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHocSinh.Text))
            {
                MessageBox.Show("Vui lòng chọn học sinh cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa học sinh này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                return;
            }

            int maHocSinh = Convert.ToInt32(txtMaHocSinh.Text);

            string ketQua = hocSinhBLL.Xoa(maHocSinh);

            if (ketQua == "OK")
            {
                MessageBox.Show("Xóa học sinh thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachHocSinh();
                LamMoi();
            }
            else
            {
                MessageBox.Show(ketQua, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDanhSachHocSinh();
            LamMoi();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            dgvHocSinh.DataSource = hocSinhBLL.TimKiem(tuKhoa);
            DinhDangDataGridView();
        }

        private void cboLocLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLocLop.SelectedValue == null)
            {
                return;
            }

            if (int.TryParse(cboLocLop.SelectedValue.ToString(), out int maLop))
            {
                dgvHocSinh.DataSource = hocSinhBLL.LocTheoLop(maLop);
                DinhDangDataGridView();
            }
        }

        private void dgvHocSinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvHocSinh.Rows[e.RowIndex];

            txtMaHocSinh.Text = row.Cells["ma_hoc_sinh"].Value.ToString();
            txtHoTen.Text = row.Cells["ho_ten"].Value.ToString();

            if (row.Cells["ngay_sinh"].Value != DBNull.Value)
            {
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["ngay_sinh"].Value);
            }

            cboGioiTinh.Text = row.Cells["gioi_tinh"].Value.ToString();
            cboLop.SelectedValue = Convert.ToInt32(row.Cells["ma_lop"].Value);
            cboTrangThai.Text = row.Cells["trang_thai"].Value.ToString();
        }

    }
}
