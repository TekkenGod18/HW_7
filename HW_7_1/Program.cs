using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_7_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите длину ребра куба: ");
            double a = Convert.ToDouble(Console.ReadLine());

            double v = Math.Pow(a, 3);

            double s = 6 * Math.Pow(a, 2);

            Console.WriteLine($"Объем куба: {v:F2}");
            Console.WriteLine($"Площадь поверхности куба: {s:F2}");
            Console.ReadKey();
        }
    }
}
