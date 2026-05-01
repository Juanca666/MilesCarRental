using System.Text;
using System.Globalization;

namespace MilesCarRental.Domain.Helpers;

public static class TextoHelper
{
    public static string QuitarTildes(string texto)
    {
        if (string.IsNullOrEmpty(texto)) return texto;

        var normalizado = texto.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (var c in normalizado)
        {
            var categoria = CharUnicodeInfo.GetUnicodeCategory(c);
            if (categoria != UnicodeCategory.NonSpacingMark)
                builder.Append(c);
        }

        return builder.ToString()
                      .Normalize(NormalizationForm.FormC)
                      .ToLower()
                      .Trim();
    }
}