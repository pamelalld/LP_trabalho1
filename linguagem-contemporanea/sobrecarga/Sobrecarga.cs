using System;

class Calculadora{
    // Método que recebe dois parâmetros
    public static int Somar(int a, int b){
        return a + b;
    }

    // Método com o mesmo nome, mas três parâmetros
    public static int Somar(int a, int b, int c){
        return a + b + c;
    }

    // Método com o mesmo nome, mas parâmetros com tipo diferente
    public static double Somar(double a, double b){
        return a + b;
    }
}

class Sobrecarga{
    static void Main(){
        Console.WriteLine(Calculadora.Somar(10, 5));
        Console.WriteLine(Calculadora.Somar(10, 5, 2));
        Console.WriteLine(Calculadora.Somar(3.5, 2.5));
    }
}

// Output:
// 15
// 17
// 6