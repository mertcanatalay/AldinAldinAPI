using AldinAldinAPI.Redis;
using AldinAldinAPI.SignalR;
using System.Security.Claims;
using System.Text;
using Serilog;
using Serilog.Events;
using AldinAldinAPI.Api.Middlewares;
using AldinAldinAPI.Api.OpenApi;
using AldinAldinAPI.Api.Services;
using AldinAldinAPI.Application;
using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Infrastructure;
using AldinAldinAPI.Infrastructure.Services.Token;
using AldinAldinAPI.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.IdentityModel.Tokens;

// Uygulama ayağa kalkarken oluşan hatalar da loglansın (asıl ayarlar appsettings "Serilog" bölümünden okunur)
Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

// Gizli bilgiler (Cloudinary vb.) repoya girmeyen appsettings.Local.json'da durur (.gitignore).
// appsettings.{Ortam}.json'dan sonra, ortam değişkenlerinden önce okunur: canlıda ortam değişkenleri yine öncelikli.
var localSettings = new JsonConfigurationSource { Path = "appsettings.Local.json", Optional = true, ReloadOnChange = true };
var envJsonIndex = builder.Configuration.Sources.ToList().FindLastIndex(
    src => src is JsonConfigurationSource { Path: { } path } && path.StartsWith("appsettings."));
builder.Configuration.Sources.Insert(envJsonIndex + 1, localSettings);

builder.Host.UseSerilog((context, services, config) => config
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithEnvironmentName()
    .Enrich.WithProperty("Application", "AldinAldinAPI"));

builder.Services.AddControllers()
    // [ApiController] model hataları da UI'nin beklediği { message, errors } formatında dönsün
    .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = ctx =>
    {
        var errors = ctx.ModelState.Where(e => e.Value?.Errors.Count > 0).ToDictionary(
            e => e.Key.Length == 0 ? "body" : char.ToLowerInvariant(e.Key[0]) + e.Key[1..],
            e => e.Value!.Errors.Select(x => string.IsNullOrEmpty(x.ErrorMessage) ? "Geçersiz değer." : x.ErrorMessage).ToArray());
        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new
        {
            message = string.Join(" ", errors.Values.SelectMany(v => v).Distinct()),
            errors
        });
    });
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecurityTransformer>();
    options.AddOperationTransformer<BearerSecurityTransformer>();
});

builder.Services.AddApplicationServices(builder.Configuration["MediatR:LicenseKey"]);
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddRedisServices(builder.Configuration);
builder.Services.AddSignalRServices();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// ---- JWT
var token = builder.Configuration.GetSection(TokenOptions.SectionName).Get<TokenOptions>()
            ?? throw new InvalidOperationException("appsettings içinde 'Token' ayarları eksik.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = token.Issuer,
            ValidAudience = token.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(token.SecurityKey)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        // [Authorize] hatalarını da UI'nin beklediği { message } formatında dön
        options.Events = new JwtBearerEvents
        {
            // WebSocket/SSE isteklerinde Authorization başlığı gönderilemez: SignalR token'ı ?access_token= ile yollar
            OnMessageReceived = ctx =>
            {
                var accessToken = ctx.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken) && ctx.HttpContext.Request.Path.StartsWithSegments(AldinAldinAPI.SignalR.ServiceRegistration.HubPath))
                    ctx.Token = accessToken;
                return Task.CompletedTask;
            },
            OnChallenge = async ctx =>
            {
                ctx.HandleResponse();
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await ctx.Response.WriteAsJsonAsync(new { message = "Oturum açmanız gerekiyor." });
            },
            OnForbidden = ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                return ctx.Response.WriteAsJsonAsync(new { message = "Bu işlem için yetkiniz yok." });
            }
        };
    });
builder.Services.AddAuthorization();

// ---- CORS (React / Vite)
var allowedOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:5173"];
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();

// her istek için tek satır: yöntem, yol, durum kodu, süre (+ kullanıcı, IP). Gövde loglanmaz.
app.UseSerilogRequestLogging(o =>
{
    o.MessageTemplate = "HTTP {RequestMethod} {RequestPath} -> {StatusCode} ({Elapsed:0} ms)";
    o.GetLevel = (http, _, ex) =>
        ex is not null || http.Response.StatusCode >= 500 ? LogEventLevel.Error
        : http.Request.Path.StartsWithSegments("/hubs") ? LogEventLevel.Debug    // SignalR negotiate/bağlantı gürültüsü
        : LogEventLevel.Information;
    o.EnrichDiagnosticContext = (diag, http) =>
    {
        diag.Set("UserId", http.User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier));
        diag.Set("ClientIp", http.Connection.RemoteIpAddress?.ToString());
        diag.Set("UserAgent", http.Request.Headers.UserAgent.ToString());
    };
});
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "AldinAldin API v1");
        options.DocumentTitle = "AldinAldin API";
        options.EnablePersistAuthorization();   // sayfa yenilense de token kalsın
        options.DisplayRequestDuration();
    });
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseMiddleware<LogContextMiddleware>();
app.UseAuthorization();
app.MapControllers();
app.MapSignalRHubs();

try
{
    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)   // EF araçları (migrations) host'u bilerek durdurur
{
    Log.Fatal(ex, "API beklenmedik şekilde kapandı");
}
finally
{
    Log.CloseAndFlush();
}
