namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe09;

public class JogoJaEmprestadoException : Exception
{
    public JogoJaEmprestadoException(string codigoBarras)
        : base($"O jogo de código {codigoBarras} já está emprestado.")
    {
    }
}
