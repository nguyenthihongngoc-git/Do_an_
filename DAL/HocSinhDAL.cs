using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using DTO;


namespace DAL
{
    public class HocSinhDAL
    {
        public DataTable LayDanhSach()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        hs.ma_hoc_sinh,
                        hs.ho_ten,
                        hs.ngay_sinh,
                        hs.gioi_tinh,
                        hs.ma_lop,
                        lh.ten_lop,
                        hs.trang_thai
                    FROM hoc_sinh hs
                    JOIN lop_hoc lh ON hs.ma_lop = lh.ma_lop
                    ORDER BY hs.ma_hoc_sinh
                ";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public bool Them(HocSinhDTO hs)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    INSERT INTO hoc_sinh
                    (ho_ten, ngay_sinh, gioi_tinh, ma_lop, trang_thai)
                    VALUES
                    (@hoTen, @ngaySinh, @gioiTinh, @maLop, @trangThai)
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@hoTen", hs.HoTen);
                cmd.Parameters.AddWithValue("@ngaySinh", hs.NgaySinh);
                cmd.Parameters.AddWithValue("@gioiTinh", hs.GioiTinh);
                cmd.Parameters.AddWithValue("@maLop", hs.MaLop);
                cmd.Parameters.AddWithValue("@trangThai", hs.TrangThai);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Sua(HocSinhDTO hs)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE hoc_sinh
                    SET 
                        ho_ten = @hoTen,
                        ngay_sinh = @ngaySinh,
                        gioi_tinh = @gioiTinh,
                        ma_lop = @maLop,
                        trang_thai = @trangThai
                    WHERE ma_hoc_sinh = @maHocSinh
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maHocSinh", hs.MaHocSinh);
                cmd.Parameters.AddWithValue("@hoTen", hs.HoTen);
                cmd.Parameters.AddWithValue("@ngaySinh", hs.NgaySinh);
                cmd.Parameters.AddWithValue("@gioiTinh", hs.GioiTinh);
                cmd.Parameters.AddWithValue("@maLop", hs.MaLop);
                cmd.Parameters.AddWithValue("@trangThai", hs.TrangThai);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Xoa(int maHocSinh)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    DELETE FROM hoc_sinh
                    WHERE ma_hoc_sinh = @maHocSinh
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maHocSinh", maHocSinh);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable TimKiem(string tuKhoa)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        hs.ma_hoc_sinh,
                        hs.ho_ten,
                        hs.ngay_sinh,
                        hs.gioi_tinh,
                        hs.ma_lop,
                        lh.ten_lop,
                        hs.trang_thai
                    FROM hoc_sinh hs
                    JOIN lop_hoc lh ON hs.ma_lop = lh.ma_lop
                    WHERE hs.ho_ten LIKE @tuKhoa
                    ORDER BY hs.ma_hoc_sinh
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable LocTheoLop(int maLop)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        hs.ma_hoc_sinh,
                        hs.ho_ten,
                        hs.ngay_sinh,
                        hs.gioi_tinh,
                        hs.ma_lop,
                        lh.ten_lop,
                        hs.trang_thai
                    FROM hoc_sinh hs
                    JOIN lop_hoc lh ON hs.ma_lop = lh.ma_lop
                    WHERE hs.ma_lop = @maLop
                    ORDER BY hs.ma_hoc_sinh
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLop", maLop);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }
    }
}
