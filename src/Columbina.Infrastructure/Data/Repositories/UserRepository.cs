using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Columbina.Infrastructure.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        // add user
        await _context.Users.AddAsync(user);
        // save to database
        await _context.SaveChangesAsync(cancellationToken);
    }

    // not implement yet
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken, bool trackChanges = true)
    {
        var query = _context.Users.AsQueryable();

        if (!trackChanges) query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _context.Users
        .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }

    public async Task<User?> GetUserByRefreshToken(string refreshToken, CancellationToken cancellationToken)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken, cancellationToken);
    }

    public Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(User user, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}