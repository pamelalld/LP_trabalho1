--Stack 
local function mostrarNumero()
    print("Gerenciamento de memória em Lua(Stack):")
    local numero = 10

    print(numero)
end

--Heap
local pessoa = {
    nome = "Erick",
    idade = 20
}

--Stack 
mostrarNumero()

--heap
print("Gerenciamento de memória em Lua(Heap):")
print(pessoa.nome)
print(pessoa.idade)

--Garbage Collector

print("Gerenciamento de memória em Lua(Garbage Collector):")
local pessoa = {
    nome = "Erick",
    idade = 20
}

print(pessoa.nome)

pessoa = nil -- O nil remove a referência ao objeto, tornando-o elegível para coleta de lixo

collectgarbage("collect") -- Força a coleta de lixo imediatamente
-- print(pessoa.nome) -- remova o print para ver o erro
print("Referencia removida.") --print ilustrativo, pois se eu printar a referencia excluida, vai dar erro de execucao


-- nao existe alocacao manual de memoria em lua