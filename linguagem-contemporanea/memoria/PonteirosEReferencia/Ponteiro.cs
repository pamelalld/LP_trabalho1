
using System; //permite usar classes basicas sem escrever 1000 linhas
            // como diria o Lucas, aumentando aumentando a redigibilidade 


//para conseguir usar ponteiros, precisamos colocar a palavra unsafe na frente do metodo
// outra coisa interresente também foi que tive que colocar no .csproj a tag <AllowUnsafeBlocks>true</AllowUnsafeBlocks> para conseguir compilar o projeto
class Ponteiro
{
        public unsafe static void ExecutarPonteiro(){
        
        Console.WriteLine("Exemplo de ponteiro:");
        
        int numero = 10;
        int* ponteiro = &numero;

        Console.WriteLine(*ponteiro);

        *ponteiro = 20;

        Console.WriteLine(numero);
    }
}
