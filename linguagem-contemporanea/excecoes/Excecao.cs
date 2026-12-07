using System;

class Excecao{
    static double Dividir(double a, double b){
        if (b == 0){
            // Interrompe a operação e gera uma exceção específica
            throw new DivideByZeroException(
                "Não é possível dividir por zero"
            );
        }

        return a / b;
    }

    static void Main(){
        // Bloco try: contém o código que pode gerar uma exceção
        try{
            double resultado = Dividir(10, 0);
            Console.WriteLine(resultado);
        }
        // Bloco catch: captura e trata a exceção do tipo especificado
        catch (DivideByZeroException e){
            Console.WriteLine("Erro: " + e.Message);
        }
        // Bloco finally: executa independentemente de ocorrer uma exceção
        finally{
            Console.WriteLine("Operação finalizada.");
        }
    }
}

// Output:
// Erro: Não é possível dividir por zero
// Operação finalizada.