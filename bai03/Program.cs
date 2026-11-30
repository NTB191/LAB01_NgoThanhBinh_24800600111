using Lab01_03;

Console.OutputEncoding = System.Text.Encoding.UTF8;
List<Person> danhSach = new List<Person>();
List<Student> danhSachSV = new List<Student>();
List<Teacher> danhSachGV = new List<Teacher>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.WriteLine("===== QUAN LY SINH VIEN VA GIANG VIEN =====");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Them giao vien");
    Console.WriteLine("3. Xuat danh sach sinh vien");
    Console.WriteLine("4. Xuat danh sach giao vien");
    Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
    Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
    Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
    Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
    Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");
    string? luaChon = Console.ReadLine();

    switch (luaChon)
    {
        case "1": ThemSinhVien(); break;
        case "2": ThemGiaoVien(); break;
        case "3": XuatDanhSachSV(danhSachSV); break;
        case "4": XuatDanhSachGV(danhSachGV); break;
        case "5": SoLuongTungDanhSach(); break;
        case "6": SinhVienKhoaCNTT(); break;
        case "7": GiaoVienChuyenMonLapTrinh(); break;
        case "8": SinhVienDiemCaoNhatCNTT(); break;
        case "9": ThongKeXepLoaiHocLuc(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("Lua chon khong hop le!"); break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey();
    }
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");
    string maSo = NhapMaSoKhongTrungSV();
    string hoTen = NhapChuoiBatBuoc("Ho ten: ");
    string khoa = NhapChuoiBatBuoc("Khoa: ");
    double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);
    Console.Write("So dien thoai (co the bo trong): ");
    string? sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null : sdtInput.Trim();

    Student sv = new Student(maSo, hoTen, khoa, diemTB, soDienThoai);
    danhSachSV.Add(sv);
    danhSach.Add(sv);
    Console.WriteLine("=> Them sinh vien thanh cong!");
}

void ThemGiaoVien()
{
    Console.WriteLine("\n--- THEM GIAO VIEN ---");
    string maSo = NhapMaSoKhongTrungGV();
    string hoTen = NhapChuoiBatBuoc("Ho ten: ");
    string khoa = NhapChuoiBatBuoc("Khoa: ");
    string chuyenMon = NhapChuoiBatBuoc("Chuyen mon: ");

    Teacher gv = new Teacher(maSo, hoTen, khoa, chuyenMon);
    danhSachGV.Add(gv);
    danhSach.Add(gv);
    Console.WriteLine("=> Them giao vien thanh cong!");
}

void XuatDanhSachSV(IEnumerable<Student> ds)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var sv in ds)
    {
        Console.WriteLine(sv);
    }
}

void XuatDanhSachGV(IEnumerable<Teacher> ds)
{
    Console.WriteLine("\n--- DANH SACH GIAO VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var gv in ds)
    {
        Console.WriteLine(gv);
    }
}

void SoLuongTungDanhSach()
{
    Console.WriteLine("\n--- SO LUONG TUNG DANH SACH ---");
    Console.WriteLine($"Tong so sinh vien: {danhSachSV.Count}");
    Console.WriteLine($"Tong so giao vien: {danhSachGV.Count}");
}

void SinhVienKhoaCNTT()
{
    var ketQua = danhSachSV.Where(x =>
        x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));
    XuatDanhSachSV(ketQua);
}

void GiaoVienChuyenMonLapTrinh()
{
    var ketQua = danhSachGV.Where(x =>
        x.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase));
    XuatDanhSachGV(ketQua);
}

void SinhVienDiemCaoNhatCNTT()
{
    var svCNTT = danhSachSV.Where(x =>
        x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));

    if (!svCNTT.Any())
    {
        Console.WriteLine("\n(Khong co sinh vien thuoc khoa CNTT)");
        return;
    }

    double maxDiem = svCNTT.Max(x => x.DiemTB);
    var ketQua = svCNTT.Where(x => x.DiemTB == maxDiem);
    XuatDanhSachSV(ketQua);
}

void ThongKeXepLoaiHocLuc()
{
    Console.WriteLine("\n--- THONG KE XEP LOAI HOC LUC ---");
    if (!danhSachSV.Any())
    {
        Console.WriteLine("(Khong co du lieu sinh vien)");
        return;
    }

    var thongKe = danhSachSV
        .GroupBy(x => x.XepLoaiHocLuc())
        .Select(g => new
        {
            XepLoai = g.Key,
            SoLuong = g.Count()
        });

    foreach (var item in thongKe)
    {
        Console.WriteLine($"Xep loai: {item.XepLoai,-15} | So luong: {item.SoLuong}");
    }
}

string NhapMaSoKhongTrungSV()
{
    while (true)
    {
        string maSo = NhapChuoiBatBuoc("Ma so: ");
        if (!danhSachSV.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
            return maSo;
        Console.WriteLine("=> Ma so sinh vien da ton tai, vui long nhap lai.");
    }
}

string NhapMaSoKhongTrungGV()
{
    while (true)
    {
        string maSo = NhapChuoiBatBuoc("Ma so: ");
        if (!danhSachGV.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
            return maSo;
        Console.WriteLine("=> Ma so giao vien da ton tai, vui long nhap lai.");
    }
}

string NhapChuoiBatBuoc(string thongBao)
{
    while (true)
    {
        Console.Write(thongBao);
        string? input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
            return input.Trim();
        Console.WriteLine("=> Khong duoc de trong, vui long nhap lai.");
    }
}

double NhapSoThuc(string thongBao, double min, double max)
{
    double gtri;
    while (true)
    {
        Console.Write(thongBao);
        if (double.TryParse(Console.ReadLine(), out gtri) && gtri >= min && gtri <= max)
            return gtri;
        Console.WriteLine("=> Gia tri khong hop le, nhap lai (tu " + min + " den " + max + ").");
    }
}
