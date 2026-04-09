/*
Valida una dirección de correo electrónico (ej. usuario@dominio.com)
^ - Inicio
\w - Cualquier carácter de palabra (letras, números)
+ - 1 o más veces
@ - el @ del gmail
\. - obliga a usar un punto
$ - Final
^\w+@\w+\.\w+$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Porfavor introduzca su email con el formato (usuario@dominio.com): ");
        string email = Console.ReadLine();
        if (Regex.IsMatch(email, @"^\w+@\w+\.\w+$"))
        {
            Console.WriteLine("El email introducido es válido");
        }
        else
        {
            Console.WriteLine("El email introducido no es válido");
        }
    }
}