using System;

namespace atv_2
{
    public class FazerAssinatura
    {
        public Aluno Aluno { get; set; }
        public string Plano { get; set; }
        public double ValorMensal { get; set; }

        public double CalcularDesconto(double porcentagem)
        {
            return ValorMensal - (ValorMensal * (porcentagem / 100.0));
        }

        public void ConfirmarPagamento()
        {
            Console.WriteLine($"Assinatura do plano {Plano} confirmada para o aluno {Aluno.Nome}. Valor: R$ {ValorMensal:F2}");
        }
    }
}