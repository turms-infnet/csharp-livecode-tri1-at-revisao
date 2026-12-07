// O menu junta peças de três pastas: Exe07 (Jogo), Exe09 (exceção e validador) e Exe11 (JSON).
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe07;
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe09;
using CsharpLivecodeTri1AtRevisao.Resolucoes.Exe11;

namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe13;

public class MenuLudoteca
{
    private List<Jogo> _jogos = new List<Jogo>();
    private ServicoEmprestimo _servico = new ServicoEmprestimo();
    private string _caminhoJson;

    public event EventHandler<ItemProcessadoEventArgs> ItemProcessado;

    public MenuLudoteca(string caminhoJson)
    {
        _caminhoJson = caminhoJson;
    }

    private string LerTexto(string pergunta)
    {
        Console.Write(pergunta);
        string texto = Console.ReadLine();
        if (texto == null)
        {
            return null;
        }
        return texto.Trim();
    }

    private int LerInteiro(string pergunta)
    {
        while (true)
        {
            string texto = LerTexto(pergunta);
            if (texto == null)
            {
                return 0;
            }
            if (int.TryParse(texto, out int valor))
            {
                return valor;
            }
            Console.WriteLine("Digite um número inteiro.");
        }
    }

    private string LerCodigoValido()
    {
        while (true)
        {
            string texto = LerTexto("Código de barras (13 números): ");
            if (texto == null)
            {
                return null;
            }
            if (ValidadorCodigo.TryValidarCodigo(texto, out string codigo))
            {
                return codigo;
            }
            Console.WriteLine("Código inválido. Digite exatamente 13 números.");
        }
    }

    private void CadastrarTabuleiro()
    {
        string codigo = LerCodigoValido();
        if (codigo == null)
        {
            return;
        }
        string titulo = LerTexto("Título: ");
        string genero = LerTexto("Gênero: ");
        int ano = LerInteiro("Ano de lançamento: ");
        string prateleira = LerTexto("Prateleira (ex.: B-03): ");

        _jogos.Add(new JogoDeTabuleiro(titulo, genero, ano, codigo, prateleira));
        Console.WriteLine("Jogo de tabuleiro cadastrado!");
    }

    private void CadastrarDigital()
    {
        string codigo = LerCodigoValido();
        if (codigo == null)
        {
            return;
        }
        string titulo = LerTexto("Título: ");
        string genero = LerTexto("Gênero: ");
        int ano = LerInteiro("Ano de lançamento: ");
        int dias = LerInteiro("Dias de licença a partir de hoje: ");

        _jogos.Add(new JogoDigital(titulo, genero, ano, codigo, DateTime.Today.AddDays(dias)));
        Console.WriteLine("Jogo digital cadastrado!");
    }

    private void Listar()
    {
        if (_jogos.Count == 0)
        {
            Console.WriteLine("Nenhum jogo cadastrado.");
            return;
        }

        foreach (Jogo jogo in _jogos)
        {
            Console.WriteLine($"{jogo} -> {jogo.DescreverDisponibilidade()}");
        }
    }

    private void Buscar()
    {
        string codigo = LerTexto("Código de barras a buscar: ");
        ResultadoDisponibilidade resultado = ConsultaJogos.BuscarPorCodigo(_jogos, codigo);
        Console.WriteLine(ConsultaJogos.DescreverMensagem(resultado));
    }

    private void ConsultarPorGenero()
    {
        Dictionary<string, List<Jogo>> porGenero = AgrupadorDeJogos.Agrupar(_jogos);

        foreach (KeyValuePair<string, List<Jogo>> par in porGenero)
        {
            Console.WriteLine($"{par.Key}: {par.Value.Count} jogo(s)");
            foreach (Jogo jogo in par.Value)
            {
                Console.WriteLine($"   - {jogo.Titulo}");
            }
        }
    }

    private void Emprestar()
    {
        string codigo = LerTexto("Código do jogo a emprestar: ");

        Jogo encontrado = null;
        foreach (Jogo jogo in _jogos)
        {
            if (jogo.CodigoBarras == codigo)
            {
                encontrado = jogo;
                break;
            }
        }

        if (encontrado == null)
        {
            Console.WriteLine("Código não encontrado.");
            return;
        }

        try
        {
            _servico.Emprestar(encontrado);

            if (ItemProcessado != null)
            {
                ItemProcessado(this, new ItemProcessadoEventArgs(encontrado));
            }
        }
        catch (JogoJaEmprestadoException ex)
        {
            Console.WriteLine($"Não foi possível emprestar: {ex.Message}");
        }
    }

    private void SalvarJson()
    {
        ArquivoJogos.Salvar(_jogos, _caminhoJson);
        Console.WriteLine($"Salvo em {_caminhoJson}");
    }

    private void CarregarJson()
    {
        if (!File.Exists(_caminhoJson))
        {
            Console.WriteLine("Ainda não existe arquivo salvo.");
            return;
        }

        _jogos = ArquivoJogos.Carregar(_caminhoJson);
        Console.WriteLine($"{_jogos.Count} jogo(s) carregado(s).");
    }

    public void Executar()
    {
        int opcao = -1;
        while (opcao != 0)
        {
            Console.WriteLine();
            Console.WriteLine("=== LUDOTECA DADO & CIA ===");
            Console.WriteLine("1 - Cadastrar jogo de tabuleiro");
            Console.WriteLine("2 - Cadastrar jogo digital");
            Console.WriteLine("3 - Listar jogos");
            Console.WriteLine("4 - Emprestar um jogo");
            Console.WriteLine("5 - Buscar por código de barras");
            Console.WriteLine("6 - Salvar em JSON");
            Console.WriteLine("7 - Carregar do JSON");
            Console.WriteLine("8 - Jogos por gênero");
            Console.WriteLine("0 - Sair");

            opcao = LerInteiro("Escolha: ");

            switch (opcao)
            {
                case 1: CadastrarTabuleiro(); break;
                case 2: CadastrarDigital(); break;
                case 3: Listar(); break;
                case 4: Emprestar(); break;
                case 5: Buscar(); break;
                case 6: SalvarJson(); break;
                case 7: CarregarJson(); break;
                case 8: ConsultarPorGenero(); break;
                case 0: Console.WriteLine("Até logo!"); break;
                default: Console.WriteLine("Opção inválida."); break;
            }
        }
    }
}
