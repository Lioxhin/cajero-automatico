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

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Saldo actual: S/ " + saldo);
                    break;

                case 2:
                    Console.Write("Cuanto desea depositar? S/ ");
                    double.TryParse(Console.ReadLine(), out double deposito);

                    if (deposito > 0)
                    {
                        saldo = saldo + deposito;
                        Console.WriteLine("Monto depositado con exito.");
                    }
                    else
                    {
                        Console.WriteLine("Ese monto no es valido.");
                    }
                    break;

                case 3:
                    Console.Write("Cuanto desea retirar? S/ ");
                    double.TryParse(Console.ReadLine(), out double retiro);

                    if (retiro > 0)
                    {
                        if (retiro <= saldo)
                        {
                            saldo = saldo - retiro;
                            Console.WriteLine("Retiro exitoso.");
                        }
                        else
                        {
                            Console.WriteLine("No tienes suficiente saldo.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Monto no valido.");
                    }
                    break;

                case 4:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opcion incorrecta.");
                    break;
            }
        }
    }
}