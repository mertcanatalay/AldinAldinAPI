using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Exceptions;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AldinAldinAPI.Infrastructure.Services.Mail;

/// SMTP ile gerçek e-posta gönderimi (Gmail, Outlook, Yandex, SendGrid/Amazon SES/Mailgun SMTP vb. ile çalışır).
public class SmtpMailService(IOptions<MailOptions> options, ILogger<SmtpMailService> logger) : IMailService
{
    private readonly MailOptions _o = options.Value;

    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_o.FromName, _o.FromAddress));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new BodyBuilder
        {
            HtmlBody = MailLayout.Wrap(subject, htmlBody),
            TextBody = MailLayout.ToPlainText(htmlBody),   // HTML göstermeyen istemciler / spam puanı için
        }.ToMessageBody();

        using var client = new SmtpClient { Timeout = _o.TimeoutSeconds * 1000 };
        try
        {
            await client.ConnectAsync(_o.Host, _o.Port, ParseSecurity(_o.Security), ct);
            if (!string.IsNullOrEmpty(_o.Username))
                await client.AuthenticateAsync(_o.Username, _o.Password ?? "", ct);
            await client.SendAsync(new MailKit.SendRequest(message), ct);
            await client.DisconnectAsync(true, ct);
            logger.LogInformation("E-posta gönderildi: {Subject}", subject);   // alıcı adresi log'a yazılmaz
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "E-posta gönderilemedi: {Subject} ({Host}:{Port})", subject, _o.Host, _o.Port);
            throw new ServiceUnavailableException("E-posta şu an gönderilemiyor, lütfen biraz sonra tekrar deneyin.");
        }
    }

    private static SecureSocketOptions ParseSecurity(string value) =>
        Enum.TryParse<SecureSocketOptions>(value, ignoreCase: true, out var s) ? s : SecureSocketOptions.StartTls;
}
