using System;
using System.Linq;

namespace Lab1_ThucHanh
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MENU 11 BAI THUC HANH LAB 1 ===");
                Console.WriteLine("1. Tinh chu vi, dien tich HCN");
                Console.WriteLine("2. Tim so lon hon trong 2 so nguyen");
                Console.WriteLine("3. Tim so lon nhat trong 3 so nguyen");
                Console.WriteLine("4. Cho biet mot thang co bao nhieu ngay");
                Console.WriteLine("5. Kiem tra so nguyen n chan/le, am/khong am");
                Console.WriteLine("6. Tinh chu vi, dien tich HCN (so thuc)");
                Console.WriteLine("7. Kiem tra tam giac (chu vi, dien tich)");
                Console.WriteLine("8. Giai phuong trinh bac 2");
                Console.WriteLine("9. Tinh tong cac phan tu trong mang");
                Console.WriteLine("10. Sap xep mang bang Selection Sort");
                Console.WriteLine("11. Chen mot so vao mang tang dan");
                Console.WriteLine("0. Thoat");
                Console.Write("Nhap lua chon: ");

                int choice = Convert.ToInt32(Console.ReadLine());
                Console.Clear();
                switch (choice)
                {
                    case 1: Bai1(); break;
                    case 2: Bai2(); break;
                    case 3: Bai3(); break;
                    case 4: Bai4(); break;
                    case 5: Bai5(); break;
                    case 6: Bai6(); break;
                    case 7: Bai7(); break;
                    case 8: Bai8(); break;
                    case 9: Bai9(); break;
                    case 10: Bai10(); break;
                    case 11: Bai11(); break;
                    case 0: return;
                    default: Console.WriteLine("Lua chon khong hop le!"); break;
                }
                Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
                Console.ReadKey();
            }
        }

        // ================== BAI 1 (code gốc) ==================
        static void Bai1()
        {
            // hập dữ liệu
            Console.Write("nhap vao chieu dai: ");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.Write("nhap vao chieu rong: ");
            double b = Convert.ToDouble(Console.ReadLine());
            // Tính chu vi và diện tích
            double fl = (a + b) * 2;
            double S = a * b;
            // iển thị kết quả
            Console.WriteLine("Chu vi la: " + fl);
            Console.WriteLine("Dien tich la: " + S);
        }

        // ================== BAI 2 (code gốc) ==================
        static void Bai2()
        {
            // hập dữ liệu
            Console.Write("nhap vao so nguyen a: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("nhap vao so nguyen b: ");
            int b = Convert.ToInt32(Console.ReadLine());

            // Tìm số max
            int max = 0;
            if (a > b)
            {
                max = a;
            }
            if (b > a)
            {
                max = b;
            }

            // iển thị kết quả
            Console.WriteLine("So lon hon trong 2 so la: " + max);
        }

        // ================== BAI 3 (code gốc) ==================
        static void Bai3()
        {
            // hập dữ liệu
            Console.Write("nhap vao so nguyen a: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("nhap vao so nguyen b: ");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.Write("nhap vao so nguyen c: ");
            int c = Convert.ToInt32(Console.ReadLine());

            // Tìm số max
            int max = 0;
            if ((a > b) && (a > c))
            {
                max = a;
            }
            else if ((b > a) && (b > c))
            {
                max = b;
            }
            else
            {
                max = c;
            }

            // iển thị kết quả
            Console.WriteLine("So lon nhat trong 3 so la: " + max);
        }

        // ================== BAI 4 (code gốc) ==================
        static void Bai4()
        {
            // hập dữ liệu
            Console.Write("nhap vao nam: ");
            int nam = Convert.ToInt32(Console.ReadLine());
            Console.Write("nhap vao thang: ");
            int thang = Convert.ToInt32(Console.ReadLine());

            // Tìm số ngày trong tháng
            switch (thang)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    Console.WriteLine("Thang co 31 ngay!");
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    Console.WriteLine("Thang co 30 ngay!");
                    break;
                case 2:
                    if ((nam % 400 == 0) || ((nam % 4 == 0) && (nam % 100 != 0)))
                    {
                        Console.WriteLine("Thang co 29 ngay!");
                    }
                    else
                    {
                        Console.WriteLine("Thang co 28 ngay!");
                    }
                    break;
                default:
                    Console.WriteLine("Thang khong hop le!");
                    break;
            }
        }

        // ================== BAI 5 ==================
        static void Bai5()
        {
            Console.Write("Nhap so nguyen n: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine(n % 2 == 0 ? "n la so chan" : "n la so le");
            Console.WriteLine(n >= 0 ? "n khong am" : "n la so am");
        }

        // ================== BAI 6 ==================
        static void Bai6()
        {
            Console.Write("Nhap chieu dai: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Nhap chieu rong: "); double b = double.Parse(Console.ReadLine());
            Console.WriteLine("Chu vi = " + (a + b) * 2);
            Console.WriteLine("Dien tich = " + (a * b));
        }

        // ================== BAI 7 ==================
        static void Bai7()
        {
            Console.Write("Nhap do dai canh a: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Nhap do dai canh b: "); double b = double.Parse(Console.ReadLine());
            Console.Write("Nhap do dai canh c: "); double c = double.Parse(Console.ReadLine());

            if (a + b > c && a + c > b && b + c > a)
            {
                double p = (a + b + c) / 2;
                double S = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
                Console.WriteLine("La tam giac. Chu vi = " + (a + b + c) + ", Dien tich = " + S);
            }
            else Console.WriteLine("Khong phai tam giac!");
        }

        // ================== BAI 8 ==================
        static void Bai8()
        {
            Console.Write("Nhap a: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Nhap b: "); double b = double.Parse(Console.ReadLine());
            Console.Write("Nhap c: "); double c = double.Parse(Console.ReadLine());

            if (a == 0)
            {
                Console.WriteLine("Day khong phai pt bac 2.");
                return;
            }

            double delta = b * b - 4 * a * c;
            if (delta < 0) Console.WriteLine("Vo nghiem");
            else if (delta == 0) Console.WriteLine("Nghiem kep x = " + (-b / (2 * a)));
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                Console.WriteLine($"Co 2 nghiem: x1 = {x1}, x2 = {x2}");
            }
        }

        // ================== BAI 9 ==================
        static void Bai9()
        {
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap arr[{i}]: ");
                arr[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Tong cac phan tu = " + arr.Sum());
        }

        // ================== BAI 10 ==================
        static void Bai10()
        {
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap arr[{i}]: ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            // Selection Sort
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                    if (arr[j] < arr[minIndex]) minIndex = j;

                int temp = arr[minIndex];
                arr[minIndex] = arr[i];
                arr[i] = temp;
            }

            Console.WriteLine("Mang sau khi sap xep: " + string.Join(", ", arr));
        }

        // ================== BAI 11 ==================
        static void Bai11()
        {
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nhap arr[{i}]: ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Array.Sort(arr);
            Console.Write("Nhap so can chen: ");
            int x = int.Parse(Console.ReadLine());

            int[] newArr = new int[n + 1];
            int k = 0;
            bool inserted = false;
            for (int i = 0; i < n; i++)
            {
                if (!inserted && x < arr[i])
                {
                    newArr[k++] = x;
                    inserted = true;
                }
                newArr[k++] = arr[i];
            }
            if (!inserted) newArr[k] = x;

            Console.WriteLine("Mang moi: " + string.Join(", ", newArr));
        }
    }
}
