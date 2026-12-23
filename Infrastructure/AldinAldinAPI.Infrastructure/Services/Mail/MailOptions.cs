namespace AldinAldinAPI.Infrastructure.Services.Mail;

/// appsettings "Mail" bölümü. Şifre gibi gizli değerler appsettings.Local.json'a (ya da ortam değişkenine) yazılır.
public class MailOptions
{
    public const string SectionName = "Mail";

    /// Log (varsayılan: e-postayı göndermez, log'a yazar) | Smtp
    public string Provider { get; set; } = MailProviders.Log;

    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    /// None | StartTls (587) | SslOnConnect (465) | Auto
    public string Security { get; set; } = "StartTls";
    public string? Username { get; set; }
    public string? Password { get; set; }

    public string FromAddress { get; set; } = "";
    public string FromName { get; set; } = "AldinAldin";
    public int TimeoutSeconds { get; set; } = 15;
}

public static class MailProviders
{
    public const string Log = "Log";
    public const string Smtp = "Smtp";

    public static bool Is(string? value, string provider) => string.Equals(value, provider, StringComparison.OrdinalIgnoreCase);
}
