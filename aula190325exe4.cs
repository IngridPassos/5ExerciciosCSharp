using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {
            int val1 = 0;
            do
            {
                Console.Write("Entre com o valor: ");
                val1 = Convert.ToInt32(Console.ReadLine());
            } while (val1 < 100);
            Console.WriteLine("Saindo do programa...");
        }
    }
}
