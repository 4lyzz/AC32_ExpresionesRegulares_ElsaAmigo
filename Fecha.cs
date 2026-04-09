/*
Valida una fecha en formato día/mes/año ej. 29/02/2024).
^ - Inicio
\d{2} - \d - cualquier numero del 0 al 9 de exactamente 2 digitos
\d{4} - \d - cualquier numero del 0 al 9 de exactamente 3 digitos
/ - Para separar el teléfono
$ - Final
^\d{2}/\d{2}$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Por favor introduzca la fecha mediante el formato de (dd/mm/aaaa): ");
        string fecha = Console.ReadLine();
        if (Regex.IsMatch(fecha, @"^\d{2}/\d{2}/\d{4}$"))
        {
            Console.WriteLine("La fecha es válida");
        }
        else
        {
            Console.WriteLine("La fecha no es válida");
        }
    }
}