using System;

class Program
{
    static void Main()
    {
        // 1. Concatenação (+) e imutabilidade (cria um novo objeto na heap)
        string a = "olá";
        string b = "o";
        b += "lá";

        // 2. Igualdade baseada em valor (==) vs. referência (ReferenceEquals)
        Console.WriteLine($"a == b: {a == b}");                                 // True
        Console.WriteLine($"Mesma referência: {object.ReferenceEquals(a, b)}"); // False

        // 3. Comprimento: UTF-16 (cada char tem 16 bits, 'á' conta como 1)
        Console.WriteLine($"Tamanho (.Length): {a.Length}"); // 3

        // 4. Acesso somente leitura por índice (começa em 0)
        char primeiro = a[0];
        Console.WriteLine($"Primeiro caractere (a[0]): {primeiro}"); // o
        // a[0] = 'O'; -> Erro de compilação (string é imutável)
    }
}