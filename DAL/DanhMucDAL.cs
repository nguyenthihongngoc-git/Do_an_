using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class DanhMucDAL
    {
        // ===================== LỚP HỌC =====================

        public DataTable LayLopHoc()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "SELECT ma_lop, ten_lop, khoi FROM lop_hoc ORDER BY khoi, ten_lop";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public bool ThemLopHoc(string tenLop, int khoi)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO lop_hoc (ten_lop, khoi) VALUES (@tenLop, @khoi)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tenLop", tenLop);
                cmd.Parameters.AddWithValue("@khoi", khoi);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaLopHoc(int maLop, string tenLop, int khoi)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE lop_hoc
                    SET ten_lop = @tenLop,
                        khoi = @khoi
                    WHERE ma_lop = @maLop
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLop", maLop);
                cmd.Parameters.AddWithValue("@tenLop", tenLop);
                cmd.Parameters.AddWithValue("@khoi", khoi);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaLopHoc(int maLop)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM lop_hoc WHERE ma_lop = @maLop";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLop", maLop);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ===================== MÔN HỌC =====================

        public DataTable LayMonHoc()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "SELECT ma_mon, ten_mon, he_so_mon FROM mon_hoc ORDER BY ten_mon";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }
    
        public bool ThemMonHoc(string tenMon, int heSoMon)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO mon_hoc (ten_mon, he_so_mon) VALUES (@tenMon, @heSoMon)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tenMon", tenMon);
                cmd.Parameters.AddWithValue("@heSoMon", heSoMon);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaMonHoc(int maMon, string tenMon, int heSoMon)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE mon_hoc
                    SET ten_mon = @tenMon,
                        he_so_mon = @heSoMon
                    WHERE ma_mon = @maMon
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maMon", maMon);
                cmd.Parameters.AddWithValue("@tenMon", tenMon);
                cmd.Parameters.AddWithValue("@heSoMon", heSoMon);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaMonHoc(int maMon)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM mon_hoc WHERE ma_mon = @maMon";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maMon", maMon);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ===================== NĂM HỌC =====================

        public DataTable LayNamHoc()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "SELECT ma_nam_hoc, ten_nam_hoc FROM nam_hoc ORDER BY ten_nam_hoc";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public bool ThemNamHoc(string tenNamHoc)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO nam_hoc (ten_nam_hoc) VALUES (@tenNamHoc)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tenNamHoc", tenNamHoc);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaNamHoc(int maNamHoc, string tenNamHoc)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE nam_hoc
                    SET ten_nam_hoc = @tenNamHoc
                    WHERE ma_nam_hoc = @maNamHoc
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maNamHoc", maNamHoc);
                cmd.Parameters.AddWithValue("@tenNamHoc", tenNamHoc);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaNamHoc(int maNamHoc)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM nam_hoc WHERE ma_nam_hoc = @maNamHoc";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maNamHoc", maNamHoc);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ===================== HỌC KỲ =====================

        public DataTable LayHocKy()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT hk.ma_hoc_ky, hk.ten_hoc_ky, hk.ma_nam_hoc, nh.ten_nam_hoc
                    FROM hoc_ky hk
                    JOIN nam_hoc nh ON hk.ma_nam_hoc = nh.ma_nam_hoc
                    ORDER BY nh.ten_nam_hoc, hk.ten_hoc_ky
                ";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public bool ThemHocKy(string tenHocKy, int maNamHoc)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO hoc_ky (ten_hoc_ky, ma_nam_hoc) VALUES (@tenHocKy, @maNamHoc)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tenHocKy", tenHocKy);
                cmd.Parameters.AddWithValue("@maNamHoc", maNamHoc);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaHocKy(int maHocKy, string tenHocKy, int maNamHoc)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE hoc_ky
                    SET ten_hoc_ky = @tenHocKy,
                        ma_nam_hoc = @maNamHoc
                    WHERE ma_hoc_ky = @maHocKy
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maHocKy", maHocKy);
                cmd.Parameters.AddWithValue("@tenHocKy", tenHocKy);
                cmd.Parameters.AddWithValue("@maNamHoc", maNamHoc);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaHocKy(int maHocKy)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM hoc_ky WHERE ma_hoc_ky = @maHocKy";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maHocKy", maHocKy);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ===================== LOẠI ĐIỂM =====================

        public DataTable LayLoaiDiem()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "SELECT ma_loai_diem, ten_loai_diem, he_so FROM loai_diem ORDER BY ma_loai_diem";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public bool ThemLoaiDiem(string tenLoaiDiem, int heSo)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO loai_diem (ten_loai_diem, he_so) VALUES (@tenLoaiDiem, @heSo)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tenLoaiDiem", tenLoaiDiem);
                cmd.Parameters.AddWithValue("@heSo", heSo);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaLoaiDiem(int maLoaiDiem, string tenLoaiDiem, int heSo)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    UPDATE loai_diem
                    SET ten_loai_diem = @tenLoaiDiem,
                        he_so = @heSo
                    WHERE ma_loai_diem = @maLoaiDiem
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLoaiDiem", maLoaiDiem);
                cmd.Parameters.AddWithValue("@tenLoaiDiem", tenLoaiDiem);
                cmd.Parameters.AddWithValue("@heSo", heSo);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaLoaiDiem(int maLoaiDiem)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM loai_diem WHERE ma_loai_diem = @maLoaiDiem";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLoaiDiem", maLoaiDiem);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
