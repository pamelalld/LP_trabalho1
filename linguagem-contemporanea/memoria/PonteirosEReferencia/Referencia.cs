
using System;//permite usar classes basicas sem escrever 1000 linhas
            // como diria o Lucas, aumentando aumentando a redigibilidade 

class Pessoa
{
    public string Nome = "";
}

class Referencia
{
    //metodos auxiliares
    static void AplicarBonus(ref int valor){ //metedo aplica bonus dentro do escopo de executar referencia2 apenas para exemplo
        valor += 50;
    }

    static void MostrarNumero(in int numero){
        Console.WriteLine($"Número recebido: {numero}"); // numero = 20 não pode modificar um parâmetro in
    }

    static void ObterNumero(out int numero){
        numero = 20;
    }

    //metodos exemplos
    public static void ExecutarReferencia(){
        Console.WriteLine("Exemplo de referencia utilizando Objeto:");
        Pessoa pessoa1 = new Pessoa();
        pessoa1.Nome = "Erick"; //referencia a um objeto pessoa na memoria
        Pessoa pessoa2 = pessoa1; //aqui fazemos uma copia de referencia, nao cria uma nova pessoa
        pessoa2.Nome = "João"; //atualiza a referencia de pessoa2, mas como pessoa1 e pessoa2 apontam para o mesmo objeto, o nome de pessoa1 também é alterad

        Console.WriteLine(pessoa1.Nome);
        Console.WriteLine(pessoa2.Nome);
    }

    public static void ExecutarReferencia2(){
        //====================================
        //exemplo de referencia utilizando ref
        Console.WriteLine("Exemplo de referencia utilizando ref:");
        
        int valorRef = 100;
        AplicarBonus(ref valorRef);
        Console.WriteLine(valorRef); // Saída e 150 pois passamos por ref

        //====================================
        //exemplo de referencia utilizando in
        Console.WriteLine("Exemplo de referencia utilizando in:");

        int valorIn = 10;
        MostrarNumero(in valorIn);
        Console.WriteLine($"Valor original: {valorIn}"); //se tentarmos alterar o valor dá erro.
        
        //====================================
        //exemplo de referencia utilizando out
        Console.WriteLine("Exemplo de referencia utilizando out:");

        int valorOut; //nao atribuimos valor
        ObterNumero(out valorOut); //dentro do metodo atribuimos o valor
        Console.WriteLine($"Valor recebido: {valorOut}");
        
        }
        
    }

