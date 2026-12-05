
using System;

class Expressoes
{
    public static void ExecutaExpressoesAritmeticas(){
        Console.WriteLine("Expressões aritmeticas em C#:");
        int a = 10;
        int b = 3;

        Console.WriteLine(a + b);
        Console.WriteLine(a - b);
        Console.WriteLine(a * b);
        Console.WriteLine(a / b);
        Console.WriteLine(a % b);

        Console.WriteLine(+a);
        Console.WriteLine(-a);

        int numero = 5;

        Console.WriteLine(numero++);
        Console.WriteLine(numero);
        Console.WriteLine(++numero);
        Console.WriteLine(numero);
        Console.WriteLine(numero--);
        Console.WriteLine(--numero);
    }

    public static void ExecutaExpressoesRelacionais(){
        int a = 10;
        int b = 5;

        Console.WriteLine(a == b);
        Console.WriteLine(a != b);
        Console.WriteLine(a > b);
        Console.WriteLine(a < b);
        Console.WriteLine(a >= b);
        Console.WriteLine(a <= b);
    }

    public static void ExecutaExpressoesLogicas(){
        Console.WriteLine("Expressões lógicas em C#:");
        bool a = true;
        bool b = false;

        Console.WriteLine(a && b);
        Console.WriteLine(a || b);
        Console.WriteLine(!a);

        Console.WriteLine(a & b);
        Console.WriteLine(a | b);
        Console.WriteLine(a ^ b);
    }

    public static void ExecutaExpressoesAtribuicao(){
        Console.WriteLine("Expressões de atribuição em C#:");
        int numero = 10;

        numero += 5;
        Console.WriteLine(numero);
        numero -= 3;
        Console.WriteLine(numero);
        numero *= 2;
        Console.WriteLine(numero);
        numero /= 4;
        Console.WriteLine(numero);
        numero %= 3;
        Console.WriteLine(numero);
        numero |= 2;
        Console.WriteLine(numero);
        numero &= 3;
        Console.WriteLine(numero);
        numero ^= 1;
        Console.WriteLine(numero);
        numero <<= 2;
        Console.WriteLine(numero);
        numero >>= 1;
        Console.WriteLine(numero);
        numero >>>= 1;
        Console.WriteLine(numero);
        string? texto = null;
        texto ??= "C# 14";

        Console.WriteLine(texto);
    }

    public static void ExecutaExpressoesCondicionais(){
        Console.WriteLine("Expressões condicionais em C#:");
        int idade = 20;
        string resultado = idade >= 18 ? "Maior de idade" : "Menor de idade";

        Console.WriteLine(resultado);
    }

    public static void ExecutarExpressoesBitABit(){
        Console.WriteLine("Expressões bit a bit em C#:");
        int a = 5;
        int b = 3;

        Console.WriteLine(a & b);
        Console.WriteLine(a | b);
        Console.WriteLine(a ^ b);
        Console.WriteLine(~a);
        Console.WriteLine(a << 1);
        Console.WriteLine(a >> 1);
        Console.WriteLine(a >>> 1);
    }

    public static void ExpressoesDeConcatenacao(){
        Console.WriteLine("Expressões de concatenação em C#:");
        string nome = "Erick";
        string sobrenome = "Baiano";

        string completo = nome + " " + sobrenome;

        string mensagem = $"Olá, {completo}!";

        Console.WriteLine(completo);
        Console.WriteLine(mensagem);
    }

    // Expressoes com curto circuito
    static bool Verificar(){
        Console.WriteLine("Metodo executado.");

        return true;
    }

    public static void ExpressoesCurtoCircuito(){
        Console.WriteLine("Expressões com curto circuito em C#:");
        bool resultado1 = false && Verificar();
        bool resultado2 = true || Verificar();

        Console.WriteLine(resultado1);
        Console.WriteLine(resultado2);
    }
}
