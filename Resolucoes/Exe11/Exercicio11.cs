using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe11;

public class Exercicio11
{
    private static void DemonstrarAgrupamento(List<Jogo> jogos)
    {
        Dictionary<string, List<Jogo>> porGenero = AgrupadorDeJogos.Agrupar(jogos);

        string generoMaisComum = "";
        int maiorQuantidade = 0;
        foreach (KeyValuePair<string, List<Jogo>> par in porGenero)
        {
            Console.WriteLine($"{par.Key}: {par.Value.Count} jogo(s)");
            if (par.Value.Count > maiorQuantidade)
            {
                maiorQuantidade = par.Value.Count;
                generoMaisComum = par.Key;
            }
        }
        Console.WriteLine($"Gênero com mais jogos: {generoMaisComum}");
    }

    private static void DemonstrarJson(List<Jogo> jogos)
    {
        string pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "arquivos");
        if (!Directory.Exists(pasta))
        {
            Directory.CreateDirectory(pasta);
        }
        string caminho = Path.Combine(pasta, "jogos.json");

        ArquivoJogos.Salvar(jogos, caminho);
        List<Jogo> recarregados = ArquivoJogos.Carregar(caminho);
        Console.WriteLine($"Jogos salvos: {jogos.Count} | recarregados: {recarregados.Count}");
        Console.WriteLine(recarregados[0]);
    }

    private static void DemonstrarRecord(List<Jogo> jogos)
    {
        if (jogos[1] is JogoDeTabuleiro dixit)
        {
            dixit.Emprestado = true;
        }

        Console.WriteLine(ConsultaJogos.DescreverMensagem(ConsultaJogos.BuscarPorCodigo(jogos, "7898357410015")));
        Console.WriteLine(ConsultaJogos.DescreverMensagem(ConsultaJogos.BuscarPorCodigo(jogos, "7898357410022")));
        Console.WriteLine(ConsultaJogos.DescreverMensagem(ConsultaJogos.BuscarPorCodigo(jogos, "0000000000000")));
        Console.WriteLine(ConsultaJogos.DescreverMensagem(new ResultadoDisponibilidade("Pandemic", "Reservado")));
    }

    private static void DemonstrarLambdas(List<Jogo> jogos)
    {
        Func<Jogo, bool> ehEstrategia = jogo => jogo.Genero == "Estratégia";
        Action<Jogo> imprimirResumo = jogo => Console.WriteLine($"  {jogo.Titulo} ({jogo.AnoLancamento})");

        List<Jogo> filtrados = new List<Jogo>();
        foreach (Jogo jogo in jogos)
        {
            if (ehEstrategia(jogo))
            {
                filtrados.Add(jogo);
            }
        }

        filtrados.Sort((a, b) => a.AnoLancamento.CompareTo(b.AnoLancamento));

        foreach (Jogo jogo in filtrados)
        {
            imprimirResumo(jogo);
        }
    }

    public static void Executar()
    {
        List<Jogo> jogos = AcervoDeExemplo.CriarJogos();

        Console.WriteLine("--- 1. Agrupar por gênero ---");
        DemonstrarAgrupamento(jogos);
        Console.WriteLine("--- 2. JSON ---");
        DemonstrarJson(jogos);
        Console.WriteLine("--- 3. record + switch ---");
        DemonstrarRecord(jogos);
        Console.WriteLine("--- 4. Lambdas ---");
        DemonstrarLambdas(jogos);
    }
}
