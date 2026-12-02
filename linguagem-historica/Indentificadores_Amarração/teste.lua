contador = 10               -- Variável global implícita 
local valor = 5             -- Variável local com declaração explícita e escopo léxico

print("inexistente")          --> nil (leitura de global não declarada não gera erro)

valor = "texto"             -- Tipagem Dinamica
print(type(valor))          --> string


do
    local valor = 99          -- Nova variável local, visível apenas neste bloco
    print(valor)              --> 99
end
print(valor)                --> texto (a variável externa permanece intacta)