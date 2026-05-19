using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;
using DTO;

namespace BLL
{
    public class HocSinhBLL
    {
        private HocSinhDAL hocSinhDAL = new HocSinhDAL();

        public DataTable LayDanhSach()
        {
            return hocSinhDAL.LayDanhSach();
        }

        public string Them(HocSinhDTO hs)
        {
            string loi = KiemTraDuLieu(hs, false);

            if (loi != "OK")
            {
                return loi;
            }

            bool ketQua = hocSinhDAL.Them(hs);

            return ketQua ? "OK" : "Thêm học sinh thất bại!";
        }

        public string Sua(HocSinhDTO hs)
        {
            string loi = KiemTraDuLieu(hs, true);

            if (loi != "OK")
            {
                return loi;
            }

            bool ketQua = hocSinhDAL.Sua(hs);

            return ketQua ? "OK" : "Sửa học sinh thất bại!";
        }

        public string Xoa(int maHocSinh)
        {
            if (maHocSinh <= 0)
            {
                return "Vui lòng chọn học sinh cần xóa!";
            }

            bool ketQua = hocSinhDAL.Xoa(maHocSinh);

            return ketQua ? "OK" : "Xóa học sinh thất bại!";
        }

        public DataTable TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return hocSinhDAL.LayDanhSach();
            }

            return hocSinhDAL.TimKiem(tuKhoa);
        }

        public DataTable LocTheoLop(int maLop)
        {
            if (maLop <= 0)
            {
                return hocSinhDAL.LayDanhSach();
            }

            return hocSinhDAL.LocTheoLop(maLop);
        }

        private string KiemTraDuLieu(HocSinhDTO hs, bool laSua)
        {
            if (laSua && hs.MaHocSinh <= 0)
            {
                return "Vui lòng chọn học sinh cần sửa!";
            }

            if (string.IsNullOrWhiteSpace(hs.HoTen))
            {
                return "Họ tên học sinh không được để trống!";
            }

            if (hs.HoTen.Length > 100)
            {
                return "Họ tên học sinh không được vượt quá 100 ký tự!";
            }

            if (hs.NgaySinh > DateTime.Now)
            {
                return "Ngày sinh không được lớn hơn ngày hiện tại!";
            }

            if (string.IsNullOrWhiteSpace(hs.GioiTinh))
            {
                return "Vui lòng chọn giới tính!";
            }

            if (hs.GioiTinh != "Nam" && hs.GioiTinh != "Nữ")
            {
                return "Giới tính không hợp lệ!";
            }

            if (hs.MaLop <= 0)
            {
                return "Vui lòng chọn lớp!";
            }

            if (string.IsNullOrWhiteSpace(hs.TrangThai))
            {
                return "Vui lòng chọn trạng thái!";
            }

            if (hs.TrangThai != "Đang học" &&
                hs.TrangThai != "Tốt nghiệp" &&
                hs.TrangThai != "Ngừng học")
            {
                return "Trạng thái không hợp lệ!";
            }

            return "OK";
        }
    }
}
