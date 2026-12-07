using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Domain.Entities;
using Columbina.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Columbina.Infrastructure.Data.Seeding;

// First admin account settings.
// Never commit the password: set it with the environment variable SeedAdmin__Password (or user secrets)
public class AdminSeedSettings
{
    public const string SectionName = "SeedAdmin";
    public string FullName { get; set; } = "Administrator";
    public string Username { get; set; } = "admin";
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

// Creates the first admin when the database has no admin yet,
// because creating users requires an admin (no self register)
public class AdminSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AdminSeedSettings _settings;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        ApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IOptions<AdminSeedSettings> settings,
        ILogger<AdminSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // an admin already exists, nothing to do
        if (await _context.Users.AnyAsync(u => u.Role == Role.Admin, cancellationToken)) return;

        if (string.IsNullOrWhiteSpace(_settings.Email) || string.IsNullOrWhiteSpace(_settings.Password))
        {
            _logger.LogWarning(
                "No admin account exists and {Section} is not configured. Set {Section}:Email and {Section}:Password to create the first admin",
                AdminSeedSettings.SectionName, AdminSeedSettings.SectionName, AdminSeedSettings.SectionName);
            return;
        }

        var admin = new User(
            _settings.FullName,
            _settings.Username,
            _settings.Email,
            _passwordHasher.HashPassword(_settings.Password),
            Role.Admin
        );

        _context.Users.Add(admin);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("First admin account {Email} created", _settings.Email);
    }
}
