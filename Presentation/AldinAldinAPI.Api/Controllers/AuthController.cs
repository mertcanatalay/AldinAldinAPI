using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public Task<AuthResponse> Register(RegisterCommand command) => mediator.Send(command);

    [HttpPost("login")]
    public Task<AuthResponse> Login(LoginCommand command) => mediator.Send(command);

    [HttpPost("refresh-token")]
    public Task<AuthResponse> RefreshToken(RefreshTokenCommand command) => mediator.Send(command);

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordCommand command)
    {
        await mediator.Send(command);
        return NoContent();
    }

    [HttpPost("verify-code")]
    public async Task<IActionResult> VerifyCode(VerifyResetCodeCommand command)
    {
        await mediator.Send(command);
        return NoContent();
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordCommand command)
    {
        await mediator.Send(command);
        return NoContent();
    }
}
