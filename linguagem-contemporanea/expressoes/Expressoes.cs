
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

        // Atribuicao multipla usando tuplas (equivalente ao "a, b = b, a" de Lua)
        int a = 10, b = 20;
        (a, b) = (b, a);
        Console.WriteLine(a);
        Console.WriteLine(b);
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

    public static void ExecutaPrecedenciaECoercao(){
        Console.WriteLine("Precedencia, divisao inteira e coercao em C#:");
        Console.WriteLine(10 + 2 * 3);   // 16
        Console.WriteLine((10 + 2) * 3); // 36

        // Divisao inteira em C# trunca em direcao a zero
        Console.WriteLine(Math.Pow(2, 3)); // C# nao possui operador nativo ^ para exponenciacao

        // Coercao em concatenacao x operacao numerica
        Console.WriteLine("10" + 5);    
        Console.WriteLine(10 + 2.5);   
    }

    public static void ExecutaExpressoesVsComandos(){
        Console.WriteLine("Expressoes x Comandos em C#:");

        // Atribuicao pode produzir valor em expressoes no C#
        int x;
        int y = (x = 10) + 5;
        Console.WriteLine($"x = {x}, y = {y}");

        int c, d;
        c = d = 20;
        Console.WriteLine($"c = {c}, d = {d}");

        // Switch expression: forma condicional moderna de C# que produz valor
        int idade = 20;
        string classificacao = idade switch
        {
            >= 18 => "Maior de idade",
            _ => "Menor de idade"
        };
        Console.WriteLine(classificacao);

        // Ja blocos { } e comandos "if" tradicionais nao produzem valor diretamente.
    }
}
