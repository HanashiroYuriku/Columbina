using Columbina.Application.Features.Users.Commands.CreateUser;
using Cortex.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Columbina.Api.Controllers.v1;

[ApiController]
[Route("api/v1/[controller]")]
public class UserController : ControllerBase
{
    // Inject Mediator
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // This end point isn't register user
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
    {
        var result = await _mediator.SendAsync(command);
        return Ok(result);
    }
}