using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe11;

public static class AgrupadorDeJogos
{
    public static Dictionary<string, List<Jogo>> Agrupar(List<Jogo> jogos)
    {
        Dictionary<string, List<Jogo>> porGenero = new Dictionary<string, List<Jogo>>();

        foreach (Jogo jogo in jogos)
        {
            if (!porGenero.ContainsKey(jogo.Genero))
            {
                porGenero[jogo.Genero] = new List<Jogo>();
            }
            porGenero[jogo.Genero].Add(jogo);
        }

        return porGenero;
    }
}
