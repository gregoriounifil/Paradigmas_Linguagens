using System;

namespace atv_2
{
    public class ChamarPersonal : ServicoAcademia
    {
        public string NomePersonal { get; set; }
        public string Especialidade { get; set; }
        public bool Disponivel { get; set; }

        public void SolicitarAcompanhamento()
        {
            if (Disponivel)
            {
                Console.WriteLine($"Personal {NomePersonal} ({Especialidade}) foi chamado com sucesso.");
            }
            else
            {
                Console.WriteLine($"Personal {NomePersonal} esta indisponivel no momento.");
            }
        }

        public void AgendarHorario(string horario)
        {
            Console.WriteLine($"Horario das {horario} agendado com o personal {NomePersonal}.");
        }
    }
}