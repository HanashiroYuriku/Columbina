using Columbina.Domain.Entities;

namespace Columbina.Application.Common.Interfaces.Repositories;

public interface IUserRepository
{
    // Get User by ID
    Task<User?> GetByIdAsync(Guid id, bool trackChanges);

    // Get User by Email
    Task<User?> GetByEmailAsync(string email);

    // Get User by Username
    Task<User?> GetByUsernameAsync(string username);

    // Get All Users
    Task<IEnumerable<User>> GetAllAsync();

    // Add new User
    Task AddAsync(User user);

    // Update a spesific User
    Task UpdateAsync(User user);

    // Delete a User
    Task DeleteAsync(User user);
}