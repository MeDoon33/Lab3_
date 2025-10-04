using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLySinhVien
{
    public class QLSV
    {
        public List<SinhVien> DanhSachSV { get; private set; }
        private readonly IStudentDataSource _dataSource;
        private readonly string _filePath;

        public QLSV(IStudentDataSource dataSource, string filePath)
        {
            _dataSource = dataSource;
            _filePath = filePath;
            DanhSachSV = _dataSource.Load(_filePath);
        }

        public void Them(SinhVien sv)
        {
            if (DanhSachSV.Exists(s => s.MSSV == sv.MSSV))
            {
                throw new Exception("Lỗi! MSSV đã tồn tại.");
            }
            DanhSachSV.Add(sv);
            _dataSource.Save(_filePath, DanhSachSV);
        }

        public void CapNhat(SinhVien sv)
        {
            int index = DanhSachSV.FindIndex(s => s.MSSV == sv.MSSV);
            if (index != -1)
            {
                DanhSachSV[index] = sv;
                _dataSource.Save(_filePath, DanhSachSV);
            }
        }

        public void Xoa(string mssv)
        {
            int removedCount = DanhSachSV.RemoveAll(s => s.MSSV == mssv);
            if (removedCount > 0)
            {
                _dataSource.Save(_filePath, DanhSachSV);
            }
        }

        public List<SinhVien> TimKiem(string keyword, string criteria)
        {
            string lowerKeyword = keyword.ToLower();
            List<SinhVien> ketQua = new List<SinhVien>();

            switch (criteria)
            {
                case "MSSV":
                    ketQua = DanhSachSV.Where(sv => sv.MSSV.Contains(lowerKeyword)).ToList();
                    break;
                case "Tên":
                    ketQua = DanhSachSV.Where(sv => sv.Ten.ToLower().Contains(lowerKeyword)).ToList();
                    break;
                case "Lớp":
                    ketQua = DanhSachSV.Where(sv => sv.Lop.ToLower().Contains(lowerKeyword)).ToList();
                    break;
            }
            return ketQua;
        }
    }
}
