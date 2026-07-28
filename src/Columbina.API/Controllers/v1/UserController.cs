using Columbina.Application.Features.Users.Commands;
using Columbina.Application.Features.Users.Queries;
using Cortex.Mediator;
using Microsoft.AspNetCore.Authorization;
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

    // This end point isn't register for user
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
    {
        var result = await _mediator.SendAsync(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Data }, result);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var query = new GetUserByIdQuery(id);
        
        var result = await _mediator.QueryAsync(query, ct);

        return Ok(result);
    }
}