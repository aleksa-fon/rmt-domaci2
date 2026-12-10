using System.Text.RegularExpressions;

namespace Common.Validation;

public static class EmailValidator
{
    private static readonly Regex sablon =
        new(@"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$", RegexOptions.Compiled);

    public static bool JeValidan(string? email)
        => !string.IsNullOrWhiteSpace(email) && email.Length <= 100 && sablon.IsMatch(email);
}
