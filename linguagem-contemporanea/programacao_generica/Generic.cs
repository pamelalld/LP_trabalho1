using System;

class Generic{
    // Método genérico que recebe dois valores do tipo T
    // A restrição exige que T implemente IComparable<T>

    static T Maior<T>(T a, T b) where T : IComparable<T>{
        if (a.CompareTo(b) > 0)
            return a;
        else
            return b;
    }

    static void Main(){
        Console.WriteLine(Maior(10, 5));
        Console.WriteLine(Maior(3.5, 7.2));
        Console.WriteLine(Maior("banana", "abacaxi"));
    }
}

// Output:
// 10
// 7.2
// banana 