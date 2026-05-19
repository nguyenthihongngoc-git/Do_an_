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

namespace GUI
{
    public partial class frmDanhMuc : Form
    {
        private DanhMucBLL bll = new DanhMucBLL();
        public frmDanhMuc()
        {
            InitializeComponent();
        }

        private void frmDanhMuc_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();

            LoadLopHoc();
            LoadMonHoc();
            LoadNamHoc();
            LoadHocKy();
            LoadLoaiDiem();

            LamMoiLop();
            LamMoiMon();
            LamMoiNamHoc();
            LamMoiHocKy();
            LamMoiLoaiDiem();
        }

        private void KhoiTaoComboBox()
        {
            cboKhoi.Items.Clear();
            cboKhoi.Items.Add(10);
            cboKhoi.Items.Add(11);
            cboKhoi.Items.Add(12);
            cboKhoi.DropDownStyle = ComboBoxStyle.DropDownList;

            cboTenHocKy.Items.Clear();
            cboTenHocKy.Items.Add("Học kỳ 1");
            cboTenHocKy.Items.Add("Học kỳ 2");
            cboTenHocKy.DropDownStyle = ComboBoxStyle.DropDownList;

            cboNamHoc.DropDownStyle = ComboBoxStyle.DropDownList;

            numHeSoMon.Minimum = 1;
            numHeSoMon.Maximum = 10;

            numHeSoLoaiDiem.Minimum = 1;
            numHeSoLoaiDiem.Maximum = 10;
        }
        #region Xử lý tab Lớp học  
        // ===================== LỚP HỌC =====================

        private void LoadLopHoc()
        {
            dgvLopHoc.DataSource = bll.LayLopHoc();

            if (dgvLopHoc.Columns.Count > 0)
            {
                dgvLopHoc.Columns["ma_lop"].HeaderText = "Mã lớp";
                dgvLopHoc.Columns["ten_lop"].HeaderText = "Tên lớp";
                dgvLopHoc.Columns["khoi"].HeaderText = "Khối";

                dgvLopHoc.ReadOnly = true;
                dgvLopHoc.AllowUserToAddRows = false;
                dgvLopHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvLopHoc.MultiSelect = false;
                dgvLopHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void LamMoiLop()
        {
            txtMaLop.Clear();
            txtTenLop.Clear();

            if (cboKhoi.Items.Count > 0)
                cboKhoi.SelectedIndex = 0;

            txtTenLop.Focus();
        }

        private void btnThemLop_Click(object sender, EventArgs e)
        {
            string tenLop = txtTenLop.Text.Trim();
            int khoi = Convert.ToInt32(cboKhoi.Text);

            string ketQua = bll.ThemLopHoc(tenLop, khoi);

            if (ketQua == "OK")
            {
                MessageBox.Show("Thêm lớp học thành công!");
                LoadLopHoc();
                LamMoiLop();
            }
            else
            {
                MessageBox.Show(ketQua);
            }
        }

        private void btnSuaLop_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp cần sửa!");
                return;
            }

            int maLop = Convert.ToInt32(txtMaLop.Text);
            string tenLop = txtTenLop.Text.Trim();
            int khoi = Convert.ToInt32(cboKhoi.Text);

            string ketQua = bll.SuaLopHoc(maLop, tenLop, khoi);

            if (ketQua == "OK")
            {
                MessageBox.Show("Sửa lớp học thành công!");
                LoadLopHoc();
                LamMoiLop();
            }
            else
            {
                MessageBox.Show(ketQua);
            }
        }

