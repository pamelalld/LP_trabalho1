print("Exemplo de variaveis e constantes:")

-- tipagem dinâmica, lua nao tem tipagem estática

local idade = 20 --o local define o escopo da variavel, se não for usado, a variavel será global
local nome = "Erick"
local altura = 1.75
local estudante = true

idade = 21
idade = "vinte e um"

print(nome)
print(idade)
print(altura)
print(estudante)

-- constantes
print("Exemplo de constantes:")

local PI <const> = 3.14159
local DIAS_SEMANA <const> = 7

local raio = 5

local area = PI * raio * raio

print(area)
print(DIAS_SEMANA)
-- PI = 3.14 -- descomente para dar erro de compilação

