/*
Valida un código de color hexadecimal (ej. #A3C1D7).
^ - Inicio
# - caracter literal
[0-9A-Fa-f] - permite números del 0 al 9 y letras mayusculas o minusculas
{6} - repite esto último exactamente 6 veces 
$ - Final
^#[0-9A-Fa-f]{6}$
*/
using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        Console.Write("Porfavor introduzca aquí su color hexadecimal: ");
        string colorHex = Console.ReadLine();
        if (Regex.IsMatch(colorHex, @"^#[0-9A-Fa-f]{6}$"))
        {
            Console.WriteLine("El codex introducido es válido");
        }
        else
        {
            Console.WriteLine("El codex introducido no es válido");
        }
    }
}
