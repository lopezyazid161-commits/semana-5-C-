using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ejemplo02();
            //ejemplo03();
            //ejemplo04();
        }
        static void ejemplo02()
        {
            Console.WriteLine("Numero base: ");
            int basNum = int.Parse(Console.ReadLine());

            Console.WriteLine("Numero limite (Del multiplicador): ");
            int limite = int.Parse(Console.ReadLine());

            for (int i = 1; i <= limite; i++)
            {
                Console.WriteLine($"{basNum} x {i} = {basNum * i}");
            }
        }

        static void ejemplo03()
        {
            for (int i = 1; i <= 10; i++)
            {
                double resultado = Math.Pow(i, 2);
                Console.WriteLine($"{i}^2 = {resultado}");
            }
        }

        static void ejemplo04()
        {
            Console.WriteLine("Ingrese un numero entero positivo: ");
            int n= int.Parse(Console.ReadLine());

            for (int i = n-1; i >= 0; i--)
            {
                Console.WriteLine($"{i}");
            }

        }

       
    }
}
