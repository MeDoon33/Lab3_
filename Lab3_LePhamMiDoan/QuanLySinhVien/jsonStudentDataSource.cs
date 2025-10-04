using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;

namespace QuanLySinhVien
{
    public class jsonStudentDataSource : IStudentDataSource
    {
        public List<SinhVien> Load(string filePath)
        {
            if (!File.Exists(filePath)) return new List<SinhVien>();

            string json = File.ReadAllText(filePath);
            // Tự động chuyển JSON thành List<Student>
            return JsonConvert.DeserializeObject<List<SinhVien>>(json);
        }

        public void Save(string filePath, List<SinhVien> students)
        {
            // Tự động chuyển List<Student> thành chuỗi JSON
            string json = JsonConvert.SerializeObject(students, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }
    }
}
