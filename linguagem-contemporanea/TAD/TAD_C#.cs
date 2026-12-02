using System;

class Conta
{
    public decimal Saldo
    {
        get => field;
        private set => field = value >= 0 ? value : 0;
    }

    public Conta(decimal saldoInicial) => Saldo = saldoInicial;

    public void Depositar(decimal v)
    {
        if (v > 0) Saldo += v;
    }
}

class Program
{
    static void Main()
    {
        var c = new Conta(100);
        c.Depositar(-50); // Ignorado pela invariante
        Console.WriteLine(c.Saldo); // resposta esperada 100
    }
}
