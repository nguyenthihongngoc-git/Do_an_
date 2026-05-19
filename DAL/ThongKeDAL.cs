using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class ThongKeDAL
    {
        public DataTable LayNamHoc()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT ma_nam_hoc, ten_nam_hoc
                    FROM nam_hoc
                    ORDER BY ten_nam_hoc
                ";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable LayHocKyTheoNamHoc(int maNamHoc)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT ma_hoc_ky, ten_hoc_ky
                    FROM hoc_ky
                    WHERE ma_nam_hoc = @maNamHoc
                    ORDER BY ten_hoc_ky
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maNamHoc", maNamHoc);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable LayLopHoc()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT ma_lop, ten_lop
                    FROM lop_hoc
                    ORDER BY ten_lop
                ";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable LayMonHoc()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT ma_mon, ten_mon
                    FROM mon_hoc
                    ORDER BY ten_mon
                ";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable BangDiemTrungBinhMonTheoLop(int maLop, int maMon, int maHocKy)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        ROW_NUMBER() OVER (ORDER BY hs.ho_ten) AS stt,
                        hs.ma_hoc_sinh,
                        hs.ho_ten,
                        lh.ten_lop,
                        mh.ten_mon,
                        tkm.diem_tb_mon,
                        tkm.xep_loai_mon
                    FROM tong_ket_mon tkm
                    JOIN hoc_sinh hs ON tkm.ma_hoc_sinh = hs.ma_hoc_sinh
                    JOIN lop_hoc lh ON hs.ma_lop = lh.ma_lop
                    JOIN mon_hoc mh ON tkm.ma_mon = mh.ma_mon
                    WHERE hs.ma_lop = @maLop
                      AND tkm.ma_mon = @maMon
                      AND tkm.ma_hoc_ky = @maHocKy
                    ORDER BY hs.ho_ten
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLop", maLop);
                cmd.Parameters.AddWithValue("@maMon", maMon);
                cmd.Parameters.AddWithValue("@maHocKy", maHocKy);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable ThongKeHocLucHocKy(int maLop, int maHocKy)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        tkhk.hoc_luc,
                        COUNT(*) AS so_luong
                    FROM tong_ket_hoc_ky tkhk
                    JOIN hoc_sinh hs ON tkhk.ma_hoc_sinh = hs.ma_hoc_sinh
                    WHERE hs.ma_lop = @maLop
                      AND tkhk.ma_hoc_ky = @maHocKy
                    GROUP BY tkhk.hoc_luc
                    ORDER BY 
                        CASE tkhk.hoc_luc
                            WHEN N'Giỏi' THEN 1
                            WHEN N'Khá' THEN 2
                            WHEN N'Trung bình' THEN 3
                            WHEN N'Yếu' THEN 4
                            ELSE 5
                        END
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLop", maLop);
                cmd.Parameters.AddWithValue("@maHocKy", maHocKy);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable DanhSachHocSinhDiemDuoi5(int maLop, int maHocKy)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        ROW_NUMBER() OVER (ORDER BY hs.ho_ten) AS stt,
                        hs.ma_hoc_sinh,
                        hs.ho_ten,
                        lh.ten_lop,
                        mh.ten_mon,
                        tkm.diem_tb_mon,
                        tkm.xep_loai_mon
                    FROM tong_ket_mon tkm
                    JOIN hoc_sinh hs ON tkm.ma_hoc_sinh = hs.ma_hoc_sinh
                    JOIN lop_hoc lh ON hs.ma_lop = lh.ma_lop
                    JOIN mon_hoc mh ON tkm.ma_mon = mh.ma_mon
                    WHERE hs.ma_lop = @maLop
                      AND tkm.ma_hoc_ky = @maHocKy
                      AND tkm.diem_tb_mon < 5
                    ORDER BY hs.ho_ten
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLop", maLop);
                cmd.Parameters.AddWithValue("@maHocKy", maHocKy);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable DanhSachHocSinhTheoHocLuc(int maLop, int maHocKy)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        ROW_NUMBER() OVER (ORDER BY tkhk.diem_tb_hoc_ky DESC) AS stt,
                        hs.ma_hoc_sinh,
                        hs.ho_ten,
                        lh.ten_lop,
                        tkhk.diem_tb_hoc_ky,
                        tkhk.hoc_luc
                    FROM tong_ket_hoc_ky tkhk
                    JOIN hoc_sinh hs ON tkhk.ma_hoc_sinh = hs.ma_hoc_sinh
                    JOIN lop_hoc lh ON hs.ma_lop = lh.ma_lop
                    WHERE hs.ma_lop = @maLop
                      AND tkhk.ma_hoc_ky = @maHocKy
                    ORDER BY tkhk.diem_tb_hoc_ky DESC
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLop", maLop);
                cmd.Parameters.AddWithValue("@maHocKy", maHocKy);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }
    }
}
