using System.Text.RegularExpressions;
using FluentValidation;

namespace AldinAldinAPI.Application.Common;

// Validator'larda tekrar eden kurallar
public static partial class ValidationRules
{
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("E-posta zorunludur.")
            .MaximumLength(256)
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.");

    // Identity ayarlarıyla aynı: en az 8 karakter, büyük harf, küçük harf, rakam
    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("Şifre zorunludur.")
            .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalıdır.")
            .MaximumLength(100)
            .Matches("[A-Z]").WithMessage("Şifre en az bir büyük harf içermelidir.")
            .Matches("[a-z]").WithMessage("Şifre en az bir küçük harf içermelidir.")
            .Matches("[0-9]").WithMessage("Şifre en az bir rakam içermelidir.");

    // 05xx xxx xx xx, +90 5xx..., 5xx... (boşluk / tire / parantez serbest)
    public static IRuleBuilderOptions<T, string?> TurkishPhone<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(p => p is null || PhoneRegex().IsMatch(Digits(p)))
            .WithMessage("Geçerli bir cep telefonu numarası girin (05xx xxx xx xx).");

    public static IRuleBuilderOptions<T, string?> TurkishIban<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(i => string.IsNullOrWhiteSpace(i) || IsValidIban(i))
            .WithMessage("Geçerli bir TR IBAN girin (TR + 24 hane).");

    public static string Digits(string s) => new(s.Where(char.IsDigit).ToArray());

    public static bool IsLuhnValid(string number)
    {
        var digits = Digits(number);
        if (digits.Length is < 13 or > 19) return false;
        var sum = 0;
        for (var i = 0; i < digits.Length; i++)
        {
            var d = digits[digits.Length - 1 - i] - '0';
            if (i % 2 == 1) { d *= 2; if (d > 9) d -= 9; }
            sum += d;
        }
        return sum % 10 == 0;
    }

    // MM/YY veya MM/YYYY, geçmiş tarih olamaz
    public static bool IsValidExpiry(string expiry)
    {
        var m = ExpiryRegex().Match(expiry.Trim());
        if (!m.Success) return false;
        var month = int.Parse(m.Groups[1].Value);
        var year = int.Parse(m.Groups[2].Value);
        if (year < 100) year += 2000;
        var now = DateTime.UtcNow;
        return year > now.Year || (year == now.Year && month >= now.Month);
    }

    private static bool IsValidIban(string iban)
    {
        var s = iban.Replace(" ", "").ToUpperInvariant();
        if (!IbanRegex().IsMatch(s)) return false;
        var rearranged = s[4..] + s[..4];
        var remainder = 0;
        foreach (var c in rearranged)
        {
            var v = char.IsLetter(c) ? (c - 'A' + 10).ToString() : c.ToString();
            foreach (var ch in v) remainder = (remainder * 10 + (ch - '0')) % 97;
        }
        return remainder == 1;
    }

    [GeneratedRegex(@"^(90|0)?5\d{9}$")] private static partial Regex PhoneRegex();
    [GeneratedRegex(@"^(0[1-9]|1[0-2])\s*/\s*(\d{2}|\d{4})$")] private static partial Regex ExpiryRegex();
    [GeneratedRegex(@"^TR\d{24}$")] private static partial Regex IbanRegex();
}
