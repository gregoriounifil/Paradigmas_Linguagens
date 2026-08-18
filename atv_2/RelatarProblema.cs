using System;

namespace atv_2
{
    public class RelatarProblema
    {
        public Aluno Solicitante { get; set; }
        public string Equipamento { get; set; }
        public string DescricaoDefeito { get; set; }

        public void RegistrarChamado()
        {
            Console.WriteLine($"Chamado aberto pelo aluno {Solicitante.Nome} para o equipamento: {Equipamento}. Defeito: {DescricaoDefeito}");
        }

        public void EncaminharManutencao()
        {
            Console.WriteLine($"Manutencao notificada sobre o problema na {Equipamento}.");
        }
    }
}