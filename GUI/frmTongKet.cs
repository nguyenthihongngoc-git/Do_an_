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
    public partial class frmTongKet : Form
    {
        private TongKetBLL bll = new TongKetBLL();
        private bool dangLoad = false;
        public frmTongKet()
        {
            InitializeComponent();
        }

        private void frmTongKet_Load(object sender, EventArgs e)
        {
            dangLoad = true;

            KhoiTaoForm();

            LoadNamHocMon();
            LoadNamHocHK();
            LoadLopMon();
            LoadLopHK();
            LoadMonHoc();

            LoadHocKyMon();
            LoadHocKyHK();

            dangLoad = false;
        }

        private void KhoiTaoForm()
        {
            cboNamHocMon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKyMon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLopMon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList;

            cboNamHocHK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKyHK.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLopHK.DropDownStyle = ComboBoxStyle.DropDownList;

            dgvTongKetMon.AllowUserToAddRows = false;
            dgvTongKetMon.ReadOnly = true;
            dgvTongKetMon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTongKetMon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvTongKetHK.AllowUserToAddRows = false;
            dgvTongKetHK.ReadOnly = true;
            dgvTongKetHK.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTongKetHK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadComboBox()
        {
            //LoadNamHocMon();
            //LoadNamHocHK();
            //LoadLopMon();
            //LoadLopHK();
            //LoadMonHoc();
            LoadNamHocMon();
            LoadNamHocHK();

            LoadLopMon();
            LoadLopHK();

            LoadMonHoc();

            LoadHocKyMon();
            LoadHocKyHK();
        }

        private void LoadNamHocMon()
        {
            DataTable dt = bll.LayNamHoc();

            cboNamHocMon.DataSource = dt;
            cboNamHocMon.DisplayMember = "ten_nam_hoc";
            cboNamHocMon.ValueMember = "ma_nam_hoc";

            if (cboNamHocMon.Items.Count > 0)
            {
                cboNamHocMon.SelectedIndex = 0;
            }
        }

        private void LoadNamHocHK()
        {
            DataTable dt = bll.LayNamHoc();

            cboNamHocHK.DataSource = dt;
            cboNamHocHK.DisplayMember = "ten_nam_hoc";
            cboNamHocHK.ValueMember = "ma_nam_hoc";

            if (cboNamHocHK.Items.Count > 0)
            {
                cboNamHocHK.SelectedIndex = 0;
            }
        }

        private void LoadHocKyMon()
        {
            if (cboNamHocMon.SelectedValue == null)
                return;

            if (!int.TryParse(cboNamHocMon.SelectedValue.ToString(), out int maNamHoc))
                return;

            DataTable dt = bll.LayHocKyTheoNamHoc(maNamHoc);

            cboHocKyMon.DataSource = dt;
            cboHocKyMon.DisplayMember = "ten_hoc_ky";
            cboHocKyMon.ValueMember = "ma_hoc_ky";

            if (cboHocKyMon.Items.Count > 0)
                cboHocKyMon.SelectedIndex = 0;
        }

        private void LoadHocKyHK()
        {
            if (cboNamHocHK.SelectedValue == null)
                return;

            if (!int.TryParse(cboNamHocHK.SelectedValue.ToString(), out int maNamHoc))
                return;

            DataTable dt = bll.LayHocKyTheoNamHoc(maNamHoc);

            cboHocKyHK.DataSource = dt;
            cboHocKyHK.DisplayMember = "ten_hoc_ky";
            cboHocKyHK.ValueMember = "ma_hoc_ky";

            if (cboHocKyHK.Items.Count > 0)
                cboHocKyHK.SelectedIndex = 0;

        }

        private void LoadLopMon()
        {
            DataTable dt = bll.LayLopHoc();

            cboLopMon.DataSource = dt;
            cboLopMon.DisplayMember = "ten_lop";
            cboLopMon.ValueMember = "ma_lop";

            if (cboLopMon.Items.Count > 0)
            {
                cboLopMon.SelectedIndex = 0;
            }
        }

        private void LoadLopHK()
        {
            DataTable dt = bll.LayLopHoc();

            cboLopHK.DataSource = dt;
            cboLopHK.DisplayMember = "ten_lop";
            cboLopHK.ValueMember = "ma_lop";

            if (cboLopHK.Items.Count > 0)
            {
                cboLopHK.SelectedIndex = 0;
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

        private void cboNamHocMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoad) return;
            LoadHocKyMon();
        }

        private void cboNamHocHK_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoad) return;
            LoadHocKyHK();
        }

        private void btnTinhTongKetMon_Click(object sender, EventArgs e)
        {
            if (dangLoad) return;
            if (cboLopMon.SelectedValue == null ||
        cboMonHoc.SelectedValue == null ||
        cboHocKyMon.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin!");
                return;
            }

            if (!int.TryParse(cboLopMon.SelectedValue.ToString(), out int maLop))
            {
                MessageBox.Show("Lớp không hợp lệ!");
                return;
            }

            if (!int.TryParse(cboMonHoc.SelectedValue.ToString(), out int maMon))
            {
                MessageBox.Show("Môn học không hợp lệ!");
                return;
            }

            if (!int.TryParse(cboHocKyMon.SelectedValue.ToString(), out int maHocKy))
            {
                MessageBox.Show("Học kỳ không hợp lệ!");
                return;
            }

            DataTable dt = bll.TinhTongKetMon(maLop, maMon, maHocKy);

            dgvTongKetMon.DataSource = dt;
            DinhDangTongKetMon();

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu điểm để tổng kết!");
            }
        }

        private void DinhDangTongKetMon()
        {
            if (dgvTongKetMon.Columns.Count == 0)
                return;

            dgvTongKetMon.Columns["ma_hoc_sinh"].HeaderText = "Mã HS";
            dgvTongKetMon.Columns["ho_ten"].HeaderText = "Họ tên";
            dgvTongKetMon.Columns["diem_tb_mon"].HeaderText = "Điểm TB môn";
            dgvTongKetMon.Columns["xep_loai_mon"].HeaderText = "Xếp loại";

            dgvTongKetMon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnLuuTongKetMon_Click(object sender, EventArgs e)
        {
            if (dgvTongKetMon.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu tổng kết môn để lưu!");
                return;
            }

            int maMon = Convert.ToInt32(cboMonHoc.SelectedValue);
            int maHocKy = Convert.ToInt32(cboHocKyMon.SelectedValue);
            int soDongLuu = 0;

            foreach (DataGridViewRow row in dgvTongKetMon.Rows)
            {
                if (row.IsNewRow)
                    continue;

                TongKetMonDTO tk = new TongKetMonDTO();

                tk.MaHocSinh = Convert.ToInt32(row.Cells["ma_hoc_sinh"].Value);
                tk.MaMon = maMon;
                tk.MaHocKy = maHocKy;
                tk.DiemTBMon = Convert.ToDecimal(row.Cells["diem_tb_mon"].Value);
                tk.XepLoaiMon = row.Cells["xep_loai_mon"].Value.ToString();

                string ketQua = bll.LuuTongKetMon(tk);

                if (ketQua == "OK")
                {
                    soDongLuu++;
                }
                else
                {
                    MessageBox.Show(ketQua);
                    return;
                }
            }

            MessageBox.Show("Lưu tổng kết môn thành công! Số dòng đã lưu: " + soDongLuu);
        }

        private void btnTinhTongKetHK_Click(object sender, EventArgs e)
        {
            if (dangLoad) return;
            if (cboLopHK.SelectedValue == null ||
                cboHocKyHK.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin!");
                return;
            }

            int maLop = Convert.ToInt32(cboLopHK.SelectedValue);
            int maHocKy = Convert.ToInt32(cboHocKyHK.SelectedValue);

            DataTable dt = bll.TinhTongKetHocKy(maLop, maHocKy);

            dgvTongKetHK.DataSource = dt;
            DinhDangTongKetHK();
        }

        private void DinhDangTongKetHK()
        {
            if (dgvTongKetHK.Columns.Count == 0)
                return;

            dgvTongKetHK.Columns["ma_hoc_sinh"].HeaderText = "Mã HS";
            dgvTongKetHK.Columns["ho_ten"].HeaderText = "Họ tên";
            dgvTongKetHK.Columns["diem_tb_hoc_ky"].HeaderText = "Điểm TB học kỳ";
            dgvTongKetHK.Columns["hoc_luc"].HeaderText = "Học lực";

            dgvTongKetHK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnLuuTongKetHK_Click(object sender, EventArgs e)
        {
            if (dgvTongKetHK.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu tổng kết học kỳ để lưu!");
                return;
            }

            int maHocKy = Convert.ToInt32(cboHocKyHK.SelectedValue);
            int soDongLuu = 0;

            foreach (DataGridViewRow row in dgvTongKetHK.Rows)
            {
                if (row.IsNewRow)
                    continue;

                TongKetHocKyDTO tk = new TongKetHocKyDTO();

                tk.MaHocSinh = Convert.ToInt32(row.Cells["ma_hoc_sinh"].Value);
                tk.MaHocKy = maHocKy;
                tk.DiemTBHocKy = Convert.ToDecimal(row.Cells["diem_tb_hoc_ky"].Value);
                tk.HocLuc = row.Cells["hoc_luc"].Value.ToString();
                tk.GhiChu = "";

                string ketQua = bll.LuuTongKetHocKy(tk);

                if (ketQua == "OK")
                {
                    soDongLuu++;
                }
                else
                {
                    MessageBox.Show(ketQua);
                    return;
                }
            }

            MessageBox.Show("Lưu tổng kết học kỳ thành công! Số dòng đã lưu: " + soDongLuu);
        }
    }
}
