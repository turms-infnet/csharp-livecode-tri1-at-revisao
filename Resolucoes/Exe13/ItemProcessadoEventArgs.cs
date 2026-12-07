// A hierarquia Jogo continua na pasta Exe07: entra aqui com o using.
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe13;

public class ItemProcessadoEventArgs : EventArgs
{
    public ItemProcessadoEventArgs(Jogo item)
    {
        Item = item;
        Momento = DateTime.Now;
    }

    public Jogo Item { get; }
    public DateTime Momento { get; }
}
