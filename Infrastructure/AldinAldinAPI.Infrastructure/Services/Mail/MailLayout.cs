using System.Net;
using System.Text.RegularExpressions;

namespace AldinAldinAPI.Infrastructure.Services.Mail;

/// Tüm e-postalar için ortak, e-posta istemcileriyle uyumlu (tablo + satır içi stil) şablon
internal static partial class MailLayout
{
    public static string Wrap(string title, string body) => $$"""
        <!DOCTYPE html>
        <html lang="tr">
        <head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>{{WebUtility.HtmlEncode(title)}}</title></head>
        <body style="margin:0;padding:0;background:#F3F1F7;font-family:Arial,Helvetica,sans-serif;color:#1C1B1F;">
          <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="background:#F3F1F7;padding:24px 12px;">
            <tr><td align="center">
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:560px;background:#FFFFFF;border-radius:12px;overflow:hidden;">
                <tr><td style="background:#2D1B4E;padding:20px 28px;color:#FFFFFF;font-size:20px;font-weight:bold;">AldinAldin</td></tr>
                <tr><td style="padding:28px;font-size:15px;line-height:1.6;">{{body}}</td></tr>
                <tr><td style="padding:16px 28px;background:#FAF8FD;color:#6B6773;font-size:12px;">
                  Bu e-posta AldinAldin hesabınızla ilgili bir işlem nedeniyle otomatik gönderilmiştir, lütfen yanıtlamayın.
                </td></tr>
              </table>
            </td></tr>
          </table>
        </body>
        </html>
        """;

    public static string ToPlainText(string html)
    {
        var text = LinkTag().Replace(html, "$2 ($1)");
        text = BlockEnd().Replace(text, "\n");
        text = AnyTag().Replace(text, "");
        return WebUtility.HtmlDecode(text).Trim();
    }

    [GeneratedRegex("<a[^>]*href=['\"]([^'\"]+)['\"][^>]*>(.*?)</a>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex LinkTag();
    [GeneratedRegex("</p>|<br\\s*/?>", RegexOptions.IgnoreCase)]
    private static partial Regex BlockEnd();
    [GeneratedRegex("<[^>]+>")]
    private static partial Regex AnyTag();
}
