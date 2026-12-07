using System.Text.Json;
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe11;

public static class ArquivoJogos
{
    public static void Salvar(List<Jogo> jogos, string caminho)
    {
        DadosLudoteca dados = new DadosLudoteca();
        foreach (Jogo jogo in jogos)
        {
            if (jogo is JogoDeTabuleiro tabuleiro)
            {
                dados.Tabuleiros.Add(tabuleiro);
            }
            else if (jogo is JogoDigital digital)
            {
                dados.Digitais.Add(digital);
            }
        }

        JsonSerializerOptions opcoes = new JsonSerializerOptions { WriteIndented = true };
        using (FileStream stream = File.Create(caminho))
        {
            JsonSerializer.Serialize(stream, dados, opcoes);
        }
    }

    public static List<Jogo> Carregar(string caminho)
    {
        using (FileStream stream = File.OpenRead(caminho))
        {
            DadosLudoteca dados = JsonSerializer.Deserialize<DadosLudoteca>(stream);

            List<Jogo> jogos = new List<Jogo>();
            jogos.AddRange(dados.Tabuleiros);
            jogos.AddRange(dados.Digitais);
            return jogos;
        }
    }
}
