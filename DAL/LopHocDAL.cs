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
    public class LopHocDAL
    {
        public DataTable LayDanhSach()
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
    }
}
