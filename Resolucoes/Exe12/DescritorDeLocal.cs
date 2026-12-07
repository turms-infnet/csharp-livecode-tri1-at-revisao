// A hierarquia Jogo continua na pasta Exe07: entra aqui com o using.
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe12;

public static class DescritorDeLocal
{
    public static string Descrever(Jogo jogo)
    {
        return jogo switch
        {
            JogoDeTabuleiro tabuleiro => $"Prateleira {tabuleiro.Prateleira}",
            JogoDigital digital => $"Licença até {digital.DataFimLicenca:dd/MM/yyyy}",
            _ => "Local desconhecido"
        };
    }
}
