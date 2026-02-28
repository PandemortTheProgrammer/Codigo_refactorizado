using System;
using System.Collections.Generic;
using System.Text;

namespace UIII_AI_CODIGOS
{
    internal class Refactorizado
    {
        public static void Main(string[] args)
        {
            string nombre;
            Console.WriteLine("Ingresa tu nombre");
            nombre = Nombres();
            Console.WriteLine("Bienvenid@ " + nombre + ", este programa múltiplica números");
            Console.WriteLine("Cualquier valor no númerico que ingrese será tomado como 1 para permitir una multiplicación");
            Procesador();
        }
        public static void Procesador()
        {
            int num1, num2, num3;
            Console.WriteLine("Ingrese un número:");
            num1 = Validador();
            Console.WriteLine("Ingrese otro número:");
            num2 = Validador();
            Console.WriteLine("Ingrese un tercer número:");
            num3 = Validador();
            Resultados(num1, num2, num3);
            return;
        }

        public static int Validador()
        {
            int validado;
            try
            {
                validado = int.Parse(Console.ReadLine());
                return validado;
            }
            catch
            {
                validado = 1;
                return validado;
            }
        }
        public static void Resultados(int n1, int n2, int n3)
        {
            int resultado = n1 * n2 * n3;
            Console.WriteLine("El resultado de multiplicar " + n1 + ", " + n2 + " y " + n3 + " da por resultado: " + resultado);
            return;
        }
        public static string Nombres()
        {
            string input = Console.ReadLine();
            string input_semipros = string.IsNullOrEmpty(input) ? "Juan Perez" : input;
            string nombre = char.ToUpper(input_semipros[0]) + input_semipros.Substring(1);
            return nombre;
        }
    }
}