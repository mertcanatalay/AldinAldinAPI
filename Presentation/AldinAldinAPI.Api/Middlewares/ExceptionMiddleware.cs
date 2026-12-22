using AldinAldinAPI.Application.Exceptions;

namespace AldinAldinAPI.Api.Middlewares;

// Tüm hataları UI'nin beklediği { message } formatında döner (axiosClient: error.response.data.message).
// Doğrulama hatalarında ek olarak { errors: { alan: [mesajlar] } } gelir.
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (RequestValidationException ex)
        {
            context.Response.StatusCode = ex.StatusCode;
            await context.Response.WriteAsJsonAsync(new { message = ex.Message, errors = ex.Errors });
        }
        catch (AppException ex)
        {
            await WriteAsync(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Beklenmeyen hata: {Path}", context.Request.Path);
            await WriteAsync(context, StatusCodes.Status500InternalServerError,
                env.IsDevelopment() ? ex.ToString() : "Beklenmeyen bir hata oluştu, lütfen tekrar deneyin.");
        }
    }

    private static Task WriteAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(new { message });
    }
}
