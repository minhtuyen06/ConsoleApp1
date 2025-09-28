using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class IntArray
    {                
            private int[] arr;            
            public int Length
            {
                get { return arr.Length; }
            }
       

        public int this[int index]
            {
                get { return arr[index]; }
                set { arr[index] = value; }
            }        
            public IntArray()
            {
                arr = new int[0];
            }      
            public IntArray(int k)
            {
                if (!KiemTraKT(k)) throw new ArgumentException("Kích thước không hợp lệ");
                arr = new int[k];
                Random rnd = new Random();
                for (int i = 0; i < k; i++)
                    arr[i] = rnd.Next(1, 201);
            }      
            public IntArray(int[] a)
            {
                arr = new int[a.Length];
                for (int i = 0; i < a.Length; i++)
                    arr[i] = a[i];
            }        
            public IntArray(IntArray obj)
            {
                arr = new int[obj.arr.Length];
                for (int i = 0; i < obj.arr.Length; i++)
                    arr[i] = obj.arr[i];
            }          
            public bool KiemTraKT(int n)
            {
                return n > 0 && n <= 1_000_000;
            }          
            public void Nhap()
            {
                int n;
                do
                {
                    Console.Write("Nhập kích thước mảng: ");
                } while (!int.TryParse(Console.ReadLine(), out n) || !KiemTraKT(n));

                arr = new int[n];
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"arr[{i}] = ");
                    arr[i] = int.Parse(Console.ReadLine());
                }
            }          
            public void Xuat()
            {
                foreach (int x in arr)
                    Console.Write(x + " ");
                Console.WriteLine();
            }        
            public int TimTuanTu(int x)
            {
                for (int i = 0; i < arr.Length; i++)
                    if (arr[i] == x) return i;
                return -1;
            }     
            public int TimNhiPhan(int x)
            {
                int left = 0, right = arr.Length - 1;
                while (left <= right)
                {
                    int mid = (left + right) / 2;
                    if (arr[mid] == x) return mid;
                    else if (arr[mid] < x) left = mid + 1;
                    else right = mid - 1;
                }
                return -1;
            }
            public int ViTriMax()
            {
                int max = arr[0], pos = 0;
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] >= max)
                    {
                        max = arr[i];
                        pos = i;
                    }
                }
                return pos;
            }        
            public void XoaGiaTriDauTien(int x)
            {
                int idx = TimTuanTu(x);
                if (idx == -1) return;
                int[] newArr = new int[arr.Length - 1];
                for (int i = 0, j = 0; i < arr.Length; i++)
                    if (i != idx) newArr[j++] = arr[i];
                arr = newArr;
            }         
            public void ChenSauMax(int x)
            {
                int pos = ViTriMax();
                int[] newArr = new int[arr.Length + 1];
                for (int i = 0, j = 0; i < newArr.Length; i++)
                {
                    if (i == pos + 1) newArr[i] = x;
                    else newArr[i] = arr[j++];
                }
                arr = newArr;
            }
        }
    }



