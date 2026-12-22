using System.Text;
using AldinAldinAPI.Api.Middlewares;
using AldinAldinAPI.Api.OpenApi;
using AldinAldinAPI.Api.Services;
using AldinAldinAPI.Application;
using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Infrastructure;
using AldinAldinAPI.Infrastructure.Services.Token;
using AldinAldinAPI.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecurityTransformer>();
    options.AddOperationTransformer<BearerSecurityTransformer>();
});

builder.Services.AddApplicationServices(builder.Configuration["MediatR:LicenseKey"]);
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);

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
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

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
app.UseAuthorization();
app.MapControllers();

app.Run();
