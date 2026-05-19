using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAL
{
    public class KetNoi
    {
        private static string connectionString =
            @"Data Source=DESKTOP-30G2GVQ\SQLEXPRESS;Initial Catalog=quan_ly_diem_hoc_sinh;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
