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

-- <const> em Lua 5.4 aceita valor calculado em tempo de execucao (so funciona em variaveis locais)
local dobroRaio <const> = raio * 2
print("Constante calculada em execucao:", dobroRaio)

-- variaveis globais x locais e tempo de vida
print("Exemplo de variavel global e tempo de vida:")
variavelGlobal = "Visivel no ambiente global (_ENV)"

do
    local temporaria = "Existe apenas dentro do bloco"
    print(temporaria)
    print(variavelGlobal)
end

-- fora do bloco, 'temporaria' nao existe mais (acessar o nome busca uma global inexistente -> nil)
print("Fora do bloco, temporaria vale:", temporaria)

-- tempo de vida estendido por closure (upvalue continua vivo apos o fim do bloco)
local function criarContador()
    local contagem = 0
    return function()
        contagem = contagem + 1
        return contagem
    end
end

local contar = criarContador()
print("Closure (1a chamada):", contar())
print("Closure (2a chamada):", contar())

