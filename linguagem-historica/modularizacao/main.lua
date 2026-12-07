-- Carrega o módulo Modulo.lua, permitindo acessar suas funções
-- por meio da tabela Calculadora

local Calculadora = require("Modulo")

print(Calculadora.somar(10, 5))
print(Calculadora.subtrair(10, 5))

-- Output:
-- 15
-- 15