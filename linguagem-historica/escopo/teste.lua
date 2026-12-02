x = 10                  -- Variável global (_ENV.x)

do
    local x = x           -- Novo 'x' local recebe o valor do 'x' externo (10)
    print(x)              --> 10
    x = x + 1
    do
        local x = x + 1     -- Shadowing permitido em bloco aninhado
        print(x)            --> 12
    end
    print(x)              --> 11 (o 'x' do bloco intermediário não foi alterado)
end

print(x)                --> 10 (o 'x' global permanece intacto)