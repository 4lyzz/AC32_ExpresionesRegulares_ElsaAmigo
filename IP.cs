/*
Valida una dirección IP en formato IPv4 (ej. 192.168.1.1).
^ - Inicio
\d{1,3} - \d - cualquier digito del 0 al 9 de 1 a 3 digitos
\. - obliga a usar un punto
$ - Final
^\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Porfavor introduzca una IP: ");
        string ip = Console.ReadLine();

        if (Regex.IsMatch(ip, @"^\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}$"))
        {
            Console.WriteLine("La IP introducida es válida");
        }
        else
        {
            Console.WriteLine("La IP introducida no es válida");
        }
    }
}
