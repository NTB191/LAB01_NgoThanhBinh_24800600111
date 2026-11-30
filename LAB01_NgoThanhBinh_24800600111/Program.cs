Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Chương trình nhập 3 số nguyên");

int a = 0, b = 0, c = 0;

// Nhập 3 số
Console.Write("Nhập số a: ");
a = int.Parse(Console.ReadLine());

Console.Write("Nhập số b: ");
b = int.Parse(Console.ReadLine());

Console.Write("Nhập số c: ");
c = int.Parse(Console.ReadLine());

// Tính tổng
int tong = a + b + c;

// Tính trung bình cộng
double tbc = (double)tong / 3;

// Tìm số lớn nhất
int max = a;
if (b > max)
    max = b;
if (c > max)
    max = c;

// Xuất kết quả
Console.WriteLine("Tổng 3 số là: " + tong);
Console.WriteLine("Trung bình cộng 3 số là: " + tbc);
Console.WriteLine("Giá trị lớn nhất là: " + max);

Console.ReadKey();


