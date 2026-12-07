// Mais uma vez: a hierarquia Jogo mora na pasta Exe07 e entra aqui com o using.
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe11;

public static class AcervoDeExemplo
{
    public static List<Jogo> CriarJogos()
    {
        List<Jogo> jogos = new List<Jogo>();
        jogos.Add(new JogoDeTabuleiro("Catan", "Estratégia", 1995, "7898357410015", "B-03"));
        jogos.Add(new JogoDeTabuleiro("Dixit", "Cartas", 2008, "7898357410022", "A-01"));
        jogos.Add(new JogoDeTabuleiro("Pandemic", "Cooperativo", 2008, "7898357410039", "C-02"));
        jogos.Add(new JogoDigital("Civilization VI", "Estratégia", 2016, "7898357410046", DateTime.Today.AddDays(90)));
        jogos.Add(new JogoDigital("Hades", "Aventura", 2020, "7898357410053", DateTime.Today.AddDays(30)));
        return jogos;
    }
}
