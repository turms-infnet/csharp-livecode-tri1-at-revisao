// Veja: aqui usamos arquivos que estão na pasta Exe07 (Jogo, JogoDeTabuleiro, JogoDigital).
// Não há problema nenhum nisso: basta o using. Se você precisar, faça o mesmo no seu AT.
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe08;

public class Ludoteca
{
    private List<Jogo> _jogos = new List<Jogo>();

    public event Action<Jogo> NotificarIndisponibilidade;

    public void Adicionar(Jogo jogo)
    {
        _jogos.Add(jogo);
    }

    public void Percorrer()
    {
        foreach (Jogo jogo in _jogos)
        {
            Console.WriteLine($"{jogo.Titulo}: {jogo.DescreverDisponibilidade()}");

            if (!jogo.PodeEmprestar())
            {
                if (NotificarIndisponibilidade != null)
                {
                    NotificarIndisponibilidade(jogo);
                }
            }
        }
    }
}
