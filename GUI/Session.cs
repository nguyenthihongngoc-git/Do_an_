using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI
{
    public static class Session
    {
        public static int MaNguoiDung { get; set; }
        public static string TenDangNhap { get; set; }
        public static string HoTen { get; set; }
        public static string VaiTro { get; set; }

        public static void Clear()
        {
            MaNguoiDung = 0;
            TenDangNhap = null;
            HoTen = null;
            VaiTro = null;
        }
    }
}
