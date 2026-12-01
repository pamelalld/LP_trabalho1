-- Simulando valor default e parâmetros nomeados via tabela
function criarUsuario(config)
    local nome = config.nome or "Anônimo"
    local idade = config.idade or 18
    print(nome .. " - " .. idade)
end

criarUsuario({ nome = "Ana" }) -- Saida experada Ana - 18
