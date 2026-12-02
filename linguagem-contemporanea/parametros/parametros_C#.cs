using System;

class Program
{
    static void CriarUsuario(string nome = "Anônimo", int idade = 18)
    {
        Console.WriteLine($"{nome} - {idade}");
    }

    static void Main()
    {
        CriarUsuario(nome: "Ana"); // resultado esperado Ana - 18
    }
}
