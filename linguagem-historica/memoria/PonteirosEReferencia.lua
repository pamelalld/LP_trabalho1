-- referencia a objetos (tabelas e funcoes sao manipuladas por referencia)
local pessoa1 = {
    nome = "Erick"
}

local pessoa2 = pessoa1

pessoa2.nome = "João"

print("Referencia a tabela:")
print(pessoa1.nome)
print(pessoa2.nome)

-- tipos primitivos (number, boolean, string) sao copiados por valor
print("Copia por valor em tipos primitivos:")
local a = 10
local b = a
b = 20

print(a) -- continua 10
print(b) -- agora e 20

-- funcoes tambem sao manipuladas por referencia
print("Referencia a funcao:")
local function saudar()
    print("Ola de Lua!")
end

local outraReferencia = saudar
outraReferencia()

-- Lua nao possui ponteiros explicitos para enderecos de memoria
-- nem modificadores de passagem por referencia como ref, in ou out.
