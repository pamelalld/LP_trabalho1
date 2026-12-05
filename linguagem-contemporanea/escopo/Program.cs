using System;

class ExemploEscopo
{
    int x = 10; // Campo da classe

    public void Executar()
    {
        int x = 20; // Shadowing PERMITIDO: oculta o campo da classe
        Console.WriteLine(x);      // 20 (variável local)
        Console.WriteLine(this.x); // 10 (campo da classe)

        {
            // int x = 30; // ERRO DE COMPILAÇÃO: 'x' já existe no bloco externo
            int y = 50;
            Console.WriteLine(y);  // 50
        }
        // Console.WriteLine(y);   // ERRO DE COMPILAÇÃO: 'y' está fora de escopo
    }

    static void Main()
    {
        ExemploEscopo exemplo = new ExemploEscopo();
        exemplo.Executar();
    }
}