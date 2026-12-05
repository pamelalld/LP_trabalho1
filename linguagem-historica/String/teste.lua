-- 1. Concatenação (..) e imutabilidade (gera uma nova string)
local a = "olá"
local b = "o"
b = b .. "lá"

-- 2. Igualdade baseada em valor
print("a == b:", a == b) -- true

-- 3. Comprimento: # conta BYTES, não caracteres visuais (UTF-8: 'á' usa 2 bytes)
print("Tamanho em bytes (#):", #a)            -- 4
print("Tamanho em caracteres (utf8):", utf8.len(a)) -- 3

-- 4. Acesso a trechos (não existe a[1]; usa-se string.sub)
print("Primeiro byte/caractere:", string.sub(a, 1, 1)) -- o

-- 5. 8-bit clean: aceita byte nulo ('\0') no meio da string
local binaria = "A\0B"
print("Tamanho da string com \\0:", #binaria) -- 3