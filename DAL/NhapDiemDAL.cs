using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class NhapDiemDAL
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
                    SELECT ma_lop, ten_lop, khoi
                    FROM lop_hoc
                    ORDER BY khoi, ten_lop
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

        public DataTable LayLoaiDiem()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT ma_loai_diem, ten_loai_diem, he_so
                    FROM loai_diem
                    ORDER BY ma_loai_diem
                ";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public DataTable LayDanhSachNhapDiem(
            int maLop,
            int maMon,
            int maHocKy,
            int maLoaiDiem,
            int lanDiem)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT 
                        hs.ma_hoc_sinh,
                        hs.ho_ten,
                        d.diem_so
                    FROM hoc_sinh hs
                    LEFT JOIN diem d
                        ON hs.ma_hoc_sinh = d.ma_hoc_sinh
                        AND d.ma_mon = @maMon
                        AND d.ma_hoc_ky = @maHocKy
                        AND d.ma_loai_diem = @maLoaiDiem
                        AND d.lan_diem = @lanDiem
                    WHERE hs.ma_lop = @maLop
                      AND hs.trang_thai = N'Đang học'
                    ORDER BY hs.ma_hoc_sinh
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maLop", maLop);
                cmd.Parameters.AddWithValue("@maMon", maMon);
                cmd.Parameters.AddWithValue("@maHocKy", maHocKy);
                cmd.Parameters.AddWithValue("@maLoaiDiem", maLoaiDiem);
                cmd.Parameters.AddWithValue("@lanDiem", lanDiem);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }

        public bool LuuDiem(DiemDTO diem)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    MERGE diem AS target
                    USING (
                        SELECT 
                            @maHocSinh AS ma_hoc_sinh,
                            @maMon AS ma_mon,
                            @maHocKy AS ma_hoc_ky,
                            @maLoaiDiem AS ma_loai_diem,
                            @lanDiem AS lan_diem
                    ) AS source
                    ON target.ma_hoc_sinh = source.ma_hoc_sinh
                    AND target.ma_mon = source.ma_mon
                    AND target.ma_hoc_ky = source.ma_hoc_ky
                    AND target.ma_loai_diem = source.ma_loai_diem
                    AND target.lan_diem = source.lan_diem

                    WHEN MATCHED THEN
                        UPDATE SET 
                            diem_so = @diemSo,
                            ngay_nhap = @ngayNhap

                    WHEN NOT MATCHED THEN
                        INSERT 
                        (
                            ma_hoc_sinh,
                            ma_mon,
                            ma_hoc_ky,
                            ma_loai_diem,
                            diem_so,
                            lan_diem,
                            ngay_nhap
                        )
                        VALUES
                        (
                            @maHocSinh,
                            @maMon,
                            @maHocKy,
                            @maLoaiDiem,
                            @diemSo,
                            @lanDiem,
                            @ngayNhap
                        );
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maHocSinh", diem.MaHocSinh);
                cmd.Parameters.AddWithValue("@maMon", diem.MaMon);
                cmd.Parameters.AddWithValue("@maHocKy", diem.MaHocKy);
                cmd.Parameters.AddWithValue("@maLoaiDiem", diem.MaLoaiDiem);
                cmd.Parameters.AddWithValue("@diemSo", diem.DiemSo);
                cmd.Parameters.AddWithValue("@lanDiem", diem.LanDiem);
                cmd.Parameters.AddWithValue("@ngayNhap", diem.NgayNhap);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
