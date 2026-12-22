using System.Text;
using System.Text.RegularExpressions;

namespace AldinAldinAPI.Application.Common;

public static partial class Slug
{
    public static string Generate(string text)
    {
        var sb = new StringBuilder(text.Trim().ToLowerInvariant());
        sb.Replace('ı', 'i').Replace('İ', 'i').Replace('ğ', 'g').Replace('ü', 'u')
          .Replace('ş', 's').Replace('ö', 'o').Replace('ç', 'c');
        var slug = NonAlnum().Replace(sb.ToString(), "-").Trim('-');
        return slug.Length > 200 ? slug[..200] : slug;
    }

    /// Çakışma olasılığına karşı sonuna kısa rastgele ek koyar.
    public static string Unique(string text) => $"{Generate(text)}-{Guid.NewGuid().ToString("N")[..6]}";

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlnum();
}
