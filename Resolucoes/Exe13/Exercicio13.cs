namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe13;

public class Exercicio13
{
    public static void Executar()
    {
        string pasta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "arquivos");
        if (!Directory.Exists(pasta))
        {
            Directory.CreateDirectory(pasta);
        }

        MenuLudoteca menu = new MenuLudoteca(Path.Combine(pasta, "ludoteca.json"));
        LogEmArquivo log = new LogEmArquivo(Path.Combine(pasta, "log.txt"));
        ContadorDoDia contador = new ContadorDoDia();

        menu.ItemProcessado += log.Registrar;
        menu.ItemProcessado += contador.Contar;

        menu.Executar();

        Console.WriteLine($"Empréstimos registrados hoje: {contador.Total}");
    }
}
