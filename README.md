```
Columbina/
    ├── Columbina.sln
    ├── src/
    │   │
    │   ├── Columbina.Domain/                        # [Enterprise Logic Layer]
    │   │   ├── Common/                              # BaseEntity.cs, AuditableEntity.cs
    │   │   ├── Entities/                            # User.cs (Pure Domain/Database Models without dependencies)
    │   │   ├── Enums/                               # RoleEnum.cs
    │   │   └── Exceptions/                          # Domain-specific custom exceptions (e.g., DomainException.cs, NotFoundException.cs)
    │   │
    │   ├── Columbina.Application/                   # [Application Layer: Use Cases (CQRS & Vertical Slicing)]
    │   │   ├── Common/                              
    │   │   │   ├── Behaviors/                       # MediatR Pipeline Behaviors (e.g., ValidationBehavior, LoggingBehavior)
    │   │   │   ├── Interfaces/                      
    │   │   │   │   ├── Authentication/              # IPasswordHasher.cs, IJwtProvider.cs
    │   │   │   │   ├── Caching/                     # ICacheService.cs
    │   │   │   │   └── Repositories/                # IUserRepository.cs
    │   │   │   └── Models/                          # ApiResponse.cs, PaginatedList.cs
    │   │   │
    │   │   ├── Features/                            
    │   │   │   └── Users/                           # All Use Cases related to Users
    │   │   │       ├── Commands/                    
    │   │   │       │   └── CreateUser/
    │   │   │       │       ├── CreateUserCommand.cs           # Request DTO / Command Object
    │   │   │       │       ├── CreateUserCommandHandler.cs    # Business logic handler for the Command
    │   │   │       │       └── CreateUserCommandValidator.cs  # FluentValidation rules for the Command
    │   │   │       └── Queries/                     
    │   │   │           └── GetAllUsers/
    │   │   │               ├── GetAllUsersQuery.cs
    │   │   │               └── GetAllUsersQueryHandler.cs
    │   │   │
    │   │   └── DependencyInjection.cs               # MediatR & FluentValidation Service Registration
    │   │
    │   ├── Columbina.Infrastructure/                # [Infrastructure Layer: External Services, Database, & Tools]
    │   │   ├── Authentication/                      # BcryptPasswordHasher.cs, JwtProvider.cs
    │   │   ├── Caching/                             # RedisCacheService.cs
    │   │   ├── Data/                                
    │   │   │   ├── Configurations/                  # EF Core Entity Configurations (Fluent API Setup)
    │   │   │   ├── Migrations/                      # Auto-generated EF Core Migrations
    │   │   │   ├── Repositories/                    # UserRepository.cs (IUserRepository Implementation)
    │   │   │   └── ApplicationDbContext.cs          # Main EF Core DbContext
    │   │   ├── ExternalServices/                    # EmailService.cs
    │   │   ├── Logging/                             # Custom Serilog Enrichers / Log Sinks
    │   │   └── DependencyInjection.cs               # DB, Redis, and Infrastructure implementations registration
    │   │
    │   └── Columbina.API/                           # [Presentation Layer / Entry Point]
    │       ├── Controllers/v1/                      # UsersController.cs
    │       ├── Extensions/                          # SwaggerSetup.cs, SerilogSetup.cs
    │       ├── Handlers/                            # GlobalExceptionHandler.cs (RFC 7807 Problem Details formatting)
    │       ├── Health/                              # DatabaseHealthCheck.cs
    │       ├── Middlewares/                         # RequestLoggingMiddleware.cs
    │       ├── Properties/                          # launchSettings.json
    │       ├── appsettings.json                     # Main configuration (Connection strings, Logging levels)
    │       ├── appsettings.Development.json         # Development environment overrides
    │       └── Program.cs                           # Composition Root: Dependency Injection & Middleware Pipeline
    │
    └── tests/
        ├── Columbina.UnitTests/                     # Tests for Domain & Application logic (No I/O dependencies)
        ├── Columbina.IntegrationTests/              # Tests for API Endpoints & actual Database integration
        └── Columbina.ArchitectureTests/             # NetArchTest (Ensures architectural boundaries are not violated)
```