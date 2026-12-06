
using System;
using System.IO;
using System.Collections.Generic;

class Comandos
{
    static readonly object bloqueio = new object();
    // 1. Declaração e atribuição
    public static void ExecutaDeclaracaoEAtribuicao()
    {
        Console.WriteLine("\n=== Declaração e atribuição ===");

        int idade = 20;

        Console.WriteLine(idade);

        idade = 25;

        Console.WriteLine(idade);

        string nome = "Erick";

        Console.WriteLine(nome);
    }

    // 2. Comandos condicionais
    public static void ExecutaCondicionais()
    {
        Console.WriteLine("\n=== Comandos condicionais ===");

        int idade = 20;

        if (idade >= 18)
        {
            Console.WriteLine("Maior de idade");
        }
        else
        {
            Console.WriteLine("Menor de idade");
        }

        int nota = 8;

        if (nota >= 9)
        {
            Console.WriteLine("Excelente");
        }
        else if (nota >= 7)
        {
            Console.WriteLine("Aprovado");
        }
        else
        {
            Console.WriteLine("Reprovado");
        }

        int opcao = 2;

        switch (opcao)
        {
            case 1:
                Console.WriteLine("Cadastrar");
                break;

            case 2:
                Console.WriteLine("Consultar");
                break;

            case 3:
                Console.WriteLine("Excluir");
                break;

            default:
                Console.WriteLine("Opção inválida");
                break;
        }
    }

    // 3. Comandos de repetição
    public static void ExecutaRepeticoes()
    {
        Console.WriteLine("\n=== Comandos de repetição ===");

        // FOR
        Console.WriteLine("For:");

        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine(i);
        }

        // FOREACH
        Console.WriteLine("Foreach:");

        int[] numeros = { 10, 20, 30, 40 };

        foreach (int numero in numeros)
        {
            Console.WriteLine(numero);
        }

        // WHILE
        Console.WriteLine("While:");

        int contador = 1;

        while (contador <= 5)
        {
            Console.WriteLine(contador);
            contador++;
        }

        // DO-WHILE
        Console.WriteLine("Do-While:");

        int numeroDoWhile = 1;

        do
        {
            Console.WriteLine(numeroDoWhile);
            numeroDoWhile++;
        }
        while (numeroDoWhile <= 5);

        // Diferente do repeat-until de Lua, uma variavel declarada dentro do bloco do while
        // nao e visivel na condicao while (  ):
        // do { int temp = 1; } while (temp < 1); // erro de compilacao
    }

    // 4. Comandos de interrupção
    public static void ExecutaInterrupcoes()
    {
        Console.WriteLine("\n=== Comandos de interrupção ===");

        // BREAK
        Console.WriteLine("Break:");

        for (int i = 1; i <= 5; i++)
        {
            if (i == 3)
            {
                break;
            }

            Console.WriteLine(i);
        }

        // CONTINUE
        Console.WriteLine("Continue:");

        for (int i = 1; i <= 5; i++)
        {
            if (i == 3)
            {
                continue;
            }

            Console.WriteLine(i);
        }
    }

    // 5. Comando de desvio
    public static void ExecutaDesvios()
    {
        Console.WriteLine("\n=== Comando GOTO ===");

        int numero = 1;

        inicio:

        Console.WriteLine(numero);

        numero++;

        if (numero <= 3)
        {
            goto inicio;
        }
    }

    // 6. Blocos de comandos
    public static void ExecutaBlocos()
    {
        Console.WriteLine("\n=== Blocos de comandos ===");

        {
            int numero = 10;

            Console.WriteLine(numero);
        }
    }

    // 7. Chamadas de funções como comandos
    public static void ExecutaChamadasDeFuncoes()
    {
        Console.WriteLine("\n=== Chamadas de funções ===");

        Saudacao();

        // O valor retornado é ignorado.
        Somar(10, 20);
    }

    static void Saudacao()
    {
        Console.WriteLine("Olá!");
    }

    static int Somar(int a, int b)
    {
        return a + b;
    }

    // 8. Comando RETURN
    public static void ExecutaRetorno()
    {
        Console.WriteLine("\n=== Comando RETURN ===");

        int resultado = Calcular();

        Console.WriteLine(resultado);

        var valores = CalcularMultiplos();

        Console.WriteLine($"{valores.a} {valores.b} {valores.c}");
    }

    static int Calcular()
    {
        return 10 + 20;
    }

    static (int a, int b, int c) CalcularMultiplos()
    {
        return (10, 20, 30);
    }

    // 9. Outros comandos específicos de C#
    public static void ExecutaComandosEspecificos()
    {
        Console.WriteLine("\n=== Outros comandos específicos ===");

        // USING: garante a liberação do recurso.
        using (StringReader leitor = new StringReader("C# 14"))
        {
            Console.WriteLine(leitor.ReadLine());
        }

        // LOCK: controla o acesso a uma região crítica.
        lock (bloqueio)
        {
            Console.WriteLine("Dentro do lock");
        }

        // CHECKED: verifica estouro aritmético.
        int numero = 10;

        checked
        {
            numero = numero + 5;
        }

        Console.WriteLine(numero);

        // UNCHECKED: desativa a verificação de estouro.
        unchecked
        {
            numero = numero + 5;
        }

        Console.WriteLine(numero);

        // YIELD: produz valores de um iterador.
        foreach (int valor in GerarNumeros())
        {
            Console.WriteLine(valor);
        }
    }

    static IEnumerable<int> GerarNumeros()
    {
        yield return 10;
        yield return 20;
        yield return 30;
    }

    //Expressões x Comandos
    public static void ExecutaExpressoesXComandos()
    {
        Console.WriteLine("\n=== Expressões x Comandos ===");

        // Atribuicao produzindo valor dentro de outra expressao
        int a;
        int b = (a = 10) + 5;
        Console.WriteLine($"a = {a}, b = {b}");

        // Comando "if" tradicional e blocos {  } nao produzem valor diretamente
        // para produzir valor condicionalmente, usa operador ternario ou switch expression:
        int idade = 20;
        string faixa = idade switch
        {
            >= 18 => "Maior de idade",
            _ => "Menor de idade"
        };
        Console.WriteLine(faixa);
    }
}
