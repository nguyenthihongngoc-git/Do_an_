using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;

namespace BLL
{
    public class LopHocBLL
    {
        private LopHocDAL lopHocDAL = new LopHocDAL();

        public DataTable LayDanhSach()
        {
            return lopHocDAL.LayDanhSach();
        }
    }
}
