using AldinAldinAPI.Application.Exceptions;
using FluentValidation;
using MediatR;

namespace AldinAldinAPI.Application.Behaviors;

// Her Command/Query handler'a ulaşmadan önce, varsa ona ait validator'larla doğrulanır.
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (!validators.Any()) return await next(ct);

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, ct)));
        var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

        if (failures.Count > 0)
            throw new RequestValidationException(failures
                .GroupBy(f => char.ToLowerInvariant(f.PropertyName[0]) + f.PropertyName[1..])   // camelCase (UI form alanları)
                .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).Distinct().ToArray()));

        return await next(ct);
    }
}
