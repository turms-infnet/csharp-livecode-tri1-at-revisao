namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe10;

public class PlanoPrateleiras
{
    private string[,] _prateleiras = new string[3, 4];

    public void Guardar(int corredor, int posicao, string codigoBarras)
    {
        _prateleiras[corredor, posicao] = codigoBarras;
    }

    public void Exibir()
    {
        for (int corredor = 0; corredor < _prateleiras.GetLength(0); corredor++)
        {
            string linha = $"Corredor {corredor + 1}: ";
            for (int posicao = 0; posicao < _prateleiras.GetLength(1); posicao++)
            {
                string codigo = _prateleiras[corredor, posicao];
                if (codigo == null)
                {
                    codigo = "(vazio)";
                }
                linha = linha + $"[{codigo}] ";
            }
            Console.WriteLine(linha);
        }
    }

    public string Buscar(string codigoBarras)
    {
        for (int corredor = 0; corredor < _prateleiras.GetLength(0); corredor++)
        {
            for (int posicao = 0; posicao < _prateleiras.GetLength(1); posicao++)
            {
                if (_prateleiras[corredor, posicao] == codigoBarras)
                {
                    return $"corredor {corredor + 1}, posição {posicao + 1}";
                }
            }
        }

        return "não existe na matriz";
    }
}
