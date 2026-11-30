namespace Lab01_03
{
    public class Student : Person
    {
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }

        public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
            : base(maSo, hoTen, khoa)
        {
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public string XepLoaiHocLuc()
        {
            if (DiemTB >= 8.0) return "Gioi";
            if (DiemTB >= 6.5) return "Kha";
            if (DiemTB >= 5.0) return "Trung binh";
            return "Yeu";
        }

        public override string ToString()
        {
            return $"{MaSo} - {HoTen} - {Khoa} - SDT: {SoDienThoai ?? "Khong co"} - DiemTB: {DiemTB:0.0} ({XepLoaiHocLuc()})";
        }
    }
}

