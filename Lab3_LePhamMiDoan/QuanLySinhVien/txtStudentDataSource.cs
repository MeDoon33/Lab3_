using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace QuanLySinhVien
{
    public class txtStudentDataSource : IStudentDataSource
    {
        public List<SinhVien> Load(string filePath)
        {
            var students = new List<SinhVien>();
            if (!File.Exists(filePath)) return students;

            string[] lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                string[] data = line.Split('|');
                if (data.Length == 10)
                {
                    var student = new SinhVien
                    {
                        MSSV = data[0],
                        HoVaTenLot = data[1],
                        Ten = data[2],
                        NgaySinh = DateTime.Parse(data[3]),
                        GioiTinh = data[4],
                        SoCMND = data[5],
                        SoDT = data[6],
                        DiaChi = data[7],
                        Lop = data[8],
                        MonHocDangKy = new List<string>(data[9].Split(','))
                    };
                    students.Add(student);
                }
            }
            return students;
        }

        public void Save(string filePath, List<SinhVien> students)
        {
            var lines = new List<string>();
            foreach (var student in students)
            {
                string monHoc = string.Join(",", student.MonHocDangKy);
                string line = string.Join("|",
                    student.MSSV, student.HoVaTenLot, student.Ten,
                    student.NgaySinh.ToString("dd-MM-yyyy"),
                    student.GioiTinh, student.SoCMND, student.SoDT,
                    student.DiaChi, student.Lop, monHoc);
                lines.Add(line);
            }
            File.WriteAllLines(filePath, lines);
        }
    }
}
