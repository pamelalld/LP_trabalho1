// Importa o namespace Projeto.Matematica, permitindo utilizar
// a classe Modulo sem precisar especificar seu namespace completo

using Projeto.Matematica;

class Program{
    static void Main(){
        Console.WriteLine(Modulo.Somar(10, 5));
        Console.WriteLine(Modulo.Subtrair(10, 5));
    }
} 
// Output: 
// 15
// 15