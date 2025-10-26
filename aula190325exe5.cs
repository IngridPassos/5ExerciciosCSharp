using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            int val1 = 0;
            int resultado = 0;

            Console.Write("Entre com o primeiro valor: ");
            val1 = Convert.ToInt32(Console.ReadLine());

            for(int i = 0; i <= 10; i++)
            {
                resultado = i * val1;
                Console.WriteLine(val1 + " * " + i + " = " + resultado);
            }
            Console.WriteLine("Saindo do programa...");
        }
    }
}
