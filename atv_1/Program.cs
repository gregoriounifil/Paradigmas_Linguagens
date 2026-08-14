using System;

namespace atv_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("          PARADIGMA IMPERATIVO (DIRETO)");
            Console.WriteLine("==================================================\n");

            double[] pesoEncomendas = { 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8, 0.9, 1.0, 2.5 };
            double valorTotalFreteImperativo = 0.0;
            int quantidadeDeEncomendas = 0;
            double pesoMaximoPermitido = 1.0;

            for (int i = pesoEncomendas.Length - 1; i >= 0; i--)
            {
                double peso = pesoEncomendas[i];

                if (peso > pesoMaximoPermitido)
                {
                    Console.WriteLine($"[IMPERATIVO] Peso {peso} kg excede o limite máximo de {pesoMaximoPermitido} kg.");
                }
                else
                {
                    double valorFrete = peso * 10.0;
                    valorTotalFreteImperativo += valorFrete;
                    quantidadeDeEncomendas++;
                    Console.WriteLine($"[IMPERATIVO] Peso: {peso} kg | Frete: R$ {valorFrete:F2}");
                }
            }

            Console.WriteLine($"\nTotal Acumulado (Imperativo): R$ {valorTotalFreteImperativo:F2}\n");

            double odometroInicial = 1000.0;
            double odometroFinal = 1500.0;
            CalculoDistancia calculoDistancia = new CalculoDistancia();
            double distancia = calculoDistancia.SomarKilometragens(odometroInicial, odometroFinal);
            Console.WriteLine($"Distância percorrida: {distancia} km\n");

            Console.WriteLine("==================================================");
            Console.WriteLine("          PARADIGMA PROCEDURAL (MÉTODOS)");
            Console.WriteLine("==================================================\n");

            PesoFrete servicoFrete = new PesoFrete();

            Console.WriteLine("--- 1. Testando 'VerificarPesoMaximo' ---");
            servicoFrete.VerificarPesoMaximo(0.5, pesoMaximoPermitido);
            servicoFrete.VerificarPesoMaximo(2.5, pesoMaximoPermitido);

            Console.WriteLine("\n--- 2. Testando 'CalcularFrete' ---");
            double freteIndividual = servicoFrete.CalcularFrete(0.5);
            Console.WriteLine($"Valor do frete individual: R$ {freteIndividual:F2}");

            Console.WriteLine("\n--- 3. Executando 'ContarPeso' (Lote completo) ---");
            int totalEncomendasValidas;
            double valorTotalFreteProcedural = servicoFrete.ContarPeso(pesoEncomendas, pesoMaximoPermitido, out totalEncomendasValidas);

            Console.WriteLine("\n==============================================");
            Console.WriteLine($"Total de encomendas aceitas : {totalEncomendasValidas}");
            Console.WriteLine($"Valor Total do Frete        : R$ {valorTotalFreteProcedural:F2}");
            Console.WriteLine("==============================================");

            Console.ReadKey();
        }
    }
}