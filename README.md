```
Columbina/
    ├── Columbina.sln
    ├── src/
    │   │
    │   ├── Columbina.Domain/                        # [Enterprise Logic]
    │   │   ├── Common/                              # BaseEntity.cs, AuditableEntity.cs
    │   │   ├── Entities/                            # User.cs (Model Database murni)
    │   │   ├── Enums/                               # RoleEnum.cs
    │   │   └── Exceptions/                          # DomainException.cs, NotFoundException.cs
    │   │
    │   ├── Columbina.Application/                   # [Use Cases (CQRS & Vertical Slicing)]
    │   │   ├── Common/                              
    │   │   │   ├── Behaviors/                       # ValidationBehavior.cs, LoggingBehavior.cs (Pipeline MediatR)
    │   │   │   ├── Interfaces/                      
    │   │   │   │   ├── Authentication/              # IPasswordHasher.cs, IJwtProvider.cs
    │   │   │   │   ├── Caching/                     # ICacheService.cs
    │   │   │   │   └── Repositories/                # IUserRepository.cs
    │   │   │   └── Models/                          # ApiResponse.cs, PaginatedList.cs
    │   │   │
    │   │   ├── Features/                            
    │   │   │   └── Users/                           # Semua Use Case tentang User
    │   │   │       ├── Commands/                    
    │   │   │       │   └── CreateUser/
    │   │   │       │       ├── CreateUserCommand.cs          # Pengganti DTO Request
    │   │   │       │       ├── CreateUserCommandHandler.cs   # Pengganti UserService.CreateUserAsync
    │   │   │       │       └── CreateUserCommandValidator.cs # FluentValidation
    │   │   │       └── Queries/                     
    │   │   │           └── GetAllUsers/
    │   │   │               ├── GetAllUsersQuery.cs
    │   │   │               └── GetAllUsersQueryHandler.cs
    │   │   │
    │   │   └── DependencyInjection.cs               # Registrasi MediatR & FluentValidation
    │   │
    │   ├── Columbina.Infrastructure/                # [External, Database, & Tools]
    │   │   ├── Authentication/                      # BcryptPasswordHasher.cs, JwtProvider.cs
    │   │   ├── Caching/                             # RedisCacheService.cs
    │   │   ├── Data/                                
    │   │   │   ├── Configurations/                  # UserConfiguration.cs (Fluent API Setup)
    │   │   │   ├── Migrations/                      # Auto-generated EF Core
    │   │   │   ├── Repositories/                    # UserRepository.cs (Implementasi IUserRepository)
    │   │   │   └── ApplicationDbContext.cs          # Jembatan EF Core
    │   │   ├── ExternalServices/                    # EmailService.cs
    │   │   ├── Logging/                             # Custom Serilog enrichers / penyerap log
    │   │   └── DependencyInjection.cs               # Registrasi DB, Redis, & class implementasi
    │   │
    │   └── Columbina.API/                           # [Presentation / Entry Point]
    │       ├── Controllers/v1/                      # UsersController.cs
    │       ├── Extensions/                          # SwaggerSetup.cs, SerilogSetup.cs
    │       ├── Handlers/                            # GlobalExceptionHandler.cs (Format RFC 7807)
    │       ├── Health/                              # DatabaseHealthCheck.cs
    │       ├── Middlewares/                         # RequestLoggingMiddleware.cs
    │       ├── Properties/                          # launchSettings.json
    │       ├── appsettings.json                     # Connection Strings & Config
    │       ├── appsettings.Development.json
    │       └── Program.cs                           # Composition Root
    │
    └── tests/
        ├── Columbina.UnitTests/                     # Test untuk Domain & Application (tanpa IO)
        ├── Columbina.IntegrationTests/              # Test API Endpoints & Database nyata
        └── Columbina.ArchitectureTests/             # NetArchTest (Memastikan UI tidak panggil Infra)
```