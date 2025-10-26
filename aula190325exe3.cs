using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            int valor1 = 0;
            int valor2 = 0;
            int resultado = 0;
            Console.Write("Entre com o primeiro valor: ");
            valor1 = Convert.ToInt32(Console.ReadLine());
            while (valor1 != 0)
            {
                Console.Write("Entre com o segundo valor: ");
                valor2 = Convert.ToInt32(Console.ReadLine());
                resultado = valor1 / valor2;
                Console.WriteLine("Resultado: " + resultado);
                Console.Write("Entre com o primeiro valor: ");
                valor1 = Convert.ToInt32(Console.ReadLine());
            }
        }
    }
}
