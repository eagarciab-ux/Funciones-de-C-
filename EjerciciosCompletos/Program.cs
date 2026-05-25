using System;

class Program
{
    // Método para validar si una edad es válida
    static bool EsEdadValida(int edad)
    {
        // Una edad válida debe estar entre 0 y 120 años
        return edad >= 0 && edad <= 120;
    }

    static void Main(string[] args)
    {
        Console.Write("Ingresa tu edad: ");
        int edad = int.Parse(Console.ReadLine());

        if (EsEdadValida(edad))
        {
            Console.WriteLine("✓ Edad válida");
        }
        else
        {
            Console.WriteLine("✗ Edad inválida. Debe estar entre 0 y 120 años.");
        }﻿
