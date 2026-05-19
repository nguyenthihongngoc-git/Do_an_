using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;

namespace BLL
{
    public class ThongKeBLL
    {
        private ThongKeDAL dal = new ThongKeDAL();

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

        public DataTable BangDiemTrungBinhMonTheoLop(int maLop, int maMon, int maHocKy)
        {
            return dal.BangDiemTrungBinhMonTheoLop(maLop, maMon, maHocKy);
        }

        public DataTable ThongKeHocLucHocKy(int maLop, int maHocKy)
        {
            return dal.ThongKeHocLucHocKy(maLop, maHocKy);
        }

        public DataTable DanhSachHocSinhDiemDuoi5(int maLop, int maHocKy)
        {
            return dal.DanhSachHocSinhDiemDuoi5(maLop, maHocKy);
        }

        public DataTable DanhSachHocSinhTheoHocLuc(int maLop, int maHocKy)
        {
            return dal.DanhSachHocSinhTheoHocLuc(maLop, maHocKy);
        }
    }
}
