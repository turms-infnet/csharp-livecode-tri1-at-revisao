// De novo: usamos arquivos da pasta Exe07 (Jogo, JogoDeTabuleiro, JogoDigital) só com o using.
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe09;

public class ServicoEmprestimo
{
    public void Emprestar(Jogo jogo)
    {
        if (!jogo.PodeEmprestar())
        {
            throw new JogoJaEmprestadoException(jogo.CodigoBarras);
        }

        jogo.RegistrarSaida();

        Console.WriteLine($"Empréstimo registrado: {jogo.Titulo}");
    }
}
