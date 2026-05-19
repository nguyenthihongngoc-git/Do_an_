using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmDangNhap : Form
    {
        private NguoiDungBLL nguoiDungBLL = new NguoiDungBLL();
        public frmDangNhap()
        {
            InitializeComponent();
        }
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            NguoiDungDTO nguoiDung;
            string ketQua = nguoiDungBLL.KiemTraDangNhap(tenDangNhap, matKhau, out nguoiDung);

            if (ketQua == "OK")
            {
                Session.MaNguoiDung = nguoiDung.MaNguoiDung;
                Session.TenDangNhap = nguoiDung.TenDangNhap;
                Session.HoTen = nguoiDung.HoTen;
                Session.VaiTro = nguoiDung.VaiTro;

                MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmTrangChu frm = new frmTrangChu();
                frm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show(ketQua, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
