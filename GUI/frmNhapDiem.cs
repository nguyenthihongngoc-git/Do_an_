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
    public partial class frmNhapDiem : Form
    {
        private NhapDiemBLL bll = new NhapDiemBLL();
        public frmNhapDiem()
        {
            InitializeComponent();
        }
        private void frmNhapDiem_Load(object sender, EventArgs e)
        {
            KhoiTaoForm();
            LoadComboBox();
        }

        private void KhoiTaoForm()
        {
            cboNamHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDiem.DropDownStyle = ComboBoxStyle.DropDownList;

            numLanDiem.Minimum = 1;
            numLanDiem.Maximum = 10;
            numLanDiem.Value = 1;

            dgvNhapDiem.AllowUserToAddRows = false;
            dgvNhapDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhapDiem.MultiSelect = false;
            dgvNhapDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadComboBox()
        {
            LoadNamHoc();
            if (cboNamHoc.Items.Count > 0)
            {
                LoadHocKyTheoNamHoc();
            }

            LoadLopHoc();
            LoadMonHoc();
            LoadLoaiDiem();
        }

        private void LoadNamHoc()
        {
            DataTable dt = bll.LayNamHoc();

            cboNamHoc.DataSource = dt;
            cboNamHoc.DisplayMember = "ten_nam_hoc";
            cboNamHoc.ValueMember = "ma_nam_hoc";

            if (cboNamHoc.Items.Count > 0)
            {
                cboNamHoc.SelectedIndex = 0;
            }
        }

        private void LoadHocKyTheoNamHoc()
        {
            if (cboNamHoc.SelectedValue == null)
            {
                return;
            }

            if (!int.TryParse(cboNamHoc.SelectedValue.ToString(), out int maNamHoc))
            {
                return;
            }

            DataTable dt = bll.LayHocKyTheoNamHoc(maNamHoc);

            cboHocKy.DataSource = dt;
            cboHocKy.DisplayMember = "ten_hoc_ky";
            cboHocKy.ValueMember = "ma_hoc_ky";

            if (cboHocKy.Items.Count > 0)
            {
                cboHocKy.SelectedIndex = 0;
            }
        }

        private void LoadLopHoc()
        {
            DataTable dt = bll.LayLopHoc();

            cboLop.DataSource = dt;
            cboLop.DisplayMember = "ten_lop";
            cboLop.ValueMember = "ma_lop";

            if (cboLop.Items.Count > 0)
            {
                cboLop.SelectedIndex = 0;
            }
        }

        private void LoadMonHoc()
        {
            DataTable dt = bll.LayMonHoc();

            cboMonHoc.DataSource = dt;
            cboMonHoc.DisplayMember = "ten_mon";
            cboMonHoc.ValueMember = "ma_mon";

            if (cboMonHoc.Items.Count > 0)
            {
                cboMonHoc.SelectedIndex = 0;
            }
        }

        private void LoadLoaiDiem()
        {
            DataTable dt = bll.LayLoaiDiem();

            cboLoaiDiem.DataSource = dt;
            cboLoaiDiem.DisplayMember = "ten_loai_diem";
            cboLoaiDiem.ValueMember = "ma_loai_diem";

            if (cboLoaiDiem.Items.Count > 0)
            {
                cboLoaiDiem.SelectedIndex = 0;
            }
        }

        private void cboNamHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHocKyTheoNamHoc();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            HienThiDanhSachNhapDiem();
        }

        private void HienThiDanhSachNhapDiem()
        {
            if (cboLop.SelectedValue == null ||
                cboMonHoc.SelectedValue == null ||
                cboHocKy.SelectedValue == null ||
                cboLoaiDiem.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int maLop = Convert.ToInt32(cboLop.SelectedValue);
            int maMon = Convert.ToInt32(cboMonHoc.SelectedValue);
            int maHocKy = Convert.ToInt32(cboHocKy.SelectedValue);
            int maLoaiDiem = Convert.ToInt32(cboLoaiDiem.SelectedValue);
            int lanDiem = Convert.ToInt32(numLanDiem.Value);

            DataTable dt = bll.LayDanhSachNhapDiem(
                maLop,
                maMon,
                maHocKy,
                maLoaiDiem,
                lanDiem
            );

            dgvNhapDiem.DataSource = dt;

            DinhDangDataGridView();
        }

        private void DinhDangDataGridView()
        {
            if (dgvNhapDiem.Columns.Count == 0)
            {
                return;
            }

            dgvNhapDiem.Columns["ma_hoc_sinh"].HeaderText = "Mã HS";
            dgvNhapDiem.Columns["ho_ten"].HeaderText = "Họ tên";
            dgvNhapDiem.Columns["diem_so"].HeaderText = "Điểm";

            dgvNhapDiem.Columns["ma_hoc_sinh"].ReadOnly = true;
            dgvNhapDiem.Columns["ho_ten"].ReadOnly = true;
            dgvNhapDiem.Columns["diem_so"].ReadOnly = false;

            dgvNhapDiem.Columns["ma_hoc_sinh"].Width = 80;
            dgvNhapDiem.Columns["ho_ten"].Width = 250;
            dgvNhapDiem.Columns["diem_so"].Width = 100;

            dgvNhapDiem.AllowUserToAddRows = false;
            dgvNhapDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhapDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnLuuDiem_Click(object sender, EventArgs e)
        {
            if (dgvNhapDiem.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có danh sách học sinh để lưu điểm!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int maMon = Convert.ToInt32(cboMonHoc.SelectedValue);
            int maHocKy = Convert.ToInt32(cboHocKy.SelectedValue);
            int maLoaiDiem = Convert.ToInt32(cboLoaiDiem.SelectedValue);
            int lanDiem = Convert.ToInt32(numLanDiem.Value);

            int soDongLuu = 0;

            foreach (DataGridViewRow row in dgvNhapDiem.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                object giaTriDiem = row.Cells["diem_so"].Value;

                if (giaTriDiem == null || giaTriDiem == DBNull.Value || giaTriDiem.ToString().Trim() == "")
                {
                    continue;
                }

                if (!decimal.TryParse(giaTriDiem.ToString(), out decimal diemSo))
                {
                    MessageBox.Show("Điểm của học sinh " + row.Cells["ho_ten"].Value.ToString() + " không hợp lệ!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (diemSo < 0 || diemSo > 10)
                {
                    MessageBox.Show("Điểm của học sinh " + row.Cells["ho_ten"].Value.ToString() + " phải từ 0 đến 10!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DiemDTO diem = new DiemDTO();
                diem.MaHocSinh = Convert.ToInt32(row.Cells["ma_hoc_sinh"].Value);
                diem.MaMon = maMon;
                diem.MaHocKy = maHocKy;
                diem.MaLoaiDiem = maLoaiDiem;
                diem.DiemSo = diemSo;
                diem.LanDiem = lanDiem;
                diem.NgayNhap = DateTime.Now;

                string ketQua = bll.LuuDiem(diem);

                if (ketQua == "OK")
                {
                    soDongLuu++;
                }
                else
                {
                    MessageBox.Show(ketQua,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            MessageBox.Show("Lưu điểm thành công! Số dòng đã lưu: " + soDongLuu,
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            HienThiDanhSachNhapDiem();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (cboNamHoc.Items.Count > 0)
            {
                cboNamHoc.SelectedIndex = 0;
            }

            if (cboLop.Items.Count > 0)
            {
                cboLop.SelectedIndex = 0;
            }

            if (cboMonHoc.Items.Count > 0)
            {
                cboMonHoc.SelectedIndex = 0;
            }

            if (cboLoaiDiem.Items.Count > 0)
            {
                cboLoaiDiem.SelectedIndex = 0;
            }

            numLanDiem.Value = 1;

            dgvNhapDiem.DataSource = null;
        }

        private void dgvNhapDiem_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvNhapDiem.CurrentCell.ColumnIndex == dgvNhapDiem.Columns["diem_so"].Index)
            {
                TextBox txt = e.Control as TextBox;

                if (txt != null)
                {
                    txt.KeyPress -= ChiChoNhapSoVaDauCham;
                    txt.KeyPress += ChiChoNhapSoVaDauCham;
                }
            }
        }

        private void ChiChoNhapSoVaDauCham(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

    }
}
