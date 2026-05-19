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
    public class NhapDiemBLL
    {
        private NhapDiemDAL dal = new NhapDiemDAL();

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

        public DataTable LayLoaiDiem()
        {
            return dal.LayLoaiDiem();
        }

        public DataTable LayDanhSachNhapDiem(
            int maLop,
            int maMon,
            int maHocKy,
            int maLoaiDiem,
            int lanDiem)
        {
            return dal.LayDanhSachNhapDiem(
                maLop,
                maMon,
                maHocKy,
                maLoaiDiem,
                lanDiem
            );
        }

        public string KiemTraDiem(decimal diemSo)
        {
            if (diemSo < 0 || diemSo > 10)
            {
                return "Điểm phải nằm trong khoảng từ 0 đến 10!";
            }

            return "OK";
        }

        public string LuuDiem(DiemDTO diem)
        {
            if (diem.MaHocSinh <= 0)
            {
                return "Mã học sinh không hợp lệ!";
            }

            if (diem.MaMon <= 0)
            {
                return "Vui lòng chọn môn học!";
            }

            if (diem.MaHocKy <= 0)
            {
                return "Vui lòng chọn học kỳ!";
            }

            if (diem.MaLoaiDiem <= 0)
            {
                return "Vui lòng chọn loại điểm!";
            }

            if (diem.LanDiem <= 0)
            {
                return "Lần điểm phải lớn hơn 0!";
            }

            string kiemTra = KiemTraDiem(diem.DiemSo);

            if (kiemTra != "OK")
            {
                return kiemTra;
            }

            bool ketQua = dal.LuuDiem(diem);

            return ketQua ? "OK" : "Lưu điểm thất bại!";
        }
    }
}
