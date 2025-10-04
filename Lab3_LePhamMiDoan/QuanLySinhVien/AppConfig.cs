using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien
{
    public class AppConfig
    {
        public List<string> DanhSachLop { get; set; }
        public List<string> DanhSachMonHoc { get; set; }

        public AppConfig()
        {
            DanhSachLop = new List<string>();
            DanhSachMonHoc = new List<string>();
        }
    }
}
