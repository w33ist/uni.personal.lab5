using System;
using System.Runtime.Serialization.Formatters;

namespace lab5
{
    class Program
    {
        static void Main(string[] args)
        {
            //n1
            int[] arr = { 1, 2, 3, 4, 5, 6 };
            int prod = 1;

            for (int i = 0; i < arr.Length; i += 2)
            {
                prod *= arr[i];
            }
            Console.WriteLine(prod);


            //n2
            int o = 0;
            int[] arr2 = { 1, 2, 3, 4, 5, 6 };
            int prod2 = 1;
            for (int y = 1; y < arr2.Length; y += 1)
            {
                prod2 += arr2[y];
                o = (prod2 - arr2[y]);
            }
            Console.WriteLine(o);


            //n3
            int[] arr3 = { -1, -2, -3, -4, 0, 1, 2, 3, 4 };
            List<int> pos = new List<int>();
            List<int> neg = new List<int>();
            int m;

            foreach (int q in arr3)
            {
                if (q >= 0)
                    pos.Add(q);
                else
                    neg.Add(q);

            }
            List<int> res = new List<int>();
            res.AddRange(pos);
            res.AddRange(neg);
            Console.WriteLine(string.Join(", ", res));


        }
    }
}

