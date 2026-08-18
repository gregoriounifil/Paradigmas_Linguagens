using System;

namespace atv_2
{
    public class ValidarEntrada
    {
        public Aluno Aluno { get; set; }
        public bool BiometriaValida { get; set; }
        public int CatracaId { get; set; }

        public bool VerificarAcesso()
        {
            return BiometriaValida && Aluno.VerificarStatus();
        }

        public void LiberarCatraca()
        {
            if (VerificarAcesso())
            {
                Console.WriteLine($"Catraca {CatracaId}: Acesso LIBERADO para o aluno {Aluno.Nome}.");
            }
            else
            {
                Console.WriteLine($"Catraca {CatracaId}: Acesso NEGADO para o aluno {Aluno.Nome}.");
            }
        }
    }
}