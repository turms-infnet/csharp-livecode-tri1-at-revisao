namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe13;

public class ContadorDoDia
{
    public int Total { get; private set; }

    public void Contar(object sender, ItemProcessadoEventArgs e)
    {
        Total++;
    }
}
