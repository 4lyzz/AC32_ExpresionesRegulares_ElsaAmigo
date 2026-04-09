/*
Valida un número de teléfono con formato de 10 dígitos (ej. 123-456-7890).
^ - Inicio
\d{3} - \d - cualquier digito del 0 al 9 de exactamente 3 numeros
\d{4} - \d - cualquier digito del 0 al 9 de exactamente 4 numeros
$ - Final
^\d{3}-\d{3}-\d{4}$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Por favor introduzca su teléfono mediante el formato de (111-111-1111): ");
        string telefono = Console.ReadLine();
        if (Regex.IsMatch(telefono, @"^\d{3}-\d{3}-\d{4}$"))
        {
            Console.WriteLine("El teléfono introducido es válido");
        }
        else
        {
            Console.WriteLine("El teléfono introducido no es válido");
        }
    }
}