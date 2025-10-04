using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace QuanLySinhVien
{
    public class xmlStudentDataSource : IStudentDataSource
    {
        public List<SinhVien> Load(string filePath)
        {
            if (!File.Exists(filePath)) return new List<SinhVien>();

            var serializer = new XmlSerializer(typeof(List<SinhVien>));
            using (var reader = new StreamReader(filePath))
            {
                // Tự động chuyển XML thành List<Student>
                return (List<SinhVien>)serializer.Deserialize(reader);
            }
        }

        public void Save(string filePath, List<SinhVien> students)
        {
            var serializer = new XmlSerializer(typeof(List<SinhVien>));
            using (var writer = new StreamWriter(filePath))
            {
                // Tự động chuyển List<Student> thành XML
                serializer.Serialize(writer, students);
            }
        }
    }
}
