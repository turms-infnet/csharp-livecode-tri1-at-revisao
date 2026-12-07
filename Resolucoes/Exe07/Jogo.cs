namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

public abstract class Jogo : IEmprestavel
{
    private string _titulo;
    private string _genero;
    private int _anoLancamento;
    private string _codigoBarras;

    protected Jogo(string titulo, string genero, int anoLancamento, string codigoBarras)
    {
        _titulo = titulo;
        _genero = genero;
        AnoLancamento = anoLancamento;
        _codigoBarras = codigoBarras;
    }

    public string Titulo { get { return _titulo; } set { _titulo = value; } }
    public string Genero { get { return _genero; } set { _genero = value; } }
    public int AnoLancamento
    {
        get { return _anoLancamento; }
        set
        {
            if (value <= DateTime.Now.Year)
            {
                _anoLancamento = value;
            }
        }
    }
    public string CodigoBarras { get { return _codigoBarras; } set { _codigoBarras = value; } }

    public abstract bool PodeEmprestar();
    public abstract void RegistrarSaida();
    public abstract string DescreverDisponibilidade();

    public override string ToString()
    {
        return $"{_titulo} ({_genero}, {_anoLancamento}) - código {_codigoBarras}";
    }
}
