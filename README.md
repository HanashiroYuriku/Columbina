# Columbina - .NET 8 BE Template
A modular backend template utilizing Clean Architecture, Vertical Slicing, and CQRS approaches on C# .NET.

## Technical Specifications

* **Language:** [C# .NET](https://learn.microsoft.com/en-us/dotnet/)
* **Web Framework:** [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0)
* **Database:** MySQL
* **ORM:** [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/) (via Pomelo.EntityFrameworkCore.MySql)
* **Architecture & Pattern:** Clean Architecture & CQRS via [Cortex.Mediator](https://medium.com/@eneshoxha_65350/cortex-mediator-a-free-open-source-alternative-to-mediatr-for-cqrs-in-net-59534e1305c7)
* **Configuration:** Native .NET appsettings.json
* **Validation:** [FluentValidation](https://docs.fluentvalidation.net/en/latest/)
* **Security & Auth:** JWT Bearer & BCrypt.Net
* **Logging & Monitoring:** Serilog & ASP.NET Core HealthChecks

## Core Features
1. **Architecture:** Implementation of Clean Architecture combined with Vertical Slice Architecture (feature-oriented development).
2. **Separation of Concerns (CQRS):** Application of the Command and Query Responsibility Segregation pattern using the Cortex.Mediator library to strictly separate data modification operations (`Commands`) from data retrieval operations (`Queries`).
3. **Data Validation:** Utilization of FluentValidation integrated into Cortex.Mediator Pipeline Behaviors to ensure all validation processes are executed automatically and centrally.
4. **Centralized Error Handling:** Implementation of a Global Exception Handler compliant with the RFC 7807 international standard (Problem Details) to generate uniform and informative error response formats.
5. **Database Management:** Utilization of the Entity Framework Core Object-Relational Mapping (ORM) alongside the Pomelo MySQL data provider, supported by database schema definitions via Fluent API configurations.
6. **Design Pattern:** Application of the Repository Pattern, serving as an abstraction layer to isolate business logic from direct data access operations.
7. **System Security:** Securing credentials and sensitive data through cryptographic hashing mechanisms using the BCrypt.Net-Next library.
8. **Activity Logging:** Implementation of a comprehensive logging system encompassing inbound request logging, as well as behavior monitoring for every Command and Query execution.
9. **Automated Testing:** Unit tests (xUnit v3 + NSubstitute), integration tests over the full HTTP pipeline against a real MySQL container (Testcontainers), and architecture tests (NetArchTest) that guard the layer dependencies.
10. **Upcoming Developments:** Container-based infrastructure management utilizing Docker.

## Template Structure
```text
Columbina/
    ├── Columbina.sln
    ├── src/
    │   │
    │   ├── Columbina.Domain/                        # [Domain Layer]
    │   │   ├── Common/                              # BaseEntity.cs (Now using Guid. You can change to UUIDNext, ULID or UUIDv7 [.NET 9+] to optimize performance)
    │   │   ├── Entities/                            # User.cs (Pure Domain/Database Models without dependencies)
    │   │   ├── Enums/                               # RoleEnum.cs
    │   │   ├── Exceptions/                          # Domain-specific custom exceptions under ColumbinaException class(e.g., NotFoundException, UnauthorizedException)
    │   │   └── Columbina.Domain.csproj
    │   │
    │   ├── Columbina.Application/                   # [Application Layer: Use Cases (CQRS & Vertical Slicing)]
    │   │   ├── Common/                              
    │   │   │   ├── Behaviors/                       # Cortex.Mediator Pipeline Behaviors (e.g., ValidationBehavior, LoggingBehavior)
    │   │   │   ├── Interfaces/                      
    │   │   │   │   ├── Authentication/              # IPasswordHasher.cs, IJwtProvider.cs
    │   │   │   │   ├── Caching/                     # ICacheService.cs (Not Implemented)
    │   │   │   │   ├── ExternalServices/            # External Services
    │   │   │   │   └── Repositories/                # IUserRepository.cs
    │   │   │   └── Models/                          # ApiResponse.cs, PagedList.cs, PaginationParams.cs
    │   │   │
    │   │   ├── Features/
    │   │   │   └── Auth/                            # All Use Cases related to Auth
    │   │   │       └── Commands/                    # Login and Refresh Token                            
    │   │   │   └── Users/                           # All Use Cases related to Users
    │   │   │       ├── Commands/                    # Request DTO / Command Object, Business logic handler, Command FluentValidation rules
    │   │   │       │   └── CreateUser.cs            # e.g., for Commands
    │   │   │       └── Queries/                     # Response DTO / Query Object, Business logic handler              
    │   │   │           └── GetUserById              # e.g., for Queries
    │   │   │
    │   │   ├── DependencyInjection.cs               # Cortex.Mediator & FluentValidation Service Registration
    │   │   └── Columbina.Application.csproj
    │   │
    │   ├── Columbina.Infrastructure/                # [Infrastructure Layer: External Services, Database, & Tools]
    │   │   ├── Authentication/                      # BcryptPasswordHasher.cs, JwtProvider.cs (Access and Refresh Token)
    │   │   ├── Caching/                             # RedisCacheService.cs or other caching services (Not implemented)
    │   │   ├── Data/                                
    │   │   │   ├── Configurations/                  # EF Core Entity Configurations
    │   │   │   ├── Repositories/                    # UserRepository.cs (IUserRepository Implementation)
    │   │   │   ├── Extensions/                      # Queryable Extensions for convert to Paged List.
    │   │   │   ├── DbTransactionManager.cs          # Database Transaction Manager
    │   │   │   └── ApplicationDbContext.cs          # Main EF Core DbContext
    │   │   ├── ExternalServices/                    # EmailService.cs
    │   │   ├── Logging/                             # Custom Logging like Elasticsearch and Custom Serilog
    │   │   ├── Migration/                           # Auto-generated EF Core Migrations
    │   │   ├── Columbina.Infrastructure.csproj
    │   │   └── DependencyInjection.cs               # DB, Redis, and Infrastructure implementations registration
    │   │
    │   └── Columbina.API/                           # [Presentation Layer / Entry Point]
    │       ├── Controllers/v1/                      # UsersController.cs
    │       ├── Extensions/                          # SwaggerSetup.cs, SerilogSetup.cs, AuthSetup.cs, CorsSetup.cs, VersioningSetup.cs, HealthCheck.cs
    │       ├── Health/                              # Database, Cache, Server, and others unit health check
    │       ├── Middlewares/                         # RequestLoggingMiddleware.cs, JwtMiddleware.cs
    │       ├── Properties/                          # launchSettings.json
    │       ├── logs/                                # Logs result
    │       ├── appsettings.json                     # Main configuration (Connection strings, Logging levels)
    │       ├── appsettings.Development.json         # Development environment overrides
    │       └── Program.cs                           # Composition Root: Dependency Injection & Middleware Pipeline
    │
    ├── tests/
    │   ├── Columbina.UnitTests/                     # Tests for Domain & Application logic (No I/O dependencies)
    │   ├── Columbina.IntegrationTests/              # Tests for API Endpoints & actual Database integration
    │   └── Columbina.ArchitectureTests/             # NetArchTest (Ensures architectural boundaries are not violated)
    ├── .gitignore
    ├── global.json
    ├── .template.config
    ├── LICENSE
    └── README.md
```

## Dependency
````mermaid
graph TD
    API[Columbina.API<br>Presentation / Entry Point] --> App[Columbina.Application<br>Use Cases / CQRS]
    API --> Infrastructure[Columbina.Infrastructure<br>External Services / DB]
    Infrastructure --> App
    App --> Domain[Columbina.Domain<br>Entities / Core Logic]
    Infrastructure --> Domain

    %% Custom Colors with Black Text (color:#333) for visibility
    style Domain fill:#ffd966,stroke:#333,stroke-width:2px,color:#333
    style App fill:#f4cccc,stroke:#333,stroke-width:2px,color:#333
    style Infrastructure fill:#cfe2f3,stroke:#333,stroke-width:2px,color:#333
    style API fill:#d9ead3,stroke:#333,stroke-width:2px,color:#333
````

## Getting Started (Local Development)
### Preparation
```bash
    # Clone repository by following command.
    git clone [https://github.com/HanashiroYuriku/Columbina.git](https://github.com/HanashiroYuriku/Columbina.git)
    
    # 2. Change directory to root project.
    cd Columbina

    # 3. Run the following command to installthe template on your local machine.
    dotnet new install .

    # 4. Create a new project from the template (replace `Your-Project-Name`).
    dotnet new Columbina -n `Your-Project-Name`

    # 5. Move to your newly created project directory.
    cd Your-Project-Name
```

### 1. Database Setup
Ensure MySQL is installed and running on your local machine. Create a new, empty database (e.g., `columbina_db`).

### 2. `appsettings` Setup
Navigate to `src/Columbina.API` and configure `appsettings.json` (or `appsettings.Development.json`) with your database credentials and JWT Secret.

Set `Database:ServerVersion` to your MySQL server version (default `8.4.0-mysql`). The version is read from configuration instead of being detected, so the API can start (and tests can run) without opening a database connection.

#### First Admin Account
There is no self register, and only an admin can create users. On startup the API creates the first admin from the `SeedAdmin` section when no admin exists yet. Set the password through an environment variable instead of committing it:
```bash
# PowerShell
$env:SeedAdmin__Password = "Your-Strong-Password1!"
# bash
export SeedAdmin__Password="Your-Strong-Password1!"
```
Then log in with `SeedAdmin:Email` (default `admin@columbina.local`). If the password is empty, the API only logs a warning and skips seeding.

### 3. Package Install
Run the following command to install all package needed.
```bash
dotnet restore
```

### 4. Run the Server
Use the following command to start the server. Makesure you are on `Columbina/src/Columbina.API` directory
```bash
dotnet run
# Your server will run on port: 5098 (or as configured in launchSettings.json)
```
### 5. Healty Check 
You can check your *server* and *database* health by accessing:
```
GET http://localhost:5098/api/health
```

### 6. Access Swagger
View the API documentation and test endpoints via Swagger at:
```text
http://localhost:5098/swagger
```

### Other CLI Commands
#### Database Migrations (Must be run from the Root Project):
```bash
# 0. Restore the pinned dotnet-ef version (.config/dotnet-tools.json), once per clone
dotnet tool restore

# 1. Create table blueprints
dotnet ef migrations add InitialCreate --project src/Columbina.Infrastructure --startup-project src/Columbina.API

# 2. Execute table creation to MySQL
dotnet ef database update --project src/Columbina.Infrastructure --startup-project src/Columbina.API

# 3. How to update the template after pull or local changes:
dotnet new install . --force
```

## Build Rules
* **Strict build:** `Directory.Build.props` sets the target framework, nullable, and treats every warning (compiler, analyzers, code style) as an error. Rule severities are tuned in `.editorconfig`.
* **Central Package Management:** package versions live only in `Directory.Packages.props`. In a `.csproj`, add `<PackageReference Include="Package.Name" />` without a version. Versions listed there also pin transitive dependencies.

## Prepush Checklist
Before committing and push your code, you are encouraged to run the verification suite locally:
```bash
# 1. Format code according to .editorconfig standards
dotnet format

# 2. Compile the application and run static analysis (strict: any warning fails the build)
dotnet build

# 2b. Check for packages with known vulnerabilities
dotnet list package --vulnerable --include-transitive

# 3. Run all tests (integration tests need Docker running)
dotnet test
```

## Testing
| Project | What it covers | Needs |
|---------|----------------|-------|
| `Columbina.UnitTests` | Domain entities, command/query handlers and validators, with repositories mocked (NSubstitute) | nothing |
| `Columbina.IntegrationTests` | Every endpoint through the real HTTP pipeline (`WebApplicationFactory`) against MySQL 8.4 in a throwaway container (Testcontainers), plus a check that the EF model matches the latest migration | Docker |
| `Columbina.ArchitectureTests` | Layer dependency rules (Domain → nothing, Application → Domain only, Infrastructure ↛ API) | nothing |

```bash
dotnet test                                              # everything
dotnet test --project tests/Columbina.UnitTests          # one project (.NET 10 SDK syntax)
dotnet test tests/Columbina.UnitTests                    # one project (.NET 8 SDK syntax)
```
* Integration tests share one container and one API instance, so each test creates its own data with unique names (`TestData.UniqueUsername()`) instead of expecting an empty database.
* `MigrationSnapshotTests` fails when an entity or EF configuration changed without `dotnet ef migrations add`. It needs no database.
* `global.json` opts `dotnet test` into Microsoft.Testing.Platform, which the .NET 10 SDK requires for xUnit v3. The .NET 8 SDK ignores that setting and runs the same tests through VSTest.

## Standardized Pagination

This template includes a built-in, reusable pagination system for both the API consumers and the backend developers. It uses `PaginationParams` to keep queries clean and `PagedList<T>` to provide comprehensive metadata in the API response.

### 1. How to Use (API Consumer)
Pagination parameters are passed via the URL query string. If no parameters are provided, the system defaults to `pageNumber=1` and `pageSize=10`.

```http
# Get default (Page 1, 10 items)
GET /api/v1/users

# Get specific page and size
GET /api/v1/users?pageNumber=2&pageSize=5
```
Expected JSON Response:
```json
{
  "items": [
    { "id": "...", "name": "John Doe" },
    { "id": "...", "name": "Jane Doe" }
  ],
  "pageNumber": 2,
  "pageSize": 5,
  "totalCount": 45,
  "totalPages": 9,
  "hasNextPage": true,
  "hasPreviousPage": true
}
```

### 2. How to Use (Backend Developer)
To implement pagination in your CQRS flow, simply inherit from the PaginationParams record in your Query.

The Query:
```C#
// Inheriting PaginationParams automatically adds PageNumber and PageSize properties
public record GetAllUsersQuery : PaginationParams, IQuery<PagedList<UserResponse>>;
```
The Handler:
```C#
public async Task<PagedList<UserResponse>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
{
    // 1. Pass the entire 'request' to the repository
    var pagedData = await _repository.GetAllAsync(request, cancellationToken);

    // 2. Map your Entity to DTO
    var dtoItems = pagedData.Items.Select(x => new UserResponse(x.Id, x.Name)).ToList();

    // 3. Return the mapped PagedList
    return new PagedList<UserResponse>(dtoItems, pagedData.TotalCount, pagedData.PageNumber, pagedData.PageSize);
}
```
* In your infrastructure layer, use the provided `ToPagedListAsync()` EF Core extension method to easily convert any `IQueryable` into a `PagedList<T>`

## Base Entity & Audit Trails

To ensure consistency across the database, all domain entities should inherit from `BaseEntity`. It provides built-in standardized primary keys, audit logging, and soft-delete mechanisms.

### Key Features
- **Audit Trails:** Automatically tracks `CreatedAt`, `CreatedBy`, `UpdatedAt`, and `UpdatedBy`.
- **Soft Delete Pattern:** Includes an `IsDeleted` flag and a `MarkAsDeleted()` method to safely archive records without hard-deleting them from the database.
- **Flexible Primary Keys:** Defaults to `Guid`, but supports any data type (e.g., `int`, `string`) via generics.

### How to Use

**1. Creating a Standard Entity (Guid as Primary Key)**
Simply inherit from `BaseEntity`. The `Id` will automatically be generated as a new `Guid`.
```csharp
public class Product : BaseEntity
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

**2. Creating an Entity with a Custom Primary Key**
If you need an int or string primary key, inherit from `BaseEntity<TId>`.
```csharp
public class Category : BaseEntity<int>
{
    public string Name { get; set; }
}
```

**3. Updating & Soft Deleting in Handlers**
The base class provides clean methods to encapsulate audit logic, keeping your Application layer neat.
```csharp
// Updating an entity
product.Name = "New Laptop";
product.SetUpdateAudit(currentUser.Id); // Sets UpdatedAt and UpdatedBy

// Soft deleting an entity
product.MarkAsDeleted(currentUser.Id);  // Sets IsDeleted = true, UpdatedAt, and UpdatedBy
```

## Credits & Acknowledgements

* **Hanashiro Yuriku | Dionisius Geovanni Caesario**
* **Gemini** - *AI Pair Programmer*
  Served as a technical consultant and coding assistant, providing architectural insights and collaborative debugging throughout the development journey.
* #### This project was generated using the [C&#111;lumbina Template](https://github.com/HanashiroYuriku/C&#111;lumbina).