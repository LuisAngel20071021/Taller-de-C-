using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_de_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escrbir mensaje
            Console.WriteLine("Bienbenido a C#");

            //-- Definir variables --
            int a, b, producto;

            //-- Entarda de datos --
            Console.WriteLine("Ingrese Primer Numero");     
            //Guardar valor de la consala --
            a = int.Parse(Console.ReadLine());

            //-- Entarda de datos --
            Console.WriteLine("Ingrese Segundo Numero");
            //Guardar valor de la consala --
            b = Convert.ToInt32(Console.ReadLine());
           
            //--Proceso --
            producto = a * b;

            //--Salida Datos --
            Console.WriteLine("El producto es: " + (producto +2));
            Console.WriteLine($"El prodicto de {a} * {b} = {producto}"); 

            //Detener pantalla para mostrar resultado --
            Console.ReadKey();


        }
    }
}
