using Asp.Versioning;
using Columbina.Application.Features.Auth.Commands;
using Cortex.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Columbina.Api.Controllers.v1;

[ApiVersion("1.0")]
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public AuthController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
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
            Expires = DateTime.UtcNow.AddDays(
                _configuration.GetValue<int>("JwtSettings:RefreshTokenExpiryDays", 7)
            ),
            Secure = true,
            SameSite = SameSiteMode.None
        };

        Response.Cookies.Append("refreshToken", token, cookieOptions);
    }
}