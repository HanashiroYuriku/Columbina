# Columbina

Columbina is a .NET backend template for building web APIs with Clean Architecture, Vertical Slices and CQRS. Every use case lives in one feature folder, and architecture tests keep the layers apart.

> **Status:** ready to use as a template. Login, refresh tokens, user management, health checks and three kinds of tests work end to end. Not included yet: CI and Docker, see [Known Limitations](#known-limitations).
>
> **Using an AI agent?** This project includes an [AGENTS.md](AGENTS.md). Many agents read it by themselves. If yours does not, ask it: "Read AGENTS.md, then help me use this template."

## Technical Specifications

* **Language:** [C# .NET](https://learn.microsoft.com/en-us/dotnet/), targeting .NET 8
* **Web Framework:** [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0)
* **Database:** MySQL
* **ORM:** [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/) (via Pomelo.EntityFrameworkCore.MySql)
* **Architecture & Pattern:** Clean Architecture & CQRS via [Cortex.Mediator](https://medium.com/@eneshoxha_65350/cortex-mediator-a-free-open-source-alternative-to-mediatr-for-cqrs-in-net-59534e1305c7)
* **Configuration:** Native .NET appsettings.json
* **Validation:** [FluentValidation](https://docs.fluentvalidation.net/en/latest/)
* **Security & Auth:** JWT Bearer & BCrypt.Net
* **Logging & Monitoring:** Serilog & ASP.NET Core HealthChecks
* **Testing:** xUnit v3, NSubstitute, Testcontainers, NetArchTest

## Features
1. **Architecture:** Implementation of Clean Architecture combined with Vertical Slice Architecture (feature-oriented development).
2. **Separation of Concerns (CQRS):** Application of the Command and Query Responsibility Segregation pattern using the Cortex.Mediator library to strictly separate data modification operations (`Commands`) from data retrieval operations (`Queries`).
3. **Data Validation:** Utilization of FluentValidation integrated into Cortex.Mediator Pipeline Behaviors to ensure all validation processes are executed automatically and centrally.
4. **Centralized Error Handling:** Implementation of a Global Exception Handler compliant with the RFC 7807 international standard (Problem Details) to generate uniform and informative error response formats.
5. **Database Management:** Utilization of the Entity Framework Core Object-Relational Mapping (ORM) alongside the Pomelo MySQL data provider, supported by database schema definitions via Fluent API configurations.
6. **Design Pattern:** Application of the Repository Pattern, serving as an abstraction layer to isolate business logic from direct data access operations.
7. **System Security:** Securing credentials and sensitive data through cryptographic hashing mechanisms using the BCrypt.Net-Next library.
8. **Activity Logging:** Implementation of a comprehensive logging system encompassing inbound request logging, as well as behavior monitoring for every Command and Query execution.
9. **Automated Testing:** Unit tests (xUnit v3 + NSubstitute), integration tests over the full HTTP pipeline against a real MySQL container (Testcontainers), and architecture tests (NetArchTest) that guard the layer dependencies.

## Architecture

The solution has four layers. The business rules in the inner layers know nothing about HTTP or MySQL, so both can change without touching a use case. `Columbina.ArchitectureTests` fails when a layer references one it should not.

### Dependency Direction

An arrow means "references".

```mermaid
flowchart TD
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
```

### Request Flow

1. A controller in `Columbina.API` turns the HTTP request into a command or query and sends it to the mediator.
2. Pipeline behaviors log the command or query and run its FluentValidation rules.
3. The handler in `Columbina.Application` runs the use case, using only interfaces such as `IUserRepository`.
4. `Columbina.Infrastructure` implements those interfaces with EF Core, JWT and BCrypt.
5. The result goes back as JSON. Exceptions become an RFC 7807 response in `GlobalExceptionHandler`.

## Project Structure

```text
Columbina/
├── src/
│   ├── Columbina.Domain/              # Domain layer, no dependencies
│   │   ├── Common/                    # BaseEntity: id, audit fields, soft delete
│   │   ├── Entities/                  # User
│   │   ├── Enums/                     # Role
│   │   └── Exceptions/                # Domain exceptions (not found, unauthorized, ...)
│   ├── Columbina.Application/         # Use cases (CQRS, vertical slices)
│   │   ├── Common/
│   │   │   ├── Behaviors/             # Mediator pipeline: validation and logging
│   │   │   ├── Interfaces/            # What the infrastructure has to implement
│   │   │   └── Models/                # ApiResponse, PagedList, PaginationParams
│   │   ├── Features/
│   │   │   ├── Auth/Commands/         # Login, refresh token
│   │   │   └── Users/                 # Commands (CreateUser) and Queries (GetAllUsers, GetUserById)
│   │   └── DependencyInjection.cs     # Mediator and validator registration
│   ├── Columbina.Infrastructure/      # Database and security
│   │   ├── Authentication/            # BCrypt hashing, JWT access and refresh tokens
│   │   ├── Data/                      # DbContext, configurations, repositories, transactions, admin seeding
│   │   ├── Migrations/                # EF Core migrations
│   │   └── DependencyInjection.cs     # Database and service registration
│   └── Columbina.API/                 # Entry point
│       ├── Controllers/v1/            # AuthController, UserController
│       ├── Extensions/                # Swagger, Serilog, auth, CORS, versioning, health check setup
│       ├── Handlers/                  # GlobalExceptionHandler
│       ├── Middlewares/               # Request logging, JWT events
│       ├── appsettings.json           # Main configuration
│       └── Program.cs                 # Composition root and middleware pipeline
├── tests/
│   ├── Columbina.UnitTests/           # Domain and application logic, no I/O
│   ├── Columbina.IntegrationTests/    # Endpoints against a real MySQL container
│   └── Columbina.ArchitectureTests/   # Layer dependency rules
├── AGENTS.md                          # Guide for AI agents (CLAUDE.md points to it)
├── docs/ROADMAP.md                    # Planned work (in Indonesian)
├── .config/dotnet-tools.json          # Pinned dotnet-ef version
├── .template.config/template.json     # Makes this repository a `dotnet new` template
├── Directory.Build.props              # Shared build settings
├── Directory.Packages.props           # Package versions
├── global.json                        # SDK version and test runner
└── Columbina.sln
```

## Getting Started

**Prerequisites:** .NET SDK 10 (pinned in `global.json`), the .NET 8 runtime (ASP.NET Core) that the projects target, and MySQL 8. Docker is only needed for the integration tests.

To start your own project, create it [from the template](#use-as-a-template) first. To run this repository itself:

```bash
git clone https://github.com/HanashiroYuriku/Columbina.git
cd Columbina
```

Then, in either case:

1. Create an empty MySQL database, for example `columbina_db`.
2. Set the connection string and JWT secret in `src/Columbina.API/appsettings.json`, see [Configuration](#configuration).
3. Install the packages and create the tables, from the root of the repository:

   ```bash
   dotnet restore
   dotnet tool restore
   dotnet ef database update --project src/Columbina.Infrastructure --startup-project src/Columbina.API
   ```

4. Set the password of the [first admin](#first-admin-account) and start the API:

   ```bash
   export SeedAdmin__Password="Your-Strong-Password1!"      # PowerShell: $env:SeedAdmin__Password = "..."
   dotnet run --project src/Columbina.API
   ```

The API runs at `http://localhost:5098`. In development, Swagger is at `http://localhost:5098/swagger`. The health of the server and database is at `http://localhost:5098/api/health`.

## Use as a Template

```bash
# Install the template once, from the root of this repository
dotnet new install .

# Create a new project from it, in the folder where it should live
dotnet new columbina -n Your-Project-Name
cd Your-Project-Name

# Refresh the template after pulling or changing it
dotnet new install . --force
```

## Configuration

| File | Purpose | What to do with it |
| --- | --- | --- |
| [appsettings.json](src/Columbina.API/appsettings.json) | Main configuration with example values | Edit it for your machine; keep real secrets out of commits |
| [appsettings.Development.json](src/Columbina.API/appsettings.Development.json) | Overrides for development | Add only what differs |

Every setting can also come from an environment variable, with `__` between the levels, such as `JwtSettings__Secret`.

| Setting | Default | Purpose |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | local `columbina_db` | MySQL connection |
| `Database:ServerVersion` | `8.4.0-mysql` | Your MySQL version. It is read from here instead of being detected, so the API and tests can start without a database connection |
| `CorsSettings:AllowedOrigins` | `http://localhost:3000`, `http://localhost:5173` | Frontends that may call the API |
| `Serilog` | console and `logs/app-.log` | Log levels and outputs |
| `JwtSettings:Secret` | example value | Signs the tokens. Replace it: the example is public |
| `JwtSettings:Issuer`, `JwtSettings:Audience` | `Columbina API`, `ColumbinaClients` | Checked in every token |
| `JwtSettings:ExpiryMinutes` | `15` | Lifetime of an access token |
| `JwtSettings:RefreshTokenExpiryDays` | `7` | Lifetime of a refresh token |
| `SeedAdmin` | `admin@columbina.local`, no password | The first admin account |

### First Admin Account

There is no self registration, and only an admin can create users. On startup the API creates the first admin from the `SeedAdmin` section when no admin exists yet. Set the password through the environment variable `SeedAdmin__Password` instead of committing it, then log in with `SeedAdmin:Email`. If the password is empty, the API only logs a warning and skips seeding.

## API

| Method | Endpoint | Access | Purpose |
| --- | --- | --- | --- |
| POST | `/api/v1/auth/login` | Public | Returns an access token and sets the refresh token cookie |
| POST | `/api/v1/auth/refresh` | Refresh token cookie | Returns a new access token |
| POST | `/api/v1/user` | Admin | Creates a user |
| GET | `/api/v1/user` | Admin | Lists users, [paged](#standardized-pagination) |
| GET | `/api/v1/user/{id}` | Admin | Returns one user |
| GET | `/api/health` | Public | Server and database health |

## Standardized Pagination

This template includes a built-in, reusable pagination system for both the API consumers and the backend developers. It uses `PaginationParams` to keep queries clean and `PagedList<T>` to provide comprehensive metadata in the API response.

### 1. How to Use (API Consumer)
Pagination parameters are passed via the URL query string. The endpoint needs an admin access token. If no parameters are provided, the system defaults to `pageNumber=1` and `pageSize=10`.

```http
# Get default (Page 1, 10 items)
GET /api/v1/user

# Get specific page and size
GET /api/v1/user?pageNumber=2&pageSize=5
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
```csharp
// Inheriting PaginationParams automatically adds PageNumber and PageSize properties
public record GetAllUsersQuery : PaginationParams, IQuery<PagedList<UserResponse>>;
```
The Handler:
```csharp
public async Task<PagedList<UserResponse>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
{
    // 1. Pass the entire 'request' to the repository
    var pagedData = await _repository.GetAllAsync(request, cancellationToken);

    // 2. Map your Entity to DTO
    var dtoItems = pagedData.Items.Select(x => new UserResponse(x.Id, x.Name)).ToList();

    // 3. Return the mapped PagedList
    return new PagedList<UserResponse>(dtoItems, pagedData.PageNumber, pagedData.PageSize, pagedData.TotalCount);
}
```
* In your infrastructure layer, use the provided `ToPagedListAsync()` EF Core extension method to easily convert any `IQueryable` into a `PagedList<T>`

## Base Entity & Audit Trails

To ensure consistency across the database, all domain entities should inherit from `BaseEntity`. It provides built-in standardized primary keys, audit logging, and soft-delete mechanisms.

### What It Provides
- **Audit Trails:** Automatically tracks `CreatedAt`, `CreatedBy`, `UpdatedAt`, and `UpdatedBy`.
- **Soft Delete Pattern:** Includes an `IsDeleted` flag and a `MarkAsDeleted()` method to safely archive records without hard-deleting them from the database.
- **Flexible Primary Keys:** Defaults to `Guid`, but supports any data type (e.g., `int`, `string`) via generics.

### How to Use It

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

## Development

| Command | Purpose |
| --- | --- |
| `dotnet build` | Build and run static analysis; any warning fails |
| `dotnet test` | Run all tests |
| `dotnet format` | Format the code |
| `dotnet ef migrations add <Name> --project src/Columbina.Infrastructure --startup-project src/Columbina.API` | Add a migration after changing an entity |
| `dotnet ef database update --project src/Columbina.Infrastructure --startup-project src/Columbina.API` | Apply the migrations |

### Build Rules
* **Strict build:** `Directory.Build.props` sets the target framework, nullable, and treats every warning (compiler, analyzers, code style) as an error. Rule severities are tuned in `.editorconfig`.
* **Central Package Management:** package versions live only in `Directory.Packages.props`. In a `.csproj`, add `<PackageReference Include="Package.Name" />` without a version. Versions listed there also pin transitive dependencies.

### Testing

| Project | What it covers | Needs |
|---------|----------------|-------|
| `Columbina.UnitTests` | Domain entities, command/query handlers and validators, with repositories mocked (NSubstitute) | nothing |
| `Columbina.IntegrationTests` | Every endpoint through the real HTTP pipeline (`WebApplicationFactory`) against MySQL 8.4 in a throwaway container (Testcontainers), plus a check that the EF model matches the latest migration | Docker |
| `Columbina.ArchitectureTests` | Layer dependency rules (Domain references nothing, Application only Domain, Infrastructure never the API) | nothing |

```bash
dotnet test                                              # everything
dotnet test --project tests/Columbina.UnitTests          # one project (.NET 10 SDK syntax)
dotnet test tests/Columbina.UnitTests                    # one project (.NET 8 SDK syntax)
```
* Integration tests share one container and one API instance, so each test creates its own data with unique names (`TestData.UniqueUsername()`) instead of expecting an empty database.
* `MigrationSnapshotTests` fails when an entity or EF configuration changed without `dotnet ef migrations add`. It needs no database.
* `global.json` opts `dotnet test` into Microsoft.Testing.Platform, which the .NET 10 SDK requires for xUnit v3. The .NET 8 SDK ignores that setting and runs the same tests through VSTest.

### Pre-Push Checklist

Before committing and pushing, run the verification suite locally:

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

## Known Limitations

* There is no CI workflow yet, so run the checklist above before pushing.
* There is no Dockerfile or Compose file yet; install MySQL yourself.
* Caching and email are not included.

## License

[MIT](LICENSE)

## Credits & Acknowledgements

* **Hanashiro Yuriku | Dionisius Geovanni Caesario**
* **Gemini** - *AI Pair Programmer*
  Served as a technical consultant and coding assistant, providing architectural insights and collaborative debugging throughout the development journey.
* **Claude Code** - *AI Pair Programmer*
  Prepared the README and the AGENTS.md guide of the template.
* **Yuriku & Agents** - *Personal AI team, powered by Claude*
  Tokiha (Application Maintainer): checks the README of the template against the shared format, and its entry in the shared project list.
* #### Based on the [C&#111;lumbina Template](https://github.com/HanashiroYuriku/C&#111;lumbina) by Hanashiro Yuriku.

**Disclaimer:** *The name C&#111;lumbina is inspired by a character from Genshin Impact. This project is open-source, purely for personal/educational purposes, and is not affiliated with, endorsed, or sponsored by HoYoverse/Cognosphere.*
