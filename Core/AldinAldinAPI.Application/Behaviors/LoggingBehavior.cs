using System.Diagnostics;
using AldinAldinAPI.Application.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AldinAldinAPI.Application.Behaviors;

/// Her komut/sorgunun adını ve süresini loglar; yavaş olanları uyarı olarak işaretler.
/// İstek gövdesi bilerek loglanmaz: şifre, token, kart ve IBAN gibi hassas alanlar loglara düşmesin.
public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private const int SlowMs = 500;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var name = typeof(TRequest).Name;
        var sw = Stopwatch.StartNew();
        try
        {
            var response = await next(ct);
            sw.Stop();
            if (sw.ElapsedMilliseconds > SlowMs)
                logger.LogWarning("Yavaş istek {RequestName} {ElapsedMs} ms sürdü", name, sw.ElapsedMilliseconds);
            else
                logger.LogDebug("{RequestName} {ElapsedMs} ms", name, sw.ElapsedMilliseconds);
            return response;
        }
        catch (AppException ex)
        {
            // iş kuralı / doğrulama hataları beklenen durumlar: hata değil bilgi seviyesinde
            logger.LogInformation("{RequestName} reddedildi ({StatusCode}): {Reason}", name, ex.StatusCode, ex.Message);
            throw;
        }
    }
}
