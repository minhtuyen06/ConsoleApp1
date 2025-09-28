// See https://aka.ms/new-console-template for more information
using ConsoleApp1;
using System.Collections;
namespace CTDLGT_BT2

        class Program
        {
            // 1️⃣ Test tìm kiếm tuần tự
            static void TestTimTuanTu()
            {
                Console.Write("Nhập số lượng phần tử k: ");
                int k;
                while (!int.TryParse(Console.ReadLine(), out k) || k <= 0)
                    Console.Write("Nhập lại k > 0: ");

                // tạo mảng ngẫu nhiên
                IntArray objA = new IntArray(k);
                Console.WriteLine("Mảng objA phát sinh: ");
                objA.Xuat();

                Console.Write("Nhập giá trị x cần tìm: ");
                int x;
                int.TryParse(Console.ReadLine(), out x);

                int pos = objA.TimTuanTu(x);
                if (pos == -1) Console.WriteLine($"Không tìm thấy {x} trong objA");
                else Console.WriteLine($"Tìm thấy {x} ở vị trí {pos}");
            }

            // 2️⃣ Test tìm kiếm nhị phân
            static void TestTimNhiPhan()
            {
                Console.Write("Nhập số lượng phần tử k (mảng tăng dần): ");
                int k;
                while (!int.TryParse(Console.ReadLine(), out k) || k <= 0)
                    Console.Write("Nhập lại k > 0: ");

                // nhập mảng tăng dần cho objB
                int[] b = new int[k];
                for (int i = 0; i < k; i++)
                {
                    Console.Write($"b[{i}] = ");
                    b[i] = int.Parse(Console.ReadLine());
                    // đảm bảo tăng dần
                    if (i > 0 && b[i] < b[i - 1])
                    {
                        Console.WriteLine("Giá trị phải ≥ phần tử trước. Nhập lại:");
                        i--;
                    }
                }
                IntArray objB = new IntArray(b);
                Console.WriteLine("Mảng objB: ");
                objB.Xuat();

                Console.Write("Nhập giá trị x cần tìm: ");
                int x;
                int.TryParse(Console.ReadLine(), out x);

                int pos = objB.TimNhiPhan(x);
                if (pos == -1) Console.WriteLine($"Không tìm thấy {x} trong objB");
                else Console.WriteLine($"Tìm thấy {x} ở vị trí {pos}");
            }
   

            // 3️⃣ So sánh số phép so sánh (minh họa thêm)
            static void MinhHoaSoSanh()
            {
                Console.Write("Nhập số lượng phần tử k: ");
                int k = int.Parse(Console.ReadLine());
                IntArray arr = new IntArray(k);
                Array.Sort(arr, 0, arr.Length); // sắp xếp để tìm nhị phân
                Console.WriteLine("Mảng đã sắp xếp: ");
                arr.Xuat();

                Console.Write("Nhập x cần tìm: ");
                int x = int.Parse(Console.ReadLine());

                // Minh họa tuần tự
                int demTuanTu = 0;
                int pos = -1;
                for (int i = 0; i < arr.Length; i++)
                {
                    demTuanTu++;
                    if (arr[i] == x) { pos = i; break; }
                }
                Console.WriteLine($"Tuần tự: {demTuanTu} lần so sánh, vị trí {pos}");

                // Minh họa nhị phân
                int demNhiPhan = 0;
                int left = 0, right = arr.Length - 1;
                pos = -1;
                while (left <= right)
                {
                    demNhiPhan++;
                    int mid = (left + right) / 2;
                    if (arr[mid] == x) { pos = mid; break; }
                    else if (arr[mid] < x) left = mid + 1;
                    else right = mid - 1;
                }
                Console.WriteLine($"Nhị phân: {demNhiPhan} lần so sánh, vị trí {pos}");
            }

            // ================== MAIN ==================
            static void Main(string[] args)
            {
                TestTimTuanTu();      // B1-B3
                TestTimNhiPhan();     // B4-B5
                MinhHoaSoSanh();      // B6 (*)
       

    }
}
    }




