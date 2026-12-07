namespace CsharpLivecodeTri1AtRevisao.Resolucoes.Exe09;

public static class ValidadorCodigo
{
    public static bool TryValidarCodigo(string texto, out string codigoValido)
    {
        codigoValido = "";

        if (string.IsNullOrEmpty(texto) || texto.Length != 13)
        {
            return false;
        }

        foreach (char caractere in texto)
        {
            if (!char.IsDigit(caractere))
            {
                return false;
            }
        }

        codigoValido = texto;
        return true;
    }
}
