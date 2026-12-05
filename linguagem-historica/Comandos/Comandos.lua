-- 1. Declaração e atribuição

print("\n=== Declaração e atribuição ===")

local idade = 20

print(idade)

idade = 25

print(idade)

local nome = "Erick"

print(nome)


-- 2. Comandos condicionais

print("\n=== Comandos condicionais ===")

local idade = 20

if idade >= 18 then
    print("Maior de idade")
else
    print("Menor de idade")
end

local nota = 8

if nota >= 9 then
    print("Excelente")
elseif nota >= 7 then
    print("Aprovado")
else
    print("Reprovado")
end


-- Lua não possui SWITCH nativo.
-- Alternativa utilizando IF e ELSEIF.

local opcao = 2

if opcao == 1 then
    print("Cadastrar")
elseif opcao == 2 then
    print("Consultar")
elseif opcao == 3 then
    print("Excluir")
else
    print("Opção inválida")
end


-- 3. Comandos de repetição

print("\n=== Comandos de repetição ===")

-- FOR NUMÉRICO

print("For:")

for i = 1, 5 do
    print(i)
end


-- FOR GENÉRICO (equivalente aproximado ao foreach)

print("For genérico:")

local numeros = {10, 20, 30, 40}

for indice, numero in ipairs(numeros) do
    print(numero)
end


-- WHILE

print("While:")

local contador = 1

while contador <= 5 do
    print(contador)
    contador = contador + 1
end


-- REPEAT-UNTIL (alternativa ao do-while)

print("Repeat-Until:")

local numero = 1

repeat
    print(numero)
    numero = numero + 1
until numero > 5


-- 4. Comandos de interrupção

print("\n=== Comandos de interrupção ===")

-- BREAK

print("Break:")

for i = 1, 5 do
    if i == 3 then
        break
    end

    print(i)
end


-- Lua não possui CONTINUE nativo.
-- Alternativa utilizando IF.

print("Alternativa ao Continue:")

for i = 1, 5 do
    if i ~= 3 then
        print(i)
    end
end


-- 5. Comando de desvio

print("\n=== Comando GOTO ===")

local numero = 1

::inicio::

print(numero)

numero = numero + 1

if numero <= 3 then
    goto inicio
end


-- 6. Blocos de comandos

print("\n=== Blocos de comandos ===")

do
    local numero = 10

    print(numero)
end


-- 7. Chamadas de funções como comandos

print("\n=== Chamadas de funções ===")

function Saudacao()
    print("Olá!")
end

function Somar(a, b)
    return a + b
end

Saudacao()

-- O valor retornado é ignorado.
Somar(10, 20)


-- 8. Comando RETURN

print("\n=== Comando RETURN ===")

function Calcular()
    return 10 + 20
end

local resultado = Calcular()

print(resultado)


-- Lua permite múltiplos valores de retorno.

function CalcularMultiplos()
    return 10, 20, 30
end

local a, b, c = CalcularMultiplos()

print(a, b, c)
