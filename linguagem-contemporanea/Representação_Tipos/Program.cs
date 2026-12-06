using System;

class Program
{
    static void Main()
    {
        // 1. Conjunto de valores fixo do tipo int (32 bits)
        int maxInt = int.MaxValue;
        Console.WriteLine($"Maior int (C#): {maxInt}");

        // 2. Overflow padrão (wrap around) vs. contexto checked
        int overflow = maxInt + 1;
        Console.WriteLine($"Após overflow (+1): {overflow}");

        try
        {
            int seguro = checked(maxInt + 1);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Com 'checked': Overflow detectado!");
        }

        // 3. Precisão: double (IEEE 754) vs. decimal (base 10, 128 bits)
        double somaDouble = 0.1 + 0.2;
        decimal somaDecimal = 0.1m + 0.2m;
        Console.WriteLine($"double (0.1 + 0.2 == 0.3): {somaDouble == 0.3}");
        Console.WriteLine($"decimal (0.1 + 0.2 == 0.3): {somaDecimal == 0.3m}");
    }
}