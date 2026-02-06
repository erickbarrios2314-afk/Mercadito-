using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("================================");
        Console.WriteLine("   BIENVENIDO A EL MERCADITO    ");
        Console.WriteLine("================================");

        // Inventario simple
        Console.WriteLine("\nPRODUCTOS:");
        Console.WriteLine("1. Tomate ($20) | 2. Limón ($15) | 3. Papa ($25)");
        
        Console.Write("\n¿Qué número de producto lleva?: ");
        int producto = Convert.ToInt32(Console.ReadLine());

        double precio = 0;
        if (producto == 1) precio = 20;
        else if (producto == 2) precio = 15;
        else if (producto == 3) precio = 25;

        Console.Write("¿Cuántos kilos lleva?: ");
        double kilos = Convert.ToDouble(Console.ReadLine());

        double total = precio * kilos;

        Console.WriteLine("\n--------------------------------");
        Console.WriteLine($"TOTAL A PAGAR: ${total}");
        Console.WriteLine("--------------------------------");
        Console.WriteLine("¡Gracias por su compra!");
    }
}

