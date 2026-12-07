namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

public class JogoDigital : Jogo
{
    private const int LicencasMaximas = 3;

    public JogoDigital(string titulo, string genero, int anoLancamento, string codigoBarras, DateTime dataFimLicenca)
        : base(titulo, genero, anoLancamento, codigoBarras)
    {
        DataFimLicenca = dataFimLicenca;
    }

    public DateTime DataFimLicenca { get; set; }
    public int LicencasEmUso { get; set; }

    public override bool PodeEmprestar()
    {
        bool licencaValida = DataFimLicenca >= DateTime.Today;
        bool temLicencaLivre = LicencasEmUso < LicencasMaximas;
        return licencaValida && temLicencaLivre;
    }

    public override void RegistrarSaida()
    {
        LicencasEmUso++;
    }

    public override string DescreverDisponibilidade()
    {
        if (DataFimLicenca < DateTime.Today)
        {
            return $"Indisponível (licença expirou em {DataFimLicenca:dd/MM/yyyy})";
        }
        if (LicencasEmUso >= LicencasMaximas)
        {
            return "Indisponível (todas as licenças em uso)";
        }
        return $"Disponível ({LicencasMaximas - LicencasEmUso} licença(s) livre(s))";
    }
}
