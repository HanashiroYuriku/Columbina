using Columbina.Application.Features.Users.Commands.Login;
using Cortex.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Columbina.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var result = await _mediator.SendAsync(command);
        return Ok(result);
    }
}