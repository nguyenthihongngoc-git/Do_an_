using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;


namespace BLL
{
    public class DanhMucBLL
    {
        private DanhMucDAL dal = new DanhMucDAL();

        // ===================== LỚP HỌC =====================

        public DataTable LayLopHoc()
        {
            return dal.LayLopHoc();
        }

        public string ThemLopHoc(string tenLop, int khoi)
        {
            if (string.IsNullOrWhiteSpace(tenLop))
                return "Tên lớp không được để trống!";

            if (khoi != 10 && khoi != 11 && khoi != 12)
                return "Khối không hợp lệ!";

            return dal.ThemLopHoc(tenLop, khoi) ? "OK" : "Thêm lớp học thất bại!";
        }

        public string SuaLopHoc(int maLop, string tenLop, int khoi)
        {
            if (maLop <= 0)
                return "Vui lòng chọn lớp cần sửa!";

            if (string.IsNullOrWhiteSpace(tenLop))
                return "Tên lớp không được để trống!";

            return dal.SuaLopHoc(maLop, tenLop, khoi) ? "OK" : "Sửa lớp học thất bại!";
        }

        public string XoaLopHoc(int maLop)
        {
            if (maLop <= 0)
                return "Vui lòng chọn lớp cần xóa!";

            return dal.XoaLopHoc(maLop) ? "OK" : "Xóa lớp học thất bại!";
        }

        // ===================== MÔN HỌC =====================

        public DataTable LayMonHoc()
        {
            return dal.LayMonHoc();
        }

        public string ThemMonHoc(string tenMon, int heSoMon)
        {
            if (string.IsNullOrWhiteSpace(tenMon))
                return "Tên môn không được để trống!";

            if (heSoMon <= 0)
                return "Hệ số môn phải lớn hơn 0!";

            return dal.ThemMonHoc(tenMon, heSoMon) ? "OK" : "Thêm môn học thất bại!";
        }

        public string SuaMonHoc(int maMon, string tenMon, int heSoMon)
        {
            if (maMon <= 0)
                return "Vui lòng chọn môn cần sửa!";

            if (string.IsNullOrWhiteSpace(tenMon))
                return "Tên môn không được để trống!";

            if (heSoMon <= 0)
                return "Hệ số môn phải lớn hơn 0!";

            return dal.SuaMonHoc(maMon, tenMon, heSoMon) ? "OK" : "Sửa môn học thất bại!";
        }

        public string XoaMonHoc(int maMon)
        {
            if (maMon <= 0)
                return "Vui lòng chọn môn cần xóa!";

            return dal.XoaMonHoc(maMon) ? "OK" : "Xóa môn học thất bại!";
        }

        // ===================== NĂM HỌC =====================

        public DataTable LayNamHoc()
        {
            return dal.LayNamHoc();
        }

        public string ThemNamHoc(string tenNamHoc)
        {
            if (string.IsNullOrWhiteSpace(tenNamHoc))
                return "Tên năm học không được để trống!";

            return dal.ThemNamHoc(tenNamHoc) ? "OK" : "Thêm năm học thất bại!";
        }

        public string SuaNamHoc(int maNamHoc, string tenNamHoc)
        {
            if (maNamHoc <= 0)
                return "Vui lòng chọn năm học cần sửa!";

            if (string.IsNullOrWhiteSpace(tenNamHoc))
                return "Tên năm học không được để trống!";

            return dal.SuaNamHoc(maNamHoc, tenNamHoc) ? "OK" : "Sửa năm học thất bại!";
        }

        public string XoaNamHoc(int maNamHoc)
        {
            if (maNamHoc <= 0)
                return "Vui lòng chọn năm học cần xóa!";

            return dal.XoaNamHoc(maNamHoc) ? "OK" : "Xóa năm học thất bại!";
        }

        // ===================== HỌC KỲ =====================

        public DataTable LayHocKy()
        {
            return dal.LayHocKy();
        }

        public string ThemHocKy(string tenHocKy, int maNamHoc)
        {
            if (string.IsNullOrWhiteSpace(tenHocKy))
                return "Vui lòng chọn học kỳ!";

            if (maNamHoc <= 0)
                return "Vui lòng chọn năm học!";

            return dal.ThemHocKy(tenHocKy, maNamHoc) ? "OK" : "Thêm học kỳ thất bại!";
        }

        public string SuaHocKy(int maHocKy, string tenHocKy, int maNamHoc)
        {
            if (maHocKy <= 0)
                return "Vui lòng chọn học kỳ cần sửa!";

            if (string.IsNullOrWhiteSpace(tenHocKy))
                return "Vui lòng chọn học kỳ!";

            if (maNamHoc <= 0)
                return "Vui lòng chọn năm học!";

            return dal.SuaHocKy(maHocKy, tenHocKy, maNamHoc) ? "OK" : "Sửa học kỳ thất bại!";
        }

        public string XoaHocKy(int maHocKy)
        {
            if (maHocKy <= 0)
                return "Vui lòng chọn học kỳ cần xóa!";

            return dal.XoaHocKy(maHocKy) ? "OK" : "Xóa học kỳ thất bại!";
        }

        // ===================== LOẠI ĐIỂM =====================

        public DataTable LayLoaiDiem()
        {
            return dal.LayLoaiDiem();
        }

        public string ThemLoaiDiem(string tenLoaiDiem, int heSo)
        {
            if (string.IsNullOrWhiteSpace(tenLoaiDiem))
                return "Tên loại điểm không được để trống!";

            if (heSo <= 0)
                return "Hệ số phải lớn hơn 0!";

            return dal.ThemLoaiDiem(tenLoaiDiem, heSo) ? "OK" : "Thêm loại điểm thất bại!";
        }

        public string SuaLoaiDiem(int maLoaiDiem, string tenLoaiDiem, int heSo)
        {
            if (maLoaiDiem <= 0)
                return "Vui lòng chọn loại điểm cần sửa!";

            if (string.IsNullOrWhiteSpace(tenLoaiDiem))
                return "Tên loại điểm không được để trống!";

            if (heSo <= 0)
                return "Hệ số phải lớn hơn 0!";

            return dal.SuaLoaiDiem(maLoaiDiem, tenLoaiDiem, heSo) ? "OK" : "Sửa loại điểm thất bại!";
        }

        public string XoaLoaiDiem(int maLoaiDiem)
        {
            if (maLoaiDiem <= 0)
                return "Vui lòng chọn loại điểm cần xóa!";

            return dal.XoaLoaiDiem(maLoaiDiem) ? "OK" : "Xóa loại điểm thất bại!";
        }
    }
}
