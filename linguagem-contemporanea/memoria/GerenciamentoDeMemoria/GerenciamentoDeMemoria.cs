
using System;

//imports para alocacao de memoria manual

using System;
using System.Runtime.InteropServices;

class GerenciamentoDeMemoria
{
    class Pessoa{
        public string Nome;

        public Pessoa(string nome){
            Nome = nome;
        }

        public Pessoa(){
            Nome = "Nome Aleatorio";
        }
    }
    static void MostrarNumero(){
        int numero = 10; //acabou o escopo da variavel numero a memoria é liberada automaticamente

        Console.WriteLine(numero);
    }
    public static void ExecutarGerenciamentoHeap(){ //heap
        Console.WriteLine("Gerenciamento de memória em C#(Heap):");
        Pessoa pessoa = new Pessoa("Erick"); //Memoria alocada para o objeto Pessoa

        Console.WriteLine(pessoa.Nome);
    }


    public static void ExecutarGerenciamentoStack(){ //stack
        Console.WriteLine("Gerenciamento de memória em C#(Stack):");
        MostrarNumero();

    }

    public static void ExecutarGerenciamentoGarbageColector(){
        //Esse exemplo desmonstra o garbage collector do C#
        Console.WriteLine("Gerenciamento de memória em C# com Garbage Collector:");
        Pessoa pessoa = new Pessoa();//aqui alocamos memoria para o objeto Pessoa

        Console.WriteLine(pessoa.Nome);//aqui usamos o objeto Pessoa

        pessoa = null; //damos o valor null para a referencia do objeto Pessoa, assim o Garbage Collector vai liberar a memoria alocada para o objeto Pessoa

        Console.WriteLine("Referência removida.");//não é visivel em prints mas o Garbage Collector vai liberar a memoria alocada para o objeto Pessoa
    }

    //Gerenciamento de Memoria Manual
    //para alocar memoria manualmente é necessaria usar
    //o <AllowUnsafeBlocks>true</AllowUnsafeBlocks> no .csproj
    public static unsafe void ExecutarAlocacaoManual(){
        Console.WriteLine("Gerenciamento de memória em C# com Alocação Manual:");
        int* memoria = (int*)NativeMemory.Alloc((nuint)sizeof(int));

        try{
            *memoria = 100;
            Console.WriteLine(*memoria);
        }
        finally{
            NativeMemory.Free(memoria);
        }
    }
}
