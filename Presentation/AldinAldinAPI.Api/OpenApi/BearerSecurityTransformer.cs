using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AldinAldinAPI.Api.OpenApi;

// Swagger'a JWT "Authorize" butonu ekler; kilit simgesi sadece [Authorize] olan uç noktalarda görünür.
// Kullanım: /auth/login'den dönen token'ı "Authorize" penceresine yapıştırın ("Bearer " yazmadan).
public sealed class BearerSecurityTransformer : IOpenApiDocumentTransformer, IOpenApiOperationTransformer
{
    private const string Scheme = "Bearer";

    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken ct)
    {
        document.Info.Title = "AldinAldin API";
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[Scheme] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "POST /api/auth/login yanıtındaki token değerini girin."
        };
        return Task.CompletedTask;
    }

    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken ct)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        var requiresAuth = metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any();
        if (!requiresAuth) return Task.CompletedTask;

        operation.Security ??= new List<OpenApiSecurityRequirement>();
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(Scheme, context.Document)] = []
        });

        // Rol kısıtı varsa açıklamaya ekle (ör. sadece satıcı)
        var roles = metadata.OfType<IAuthorizeData>().Select(a => a.Roles).Where(r => !string.IsNullOrEmpty(r)).Distinct().ToList();
        if (roles.Count > 0)
            operation.Description = $"{operation.Description}\n\n**Gerekli rol:** {string.Join(", ", roles)}".Trim();

        operation.Responses ??= new OpenApiResponses();
        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Oturum açılmamış veya token geçersiz" });
        if (roles.Count > 0)
            operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Bu işlem için yetki yok" });
        return Task.CompletedTask;
    }
}
