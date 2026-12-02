using System;

class Program
{
    static (double? Resultado, string? Erro) Dividir(double a, double b)
    {
        if (b == 0) return (null, "Divisão por zero");
        return (a / b, null);
    }

    static void Main()
    {
        var (resultado, erro) = Dividir(10, 2);
        Console.WriteLine(resultado); // resultado esperado 5
    }
}
