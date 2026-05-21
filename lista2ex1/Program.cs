using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace marcoslista2ex1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a;
            int b;
            Console.WriteLine("digite o primeiro número");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("digite o segundo número");
            b = int.Parse(Console.ReadLine());
            if (a > b)
            {
                Console.WriteLine("O maior número é: " + a);
            }
            else
            {
                Console.WriteLine("O maior número é: " + b);
            }
        }
    }
}
