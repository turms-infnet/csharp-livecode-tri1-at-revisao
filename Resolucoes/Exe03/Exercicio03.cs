namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe03;

public class Exercicio03
{
    public static void Executar()
    {
        double valorPorDia = 2.5;

        while (true)
        {
            Console.Write("Dias de atraso (-1 para encerrar): ");
            int diasAtraso = int.Parse(Console.ReadLine());
            if (diasAtraso == -1)
            {
                break;
            }

            Console.Write("Atrasos anteriores do sócio: ");
            int atrasosAnteriores = int.Parse(Console.ReadLine());

            double multa = diasAtraso * valorPorDia;
            if (atrasosAnteriores >= 2)
            {
                multa = multa * 2;
            }

            string situacao;
            if (diasAtraso == 0)
            {
                situacao = "regular";
            }
            else if (atrasosAnteriores < 2)
            {
                situacao = "em alerta";
            }
            else
            {
                situacao = "suspenso";
            }

            Console.WriteLine($"Multa: R$ {multa:F2} | Situação: {situacao}");
            Console.WriteLine();
        }

        Console.WriteLine("Fim do cálculo.");
    }
}
