namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe02;

public class Exercicio02
{
    public static void Executar()
    {
        int diaEmprestimo = 40;
        int diaDevolucao = 52;
        byte prazoEmDias = 7;

        int diasComOJogo = diaDevolucao - diaEmprestimo;
        bool atrasou = diasComOJogo > prazoEmDias;

        Console.WriteLine($"O jogo ficou {diasComOJogo} dias com o sócio.");
        Console.WriteLine($"Devolveu com atraso? {atrasou}");
    }
}
