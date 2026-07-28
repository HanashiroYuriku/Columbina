using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Application.Common.Models;
using Columbina.Domain.Exceptions;
using Cortex.Mediator.Queries;

namespace Columbina.Application.Features.Users.Queries;

// Query
// IRequest indicates this is a message for Cortex Mediator
// ApiResponse<GetUserByIdResponse> is the expected response
public record GetUserByIdQuery(Guid Id) : IQuery<ApiResponse<GetUserByIdResponse>>;


// DTO - Represent Response
public record GetUserByIdResponse(
    Guid Id,
    string FullName,
    string Username,
    string Email,
    string Role
);


// Handler
public class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, ApiResponse<GetUserByIdResponse>>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<ApiResponse<GetUserByIdResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken, trackChanges: false);

        if (user == null)
        {
            throw new NotFoundException($"User with ID {request.Id} not found."); 
        }

        var userResponse = new GetUserByIdResponse(
            user.Id,
            user.FullName,
            user.Username,
            user.Email,
            user.Role.ToString()
        );

        return ApiResponse<GetUserByIdResponse>.SuccessResult(userResponse, "User retrieved successfully.");
    }
}