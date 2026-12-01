# Todo API (backend)

A small ASP.NET Core (.NET 8) Web API for managing todos, backed by SQL Server. It is the backend half of a learning project that deploys a production-style app to Azure with Terraform and GitHub Actions. The React frontend lives in a separate repo, `sample-app-frontend`.

## Tech stack

- .NET 8, ASP.NET Core controllers
- EF Core 8 with SQL Server
- FluentValidation
- Serilog (structured logging)
- Swagger UI (Development only)
- xUnit (unit and integration tests)

## Architecture

The solution is split into layers. Dependencies point inward, and the compiler enforces it.

```
src/
├── TodoApi.Domain          Entities. No dependencies.
├── TodoApi.Application     Services, DTOs, validators, repository interfaces.
├── TodoApi.Infrastructure  EF Core DbContext, repositories, migrations.
└── TodoApi.Api             Controllers, middleware, Program.cs (HTTP only).
tests/
├── TodoApi.UnitTests         Service logic with a fake repository.
└── TodoApi.IntegrationTests  Full HTTP pipeline with an in-memory database.
```

Request flow: `Controller -> Service -> Repository -> SQL Server`.

Errors are handled in one place (`GlobalExceptionHandler`) and returned as RFC 7807 ProblemDetails: validation errors give `400`, missing resources give `404`, and anything else gives `500` with no stack trace in the response.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- EF Core CLI tool: `dotnet tool install --global dotnet-ef --version "8.*"`

## Getting started

### 1. Start SQL Server in Docker

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Passw0rd" -p 1433:1433 --name sql -d mcr.microsoft.com/mssql/server:2022-latest
```

- The password must be 8+ characters and include three of: uppercase, lowercase, digits, symbols.
- It is only read when the container is first created. If the container exits right away, check `docker logs sql`, then `docker rm -f sql` and recreate it.
- Next time, just `docker start sql`.
- On Apple Silicon, add `--platform linux/amd64`.

### 2. Configure the connection string

The connection string is not stored in the repo. Set it with .NET user secrets (the password must match the one used in the `docker run` command):

```bash
dotnet user-secrets init --project src/TodoApi.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=TodoDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True" --project src/TodoApi.Api
```

User secrets load automatically when the environment is `Development`.

### 3. Create the database schema

Migrations are not applied automatically at startup. Apply them explicitly:

```bash
dotnet ef database update -p src/TodoApi.Infrastructure -s src/TodoApi.Api
```

### 4. Run the API

```bash
dotnet run --project src/TodoApi.Api --urls http://localhost:5000
```

- Swagger UI: http://localhost:5000/swagger
- Health check: http://localhost:5000/health (also verifies the database connection)

## API

| Method | Path | Description | Success |
|---|---|---|---|
| GET | `/api/v1/todos` | List all todos | `200` |
| POST | `/api/v1/todos` | Create a todo (`{ "title": "..." }`, 1-200 chars) | `201` |
| DELETE | `/api/v1/todos/{id}` | Delete a todo (`id` is a GUID) | `204` |

Error responses use ProblemDetails: `400` for validation failures (with an `errors` map), `404` when the todo does not exist.

Quick check:

```bash
curl http://localhost:5000/health
curl -X POST http://localhost:5000/api/v1/todos -H "Content-Type: application/json" -d '{"title":"learn azure"}'
curl http://localhost:5000/api/v1/todos
```

## Tests

```bash
dotnet test
```

- Unit tests cover the service's business rules (no database, no HTTP).
- Integration tests boot the real API in memory with the EF Core in-memory provider (no Docker needed) and check status codes, validation and error handling.

## Configuration

Settings can be overridden with environment variables, which is how they are supplied in Azure.

| Setting | Environment variable | Purpose |
|---|---|---|
| `ConnectionStrings:Default` | `ConnectionStrings__Default` | SQL Server connection string |
| `Cors:AllowedOrigins:0` | `Cors__AllowedOrigins__0` | Allowed frontend origin (add `__1`, `__2` for more) |
| `Serilog:*` | `Serilog__*` | Log levels |

Local default for CORS is `http://localhost:5173` (the Vite dev server).

## Working with migrations

Add a migration after changing entities:

```bash
dotnet ef migrations add <Name> -p src/TodoApi.Infrastructure -s src/TodoApi.Api -o Persistence/Migrations
dotnet ef database update -p src/TodoApi.Infrastructure -s src/TodoApi.Api
```

## Conventions

- Warnings are treated as errors, and analyzers run on every build (`Directory.Build.props`, `.editorconfig`).
- Package versions follow the target framework. Keep `Microsoft.*` packages, Swashbuckle (6.x) and Serilog.AspNetCore (8.x) on versions compatible with .NET 8.
- DTOs, not entities, cross the API boundary.
- All async methods accept a `CancellationToken`.

## Troubleshooting

| Symptom | Likely cause |
|---|---|
| `Login failed for user 'sa'` | Password in the connection string differs from the Docker one |
| Network or instance-specific error | SQL container not running or still starting (`docker ps`) |
| `/health` reports Unhealthy | Migration not applied or wrong connection string |
| `Cannot open database "TodoDb"` | Run `dotnet ef database update ...` |
| Port 1433 already in use | Stop local SQL Server, or map `-p 1434:1433` and use `localhost,1434` |
| Browser shows a CORS error | `Cors:AllowedOrigins` must exactly match the frontend origin, with no trailing slash |

## Deployment

Infrastructure (Terraform) and CI/CD (GitHub Actions) are tracked in separate repos and will be linked here once added.