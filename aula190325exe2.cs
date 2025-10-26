using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcao;
            Console.WriteLine("---------------");
            Console.WriteLine("Menu Principal");
            Console.WriteLine("---------------");
            Console.WriteLine("1 - Opcao 1");
            Console.WriteLine("2 - Opcao 2");
            Console.WriteLine("3 - Opcao 3");
            Console.WriteLine("4 - Opcao 4");
            Console.WriteLine("0 - SAIR");
            Console.WriteLine(" ");
            Console.WriteLine("---------------");
            Console.Write("Digite a Opcao: ");
            opcao = Convert.ToInt32(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.WriteLine("Selecionada a opcao 1");
                    break;
                case 2:
                    Console.WriteLine("Selecionada a opcao 2");
                    break;
                case 3:
                    Console.WriteLine("Selecionada a opcao 3");
                    break;
                case 4:
                    Console.WriteLine("Selecionada a opcao 4");
                    break;
                case 0:
                    Console.WriteLine("Selecionada a opcao 0");
                    break;
                default:
                    Console.WriteLine("Opcao inválida!");
                    break;
            }
            Console.ReadLine();

        }
    }
}
