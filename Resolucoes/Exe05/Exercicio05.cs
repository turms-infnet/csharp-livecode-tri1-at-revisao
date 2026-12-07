namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe05;

public class Exercicio05
{
    private static (bool Valida, string Titulo, string Genero, string Ano, string Codigo) ParsearLinha(string linha)
    {
        string[] partes = linha.Split(';');
        if (partes.Length < 4)
        {
            return (false, "", "", "", "");
        }

        return (true, partes[0], partes[1], partes[2], partes[3]);
    }

    private static string FormatarResumo(string titulo, string genero, string ano, string codigo)
    {
        return FormatarResumo(titulo, genero, ano, codigo, false);
    }

    private static string FormatarResumo(string titulo, string genero, string ano, string codigo, bool incluirCodigo)
    {
        string resumo = $"{titulo} ({genero}, {ano})";
        if (incluirCodigo)
        {
            resumo = resumo + $" - código {codigo}";
        }
        return resumo;
    }

    public static void Executar()
    {
        string[] linhas =
        {
            "Catan;Estratégia;1995;7898357410015",
            "Dixit;Cartas;2008;7898357410022",
            "Pandemic;Cooperativo"
        };

        foreach (string linha in linhas)
        {
            var resultado = ParsearLinha(linha);
            if (!resultado.Valida)
            {
                Console.WriteLine($"Linha inválida: {linha}");
                continue;
            }

            Console.WriteLine(FormatarResumo(resultado.Titulo, resultado.Genero, resultado.Ano, resultado.Codigo));
            Console.WriteLine(FormatarResumo(resultado.Titulo, resultado.Genero, resultado.Ano, resultado.Codigo, true));
        }
    }
}
