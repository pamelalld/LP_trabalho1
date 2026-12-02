using System;

class Program
{
    static Func<int> CriarContador()
    {
        int count = 0;
        return () => ++count; // Lambda formando uma closure
    }

    static void Main()
    {
        Func<int> inc = CriarContador();
        Console.WriteLine($"{inc()} {inc()}"); // valores esperados 1 2
    }
}
