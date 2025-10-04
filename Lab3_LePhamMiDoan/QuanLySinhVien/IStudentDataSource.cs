using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace QuanLySinhVien
{
    public interface IStudentDataSource
    {
        List<SinhVien> Load(string filePath);
        void Save(string filePath, List<SinhVien> students);
    }
}
