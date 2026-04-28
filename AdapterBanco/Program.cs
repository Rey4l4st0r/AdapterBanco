using AdapterBanco;
using System;

class Program
{
    static void Main(string[] args)
    {
        BancoLegacy sistemaViejo = new BancoLegacy();
        IBancoModerno banco = new BancoAdapter(sistemaViejo);

        int opcion;

        do
        {
            Console.WriteLine("\n--- SISTEMA BANCARIO ---");
            Console.WriteLine("1. Depositar");
            Console.WriteLine("2. Retirar");
            Console.WriteLine("3. Salir");
            Console.Write("Opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Monto a depositar: ");
                    double dep = double.Parse(Console.ReadLine());
                    banco.Depositar(dep);
                    break;

                case 2:
                    Console.Write("Monto a retirar: ");
                    double ret = double.Parse(Console.ReadLine());
                    banco.Retirar(ret);
                    break;
            }

        } while (opcion != 3);
    }
}
