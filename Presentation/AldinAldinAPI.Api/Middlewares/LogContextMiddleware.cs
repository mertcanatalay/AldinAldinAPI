using System.Security.Claims;
using Serilog.Context;

namespace AldinAldinAPI.Api.Middlewares;

/// Kimlik doğrulamadan sonra çalışır: istek boyunca yazılan her loga UserId eklenir (Seq'te kullanıcıya göre filtre)
public class LogContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        using (LogContext.PushProperty("UserId", userId))
            await next(context);
    }
}
