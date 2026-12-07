-- Função que retorna o maior entre dois valores
-- Pode receber diferentes tipos, desde que sejam comparáveis com a operação

function maior(a, b)
    if a > b then
        return a
    else
        return b
    end
end

print(maior(10, 5))
print(maior(3.5, 7.2))
print(maior("banana", "abacaxi"))

-- Output:
-- 10
-- 7.2
-- banana