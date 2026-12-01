using System;
using System.Collections.Generic;
using System.Linq;
namespace QLDSHS
{
    class Program
    {
        static void Main(string[] args)
        {
            // Tao danh sach hoc sinh
            List<Student> ds = new List<Student>();
            ds.Add(new Student(1, "An", 15));
            ds.Add(new Student(2, "Binh", 17));
            ds.Add(new Student(3, "Anh", 18));
            ds.Add(new Student(4, "Chau", 14));
            ds.Add(new Student(5, "Dung", 20));
            ds.Add(new Student(6, "Ha", 16));
            ds.Add(new Student(7, "Khoa", 19));
            // a. In toan bo danh sach
            Console.WriteLine(" a. Danh sach toan bo hoc sinh ");
            var kqA = from s in ds select s;
            InDanhSach(kqA.ToList());
            // b. Hoc sinh tu 15 den 18 tuoi
            Console.WriteLine();
            Console.WriteLine(" b. Hoc sinh tu 15 den 18 tuoi ");
            var kqB = ds.Where(s => s.Age >= 15 && s.Age <= 18).ToList();
            InDanhSach(kqB);
            // c. Hoc sinh co ten bat dau bang chu A
            Console.WriteLine();
            Console.WriteLine(" c. Hoc sinh co ten bat dau bang chu A");
            var kqC = ds.Where(s => s.Name.StartsWith("A")).ToList();
            InDanhSach(kqC);
            // d. Tong tuoi
            Console.WriteLine();
            Console.WriteLine(" d. Tong tuoi cua tat ca hoc sinh ");
            int tongTuoi = ds.Sum(s => s.Age);
            Console.WriteLine("Tong tuoi: " + tongTuoi);
            // e. Hoc sinh co tuoi lon nhat
            Console.WriteLine();
            Console.WriteLine(" e. Hoc sinh co tuoi lon nhat ");
            int tuoiMax = ds.Max(s => s.Age);
            var kqE = ds.Where(s => s.Age == tuoiMax).ToList();
            InDanhSach(kqE);
            // f. Sap xep tuoi tang dan
            Console.WriteLine();
            Console.WriteLine(" f. Danh sach sap xep theo tuoi tang dan ");
            var kqF = ds.OrderBy(s => s.Age).ToList();
            InDanhSach(kqF);
            Console.ReadKey();
        }
        // Ham in danh sach hoc sinh
        static void InDanhSach(List<Student> danhSach)
        {
            foreach (Student hs in danhSach)
            {
                hs.Show();
            }
        }
    }
}