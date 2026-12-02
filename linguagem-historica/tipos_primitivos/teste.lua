local inteiro = 10
local flutuante = 10.5

print(type(inteiro), math.type(inteiro))     -- number  integer
print(type(flutuante), math.type(flutuante)) -- number  float

-- Lua usa ponto flutuante binário (IEEE 754) para decimais
local soma = 0.1 + 0.2
print("0.1 + 0.2 == 0.3?", soma == 0.3)      -- false