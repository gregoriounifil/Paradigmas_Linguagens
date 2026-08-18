using System;

namespace atv_2
{
    public class Aluno
    {
        public string Nome { get; set; }
        public int Matricula { get; set; }
        public string Cpf { get; set; }
        public bool StatusAtivo { get; set; }

        public void ExibirIdentificacao()
        {
            Console.WriteLine($"Aluno: {Nome} | Matricula: {Matricula}");
        }

        public bool VerificarStatus()
        {
            return StatusAtivo;
        }
    }
}