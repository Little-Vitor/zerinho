using System.Text.RegularExpressions;

namespace UserService.Domain.Services;

/// <summary>
/// Valida o FORMATO de uma chave Pix (CPF, CNPJ, e-mail, telefone ou chave aleatória),
/// incluindo o dígito verificador real de CPF/CNPJ. Isso NÃO confirma que a chave está
/// de fato registrada/ativa no Pix de alguém — essa consulta (DICT) só é acessível a
/// instituições financeiras licenciadas pelo Banco Central.
/// </summary>
public static class PixKeyValidator
{
    private static readonly Regex EmailRegex = new(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", RegexOptions.Compiled);
    private static readonly Regex RandomKeyRegex = new(
        @"^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static bool IsValidFormat(string? rawKey)
    {
        if (string.IsNullOrWhiteSpace(rawKey)) return true; // chave Pix é opcional

        var key = rawKey.Trim();

        if (EmailRegex.IsMatch(key)) return true;
        if (RandomKeyRegex.IsMatch(key)) return true;

        var digitsOnly = new string(key.Where(char.IsDigit).ToArray());

        if (key.StartsWith('+') && digitsOnly.Length is >= 12 and <= 13) return true;
        if (digitsOnly.Length == 11) return IsValidCpf(digitsOnly);
        if (digitsOnly.Length == 14) return IsValidCnpj(digitsOnly);

        return false;
    }

    private static bool IsValidCpf(string cpf)
    {
        if (cpf.Distinct().Count() == 1) return false;

        var digits = cpf.Select(c => c - '0').ToArray();

        var firstCheck = 0;
        for (var i = 0; i < 9; i++) firstCheck += digits[i] * (10 - i);
        var firstRemainder = firstCheck % 11;
        var firstExpected = firstRemainder < 2 ? 0 : 11 - firstRemainder;
        if (digits[9] != firstExpected) return false;

        var secondCheck = 0;
        for (var i = 0; i < 10; i++) secondCheck += digits[i] * (11 - i);
        var secondRemainder = secondCheck % 11;
        var secondExpected = secondRemainder < 2 ? 0 : 11 - secondRemainder;
        return digits[10] == secondExpected;
    }

    private static bool IsValidCnpj(string cnpj)
    {
        if (cnpj.Distinct().Count() == 1) return false;

        var digits = cnpj.Select(c => c - '0').ToArray();
        int[] firstWeights = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] secondWeights = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var firstCheck = 0;
        for (var i = 0; i < 12; i++) firstCheck += digits[i] * firstWeights[i];
        var firstRemainder = firstCheck % 11;
        var firstExpected = firstRemainder < 2 ? 0 : 11 - firstRemainder;
        if (digits[12] != firstExpected) return false;

        var secondCheck = 0;
        for (var i = 0; i < 13; i++) secondCheck += digits[i] * secondWeights[i];
        var secondRemainder = secondCheck % 11;
        var secondExpected = secondRemainder < 2 ? 0 : 11 - secondRemainder;
        return digits[13] == secondExpected;
    }
}
