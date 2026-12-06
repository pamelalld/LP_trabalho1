// Define o namespace Projeto.Matematica para organizar a classe Modulo,
// evitando conflitos de nomes e permitindo sua reutilização em outros projetos

namespace Projeto.Matematica;

public class Modulo{
    private static bool Validar(int a, int b){
        return a >= 0 && b >= 0;
    }

    public static int Somar(int a, int b){
        if (!Validar(a, b))
            throw new ArgumentException("Valores inválidos");

        return a + b;
    }

    public static int Subtrair(int a, int b){
        if (!Validar(a, b))
            throw new ArgumentException("Valores inválidos");

        return a - b;
    }
}