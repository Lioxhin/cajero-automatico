using System;

class Program
{
    static void Main()
    {
        double saldo = 1000;
        int opcion = 0;

        while (opcion != 4)
        {
            Console.WriteLine("\n=== BIENVENIDO AL CAJERO ===");
            Console.WriteLine("1) Ver mi saldo");
            Console.WriteLine("2) Depositar");
            Console.WriteLine("3) Retirar");
            Console.WriteLine("4) Salir del sistema");
            Console.Write("Por favor, elija una opcion: ");

            int.TryParse(Console.ReadLine(), out opcion);
        }
    }
}
