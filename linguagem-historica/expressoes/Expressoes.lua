print("Expressões Aritmeticas em Lua:")

local a = 10
local b = 3

print(a + b)
print(a - b)
print(a * b)
print(a / b)
print(a // b) --Uma diferença e que C# realiza divisão inteira com truncamento em direção a zero quando os dois operandos são inteiros
print(a % b)        --enquanto Lua utiliza divisão inteira com arredondamento para baixo.
print(a ^ b)
print(-a)

local texto = "Lua 5.4"

print(#texto)

local numero = 5

-- Lua nao possui "++" ou "--"
-- O incremento e decremento sao feitos por atribuicao

print(numero)
numero = numero + 1
print(numero)

numero = numero - 1
print(numero)

print("Expressões Relacionais em Lua:")

-- redefinindo para fazer exemplos iguais
local a = 10
local b = 5

print(a == b)
print(a ~= b)
print(a > b)
print(a < b)
print(a >= b)
print(a <= b)

print("Expressões Lógicas em Lua:")

local a = true
local b = false

print(a and b)  --Uma característica muito importante de Lua é que os operadores and e or não retornam necessariamente valores booleanos.
print(a or b)
print(not b)
--Em Lua, somente false e nil são considerados falsos. Valores como 0 e "" são verdadeiros.

print("Expressões de Atribuição em Lua:")

--não possui operadores compostos como +=, -=, *= e /=.

local numero = 10

numero = numero + 5
print(numero)
numero = numero - 3
print(numero)
numero = numero * 2
print(numero)
numero = numero / 4
print(numero)
numero = numero // 2
print(numero)
numero = numero % 3
print(numero)
numero = numero ^ 3
print(numero)
local a, b = 10, 20
a, b = b, a

print(a)
print(b)

print("Expressões Condicionais em Lua:")
--Lua não tem um operador ternário nativo equivalente ao ? : de C#.
local idade = 20
local resultado = idade >= 18 and "Maior de idade" or "Menor de idade"

local resultado = false and "Sim" or "Não"

print(resultado)
print(resultado)

-- Armadilha: se o valor verdadeiro for false ou nil, o padrao "and ... or" falha
local condicao = true
local resultadoArmadilha = condicao and false or "Fallback"
print(resultadoArmadilha) -- imprime "Fallback" em vez de false

print("Expressões Bit a Bit em Lua:")

local a = 5
local b = 3

print(a & b)
print(a | b)
print(a ~ b)
print(~a)
print(a << 1)
print(a >> 1)

print("Expressões de Concatenacao em Lua:")
--Lua usa o operador .. para concatenar strings.
local nome = "Lucas"
local sobrenome = "Braganca"

local completo = nome .. " " .. sobrenome

local mensagem = "O Professor, " .. completo .. ",gosta muito de FPGA!"

print(completo)
print(mensagem)

print("Expressões de Curto Circuito em Lua:")
--Lua tambem utiliza avaliacao em curto-circuito nos operadores and e or.
local function verificar()
    print("Funcao executada.")

    return true
end

local resultado1 = false and verificar()

local resultado2 = true or verificar()

print(resultado1)
print(resultado2)

print("Precedencia, associatividade e coercao em Lua:")
print(10 + 2 * 3)   -- 16 multiplicacao tem maior precedencia
print((10 + 2) * 3) -- 36
print(2 ^ 3 ^ 2)    -- 512 exponenciacao associa a direita 2 ^ (3 ^ 2)
print("10" + 5)     -- 15 coercao implicita de string numerica em operacao aritmetica
print(10 .. 5)      -- "105" operador .. converte numeros para string na concatenacao

print("Multiplos retornos em expressoes:")
local function doisValores()
    return 10, 20
end

local x, y = doisValores() -- ultima posicao preserva todos os retornos
print(x, y)

local soma = doisValores() + 1 -- no meio de uma expressao, ajusta para apenas 1 valor (10 + 1)
print(soma)

local primeiro, segundo = doisValores(), 99 -- nao e o ultimo da lista: ajusta para 1 valor (10, 99)
print(primeiro, segundo)

print("Expressoes x Comandos em Lua:")
-- Em Lua, atribuicoes, blocos "do ... end" e condicionais "if ... then ... end" sao comandos
-- e nao produzem valor diretamente:
-- local z = (x = 5) -- erro de sintaxe
-- local w = if true then 1 else 2 end -- erro de sintaxe
-- Para produzir valores condicionalmente em expressoes, usa-se "and / or" ou chamadas de funcao.
