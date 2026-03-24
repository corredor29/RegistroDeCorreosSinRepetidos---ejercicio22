using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        HashSet<string> Correos = new HashSet<string>();
        string Correo;

        while (true)
        {
            Console.Write("Ingrese un correo (o 'salir' para terminar): ");
            Correo = Console.ReadLine()??"";

            if (Correo.ToLower() == "salir")
            {
                break;
            }

            if (Correos.Add(Correo))
            {
                Console.WriteLine("Correo registrado.");
            }
            else
            {
                Console.WriteLine("El correo ya existe.");
            }
        }

        Console.WriteLine("\nCorreos registrados:");
        foreach (string c in Correos)
        {
            Console.WriteLine(c);
        }
    }
}