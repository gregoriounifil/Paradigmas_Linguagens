using System;

namespace atv_2
{
    public class PegarTreino
    {
        public Aluno Aluno { get; set; }
        public string DivisaoTreino { get; set; }
        public int QuantidadeExercicios { get; set; }

        public void BuscarFicha()
        {
            Console.WriteLine($"Exibindo {DivisaoTreino} do aluno {Aluno.Nome} ({QuantidadeExercicios} exercicios).");
        }

        public void AtualizarCarga(string exercicio, double novaCarga)
        {
            Console.WriteLine($"Carga do exercicio {exercicio} atualizada para {novaCarga} kg para o aluno {Aluno.Nome}.");
        }
    }
}