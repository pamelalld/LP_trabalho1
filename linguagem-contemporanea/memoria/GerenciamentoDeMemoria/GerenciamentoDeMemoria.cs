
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

    class RecursoSimulado : IDisposable
    {
        public string Nome { get; }

        public RecursoSimulado(string nome){
            Nome = nome;
            Console.WriteLine($"Recurso aberto: {Nome}");
        }

        public void Dispose(){
            Console.WriteLine($"Recurso liberado deterministicamente (Dispose): {Nome}");
        }
    }

    static WeakReference<Pessoa> CriarPessoaTemporaria(){
        return new WeakReference<Pessoa>(new Pessoa());
    }

    public static void ExecutarGerenciamentoGarbageColector(){
        //Esse exemplo desmonstra o garbage collector do C#
        Console.WriteLine("Gerenciamento de memória em C# com Garbage Collector:");
        Pessoa? pessoa = new Pessoa();//aqui alocamos memoria para o objeto Pessoa

        Console.WriteLine(pessoa.Nome);//aqui usamos o objeto Pessoa

        pessoa = null; //damos o valor null para a referencia do objeto Pessoa, assim o Garbage Collector vai liberar a memoria alocada para o objeto Pessoa

        Console.WriteLine("Referência removida.");

        // Demonstracao observavel com WeakReference e coleta forcada
        WeakReference<Pessoa> referenciaFraca = CriarPessoaTemporaria();
        Console.WriteLine($"Objeto vivo antes da coleta? {referenciaFraca.TryGetTarget(out _)}");

        GC.Collect();
        GC.WaitForPendingFinalizers();

        Console.WriteLine($"Objeto vivo depois da coleta? {referenciaFraca.TryGetTarget(out _)}");
    }

    // Liberacao deterministica de recursos externos com IDisposable e using
    public static void ExecutarLiberacaoDeterministica(){
        Console.WriteLine("Gerenciamento de recursos externos em C# (IDisposable + using):");

        using (RecursoSimulado recurso = new RecursoSimulado("ArquivoSimulado"))
        {
            Console.WriteLine($"Usando recurso: {recurso.Nome}");
        } // Dispose() e chamado automaticamente ao sair do bloco using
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
