namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe13;

public class LogEmArquivo
{
    private readonly string _caminho;

    public LogEmArquivo(string caminho)
    {
        _caminho = caminho;
    }

    public void Registrar(object sender, ItemProcessadoEventArgs e)
    {
        string linha = $"{e.Momento:yyyy-MM-dd HH:mm:ss} - empréstimo de {e.Item.Titulo} ({e.Item.CodigoBarras})";
        File.AppendAllText(_caminho, linha + Environment.NewLine);
    }
}
