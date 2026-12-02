using System;

class Program
{
    static void Dobrar(ref int x, int[] array)
    {
        x *= 2;        // Altera a variável original do chamador
        array[0] *= 2; // Altera o conteúdo do array via cópia de referência
    }

    static void Main()
    {
        int num = 5;
        int[] arr = { 5 };
        Dobrar(ref num, arr);
        Console.WriteLine($"{num} {arr[0]}"); // valores esperados 10 10
    }
}
