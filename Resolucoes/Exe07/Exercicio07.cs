namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

public class Exercicio07
{
    // is com padrão: mais legível quando você só precisa do objeto convertido dentro do if.
    private static void MostrarLocalComIs(Jogo jogo)
    {
        if (jogo is JogoDeTabuleiro tabuleiro)
        {
            Console.WriteLine($"{jogo.Titulo} está na prateleira {tabuleiro.Prateleira}");
        }
        else
        {
            Console.WriteLine($"{jogo.Titulo} não tem prateleira (é digital)");
        }
    }

    // as + null: mais legível quando o resultado vai ser guardado e usado em vários pontos, ou testado depois.
    private static void MostrarLocalComAs(Jogo jogo)
    {
        JogoDeTabuleiro tabuleiro = jogo as JogoDeTabuleiro;
        if (tabuleiro != null)
        {
            Console.WriteLine($"{jogo.Titulo} está na prateleira {tabuleiro.Prateleira}");
        }
        else
        {
            Console.WriteLine($"{jogo.Titulo} não tem prateleira (é digital)");
        }
    }

    public static void Executar()
    {
        Jogo catan = new JogoDeTabuleiro("Catan", "Estratégia", 1995, "7898357410015", "B-03");
        Jogo hades = new JogoDigital("Hades", "Aventura", 2020, "7898357410053", DateTime.Today.AddDays(30));

        MostrarLocalComIs(catan);
        MostrarLocalComIs(hades);
        MostrarLocalComAs(catan);
        MostrarLocalComAs(hades);

        Console.WriteLine(catan.DescreverDisponibilidade());
        Console.WriteLine(hades.DescreverDisponibilidade());
    }
}
