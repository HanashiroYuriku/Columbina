# Columbina - .NET 8 Base Template
An Enterprise-standard modular backend template utilizing Clean Architecture, Vertical Slicing, and CQRS approaches.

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
    │   │   │   ├── Behaviors/                       # Cortex.Mediator Pipeline Behaviors (e.g., ValidationBehavior, LoggingBehavior)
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
    │   │   └── DependencyInjection.cs               # Cortex.Mediator & FluentValidation Service Registration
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

## Core Features
- Architecture: Clean Architecture + Vertical Slice Architecture (feature-based).

- CQRS: Cortex.Mediator (Separation of Commands and Queries).

- Validation: FluentValidation integrated with Cortex.Mediator Pipeline Behaviors.

- Error Handling: International standard Global Exception Handler (RFC 7807 / Problem Details).

- Database: Entity Framework Core + Pomelo MySQL + Fluent API Configurations.

- Design Pattern: Repository Pattern (Database abstraction).

- Security: Hashing using BCrypt.Net-Next.

- Logging (Upcoming): Global Serilog + Cortex.Mediator Logging Behavior.

## Execution Roadmap
### 1. Legacy Architecture Cleanup: Removing traditional, centralized Services and DTOs patterns.

### 2. Domain Setup: Defining Entities, Enums (core business rules), and Exceptions.

### 3. Application Setup (CQRS):

- Creating the Features folder.

- Creating Commands, Handlers, and Validators.

- Registering Cortex.Mediator and FluentValidation in DI.

### 4. Infrastructure Setup (Database):

- Creating ApplicationDbContext.

- Configuring ConnectionStrings in appsettings.json.

- Creating table rules using Fluent API (Configurations).

### 5. Repositories Setup (Contracts):

- Creating concrete implementation classes (e.g., UserRepository).

- Implementing all interface methods (use throw new NotImplementedException(); for unused ones to comply with strict compiler rules).

### 6. Database Migration Execution: Generating and pushing tables to MySQL.

## CLI Commands
### 1. Package Installation (Application Layer):
```bash
cd src/Columbina.Application
dotnet add package Cortex.Mediator
dotnet add package FluentValidation.DependencyInjectionExtensions
```

### 2. Package Installation (Infrastructure & API Layers):
```bash
cd src/Columbina.Infrastructure
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.11
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 8.0.2
dotnet add package BCrypt.Net-Next

cd ../Columbina.API
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.11
```

### 3. Compilation Check (Must be run from the Root Project):
```bash
dotnet build
```

### 4. Database Migrations (Must be run from the Root Project):
```bash
# 1. Create table blueprints
dotnet ef migrations add InitialCreate --project src/Columbina.Infrastructure --startup-project src/Columbina.API

# 2. Execute table creation to MySQL
dotnet ef database update --project src/Columbina.Infrastructure --startup-project src/Columbina.API
```