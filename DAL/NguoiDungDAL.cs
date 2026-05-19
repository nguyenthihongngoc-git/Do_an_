using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace DAL
{
    public class NguoiDungDAL
    {
        public NguoiDungDTO DangNhap(string tenDangNhap, string matKhau)
        {
            NguoiDungDTO nguoiDung = null;

            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT ma_nguoi_dung, ten_dang_nhap, mat_khau, ho_ten, 
                           vai_tro, email, so_dien_thoai, trang_thai
                    FROM nguoi_dung
                    WHERE ten_dang_nhap = @tenDangNhap
                      AND mat_khau = @matKhau
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tenDangNhap", tenDangNhap);
                cmd.Parameters.AddWithValue("@matKhau", matKhau);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    nguoiDung = new NguoiDungDTO();

                    nguoiDung.MaNguoiDung = Convert.ToInt32(reader["ma_nguoi_dung"]);
                    nguoiDung.TenDangNhap = reader["ten_dang_nhap"].ToString();
                    nguoiDung.MatKhau = reader["mat_khau"].ToString();
                    nguoiDung.HoTen = reader["ho_ten"].ToString();
                    nguoiDung.VaiTro = reader["vai_tro"].ToString();
                    nguoiDung.Email = reader["email"].ToString();
                    nguoiDung.SoDienThoai = reader["so_dien_thoai"].ToString();
                    nguoiDung.TrangThai = reader["trang_thai"].ToString();
                }

                reader.Close();
            }

            return nguoiDung;
        }
    }
}
