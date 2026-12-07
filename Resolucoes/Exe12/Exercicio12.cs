// Aqui usamos duas pastas de exercícios anteriores: Exe07 (Jogo) e Exe09 (ServicoEmprestimo).
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe09;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe12;

public class Exercicio12
{
    public static void Executar()
    {
        ServicoEmprestimo servico = new ServicoEmprestimo();
        JogoDeTabuleiro catan = new JogoDeTabuleiro("Catan", "Estratégia", 1995, "7898357410015", "B-03");
        JogoDigital hades = new JogoDigital("Hades", "Aventura", 2020, "7898357410053", new DateTime(2035, 12, 31));

        Console.WriteLine(DescritorDeLocal.Descrever(catan));
        Console.WriteLine(DescritorDeLocal.Descrever(hades));

        servico.Emprestar(catan);
        servico.Emprestar(hades);

        try
        {
            servico.Emprestar(catan);
        }
        catch (JogoJaEmprestadoException ex)
        {
            Console.WriteLine($"Não foi possível emprestar: {ex.Message}");
        }

        Console.WriteLine(catan.DescreverDisponibilidade());
        Console.WriteLine(hades.DescreverDisponibilidade());
    }
}
