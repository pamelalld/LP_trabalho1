// A classe Animal define um método virtual que pode ser sobrescrito
// pelas classes derivadas, permitindo diferentes comportamentos

using System;

class Animal{
    public virtual void EmitirSom(){
        Console.WriteLine("Som de animal");
    }
}

// Cachorro herda de Animal e sobrescreve o método EmitirSom
class Cachorro : Animal{
    public override void EmitirSom(){
        Console.WriteLine("Au au!");
    }
}

class Gato : Animal{
    public override void EmitirSom(){
        Console.WriteLine("Miau!");
    }
}

// A variável do tipo Animal recebe um objeto Cachorro
// O despacho dinâmico executa a implementação correspondente
// ao tipo real do objeto durante a execução

class Program{
    static void Main(){
        Animal animal = new Cachorro();
        animal.EmitirSom(); 
        // Output: Au au!
    }
}