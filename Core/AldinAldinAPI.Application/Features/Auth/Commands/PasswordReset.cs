using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace AldinAldinAPI.Application.Features.Auth.Commands;

// Akış: forgot-password (kod e-postayla gider) -> verify-code -> reset-password

public record ForgotPasswordCommand(string Email) : IRequest;

public class ForgotPasswordHandler(UserManager<User> userManager, IMailService mail, IConfiguration config) : IRequestHandler<ForgotPasswordCommand>
{
    public async Task Handle(ForgotPasswordCommand r, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(r.Email.Trim());
        if (user is null) return;     // e-posta var/yok bilgisini sızdırmamak için sessizce bitir

        var code = await userManager.GeneratePasswordResetTokenAsync(user);   // 6 haneli kod
        // UI: /reset-password?email=...&code=... (kodu elle girmeden şifre yenileme)
        var clientUrl = (config["Client:Url"] ?? "http://localhost:5173").TrimEnd('/');
        var link = $"{clientUrl}/reset-password?email={Uri.EscapeDataString(user.Email!)}&code={Uri.EscapeDataString(code)}";
        await mail.SendAsync(user.Email!, "AldinAldin şifre sıfırlama kodu",
            $"<p>Merhaba {System.Net.WebUtility.HtmlEncode(user.FirstName)},</p><p>Şifre sıfırlama kodunuz: <b>{code}</b></p>" +
            $"<p>Ya da <a href='{link}'>buraya tıklayarak</a> yeni şifrenizi belirleyin.</p>" +
            "<p>Bu isteği siz yapmadıysanız bu e-postayı dikkate almayın.</p>", ct);
    }
}

public record VerifyResetCodeCommand(string Email, string Code) : IRequest;

public class VerifyResetCodeHandler(UserManager<User> userManager) : IRequestHandler<VerifyResetCodeCommand>
{
    public async Task Handle(VerifyResetCodeCommand r, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(r.Email.Trim());
        var valid = user is not null && await userManager.VerifyUserTokenAsync(user,
            userManager.Options.Tokens.PasswordResetTokenProvider, UserManager<User>.ResetPasswordTokenPurpose, r.Code);
        if (!valid) throw new BusinessException("Kod hatalı veya süresi dolmuş.");
    }
}

public record ResetPasswordCommand(string Email, string Code, string Password) : IRequest;

public class ResetPasswordHandler(UserManager<User> userManager) : IRequestHandler<ResetPasswordCommand>
{
    public async Task Handle(ResetPasswordCommand r, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(r.Email.Trim())
                   ?? throw new BusinessException("Kod hatalı veya süresi dolmuş.");

        var result = await userManager.ResetPasswordAsync(user, r.Code, r.Password);
        if (!result.Succeeded)
            throw new BusinessException(string.Join(" ", result.Errors.Select(e => e.Description)));

        // eski oturumları geçersiz kıl
        user.RefreshToken = null;
        await userManager.UpdateAsync(user);
    }
}
