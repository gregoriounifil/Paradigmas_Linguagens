using System;

namespace atv_2
{
    public class AlunoVip : Aluno
    {
        public double DescontoExclusivo { get; set; }
        public bool AcessoArmario { get; set; }
        public string PersonalDedicado { get; set; }

        public void SolicitarPersonal()
        {
            Console.WriteLine($"Aluno VIP {Nome} solicitou acompanhamento do personal {PersonalDedicado}.");
        }

        public double CalcularMensalidadeComDesconto(double valorBase)
        {
            return valorBase - (valorBase * (DescontoExclusivo / 100.0));
        }
    }
}