-- Carrega o módulo definido em outro arquivo
local Calculadora = require("Modulo")

print(Calculadora.somar(10, 5))

-- Output: 15

-- Cada arquivo pode ser pré-compilado individualmente para bytecode utilizando luac:

--luac -o Modulo.luac Modulo.lua
--luac -o main.luac main.lua

----------///////------------

-- Para executar:

-- lua main.luac