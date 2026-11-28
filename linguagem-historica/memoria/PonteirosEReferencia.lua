-- referencia a objetos
local pessoa1 = {
    nome = "Erick"
}

local pessoa2 = pessoa1

pessoa2.nome = "João"

print(pessoa1.nome)
print(pessoa2.nome)