        private void btnXoaLop_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text))
            {
                MessageBox.Show("Vui lòng chọn lớp cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa lớp này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            int maLop = Convert.ToInt32(txtMaLop.Text);

            try
            {
                string ketQua = bll.XoaLopHoc(maLop);

                if (ketQua == "OK")
                {
                    MessageBox.Show("Xóa lớp học thành công!");
                    LoadLopHoc();
                    LamMoiLop();
                }
                else
                {
                    MessageBox.Show(ketQua);
                }
            }
            catch
            {
                MessageBox.Show("Không thể xóa lớp này vì đang có học sinh thuộc lớp này!");
            }
        }

        private void btnLamMoiLop_Click(object sender, EventArgs e)
        {
            LamMoiLop();
            LoadLopHoc();
        }

        private void dgvLopHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLopHoc.Rows[e.RowIndex];

            txtMaLop.Text = row.Cells["ma_lop"].Value.ToString();
            txtTenLop.Text = row.Cells["ten_lop"].Value.ToString();
            cboKhoi.Text = row.Cells["khoi"].Value.ToString();
        }
        #endregion
        #region Xử lý tab Môn học 
        // ===================== MÔN HỌC =====================

        private void LoadMonHoc()
        {
            dgvMonHoc.DataSource = bll.LayMonHoc();

            if (dgvMonHoc.Columns.Count > 0)
            {
                dgvMonHoc.Columns["ma_mon"].HeaderText = "Mã môn";
                dgvMonHoc.Columns["ten_mon"].HeaderText = "Tên môn";
                dgvMonHoc.Columns["he_so_mon"].HeaderText = "Hệ số môn";

                dgvMonHoc.ReadOnly = true;
                dgvMonHoc.AllowUserToAddRows = false;
                dgvMonHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMonHoc.MultiSelect = false;
                dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void LamMoiMon()
        {
            txtMaMon.Clear();
            txtTenMon.Clear();
            numHeSoMon.Value = 1;
            txtTenMon.Focus();
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            string ketQua = bll.ThemMonHoc(txtTenMon.Text.Trim(), Convert.ToInt32(numHeSoMon.Value));

            if (ketQua == "OK")
            {
                MessageBox.Show("Thêm môn học thành công!");
                LoadMonHoc();
                LamMoiMon();
            }
            else
            {
                MessageBox.Show(ketQua);
            }
        }

        private void btnSuaMon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng chọn môn cần sửa!");
                return;
            }

            int maMon = Convert.ToInt32(txtMaMon.Text);
            string tenMon = txtTenMon.Text.Trim();
            int heSoMon = Convert.ToInt32(numHeSoMon.Value);

            string ketQua = bll.SuaMonHoc(maMon, tenMon, heSoMon);

            if (ketQua == "OK")
            {
                MessageBox.Show("Sửa môn học thành công!");
                LoadMonHoc();
                LamMoiMon();
            }
            else
            {
                MessageBox.Show(ketQua);
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng chọn môn cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa môn này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            try
            {
                int maMon = Convert.ToInt32(txtMaMon.Text);
                string ketQua = bll.XoaMonHoc(maMon);

                if (ketQua == "OK")
                {
                    MessageBox.Show("Xóa môn học thành công!");
                    LoadMonHoc();
                    LamMoiMon();
                }
                else
                {
                    MessageBox.Show(ketQua);
                }
            }
            catch
            {
                MessageBox.Show("Không thể xóa môn này vì đã có dữ liệu điểm liên quan!");
            }
        }

        private void btnLamMoiMon_Click(object sender, EventArgs e)
        {
            LamMoiMon();
            LoadMonHoc();
        }

        private void dgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvMonHoc.Rows[e.RowIndex];

            txtMaMon.Text = row.Cells["ma_mon"].Value.ToString();
            txtTenMon.Text = row.Cells["ten_mon"].Value.ToString();
            numHeSoMon.Value = Convert.ToDecimal(row.Cells["he_so_mon"].Value);
        }
        #endregion
        #region Xử lý tab Năm học 
        // ===================== NĂM HỌC =====================

        private void LoadNamHoc()
        {
            dgvNamHoc.DataSource = bll.LayNamHoc();

            if (dgvNamHoc.Columns.Count > 0)
            {
                dgvNamHoc.Columns["ma_nam_hoc"].HeaderText = "Mã năm học";
                dgvNamHoc.Columns["ten_nam_hoc"].HeaderText = "Tên năm học";

                dgvNamHoc.ReadOnly = true;
                dgvNamHoc.AllowUserToAddRows = false;
                dgvNamHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvNamHoc.MultiSelect = false;
                dgvNamHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            LoadComboNamHoc();
        }

        private void LoadComboNamHoc()
        {
            DataTable dt = bll.LayNamHoc();

            cboNamHoc.DataSource = dt;
            cboNamHoc.DisplayMember = "ten_nam_hoc";
            cboNamHoc.ValueMember = "ma_nam_hoc";
        }

        private void LamMoiNamHoc()
        {
            txtMaNamHoc.Clear();
            txtTenNamHoc.Clear();
            txtTenNamHoc.Focus();
        }

        private void btnThemNamHoc_Click(object sender, EventArgs e)
        {
            string ketQua = bll.ThemNamHoc(txtTenNamHoc.Text.Trim());

            if (ketQua == "OK")
            {
                MessageBox.Show("Thêm năm học thành công!");
                LoadNamHoc();
                LoadHocKy();
                LamMoiNamHoc();
            }
            else
            {
                MessageBox.Show(ketQua);
            }
        }

        private void btnSuaNamHoc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNamHoc.Text))
            {
                MessageBox.Show("Vui lòng chọn năm học cần sửa!");
                return;
            }

            int maNamHoc = Convert.ToInt32(txtMaNamHoc.Text);
            string tenNamHoc = txtTenNamHoc.Text.Trim();

            string ketQua = bll.SuaNamHoc(maNamHoc, tenNamHoc);

            if (ketQua == "OK")
            {
                MessageBox.Show("Sửa năm học thành công!");
                LoadNamHoc();
                LoadHocKy();
                LamMoiNamHoc();
            }
            else
            {
                MessageBox.Show(ketQua);
            }
        }

        private void btnXoaNamHoc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNamHoc.Text))
            {
                MessageBox.Show("Vui lòng chọn năm học cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa năm học này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            try
            {
                int maNamHoc = Convert.ToInt32(txtMaNamHoc.Text);
                string ketQua = bll.XoaNamHoc(maNamHoc);

                if (ketQua == "OK")
                {
                    MessageBox.Show("Xóa năm học thành công!");
                    LoadNamHoc();
                    LoadHocKy();
                    LamMoiNamHoc();
                }
                else
                {
                    MessageBox.Show(ketQua);
                }
            }
            catch
            {
                MessageBox.Show("Không thể xóa năm học này vì đã có học kỳ liên quan!");
            }
        }

        private void btnLamMoiNamHoc_Click(object sender, EventArgs e)
        {
            LamMoiNamHoc();
            LoadNamHoc();
        }

        private void dgvNamHoc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvNamHoc.Rows[e.RowIndex];

            txtMaNamHoc.Text = row.Cells["ma_nam_hoc"].Value.ToString();
            txtTenNamHoc.Text = row.Cells["ten_nam_hoc"].Value.ToString();
        }
        #endregion
        #region Xử lý tab Học kỳ 
        // ===================== HỌC KỲ =====================

        private void LoadHocKy()
        {
            dgvHocKy.DataSource = bll.LayHocKy();

            if (dgvHocKy.Columns.Count > 0)
            {
                dgvHocKy.Columns["ma_hoc_ky"].HeaderText = "Mã học kỳ";
                dgvHocKy.Columns["ten_hoc_ky"].HeaderText = "Tên học kỳ";
                dgvHocKy.Columns["ten_nam_hoc"].HeaderText = "Năm học";

                dgvHocKy.Columns["ma_nam_hoc"].Visible = false;

                dgvHocKy.ReadOnly = true;
                dgvHocKy.AllowUserToAddRows = false;
                dgvHocKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvHocKy.MultiSelect = false;
                dgvHocKy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void LamMoiHocKy()
        {
            txtMaHocKy.Clear();

            if (cboTenHocKy.Items.Count > 0)
                cboTenHocKy.SelectedIndex = 0;

            if (cboNamHoc.Items.Count > 0)
                cboNamHoc.SelectedIndex = 0;
        }

        private void btnThemHocKy_Click(object sender, EventArgs e)
        {
            string tenHocKy = cboTenHocKy.Text;
            int maNamHoc = Convert.ToInt32(cboNamHoc.SelectedValue);

            try
            {
                string ketQua = bll.ThemHocKy(tenHocKy, maNamHoc);

                if (ketQua == "OK")
                {
                    MessageBox.Show("Thêm học kỳ thành công!");
                    LoadHocKy();
                    LamMoiHocKy();
                }
                else
                {
                    MessageBox.Show(ketQua);
                }
            }
            catch
            {
                MessageBox.Show("Học kỳ này đã tồn tại trong năm học đã chọn!");
            }
        }

        private void btnSuaHocKy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHocKy.Text))
            {
                MessageBox.Show("Vui lòng chọn học kỳ cần sửa!");
                return;
            }

            int maHocKy = Convert.ToInt32(txtMaHocKy.Text);
            string tenHocKy = cboTenHocKy.Text;
            int maNamHoc = Convert.ToInt32(cboNamHoc.SelectedValue);

            try
            {
                string ketQua = bll.SuaHocKy(maHocKy, tenHocKy, maNamHoc);

                if (ketQua == "OK")
                {
                    MessageBox.Show("Sửa học kỳ thành công!");
                    LoadHocKy();
                    LamMoiHocKy();
                }
                else
                {
                    MessageBox.Show(ketQua);
                }
            }
            catch
            {
                MessageBox.Show("Học kỳ này đã tồn tại trong năm học đã chọn!");
            }
        }

        private void btnXoaHocKy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHocKy.Text))
            {
                MessageBox.Show("Vui lòng chọn học kỳ cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa học kỳ này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            try
            {
                int maHocKy = Convert.ToInt32(txtMaHocKy.Text);
                string ketQua = bll.XoaHocKy(maHocKy);

                if (ketQua == "OK")
                {
                    MessageBox.Show("Xóa học kỳ thành công!");
                    LoadHocKy();
                    LamMoiHocKy();
                }
                else
                {
                    MessageBox.Show(ketQua);
                }
            }
            catch
            {
                MessageBox.Show("Không thể xóa học kỳ này vì đã có dữ liệu điểm liên quan!");
            }
        }

        private void btnLamMoiHocKy_Click(object sender, EventArgs e)
        {
            LamMoiHocKy();
            LoadHocKy();
        }

        private void dgvHocKy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvHocKy.Rows[e.RowIndex];

            txtMaHocKy.Text = row.Cells["ma_hoc_ky"].Value.ToString();
            cboTenHocKy.Text = row.Cells["ten_hoc_ky"].Value.ToString();
            cboNamHoc.SelectedValue = Convert.ToInt32(row.Cells["ma_nam_hoc"].Value);
        }
        #endregion
        #region Xử lý tab Loại điểm 
        // ===================== LOẠI ĐIỂM =====================

        private void LoadLoaiDiem()
        {
            dgvLoaiDiem.DataSource = bll.LayLoaiDiem();

            if (dgvLoaiDiem.Columns.Count > 0)
            {
                dgvLoaiDiem.Columns["ma_loai_diem"].HeaderText = "Mã loại điểm";
                dgvLoaiDiem.Columns["ten_loai_diem"].HeaderText = "Tên loại điểm";
                dgvLoaiDiem.Columns["he_so"].HeaderText = "Hệ số";

                dgvLoaiDiem.ReadOnly = true;
                dgvLoaiDiem.AllowUserToAddRows = false;
                dgvLoaiDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvLoaiDiem.MultiSelect = false;
                dgvLoaiDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void LamMoiLoaiDiem()
        {
            txtMaLoaiDiem.Clear();
            txtTenLoaiDiem.Clear();
            numHeSoLoaiDiem.Value = 1;
            txtTenLoaiDiem.Focus();
        }

        private void btnThemLoaiDiem_Click(object sender, EventArgs e)
        {
            string tenLoaiDiem = txtTenLoaiDiem.Text.Trim();
            int heSo = Convert.ToInt32(numHeSoLoaiDiem.Value);

            string ketQua = bll.ThemLoaiDiem(tenLoaiDiem, heSo);

            if (ketQua == "OK")
            {
                MessageBox.Show("Thêm loại điểm thành công!");
                LoadLoaiDiem();
                LamMoiLoaiDiem();
            }
            else
            {
                MessageBox.Show(ketQua);
            }
        }

        private void btnSuaLoaiDiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoaiDiem.Text))
            {
                MessageBox.Show("Vui lòng chọn loại điểm cần sửa!");
                return;
            }

            int maLoaiDiem = Convert.ToInt32(txtMaLoaiDiem.Text);
            string tenLoaiDiem = txtTenLoaiDiem.Text.Trim();
            int heSo = Convert.ToInt32(numHeSoLoaiDiem.Value);

            string ketQua = bll.SuaLoaiDiem(maLoaiDiem, tenLoaiDiem, heSo);

            if (ketQua == "OK")
            {
                MessageBox.Show("Sửa loại điểm thành công!");
                LoadLoaiDiem();
                LamMoiLoaiDiem();
            }
            else
            {
                MessageBox.Show(ketQua);
            }
        }

        private void btnXoaLoaiDiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoaiDiem.Text))
            {
                MessageBox.Show("Vui lòng chọn loại điểm cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa loại điểm này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            try
            {
                int maLoaiDiem = Convert.ToInt32(txtMaLoaiDiem.Text);
                string ketQua = bll.XoaLoaiDiem(maLoaiDiem);

                if (ketQua == "OK")
                {
                    MessageBox.Show("Xóa loại điểm thành công!");
                    LoadLoaiDiem();
                    LamMoiLoaiDiem();
                }
                else
                {
                    MessageBox.Show(ketQua);
                }
            }
            catch
            {
                MessageBox.Show("Không thể xóa loại điểm này vì đã có điểm liên quan!");
            }
        }

        private void btnLamMoiLoaiDiem_Click(object sender, EventArgs e)
        {
            LamMoiLoaiDiem();
            LoadLoaiDiem();
        }

        private void dgvLoaiDiem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLoaiDiem.Rows[e.RowIndex];

            txtMaLoaiDiem.Text = row.Cells["ma_loai_diem"].Value.ToString();
            txtTenLoaiDiem.Text = row.Cells["ten_loai_diem"].Value.ToString();
            numHeSoLoaiDiem.Value = Convert.ToDecimal(row.Cells["he_so"].Value);
        }
        #endregion
    }
}
