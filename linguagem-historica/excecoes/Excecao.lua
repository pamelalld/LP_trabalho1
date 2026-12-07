
function dividir(a, b)
    -- Verifica se o divisor é zero e gera um erro caso seja
    if b == 0 then
        error("Não é possível dividir por zero")
    end

    return a / b
end

-- Executa a função dividir em modo protegido com pcall()
-- Retorna um booleano indicando o sucesso da execução e o resultado ou erro
local sucesso, resultado = pcall(dividir, 10, 0)

-- Verifica se a execução foi bem-sucedida
if sucesso then
    print(resultado)
else
    -- Caso ocorra um erro, exibe a mensagem correspondente
    print("Erro:", resultado)
end

-- Output: 
-- Erro: Não é possível dividir por zero