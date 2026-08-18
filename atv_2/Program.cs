using System;

namespace atv_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE ACADEMIA ===\n");

            AlunoVip alunoVip = new AlunoVip();
            alunoVip.Nome = "Gregorio Celso";
            alunoVip.Matricula = 1024;
            alunoVip.Cpf = "123.456.789-00";
            alunoVip.DescontoExclusivo = 15.0;
            alunoVip.AcessoArmario = true;
            alunoVip.PersonalDedicado = "Douglas";

            alunoVip.ExibirIdentificacao();
            alunoVip.SolicitarPersonal();
            Console.WriteLine();

            FazerAssinatura assinatura = new FazerAssinatura();
            assinatura.Aluno = alunoVip;
            assinatura.Plano = "VIP Anual";
            assinatura.ValorMensal = 150.00;
            assinatura.ConfirmarPagamento();
            double valorFinal = alunoVip.CalcularMensalidadeComDesconto(assinatura.ValorMensal);
            Console.WriteLine($"Valor com desconto VIP: R$ {valorFinal:F2}\n");

            ValidarEntrada catraca = new ValidarEntrada();
            catraca.Aluno = alunoVip;
            catraca.BiometriaValida = true;
            catraca.CatracaId = 1;
            catraca.LiberarCatraca();
            Console.WriteLine();

            PegarTreino treino = new PegarTreino();
            treino.Aluno = alunoVip;
            treino.DivisaoTreino = "Treino A - Peito e Triceps";
            treino.QuantidadeExercicios = 6;
            treino.BuscarFicha();
            treino.AtualizarCarga("Supino Reto", 45.0);
            Console.WriteLine();

            RelatarProblema chamadoManutencao = new RelatarProblema();
            chamadoManutencao.Solicitante = alunoVip;
            chamadoManutencao.Equipamento = "Esteira 03";
            chamadoManutencao.DescricaoDefeito = "Painel nao liga";
            chamadoManutencao.RegistrarChamado();
            chamadoManutencao.EncaminharManutencao();

            Console.ReadKey();
        }
    }
}