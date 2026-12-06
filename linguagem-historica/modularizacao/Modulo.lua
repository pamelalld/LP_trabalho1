
-- Define uma tabela para agrupar as funcionalidades do módulo,
-- permitindo que outros arquivos acessem suas funções por meio de require

local Modulo = {}

local function validar(a, b)
    return type(a) == "number"
       and type(b) == "number"
end

function Modulo.somar(a, b)
    if validar(a, b) then
        return a + b
    end

    error("Os valores devem ser numericos")
end

function Modulo.subtrair(a, b)
    if validar(a, b) then
        return a - b
    end

    error("Os valores devem ser numericos")
end

return Modulo