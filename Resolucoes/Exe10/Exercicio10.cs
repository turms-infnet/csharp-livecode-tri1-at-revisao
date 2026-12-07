namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe10;

public class Exercicio10
{
    public static void Executar()
    {
        PlanoPrateleiras plano = new PlanoPrateleiras();
        plano.Guardar(0, 0, "7898357410015");
        plano.Guardar(0, 2, "7898357410022");
        plano.Guardar(1, 1, "7898357410053");
        plano.Guardar(2, 3, "7898357410046");

        plano.Exibir();

        Console.WriteLine($"Código ...053: {plano.Buscar("7898357410053")}");
        Console.WriteLine($"Código 0000000000000: {plano.Buscar("0000000000000")}");
    }
}
