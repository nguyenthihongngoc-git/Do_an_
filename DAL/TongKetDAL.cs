using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace DAL
{
    public class TongKetDAL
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

        public DataTable TinhTongKetMon(int maLop, int maMon, int maHocKy)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        hs.ma_hoc_sinh,
                        hs.ho_ten,
                        ROUND(SUM(d.diem_so * ld.he_so) / SUM(ld.he_so), 2) AS diem_tb_mon,
                        CASE
                            WHEN ROUND(SUM(d.diem_so * ld.he_so) / SUM(ld.he_so), 2) >= 8.0 THEN N'Giỏi'
                            WHEN ROUND(SUM(d.diem_so * ld.he_so) / SUM(ld.he_so), 2) >= 6.5 THEN N'Khá'
                            WHEN ROUND(SUM(d.diem_so * ld.he_so) / SUM(ld.he_so), 2) >= 5.0 THEN N'Trung bình'
                            ELSE N'Yếu'
                        END AS xep_loai_mon
                    FROM hoc_sinh hs
                    JOIN diem d ON hs.ma_hoc_sinh = d.ma_hoc_sinh
                    JOIN loai_diem ld ON d.ma_loai_diem = ld.ma_loai_diem
                    WHERE hs.ma_lop = @maLop
                      AND d.ma_mon = @maMon
                      AND d.ma_hoc_ky = @maHocKy
                      AND hs.trang_thai = N'Đang học'
                    GROUP BY hs.ma_hoc_sinh, hs.ho_ten
                    ORDER BY hs.ma_hoc_sinh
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

        public bool LuuTongKetMon(TongKetMonDTO tk)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    MERGE tong_ket_mon AS target
                    USING (
                        SELECT 
                            @maHocSinh AS ma_hoc_sinh,
                            @maMon AS ma_mon,
                            @maHocKy AS ma_hoc_ky
                    ) AS source
                    ON target.ma_hoc_sinh = source.ma_hoc_sinh
                    AND target.ma_mon = source.ma_mon
                    AND target.ma_hoc_ky = source.ma_hoc_ky

                    WHEN MATCHED THEN
                        UPDATE SET
                            diem_tb_mon = @diemTBMon,
                            xep_loai_mon = @xepLoaiMon

                    WHEN NOT MATCHED THEN
                        INSERT
                        (
                            ma_hoc_sinh,
                            ma_mon,
                            ma_hoc_ky,
                            diem_tb_mon,
                            xep_loai_mon
                        )
                        VALUES
                        (
                            @maHocSinh,
                            @maMon,
                            @maHocKy,
                            @diemTBMon,
                            @xepLoaiMon
                        );
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maHocSinh", tk.MaHocSinh);
                cmd.Parameters.AddWithValue("@maMon", tk.MaMon);
                cmd.Parameters.AddWithValue("@maHocKy", tk.MaHocKy);
                cmd.Parameters.AddWithValue("@diemTBMon", tk.DiemTBMon);
                cmd.Parameters.AddWithValue("@xepLoaiMon", tk.XepLoaiMon);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable TinhTongKetHocKy(int maLop, int maHocKy)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        hs.ma_hoc_sinh,
                        hs.ho_ten,
                        ROUND(SUM(tkm.diem_tb_mon * mh.he_so_mon) / SUM(mh.he_so_mon), 2) AS diem_tb_hoc_ky,
                        CASE
                            WHEN ROUND(SUM(tkm.diem_tb_mon * mh.he_so_mon) / SUM(mh.he_so_mon), 2) >= 8.0 THEN N'Giỏi'
                            WHEN ROUND(SUM(tkm.diem_tb_mon * mh.he_so_mon) / SUM(mh.he_so_mon), 2) >= 6.5 THEN N'Khá'
                            WHEN ROUND(SUM(tkm.diem_tb_mon * mh.he_so_mon) / SUM(mh.he_so_mon), 2) >= 5.0 THEN N'Trung bình'
                            ELSE N'Yếu'
                        END AS hoc_luc
                    FROM hoc_sinh hs
                    JOIN tong_ket_mon tkm ON hs.ma_hoc_sinh = tkm.ma_hoc_sinh
                    JOIN mon_hoc mh ON tkm.ma_mon = mh.ma_mon
                    WHERE hs.ma_lop = @maLop
                      AND tkm.ma_hoc_ky = @maHocKy
                      AND hs.trang_thai = N'Đang học'
                    GROUP BY hs.ma_hoc_sinh, hs.ho_ten
                    ORDER BY hs.ma_hoc_sinh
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

        public bool LuuTongKetHocKy(TongKetHocKyDTO tk)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    MERGE tong_ket_hoc_ky AS target
                    USING (
                        SELECT 
                            @maHocSinh AS ma_hoc_sinh,
                            @maHocKy AS ma_hoc_ky
                    ) AS source
                    ON target.ma_hoc_sinh = source.ma_hoc_sinh
                    AND target.ma_hoc_ky = source.ma_hoc_ky

                    WHEN MATCHED THEN
                        UPDATE SET
                            diem_tb_hoc_ky = @diemTBHocKy,
                            hoc_luc = @hocLuc,
                            ghi_chu = @ghiChu

                    WHEN NOT MATCHED THEN
                        INSERT
                        (
                            ma_hoc_sinh,
                            ma_hoc_ky,
                            diem_tb_hoc_ky,
                            hoc_luc,
                            ghi_chu
                        )
                        VALUES
                        (
                            @maHocSinh,
                            @maHocKy,
                            @diemTBHocKy,
                            @hocLuc,
                            @ghiChu
                        );
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maHocSinh", tk.MaHocSinh);
                cmd.Parameters.AddWithValue("@maHocKy", tk.MaHocKy);
                cmd.Parameters.AddWithValue("@diemTBHocKy", tk.DiemTBHocKy);
                cmd.Parameters.AddWithValue("@hocLuc", tk.HocLuc);
                cmd.Parameters.AddWithValue("@ghiChu", tk.GhiChu ?? "");

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
