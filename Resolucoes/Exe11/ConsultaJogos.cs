using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe11;

public static class ConsultaJogos
{
    public static ResultadoDisponibilidade BuscarPorCodigo(List<Jogo> jogos, string codigoBarras)
    {
        foreach (Jogo jogo in jogos)
        {
            if (jogo.CodigoBarras == codigoBarras)
            {
                string estado;
                if (jogo.PodeEmprestar())
                {
                    estado = "Disponível";
                }
                else
                {
                    estado = "Emprestado";
                }
                return new ResultadoDisponibilidade(jogo.Titulo, estado);
            }
        }

        return null;
    }

    public static string DescreverMensagem(ResultadoDisponibilidade resultado)
    {
        return resultado switch
        {
            null => "Código não encontrado.",
            { Estado: "Disponível" } => $"{resultado.Titulo} está disponível para empréstimo.",
            { Estado: "Emprestado" } => $"{resultado.Titulo} está emprestado, volte mais tarde.",
            { Estado: "Reservado" } => $"{resultado.Titulo} está reservado para outro sócio.",
            _ => "Estado desconhecido."
        };
    }
}
