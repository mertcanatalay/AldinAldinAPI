using AldinAldinAPI.Application.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace AldinAldinAPI.Infrastructure.Services.Mail;

// Geliştirme için: e-postayı göndermek yerine log'a yazar (şifre sıfırlama kodunu konsolda görürsün).
// Gerçek gönderim için appsettings'te "Mail:Provider": "Smtp" (bkz. SmtpMailService).
public class LogMailService(ILogger<LogMailService> logger) : IMailService
{
    public Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        logger.LogInformation("[MAIL] To: {To} | Subject: {Subject}\n{Body}", to, subject, htmlBody);
        return Task.CompletedTask;
    }
}
