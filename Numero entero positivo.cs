/*
Valida un número entero positivo, que puede tener más de un dígito (ej. 123).
^ - Inicio
\d - cualquier digito del 0 al 9
+ para repetir varios caracteres
$ - Final
^\d+$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Introduzca su número positivo: ");
        string numeroPositivo = Console.ReadLine();
        if (Regex.IsMatch(numeroPositivo, @"^\d+$"))
        {
            Console.WriteLine("Su numero entero positivo es válido");
        }
        else
        {
            Console.WriteLine("Su numero entero positivo no es válido");
        }
    }
}
