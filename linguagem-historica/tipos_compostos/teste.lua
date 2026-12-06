-- 1. Mapeamento como sequência (índice começa em 1)
local frutas = { "Maçã", "Banana", "Uva" }
print("Primeira fruta:", frutas[1])

-- 2. Mapeamento como dicionário (chave -> valor)
local notas = { Ana = 9.5, Joao = 8.0 }
print("Nota da Ana:", notas["Ana"])

-- 3. Produto cartesiano (registro / struct)
local pessoa = { nome = "Bia", idade = 21 }
print("Pessoa:", pessoa.nome, pessoa.idade)
print("Campo inexistente (erro silencioso):", pessoa.endereco) -- nil

-- 4. Tipo recursivo (nó de lista encadeada)
local no2 = { valor = 20, proximo = nil }
local no1 = { valor = 10, proximo = no2 }
print("Lista encadeada:", no1.valor, "->", no1.proximo.valor)