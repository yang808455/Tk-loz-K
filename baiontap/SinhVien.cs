using System;
using System.Collections.Generic;
using System.Text;

namespace baiontap
{
    public class SinhVien
    {
        public string MaSV { get; set; } = "";
        public string TenSV { get; set; } = "";
        public string GioiTinh { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string Lop { get; set; } = "";
        public double DiemTB { get; set; }
        public int SoTinChi { get; set; }
        public string XepLoai()
        {
            if (DiemTB < 5)
                return "Yếu";
            else if (DiemTB < 6.5)
                return "TB";
            else if (DiemTB < 8)
                return "Khá";
            else
                return "Giỏi";
        }
        public override string ToString()
        {
            return MaSV + " - " + TenSV;
        }
        public string[] ToArray()
        {
            return new string[]
            {
                MaSV + " - " + TenSV + " - " + GioiTinh,
                NgaySinh.ToString("'Ngày' dd 'tháng' MM 'năm' yyyy"),
                Lop,
                DiemTB + " - " + SoTinChi,
                XepLoai()
            };
        }
    }
}
