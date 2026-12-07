using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe09;

public class Exercicio09
{
    public static void Executar()
    {
        ServicoEmprestimo servico = new ServicoEmprestimo();
        JogoDeTabuleiro catan = new JogoDeTabuleiro("Catan", "Estratégia", 1995, "7898357410015", "B-03");

        try
        {
            servico.Emprestar(catan);
            servico.Emprestar(catan);
        }
        catch (JogoJaEmprestadoException ex)
        {
            Console.WriteLine($"Não foi possível emprestar: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Fim do atendimento deste sócio.");
        }

        string[] testes = { "7898357410015", "123", "78983574100AB" };
        foreach (string teste in testes)
        {
            if (ValidadorCodigo.TryValidarCodigo(teste, out string codigo))
            {
                Console.WriteLine($"Código válido: {codigo}");
            }
            else
            {
                Console.WriteLine($"Código inválido: \"{teste}\"");
            }
        }
    }
}
