
using System;
//permite usar classes basicas sem escrever 1000 linhas
// como diria o Lucas, aumentando aumentando a redigibilidade 

class Variaveis
{
    //variavel estatica: tempo de vida dura toda a execucao do programa
    static int contadorGlobal = 0;

    //variavel Readonly, só pode ser atribuida no momento da declaração ou no construtor da classe
    public readonly int limite;

    public Variaveis(){
        limite = 10;
    }
    //outros exemplos de variaveis e constantes
    public static void ExecutarVariaveis(){

        // tipagens estática
        Console.WriteLine("Exemplo de inferencia de tipo:");

        int idade = 20;
        double altura = 1.75;
        string nome = "Erick";
        bool estudante = true;

        idade = 21; //alterando o valor das variaveis

        Console.WriteLine(nome);
        Console.WriteLine(idade);
        Console.WriteLine(altura);
        Console.WriteLine(estudante);

        //Inferencia de tipo 
        Console.WriteLine("Exemplo de inferencia de tipo:");

        var idadeVar = 300;
        var nomeVar = "Erick Velho";
        var alturaVar = 1.02;

        Console.WriteLine(nomeVar);
        Console.WriteLine(idadeVar);
        Console.WriteLine(alturaVar);

        //tipagem Dinamica

        Console.WriteLine("Exemplo de tipagem dinamica:");
        dynamic variavelDinamica = -1;
        Console.WriteLine(variavelDinamica);
        variavelDinamica = "Troquei de tipo mlk :0";
        Console.WriteLine(variavelDinamica);

    }

    public static void ExecutarConstantes(){
        Console.WriteLine("Exemplo de constantes:");
        const double PI = 3.14159;
        const int DIAS_SEMANA = 7;

        double raio = 5;
        double area = PI * raio * raio;

        Console.WriteLine(area);
        Console.WriteLine(DIAS_SEMANA);

        // PI = 3.14; //descomente para dar erro de compilação
    }

    public static void ExecutarVariaveisReadOnly(){
        Console.WriteLine("Exemplo de variavel Readonly:");
        Variaveis variavel = new Variaveis();
        Console.WriteLine(variavel.limite);
        //variavel.limite = 20; //descomente para dar erro de compilação
    }

    public static void ExecutarTempoDeVida(){
        Console.WriteLine("Exemplo de tempo de vida das variaveis:");
        {
            int temporaria = 42;
            Console.WriteLine($"Dentro do bloco: {temporaria}");
        }
        // Console.WriteLine(temporaria); // erro de compilacao: fora do escopo/tempo de vida

        // Variavel estatica persiste entre chamadas durante toda a execucao
        contadorGlobal++;
        Console.WriteLine($"Variavel static (1a chamada): {contadorGlobal}");
        contadorGlobal++;
        Console.WriteLine($"Variavel static (2a chamada): {contadorGlobal}");

        // Variavel local capturada por closure permanece viva enquanto o delegate existir
        int contagem = 0;
        Func<int> contar = () => ++contagem;
        Console.WriteLine($"Closure (1a chamada): {contar()}");
        Console.WriteLine($"Closure (2a chamada): {contar()}");
    }
}
