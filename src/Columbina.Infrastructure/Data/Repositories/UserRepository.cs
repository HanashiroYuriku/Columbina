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

    public void Add(User user)
    {
        _context.Users.Add(user);
    }

    // not implement yet
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken, bool trackChanges = false)
    {
        var query = _context.Users.AsQueryable();

        if (!trackChanges) query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken, bool trackChanges = false)
    {
        var query = _context.Users.AsQueryable();

        if (!trackChanges) query = query.AsNoTracking();

        return await query
        .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken, bool trackChanges = false)
    {
        var query = _context.Users.AsQueryable();

        if (!trackChanges) query = query.AsNoTracking();

        return await query
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }

    public async Task<User?> GetUserByRefreshToken(string refreshToken, CancellationToken cancellationToken, bool trackChanges = false)
    {
        var query = _context.Users.AsQueryable();

        if (!trackChanges) query = query.AsNoTracking();

        return await query
            .FirstOrDefaultAsync(u => 
                u.RefreshToken == refreshToken, 
                cancellationToken);
    }

    public Task<IEnumerable<User>> GetAllAsync(CancellationToken cancellationToken, bool trackChanges = false)
    {
        throw new NotImplementedException();
    }

    public void Update(User user)
    {
        var trackEntity = _context.ChangeTracker.Entries<User>()
            .FirstOrDefault(e => e.Entity.Id == user.Id);
        
        if (trackEntity == null) _context.Users.Update(user);
    }

    public void Delete(User user)
    {
        _context.Users.Remove(user);
    }
}