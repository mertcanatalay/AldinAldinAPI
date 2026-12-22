namespace AldinAldinAPI.Application.Abstractions.Services;

public interface IMailService
{
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
}
