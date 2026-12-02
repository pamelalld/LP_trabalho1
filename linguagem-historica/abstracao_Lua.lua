-- Abstração de dados via tabela + metatabela
local Retangulo = {}
Retangulo.__index = Retangulo

function Retangulo.novo(largura, altura)
    return setmetatable({ l = largura, a = altura }, Retangulo)
end

function Retangulo:area() return self.l * self.a end

local r = Retangulo.novo(4, 5)
print(r:area()) -- saída esperada 20
