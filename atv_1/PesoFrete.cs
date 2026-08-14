using System;

namespace atv_1
{
    public class PesoFrete
    {
        public bool VerificarPesoMaximo(double peso, double pesoMaximo)
        {
            if (peso > pesoMaximo)
            {
                Console.WriteLine($"Peso de {peso} kg excede o limite máximo de {pesoMaximo} kg.");
                return false;
            }

            Console.WriteLine($"Peso da encomenda: {peso} kg (Aceito)");
            return true;
        }

        public double CalcularFrete(double peso)
        {
            double valorFrete = peso * 10.0;
            return valorFrete;
        }

        public double ContarPeso(double[] pesoEncomenda, double pesoMaximo, out int quantidadeProcessadas)
        {
            double valorTotalFrete = 0.0;
            quantidadeProcessadas = 0;

            for (int i = pesoEncomenda.Length - 1; i >= 0; i--)
            {
                double peso = pesoEncomenda[i];

                if (VerificarPesoMaximo(peso, pesoMaximo))
                {
                    valorTotalFrete += CalcularFrete(peso);
                    quantidadeProcessadas++;
                }
            }

            return valorTotalFrete;
        }
    }
}