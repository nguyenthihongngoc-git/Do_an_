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
using System.Windows.Forms.DataVisualization.Charting;

namespace GUI
{
    public partial class frmThongKeBaoCao : Form
    {
        private ThongKeBLL bll = new ThongKeBLL();
        private bool dangLoad = false;
        public frmThongKeBaoCao()
        {
            InitializeComponent();
        }
        private void frmThongKeBaoCao_Load(object sender, EventArgs e)
        {
            dangLoad = true;

            KhoiTaoForm();
            LoadNamHoc();
            LoadLopHoc();
            LoadMonHoc();

            dangLoad = false;

            LoadHocKyTheoNamHoc();
        }

        private void KhoiTaoForm()
        {
            cboNamHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiBaoCao.DropDownStyle = ComboBoxStyle.DropDownList;

            cboLoaiBaoCao.Items.Clear();
            cboLoaiBaoCao.Items.Add("Bảng điểm trung bình môn theo lớp");
            cboLoaiBaoCao.Items.Add("Thống kê học lực học kỳ");
            cboLoaiBaoCao.Items.Add("Danh sách học sinh điểm dưới 5");
            cboLoaiBaoCao.Items.Add("Danh sách học sinh theo học lực");

            if (cboLoaiBaoCao.Items.Count > 0)
            {
                cboLoaiBaoCao.SelectedIndex = 0;
            }

            dgvThongKe.ReadOnly = true;
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.MultiSelect = false;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            KhoiTaoBieuDo();
        }
        private void KhoiTaoBieuDo()
        {
            chartThongKe.Series.Clear();
            chartThongKe.ChartAreas.Clear();
            chartThongKe.Titles.Clear();

            ChartArea chartArea = new ChartArea("ChartArea1");
            chartThongKe.ChartAreas.Add(chartArea);

            chartThongKe.Titles.Add("BIỂU ĐỒ THỐNG KÊ");

            Series series = new Series("Dữ liệu");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;

            chartThongKe.Series.Add(series);
        }
        private void VeBieuDoHocLuc(DataTable dt)
        {
            chartThongKe.Series.Clear();
            chartThongKe.ChartAreas.Clear();
            chartThongKe.Titles.Clear();
            chartThongKe.Legends.Clear();

            ChartArea chartArea = new ChartArea("ChartArea1");
            chartThongKe.ChartAreas.Add(chartArea);

            chartThongKe.Titles.Add("Tỷ lệ học lực học kỳ");

            Legend legend = new Legend("Legend1");
            legend.Docking = Docking.Right;
            chartThongKe.Legends.Add(legend);

            Series series = new Series("Học lực");
            series.ChartType = SeriesChartType.Pie;
            series.IsValueShownAsLabel = true;
            series.Legend = "Legend1";

            foreach (DataRow row in dt.Rows)
            {
                string hocLuc = row["hoc_luc"].ToString();
                int soLuong = Convert.ToInt32(row["so_luong"]);

                int pointIndex = series.Points.AddXY(hocLuc, soLuong);

                series.Points[pointIndex].Label = hocLuc + ": " + soLuong;
                series.Points[pointIndex].LegendText = hocLuc;
            }

            chartThongKe.Series.Add(series);
        }

        private void VeBieuDoDiemTBMon(DataTable dt)
        {
            chartThongKe.Series.Clear();
            chartThongKe.ChartAreas.Clear();
            chartThongKe.Titles.Clear();

            ChartArea chartArea = new ChartArea("ChartArea1");
            chartThongKe.ChartAreas.Add(chartArea);

            chartThongKe.Titles.Add("Biểu đồ điểm trung bình môn theo học sinh");

            Series series = new Series("Điểm TB môn");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;

            foreach (DataRow row in dt.Rows)
            {
                string hoTen = row["ho_ten"].ToString();
                decimal diemTB = Convert.ToDecimal(row["diem_tb_mon"]);

                series.Points.AddXY(hoTen, diemTB);
            }

            chartThongKe.Series.Add(series);
        }

        private void VeBieuDoDiemTBHocKy(DataTable dt)
        {
            chartThongKe.Series.Clear();
            chartThongKe.ChartAreas.Clear();
            chartThongKe.Titles.Clear();

            ChartArea chartArea = new ChartArea("ChartArea1");
            chartThongKe.ChartAreas.Add(chartArea);

            chartThongKe.Titles.Add("Biểu đồ điểm trung bình học kỳ");

            Series series = new Series("Điểm TB học kỳ");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;

            foreach (DataRow row in dt.Rows)
            {
                string hoTen = row["ho_ten"].ToString();
                decimal diemTB = Convert.ToDecimal(row["diem_tb_hoc_ky"]);

                series.Points.AddXY(hoTen, diemTB);
            }

            chartThongKe.Series.Add(series);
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
                return;

            if (!int.TryParse(cboNamHoc.SelectedValue.ToString(), out int maNamHoc))
                return;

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

        private void cboNamHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangLoad) return;

            LoadHocKyTheoNamHoc();
        }

