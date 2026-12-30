# AGENTS.md

Columbina is a Clean Architecture template with vertical slices and CQRS for .NET 8 web APIs, using EF Core and MySQL. See [README.md](README.md) for the full description.

## Starting a New Project

1. In this repository, run `dotnet new install .` once.
2. In the folder for the new project, run `dotnet new columbina -n <ProjectName>`. It renames every project, folder and namespace.
3. Set the connection string and a new `JwtSettings:Secret` in `appsettings.json` of the API project. The example secret is public.
4. Create the database, apply the migrations and set `SeedAdmin__Password` for the first start.
5. Keep the `Auth` and `Users` features as the pattern for your own.

## Commands

Run these from the root of the repository. The integration tests need Docker running.

| Command | Purpose |
| --- | --- |
| `dotnet tool restore` | Install `dotnet-ef` in the pinned version |
| `dotnet run --project src/Columbina.API` | Start the API on `http://localhost:5098` |
| `dotnet build` | Build and analyze; any warning fails |
| `dotnet test` | Run all tests |
| `dotnet test --project tests/Columbina.UnitTests` | Run one test project (.NET 10 SDK syntax) |
| `dotnet format` | Format the code |
| `dotnet ef migrations add <Name> --project src/Columbina.Infrastructure --startup-project src/Columbina.API` | Add a migration |
| `dotnet ef database update --project src/Columbina.Infrastructure --startup-project src/Columbina.API` | Apply the migrations |

## Project Structure

- `src/Columbina.Domain/`: entities, enums and domain exceptions. No dependencies.
- `src/Columbina.Application/Features/<Area>/`: use cases, split into `Commands` and `Queries`. Interfaces and shared models are in `Common/`.
- `src/Columbina.Infrastructure/`: DbContext, table configurations, repositories, JWT, BCrypt, migrations.
- `src/Columbina.API/`: controllers, middleware, setup in `Extensions/`, `Program.cs`.
- `tests/`: unit, integration and architecture tests.

## Architecture

- References go API → Infrastructure → Application → Domain. `Domain` and `Application` use neither EF Core nor ASP.NET Core. `Columbina.ArchitectureTests` checks this; when it fails, move the code instead of changing the test.
- A request goes: controller (`Controllers/v1/UserController.cs`) → mediator behaviors (`Common/Behaviors/`) → handler (`Features/Users/Commands/CreateUser.cs`) → repository interface → `Data/Repositories/UserRepository.cs`.
- Controllers only send a command or query and return the result. Logic belongs in the handler or the entity.

## Conventions

- One use case is one file with the DTO, the command or query, its validator and its handler. Copy from `Features/Users/Commands/CreateUser.cs` or `Features/Users/Queries/GetUserById.cs`.
- Validators and handlers are found automatically. Repositories and services are registered in `src/Columbina.Infrastructure/DependencyInjection.cs`.
- The validation behavior runs for commands only, not for queries.
- Handlers throw `NotFoundException`, `ConflictException` or `UnauthorizedException` from `src/Columbina.Domain/Exceptions/CustomException.cs`. `GlobalExceptionHandler` turns them into RFC 7807 responses, so do not catch them in controllers.
- Save through `IDbTransactionManager`, not inside a repository.
- Entities inherit from `BaseEntity`. Delete with `MarkAsDeleted`, not with a hard delete. Nothing filters deleted rows yet, so a query must check `IsDeleted` itself.
- Lists use `PaginationParams` and `PagedList<T>`. Copy from `Features/Users/Queries/GetAllUsers.cs`.
- Package versions live only in `Directory.Packages.props`; a `.csproj` names the package without a version.
- Tests that share the MySQL container create their own data with unique names; see `tests/Columbina.IntegrationTests/Support/TestData.cs`.
- Commits: small, English, Conventional Commits (`feat:`, `fix:`, `docs:`). No `Co-Authored-By` line and no AI attribution.

## Common Tasks

### Add a feature with a new entity

1. Add the entity in `src/Columbina.Domain/Entities/`, inheriting from `BaseEntity`.
2. Add its `DbSet` to `ApplicationDbContext.cs` and its mapping in `Data/Configurations/`, like `UserConfiguration.cs`.
3. Add the repository interface in `Common/Interfaces/Repositories/`, the class in `Data/Repositories/`, and register it.
4. Add the commands and queries under `Features/<Area>/`.
5. Add a controller in `Controllers/v1/`, with `[Authorize]` unless the endpoint must be public.
6. Add a migration. `MigrationSnapshotTests` fails if you forget.
7. Add unit tests for the handlers, integration tests for the endpoints, and update the API table in `README.md`.

## Boundaries

- Do not edit committed files in `src/Columbina.Infrastructure/Migrations/`; add a new migration.
- Do not silence warnings or change `Directory.Build.props` to make the build pass.
- Never commit real secrets. Use environment variables such as `JwtSettings__Secret`.
- Ask before adding a package or moving to another major version of .NET, EF Core or Pomelo.

## Before You Finish

```bash
dotnet format
dotnet build
dotnet test
```
