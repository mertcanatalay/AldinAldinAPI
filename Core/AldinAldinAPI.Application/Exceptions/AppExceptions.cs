namespace AldinAldinAPI.Application.Exceptions;

// Api'deki exception middleware bunları { message } gövdesi ve ilgili HTTP koduyla döner.
public abstract class AppException(string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public class BusinessException(string message) : AppException(message, 400);
public class UnauthorizedException(string message = "Oturum açmanız gerekiyor.") : AppException(message, 401);
public class ForbiddenException(string message = "Bu işlem için yetkiniz yok.") : AppException(message, 403);
public class NotFoundException(string message) : AppException(message, 404);
/// Redis gibi bir dış servise ulaşılamadığında
public class ServiceUnavailableException(string message) : AppException(message, 503);

// FluentValidation hataları: { message, errors: { alan: [mesajlar] } }
public class RequestValidationException(IDictionary<string, string[]> errors)
    : AppException(string.Join(" ", errors.SelectMany(e => e.Value)), 400)
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}