        private void cboLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiBaoCao.Text == "Bảng điểm trung bình môn theo lớp")
            {
                cboMonHoc.Enabled = true;
            }
            else
            {
                cboMonHoc.Enabled = false;
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (cboNamHoc.SelectedValue == null ||
                cboHocKy.SelectedValue == null ||
                cboLop.SelectedValue == null ||
                cboLoaiBaoCao.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(cboHocKy.SelectedValue.ToString(), out int maHocKy))
            {
                MessageBox.Show("Học kỳ không hợp lệ!");
                return;
            }

            if (!int.TryParse(cboLop.SelectedValue.ToString(), out int maLop))
            {
                MessageBox.Show("Lớp không hợp lệ!");
                return;
            }

            string loaiBaoCao = cboLoaiBaoCao.Text;
            DataTable dt = new DataTable();

            if (loaiBaoCao == "Bảng điểm trung bình môn theo lớp")
            {
                if (cboMonHoc.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn môn học!");
                    return;
                }

                if (!int.TryParse(cboMonHoc.SelectedValue.ToString(), out int maMon))
                {
                    MessageBox.Show("Môn học không hợp lệ!");
                    return;
                }

                dt = bll.BangDiemTrungBinhMonTheoLop(maLop, maMon, maHocKy);
            }
            else if (loaiBaoCao == "Thống kê học lực học kỳ")
            {
                dt = bll.ThongKeHocLucHocKy(maLop, maHocKy);
            }
            else if (loaiBaoCao == "Danh sách học sinh điểm dưới 5")
            {
                dt = bll.DanhSachHocSinhDiemDuoi5(maLop, maHocKy);
            }
            else if (loaiBaoCao == "Danh sách học sinh theo học lực")
            {
                dt = bll.DanhSachHocSinhTheoHocLuc(maLop, maHocKy);
            }

            dgvThongKe.DataSource = dt;
            DinhDangDataGridView();
            VeBieuDoTheoLoaiBaoCao(loaiBaoCao, dt);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu phù hợp để thống kê!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            //if (dt.Rows.Count == 0)
            //{
            //    MessageBox.Show("Không có dữ liệu phù hợp để thống kê!",
            //        "Thông báo",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Information);
            //}
        }

        private void VeBieuDoTheoLoaiBaoCao(string loaiBaoCao, DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                KhoiTaoBieuDo();
                return;
            }

            if (loaiBaoCao == "Thống kê học lực học kỳ")
            {
                VeBieuDoHocLuc(dt);
            }
            else if (loaiBaoCao == "Bảng điểm trung bình môn theo lớp")
            {
                VeBieuDoDiemTBMon(dt);
            }
            else if (loaiBaoCao == "Danh sách học sinh theo học lực")
            {
                VeBieuDoDiemTBHocKy(dt);
            }
            else if (loaiBaoCao == "Danh sách học sinh điểm dưới 5")
            {
                VeBieuDoDiemTBMon(dt);
            }
        }

        private void DinhDangDataGridView()
        {
            if (dgvThongKe.Columns.Count == 0)
                return;

            if (dgvThongKe.Columns.Contains("stt"))
                dgvThongKe.Columns["stt"].HeaderText = "STT";

            if (dgvThongKe.Columns.Contains("ma_hoc_sinh"))
                dgvThongKe.Columns["ma_hoc_sinh"].HeaderText = "Mã HS";

            if (dgvThongKe.Columns.Contains("ho_ten"))
                dgvThongKe.Columns["ho_ten"].HeaderText = "Họ tên";

            if (dgvThongKe.Columns.Contains("ten_lop"))
                dgvThongKe.Columns["ten_lop"].HeaderText = "Lớp";

            if (dgvThongKe.Columns.Contains("ten_mon"))
                dgvThongKe.Columns["ten_mon"].HeaderText = "Môn học";

            if (dgvThongKe.Columns.Contains("diem_tb_mon"))
                dgvThongKe.Columns["diem_tb_mon"].HeaderText = "Điểm TB môn";

            if (dgvThongKe.Columns.Contains("xep_loai_mon"))
                dgvThongKe.Columns["xep_loai_mon"].HeaderText = "Xếp loại môn";

            if (dgvThongKe.Columns.Contains("diem_tb_hoc_ky"))
                dgvThongKe.Columns["diem_tb_hoc_ky"].HeaderText = "Điểm TB học kỳ";

            if (dgvThongKe.Columns.Contains("hoc_luc"))
                dgvThongKe.Columns["hoc_luc"].HeaderText = "Học lực";

            if (dgvThongKe.Columns.Contains("so_luong"))
                dgvThongKe.Columns["so_luong"].HeaderText = "Số lượng";

            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (cboNamHoc.Items.Count > 0)
                cboNamHoc.SelectedIndex = 0;

            if (cboLop.Items.Count > 0)
                cboLop.SelectedIndex = 0;

            if (cboMonHoc.Items.Count > 0)
                cboMonHoc.SelectedIndex = 0;

            if (cboLoaiBaoCao.Items.Count > 0)
                cboLoaiBaoCao.SelectedIndex = 0;

            dgvThongKe.DataSource = null;

            KhoiTaoBieuDo();
        }

    }
}
