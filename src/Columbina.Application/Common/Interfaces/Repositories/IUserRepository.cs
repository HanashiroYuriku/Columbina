using Columbina.Domain.Entities;

namespace Columbina.Application.Common.Interfaces.Repositories;

public interface IUserRepository
{
    // Get User by ID
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken, bool trackChanges);

    // Get User by Email
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    // Get User by Username
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken);

    // Get User by Refresh 
    Task<User?> GetUserByRefreshToken(string refreshToken, CancellationToken cancellationToken);

    // Get All Users
    Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken);

    // Add new User
    Task AddAsync(User user, CancellationToken cancellationToken);

    // Update a spesific User
    Task UpdateAsync(User user, CancellationToken cancellationToken);

    // Delete a User
    Task DeleteAsync(User user, CancellationToken cancellationToken);
}