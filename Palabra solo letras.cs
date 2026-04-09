/*
Valida una palabra que contenga solo letras, sin números ni caracteres especiales (ej. "Hola").
^ - Inicio
[a-zA-Z] - cualquier letra de la A a la Z mayúscula o minúscula
+ para repetir varios caracteres
$ - Final
^[a-zA-Z]+$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Escriba aquí su palabra porfavor: ");
        string palabra = Console.ReadLine();

        if (Regex.IsMatch(palabra, @"^[a-zA-Z]+$"))
        {
            Console.WriteLine("La palabra introducida es válida");
        }
        else
        {
            Console.WriteLine("La palabra introducida no es válida");
        }
    }
}
