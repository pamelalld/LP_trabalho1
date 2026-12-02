int contador = 10;          // Tipo explícito
var valor = 5;              // Inferência estática (compilador fixa como System.Int32)
string @if = "permitido";   // Uso de palavra reservada como identificador via '@'

Console.WriteLine(contador);          // 10
Console.WriteLine(valor);             // 5
Console.WriteLine(valor.GetType());   // System.Int32
Console.WriteLine(@if);               // permitido

// valor = "C#";                      // ERRO DE COMPILAÇÃO: não é possível converter string em int
// Console.WriteLine(inexistente);    // ERRO DE COMPILAÇÃO: o nome 'inexistente' não existe no contexto atual