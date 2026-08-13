using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atv_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] pesoEcomenda = { 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0 };
            double valorTotalFrete = 0.0;
            int quantidadeDeEncomendas = 0;

            for (int i = pesoEcomenda.Length - 1; i >= 0; i--)
            {
                double peso = pesoEcomenda[i];
                double pesoMaximo = 1.0;

                if (peso > pesoMaximo)
                {
                    Console.WriteLine("Peso da encomenda excede o limite máximo de 1 kg.");
                }
                else
                {
                    double valorFrete = peso * 10.0;
                    valorTotalFrete += valorFrete;
                    quantidadeDeEncomendas++;
                }
                Console.WriteLine($"Peso da encomenda: {peso} kg, Valor do frete: R$ {valorTotalFrete:F2}");
            }

            double odometroInicial = 1000.0;
            double odometroFinal = 1500.0;
            CalculoDistancia calculoDistancia = new CalculoDistancia();
            double distancia = calculoDistancia.SomarKilometragens(odometroInicial, odometroFinal);
            Console.WriteLine($"Distância percorrida: {distancia} km");
        }
    }
}

