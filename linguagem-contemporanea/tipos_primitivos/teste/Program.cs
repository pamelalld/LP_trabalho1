using System;

class Program
{
    static void Main()
    {
        byte pequeno = 255;            // 8 bits sem sinal
        int inteiro = 10;              // 32 bits com sinal
        double flutuante = 0.1 + 0.2;  // 64 bits (IEEE 754)
        decimal exato = 0.1m + 0.2m;   // 128 bits (base 10, sem erro binário)

        Console.WriteLine($"byte: {pequeno}, int: {inteiro}");
        Console.WriteLine($"double (0.1 + 0.2 == 0.3): {flutuante == 0.3}");  // False
        Console.WriteLine($"decimal (0.1 + 0.2 == 0.3): {exato == 0.3m}");    // True
    }
}
