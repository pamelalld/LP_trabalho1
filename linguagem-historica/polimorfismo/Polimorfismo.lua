-- Cria tabelas que representam cachorro e gato,
-- disponibilizando o método emitirSom()
local cachorro = {
    emitirSom = function()
        print("Au au!")
    end
}

local gato = {
    emitirSom = function()
        print("Miau!")
    end
}
-- Recebe diferentes estruturas e executa o método emitirSom()
-- Não exige que os objetos pertençam a uma mesma classe ou interface,
-- apenas que disponibilizem o método esperado

function fazerSom(animal)
    animal.emitirSom()
end

-- demonstra o polimorfismo por duck typing
fazerSom(cachorro)
fazerSom(gato)

-- Output: 
-- Au au!
-- Miau!