function criarContador()
    local count = 0
    return function() -- Closure anônima
        count = count + 1
        return count
    end
end

local inc = criarContador()
print(inc(), inc()) -- saída esperada 1  2
