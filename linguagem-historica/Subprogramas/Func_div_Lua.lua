function dividir(a, b)
    if b == 0 then return nil, "Divisão por zero" end
    return a / b, nil
end

local resultado, erro = dividir(10, 2)
print(resultado) -- 5.0
