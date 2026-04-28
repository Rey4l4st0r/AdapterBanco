using System;

public class BancoLegacy
{
    private double saldo = 0;

    public void IngresarDinero(double cantidad)
    {
        saldo += cantidad;
        Console.WriteLine("Legacy: Depósito realizado. Saldo: " + saldo);
    }

    public void SacarDinero(double cantidad)
    {
        if (cantidad <= saldo)
        {
            saldo -= cantidad;
            Console.WriteLine("Legacy: Retiro realizado. Saldo: " + saldo);
        }
        else
        {
            Console.WriteLine("Legacy: Fondos insuficientes");
        }
    }
}