/*
Valida un código postal de 5 dígitos (ej. 12345).
^ - Inicio
\d{5} - \d - cualquier digito del 0 al 9 de exactamente 5 digitos
$ - Final
^\d{5}$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Introduzca su código postal de cinco dígitos porfavor: ");
        string codigoPostal = Console.ReadLine();
        if (Regex.IsMatch(codigoPostal, @"^\d{5}$"))
        {
            Console.WriteLine("Su codigo postal es válido");
        }
        else
        {
            Console.WriteLine("Su codigo postal no es válido");
        }
    }
}
