namespace plinko
{
    //1
    //using System;
    //using System.IO;
    //using System.Linq;
    //using System.Collections.Generic;

    //class Program
    //{
    //    static void Main()
    //    {
    //        var numbers = File.ReadAllLines("numbers.txt")
    //        .Select(int.Parse)
    //        .ToList();

    //        var parallel = numbers.AsParallel();

    //        int sum = parallel.Sum();
    //        double average = parallel.Average();
    //        int min = parallel.Min();
    //        int max = parallel.Max();
    //        int uniqueCount = parallel.Distinct().Count();
    //        var array = parallel.ToArray();
    //        long product = 1;

    //        foreach (var n in array)
    //        {
    //            product *= n;
    //        }

    //        Console.WriteLine(sum);
    //        Console.WriteLine(product);
    //        Console.WriteLine(average);
    //        Console.WriteLine(min);
    //        Console.WriteLine(max);
    //        Console.WriteLine(uniqueCount);
    //    }
    //}
    /////////////////////////
    
    //2
    using System;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;

    class Program
    {
        static void Main()
        {
            Console.Write("start: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("end: ");
            int end = int.Parse(Console.ReadLine());

            string[] result = new string[end - start + 1];

            Parallel.For(start, end + 1, i =>
            {
                StringBuilder sb = new StringBuilder();

                for (int j = 1; j <= 10; j++)
                {
                    sb.AppendLine($"{i} x {j} = {i * j}");
                }

                result[i - start] = sb.ToString();
            });

            File.WriteAllLines("resulttxt.txt", result);
        }
    }
}
