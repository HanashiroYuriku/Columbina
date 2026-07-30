using Asp.Versioning;
using Columbina.Application.Features.Auth.Commands;
using Columbina.Infrastructure.Authentication;
using Cortex.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Columbina.Api.Controllers.v1;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly JwtSettings _jwtSettings;

    public AuthController(IMediator mediator, IOptions<JwtSettings> jwtSettings)
    {
        _mediator = mediator;
        _jwtSettings = jwtSettings.Value;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.SendAsync(command, cancellationToken);

        SetRefreshTokenCookie(result.RefreshToken);

        return Ok(new
        {
            accessToken = result.AccessToken
        });
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken)) return Unauthorized(new
        {
            messsage = "Refresh Token is missing in cookies"
        });

        var command = new RefreshTokenCommand(refreshToken);

        var result = await _mediator.SendAsync(command, cancellationToken);

        SetRefreshTokenCookie(result.RefreshToken);
        return Ok(new
        {
            accessToken = result.AccessToken
        });
    }

    // === Private Function
    private void SetRefreshTokenCookie(string token)
    {
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays),
            Secure = true,
            SameSite = SameSiteMode.None
        };

        Response.Cookies.Append("refreshToken", token, cookieOptions);
    }
}