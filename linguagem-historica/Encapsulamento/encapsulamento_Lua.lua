-- Encapsulamento via escopo local de módulo/função
local segredo = "1234" -- Inacessível fora deste arquivo/bloco

local Cofre = {}
function Cofre.validar(tentativa)
    local x =10
    print(segredo)
    return tentativa == segredo
end
print(Cofre.validar("1234")) -- resposta esperada true
print(x) -- resposta esperada nil
