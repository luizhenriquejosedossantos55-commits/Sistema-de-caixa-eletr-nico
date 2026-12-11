
using System;

namespace caixaEletronico.Models
{
    public class Cedulas
    {
        public int[] cedulas = { 200, 100, 50, 20, 10, 5, 2 };

        public int Mensagem()
        {
            Console.Write("Digite um valor inteiro em reais: ");

            int valor = int.Parse(Console.ReadLine()!);

            return valor;
        }

        public void CalcularCedulas(int valor)
        {
            if (valor < 0)
            {
                Console.WriteLine("Valor inválido!");
                return;
            }

            int restante = valor;
            int quantidadeTotal = 0;

            foreach (int cedula in cedulas)
            {
                int quantidade = restante / cedula;

                restante %= cedula;

                if (quantidade > 0)
                {
                    Console.WriteLine(
                        $"{quantidade} nota(s) de R$ {cedula}"
                    );

                    quantidadeTotal += quantidade;
                }
            }

            if (restante != 0)
            {
                Console.WriteLine(
                    $"Não é possível representar exatamente R$ {valor}."
                );
            }
            else
            {
                Console.WriteLine(
                    $"Quantidade total de cédulas: {quantidadeTotal}"
                );
            }
        }
    }
}
