using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DiemDTO
    {
        public int MaHocSinh { get; set; }
        public int MaMon { get; set; }
        public int MaHocKy { get; set; }
        public int MaLoaiDiem { get; set; }
        public decimal DiemSo { get; set; }
        public int LanDiem { get; set; }
        public DateTime NgayNhap { get; set; }
    }
}
