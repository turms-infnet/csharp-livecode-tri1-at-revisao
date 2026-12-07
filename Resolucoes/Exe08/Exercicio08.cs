using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe08;

public class Exercicio08
{
    private static void AvisarIndisponivel(Jogo jogo)
    {
        Console.WriteLine($"   >> Aviso: o jogo de código {jogo.CodigoBarras} está indisponível!");
    }

    public static void Executar()
    {
        Ludoteca ludoteca = new Ludoteca();
        ludoteca.NotificarIndisponibilidade += AvisarIndisponivel;

        ludoteca.Adicionar(new JogoDeTabuleiro("Catan", "Estratégia", 1995, "7898357410015", "B-03"));

        JogoDeTabuleiro dixit = new JogoDeTabuleiro("Dixit", "Cartas", 2008, "7898357410022", "A-01");
        dixit.Emprestado = true;
        ludoteca.Adicionar(dixit);

        ludoteca.Adicionar(new JogoDigital("Hades", "Aventura", 2020, "7898357410053", DateTime.Today.AddDays(30)));
        ludoteca.Adicionar(new JogoDigital("Doom Antigo", "Tiro", 1993, "7898357410060", new DateTime(2020, 1, 15)));

        ludoteca.Percorrer();
    }
}
