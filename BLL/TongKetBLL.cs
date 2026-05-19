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
    public class TongKetBLL
    {
        private TongKetDAL dal = new TongKetDAL();

        public DataTable LayNamHoc()
        {
            return dal.LayNamHoc();
        }

        public DataTable LayHocKyTheoNamHoc(int maNamHoc)
        {
            return dal.LayHocKyTheoNamHoc(maNamHoc);
        }

        public DataTable LayLopHoc()
        {
            return dal.LayLopHoc();
        }

        public DataTable LayMonHoc()
        {
            return dal.LayMonHoc();
        }

        public DataTable TinhTongKetMon(int maLop, int maMon, int maHocKy)
        {
            return dal.TinhTongKetMon(maLop, maMon, maHocKy);
        }

        public string LuuTongKetMon(TongKetMonDTO tk)
        {
            if (tk.MaHocSinh <= 0)
                return "Mã học sinh không hợp lệ!";

            if (tk.MaMon <= 0)
                return "Mã môn không hợp lệ!";

            if (tk.MaHocKy <= 0)
                return "Mã học kỳ không hợp lệ!";

            if (tk.DiemTBMon < 0 || tk.DiemTBMon > 10)
                return "Điểm trung bình môn không hợp lệ!";

            return dal.LuuTongKetMon(tk) ? "OK" : "Lưu tổng kết môn thất bại!";
        }

        public DataTable TinhTongKetHocKy(int maLop, int maHocKy)
        {
            return dal.TinhTongKetHocKy(maLop, maHocKy);
        }

        public string LuuTongKetHocKy(TongKetHocKyDTO tk)
        {
            if (tk.MaHocSinh <= 0)
                return "Mã học sinh không hợp lệ!";

            if (tk.MaHocKy <= 0)
                return "Mã học kỳ không hợp lệ!";

            if (tk.DiemTBHocKy < 0 || tk.DiemTBHocKy > 10)
                return "Điểm trung bình học kỳ không hợp lệ!";

            return dal.LuuTongKetHocKy(tk) ? "OK" : "Lưu tổng kết học kỳ thất bại!";
        }
    }
}
