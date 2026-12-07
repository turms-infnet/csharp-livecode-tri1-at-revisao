namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe04;

public class Exercicio04
{
    public static void Executar()
    {
        Console.WriteLine("Digite um jogo por linha (Titulo;Genero;Ano;Codigo). Linha vazia encerra.");

        string linha = Console.ReadLine();
        while (!string.IsNullOrEmpty(linha))
        {
            string[] partes = linha.Split(';');

            if (partes.Length < 4)
            {
                Console.WriteLine($"Erro: a linha \"{linha}\" tem {partes.Length} campo(s), mas são necessários 4.");
            }
            else
            {
                Console.WriteLine($"Jogo: {partes[0]} | Gênero: {partes[1]} | Ano: {partes[2]} | Código: {partes[3]}");
            }

            linha = Console.ReadLine();
        }
    }
}
