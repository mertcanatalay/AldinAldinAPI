namespace AldinAldinAPI.Infrastructure.Services.Token;

public class TokenOptions
{
    public const string SectionName = "Token";

    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public string SecurityKey { get; set; } = null!;     // en az 32 karakter
    public int AccessTokenMinutes { get; set; } = 60;
    public int RefreshTokenDays { get; set; } = 7;
}
