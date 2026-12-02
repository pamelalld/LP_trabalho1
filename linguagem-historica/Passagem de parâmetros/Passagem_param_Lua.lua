function dobrar(x, tabela)
    x = x * 2            -- Não altera a variável original
    tabela.valor = tabela.valor * 2 -- Altera o conteúdo da tabela
end

local num = 5
local obj = { valor = 5 }
dobrar(num, obj)
print(num, obj.valor) -- Resultado esperado 5  10
