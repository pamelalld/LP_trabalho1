-- 1. Conjunto de valores do subtipo integer (64 bits no padrão)
local maxInt = math.maxinteger
print("Maior inteiro (Lua):", maxInt)

-- 2. Overflow silencioso (wrap around em complemento de dois)
local overflow = maxInt + 1
print("Após overflow (+1):", overflow)

-- 3. Precisão do subtipo float (64 bits, IEEE 754)
local soma = 0.1 + 0.2
print("0.1 + 0.2 == 0.3?", soma == 0.3)