function criarConta(saldoInicial)
    local saldo = saldoInicial >= 0 and saldoInicial or 0
    return {
        depositar = function(v) if v > 0 then saldo = saldo + v end end,
        verSaldo = function() return saldo end
    }
end

local c = criarConta(100)
c.depositar(-50) -- Ignorado pela invariante
print(c.verSaldo()) -- saida esperada 100
