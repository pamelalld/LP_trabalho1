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
print(string.format("Memoria antes da alocacao: %.2f KB", collectgarbage("count")))

local listaTemporaria = {}
for i = 1, 5000 do
    listaTemporaria[i] = { valor = i }
end
print(string.format("Memoria apos alocacao: %.2f KB", collectgarbage("count")))

listaTemporaria = nil -- O nil remove a referência ao objeto, tornando-o elegível para coleta de lixo

collectgarbage("collect") -- Força a coleta de lixo imediatamente
print(string.format("Memoria apos coleta: %.2f KB", collectgarbage("count")))
-- print(listaTemporaria[1].valor) -- erro de execucao ao tentar acessar referencia removida
print("Referencia removida.")

-- Metatable com metodo de finalizacao (__gc) chamado pelo Garbage Collector
print("Gerenciamento de memória em Lua(Finalizador __gc):")
local objetoMonitorado = setmetatable({ nome = "RecursoGC" }, {
    __gc = function(self)
        print("Finalizador __gc executado para: " .. self.nome)
    end
})
objetoMonitorado = nil
collectgarbage("collect")

-- Atributo <close> (Lua 5.4) para liberacao deterministica de recursos externos (equivalente ao using/IDisposable em C#)
print("Gerenciamento de recursos externos em Lua(<close> e __close):")
do
    local recurso <close> = setmetatable({ nome = "ArquivoSimulado" }, {
        __close = function(self)
            print("Recurso fechado ao sair do bloco (__close): " .. self.nome)
        end
    })
    print("Usando recurso: " .. recurso.nome)
end

-- nao existe alocacao manual de memoria em lua