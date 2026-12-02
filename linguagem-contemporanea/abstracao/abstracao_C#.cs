using System;

interface IForma
{
    double Area();
}

class Retangulo(double l, double a) : IForma
{
    public double Area() => l * a;
}

class Program
{
    static void Main()
    {
        IForma r = new Retangulo(4, 5);
        Console.WriteLine(r.Area()); // resposta esperada 20
    }
}
