/*
Valida una URL (ej. http://www.ejemplo.com/).
^ - Inicio
https? - obliga a que empiece con http o https
:// - caracter literal de uso obligatorio 
www - caracter literal
\. - punto escapado
\w+ - cualquier carácter de palabras 1 o más veces
/? - permite que haya una / final o no
$ - Final
^https?://www\.\w+\.\w+/?$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Porfavor introduzca su URL aquí mediante el formato de (http(s)//:www.dominio.com): ");
        string url = Console.ReadLine();
        if (Regex.IsMatch(url, @"^https?://www\.\w+\.\w+/?$"))
        {
            Console.WriteLine("La URL es válida");
        }
        else
        {
            Console.WriteLine("La URL no es válida");
        }
    }
}
