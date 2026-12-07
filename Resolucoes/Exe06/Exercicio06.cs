namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe06;

public class Exercicio06
{
    public static void Executar()
    {
        Jogo catan = new Jogo("Catan", "Estratégia", 1995, "7898357410015");
        Console.WriteLine(catan);

        catan.AnoLancamento = 2999;
        Console.WriteLine($"Ano depois da tentativa: {catan.AnoLancamento}");
    }
}
