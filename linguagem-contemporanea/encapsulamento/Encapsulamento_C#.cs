using System;

class Cofre
{
    private readonly string _segredo = "1234"; // Ocultação garantida pelo compilador

    public bool Validar(string tentativa) => tentativa == _segredo;
}

class Program
{
    static void Main()
    {
        var cofre = new Cofre();
        Console.WriteLine(cofre.Validar("1234")); // resposta esperada True
    }
}
