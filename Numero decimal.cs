/*
Valida un número decimal con punto (ej. 12.23)
^ - Inicio
\d+ - permite uno o más digitos
\. - punto literal escapado
$ - Final
^\d+\.\d+$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Introduzca su numero decimal porfavor: ");
        string numDecimal = Console.ReadLine();
        if (Regex.IsMatch(numDecimal, @"^\d+\.\d+$"))
        {
            Console.WriteLine("Su número decimal es válido");
        }
        else
        {
            Console.WriteLine("Su número decimal no es válido");
        }
    }
}