-- Simula uma sobrecarga verificando a quantidade de argumentos
function somar(a, b, c)
    if c ~= nil then
        return a + b + c
    elseif b ~= nil then
        return a + b
    else
        return a
    end
end

print(somar(10, 5))
print(somar(10, 5, 2))
print(somar(10))

-- Output:
-- 15
-- 17
-- 10
