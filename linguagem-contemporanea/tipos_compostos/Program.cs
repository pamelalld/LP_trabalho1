using System;
using System.Collections.Generic;

// 1. Mapeamento como sequência (Array: tamanho fixo, índice começa em 0)
string[] frutas = { "Maçã", "Banana", "Uva" };
Console.WriteLine($"Primeira fruta: {frutas[0]}");

// 2. Mapeamento como dicionário (chave -> valor com tipos fixos)
var notas = new Dictionary<string, double>
{
    { "Ana", 9.5 },
    { "Joao", 8.0 }
};
Console.WriteLine($"Nota da Ana: {notas["Ana"]}");

// 3. Produto cartesiano (registro / struct com campos fixos)
Pessoa pessoa = new Pessoa { Nome = "Bia", Idade = 21 };
Console.WriteLine($"Pessoa: {pessoa.Nome}, {pessoa.Idade}");
// Console.WriteLine(pessoa.Endereco); // Erro de compilação (não retorna nulo silenciosamente)

// 4. Tipo recursivo (nó de lista encadeada com class)
No no2 = new No { Valor = 20, Proximo = null };
No no1 = new No { Valor = 10, Proximo = no2 };
Console.WriteLine($"Lista encadeada: {no1.Valor} -> {no1.Proximo!.Valor}");

// Definições dos tipos compostos (obrigatórias em C#)
struct Pessoa
{
    public string Nome;
    public int Idade;
}

class No
{
    public int Valor;
    public No? Proximo;
}