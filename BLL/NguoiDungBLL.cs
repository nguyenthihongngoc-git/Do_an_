using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class NguoiDungBLL
    {
        private NguoiDungDAL nguoiDungDAL = new NguoiDungDAL();

        public string KiemTraDangNhap(string tenDangNhap, string matKhau, out NguoiDungDTO nguoiDung)
        {
            nguoiDung = null;

            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                return "Vui lòng nhập tên đăng nhập!";
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                return "Vui lòng nhập mật khẩu!";
            }

            nguoiDung = nguoiDungDAL.DangNhap(tenDangNhap, matKhau);

            if (nguoiDung == null)
            {
                return "Tên đăng nhập hoặc mật khẩu không đúng!";
            }

            if (nguoiDung.TrangThai == "khoa")
            {
                return "Tài khoản này đã bị khóa!";
            }

            return "OK";
        }
    }
}
