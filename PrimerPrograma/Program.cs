using System;

namespace PrimerPrograma
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hola Mundo");

            Console.Write("Ingrese su edad: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int edad))
            {
                if (edad >= 18)
                {
                    Console.WriteLine("Es mayor");
                }
                else
                {
                    Console.WriteLine("Es menor");
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida. Por favor ingrese un número.");
            }

            Console.WriteLine("Presione Enter para salir...");
            Console.ReadLine();
        }
    }
}
