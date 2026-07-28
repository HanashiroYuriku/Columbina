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

    public async Task AddAsync(User user)
    {
        // add user
        await _context.Users.AddAsync(user);
        // save to database
        await _context.SaveChangesAsync();
    }

    // not implement yet
    public async Task<User?> GetByIdAsync(Guid id, bool trackChanges = true)
    {
        var query = _context.Users.AsQueryable();

        if (!trackChanges) query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
        .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public Task<IEnumerable<User>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public Task DeleteAsync(User user)
    {
        throw new NotImplementedException();
    }
}