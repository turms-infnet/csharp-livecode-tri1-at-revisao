namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

public class JogoDeTabuleiro : Jogo
{
    public JogoDeTabuleiro(string titulo, string genero, int anoLancamento, string codigoBarras, string prateleira)
        : base(titulo, genero, anoLancamento, codigoBarras)
    {
        Prateleira = prateleira;
    }

    public string Prateleira { get; }
    public bool Emprestado { get; set; }

    public override bool PodeEmprestar()
    {
        return !Emprestado;
    }

    public override void RegistrarSaida()
    {
        Emprestado = true;
    }

    public override string DescreverDisponibilidade()
    {
        if (Emprestado)
        {
            return $"Emprestado (exemplar da prateleira {Prateleira} está fora)";
        }
        return $"Disponível na prateleira {Prateleira}";
    }
}
