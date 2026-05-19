using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GUI;

namespace GUI
{
    public partial class frmTrangChu : Form
    {
        public frmTrangChu()
        {
            InitializeComponent();
        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            PhanQuyen();
        }
        private void PhanQuyen()
        {
            if (Session.VaiTro == "admin")
            {
                btnDanhMuc.Enabled = true;
                btnHocSinh.Enabled = true;
                btnNhapDiem.Enabled = true;
                btnTongKet.Enabled = true;
                btnThongKe.Enabled = true;
            }
            else if (Session.VaiTro == "giao_vien")
            {
                btnDanhMuc.Enabled = false;
                btnHocSinh.Enabled = false;
                btnNhapDiem.Enabled = true;
                btnTongKet.Enabled = true;
                btnThongKe.Enabled = true;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {

            //Session.Clear();

            //frmDangNhap frm = new frmDangNhap();
            //frm.Show();

            //this.Close();

            DialogResult result = MessageBox.Show(
        "Bạn có muốn đăng xuất và quay lại màn hình đăng nhập không?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                Session.Clear();

                frmDangNhap frm = new frmDangNhap();
                frm.Show();

                this.Close();
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();

            frmDangNhap frm = new frmDangNhap();
            frm.Show();

            this.Close();
        }

        private void btnHocSinh_Click(object sender, EventArgs e)
        {
            frmHocSinh frm = new frmHocSinh();
            MoFormTrongPanel(frm);
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
        }

        private void MoFormTrongPanel(Form formCon)
        {
            panelNoiDung.Controls.Clear();

            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;

            panelNoiDung.Controls.Add(formCon);
            panelNoiDung.Tag = formCon;

            formCon.Show();
        }

        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            frmDanhMuc frm = new frmDanhMuc();
            MoFormTrongPanel(frm);
        }

        private void btnNhapDiem_Click(object sender, EventArgs e)
        {
            frmNhapDiem frm = new frmNhapDiem();
            MoFormTrongPanel(frm);
        }

        private void btnTongKet_Click(object sender, EventArgs e)
        {
            frmTongKet frm = new frmTongKet();
            MoFormTrongPanel(frm);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            frmThongKeBaoCao frm = new frmThongKeBaoCao();
            MoFormTrongPanel(frm);
        }

      
    }
}

