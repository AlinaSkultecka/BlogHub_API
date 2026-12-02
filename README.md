# BlogHub API

[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4)](https://learn.microsoft.com/aspnet/core/)
[![Database](https://img.shields.io/badge/Database-SQL_Server-CC2927)](https://learn.microsoft.com/sql/)
[![Cloud](https://img.shields.io/badge/Cloud-Microsoft_Azure-0078D4)](https://azure.microsoft.com/)
[![Testing](https://img.shields.io/badge/Tests-xUnit_%26_Moq-239120)](#automated-testing)

A RESTful backend for a blogging and community platform, built with ASP.NET Core, Entity Framework Core and SQL Server. BlogHub enables users to register, authenticate, publish posts, browse categories and interact through comments.

This portfolio project evolved from an academic assignment into a layered backend application with secure password storage, JWT authentication, ownership-based authorization, centralized exception handling, automated tests and Azure infrastructure integration.

## Features

- User registration, login, account updates and deletion.
- JWT bearer authentication and ownership-based access control.
- Salted password hashing using ASP.NET Core `PasswordHasher<TUser>`.
- Unique usernames enforced by application validation and a SQL Server unique index.
- Post creation, editing, deletion and searching by title or category.
- Comment creation, retrieval and deletion, with ownership checks and a rule preventing users from commenting on their own posts.
- Ten predefined blog categories and category post counts.
- Centralized exception handling with `ProblemDetails`, appropriate HTTP status codes and request trace IDs.
- Structured application logging and Azure Blob Storage logging.
- Interactive API documentation through Swagger / OpenAPI.

## Technology stack

| Area | Technologies |
| --- | --- |
| Backend | C#, .NET 10, ASP.NET Core Web API |
| Data access | Entity Framework Core, SQL Server, LINQ, migrations |
| Authentication | JWT bearer authentication, ASP.NET Core PasswordHasher |
| API documentation | Swagger, OpenAPI, Swashbuckle |
| Testing | xUnit, Moq, WebApplicationFactory |
| Local development | Visual Studio, SQL Server LocalDB, Azurite, .NET User Secrets |
| Cloud infrastructure | Azure App Service, Azure SQL, Blob Storage, Key Vault, Application Insights |
| Version control and automation | Git, GitHub, GitHub Actions |

## Architecture

BlogHub uses a layered architecture with dependency injection and interface-based service and repository abstractions.

```mermaid
flowchart TD
    Client[HTTP Client / Swagger] --> Pipeline[ASP.NET Core HTTP Pipeline]
    Pipeline --> Auth[JWT Authentication and Authorization]
    Auth --> Controllers[Controllers]
    Controllers --> Services[Service Layer]
    Services --> Repositories[Repository Layer]
    Repositories --> EF[Entity Framework Core]
    EF --> SQL[(SQL Server)]
    Pipeline -. Exception handling .-> Errors[Global Exception Handler]
    Controllers --> Logging[Logging Service]
    Logging --> Blob[(Azure Blob Storage)]
    Errors --> Logs[Application Logs]
```

| Layer | Responsibility |
| --- | --- |
| Controllers | HTTP requests, response codes and authentication context |
| Services | Business rules, validation, password hashing and DTO mapping |
| Repositories | Database queries and persistence |
| Data | Entity models, DTOs, EF Core context and migrations |
| Infrastructure | Centralized exception handling and logging |

### Project structure

```text
BlogHub_API/
├── .github/workflows/          # GitHub Actions workflows
├── BlogHub_API/
│   ├── Controllers/            # REST endpoints
│   ├── Core/Services/          # Business logic and interfaces
│   ├── Data/
│   │   ├── DTOs/               # Request and response contracts
│   │   ├── Entities/           # Database entities
│   │   ├── Interfaces/         # Repository contracts
│   │   ├── Repositories/       # Database access
│   │   ├── Migrations/         # Database schema history
│   │   └── AppDbContext.cs
│   ├── Extensions/             # Shared claims helpers
│   ├── Infrastructure/
│   │   ├── Exceptions/         # Global exception handler
│   │   └── Logging/            # Blob logging
│   └── Program.cs              # Dependency injection and middleware
├── BlogHub_API.Tests/          # Unit and HTTP integration tests
├── BlogHub_API.slnx
└── README.md
```

## API overview

The API uses JSON request and response bodies. Protected endpoints require a valid bearer token.

| Method | Endpoint | Access |
| --- | --- | --- |
| POST | `/api/User` | Public registration |
| POST | `/api/User/login` | Public login |
| PUT | `/api/User` | Authenticated account owner |
| DELETE | `/api/User/{id}` | Authenticated account owner |
| GET | `/api/Post` | Authenticated |
| POST | `/api/Post` | Authenticated |
| PUT | `/api/Post` | Authenticated post owner |
| DELETE | `/api/Post/{postId}` | Authenticated post owner |
| GET | `/api/Post/search/title?title=C%23` | Authenticated |
| GET | `/api/Post/search/category?categoryId=4` | Authenticated |
| GET | `/api/Comment/{postId}` | Authenticated |
| POST | `/api/Comment` | Authenticated |
| DELETE | `/api/Comment/{commentId}` | Authenticated comment owner |
| GET | `/api/Category` | Public |
| GET | `/api/Category/counts` | Public |

Swagger is the interactive reference for the complete endpoint list and request schemas. Category management should be restricted before public production deployment; the portfolio relies on predefined categories.

### Authentication example

Register a disposable development account using `POST /api/User`:

```json
{
  "userName": "DemoUser",
  "email": "demo@example.com",
  "password": "DemoPassword123!"
}
```

Log in using `POST /api/User/login`:

```json
{
  "userName": "DemoUser",
  "password": "DemoPassword123!"
}
```

Use the returned token in subsequent requests:

```http
Authorization: Bearer <your-jwt-token>
```

### Standardized error responses

For example, duplicate registration returns HTTP `409 Conflict` with an `application/problem+json` response:

```json
{
  "title": "Conflict",
  "status": 409,
  "detail": "Username already exists.",
  "instance": "/api/User",
  "traceId": "example-request-trace-id"
}
```

Unexpected exceptions are logged on the server and return a generic `500` response without exposing internal exception details.

## Getting started

### Prerequisites

- .NET 10 SDK
- SQL Server or SQL Server LocalDB
- Azurite for local Azure Blob Storage emulation
- Git
- Optional: Visual Studio with ASP.NET and web development tooling

Run the following PowerShell commands from the repository root.

### 1. Restore dependencies

```powershell
dotnet restore .\BlogHub_API.slnx
```

### 2. Configure development secrets

```powershell
cd .\BlogHub_API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=Lab2_v4_Db;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "ConnectionStrings:AzureBlobStorage" "UseDevelopmentStorage=true"
dotnet user-secrets set "Storage:ContainerName" "logs"
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32)))
dotnet user-secrets set "Jwt:Issuer" "BlogHubAPI"
dotnet user-secrets set "Jwt:Audience" "BlogHubClient"
dotnet user-secrets set "Jwt:ExpiresInMinutes" "20"
```

Start Azurite before running the API. User Secrets are intended for local development only and must not contain production credentials. Do not commit connection strings, signing keys or access tokens.

### 3. Apply database migrations

Install the .NET EF CLI if it is not already installed (use a 10.x version compatible with the project's EF Core packages):

```powershell
dotnet tool install --global dotnet-ef --version '10.*'
```

For a **new local development database**, run:

```powershell
dotnet ef database update
```

The migrations create the schema and seed ten categories. Existing legacy databases require a separate migration review: the password-storage migration removes the old plaintext password column, and the username index requires existing usernames to be unique. Never apply these changes blindly to a production database.

### 4. Start the API

```powershell
dotnet run
```

Open the Swagger UI at `/swagger/index.html` using the local base URL displayed in the terminal.

## Automated testing

The test suite contains 63 implemented tests: 45 unit tests and 18 HTTP integration tests.

| Test area | Tests |
| --- | ---: |
| Category service | 9 |
| Comment service | 6 |
| Post service | 9 |
| User service | 16 |
| Claims helpers | 5 |
| Category endpoints | 1 |
| Post endpoints | 5 |
| User endpoints | 6 |
| Exception handling | 6 |
| **Total** | **63** |

Tests cover business validation, DTO mapping, password hashing, authentication, account ownership, duplicate registration and standardized exception responses.

HTTP integration tests exercise the ASP.NET Core request pipeline using `WebApplicationFactory`, real authentication and service logic, and mocked repositories and blob logging. They do not require a live Azure service or SQL Server instance. Database constraints and migrations require separate database verification.

Run the complete suite from the repository root:

```powershell
dotnet test .\BlogHub_API.slnx
```

## Azure infrastructure

The project integrates with Azure infrastructure originally provisioned for the academic version. The diagram represents the intended deployment architecture for the refactored application.

```mermaid
flowchart TD
    Client[API Client] --> App[Azure App Service]
    App --> SQL[(Azure SQL Database)]
    App --> Blob[(Azure Blob Storage)]
    App --> AI[Application Insights]
    App --> MI[Managed Identity]
    MI --> KV[Azure Key Vault]
    KV -. Secret references .-> App
    GH[GitHub Actions] -. Build, test and deploy .-> App
```

- **Azure App Service:** Hosts the ASP.NET Core application.
- **Azure SQL Database:** Stores users, posts, comments and categories.
- **Azure Blob Storage:** Stores application logs.
- **Azure Key Vault:** Stores sensitive configuration, accessed through managed identity and secret references.
- **Application Insights:** Supports application monitoring and diagnostics.
- **GitHub Actions:** Provides the deployment workflow; automated test gating is the next pipeline improvement.

The refactored version's Azure deployment and database migration require final verification before release.

## Security and engineering decisions

- Passwords are stored as salted hashes rather than plaintext.
- Password hashes can be upgraded during successful login when required by the password hasher.
- JWT issuer, audience, signature and expiration are validated.
- Ownership checks restrict account and content modifications.
- A unique database index protects against concurrent duplicate username inserts.
- Sensitive configuration is kept outside committed configuration files.
- Custom exceptions distinguish expected business errors from unexpected server errors.
- Explicit DTO mapping avoids exposing internal entity properties unnecessarily.

### Remaining production hardening

Before a public release, complete the Azure password migration strategy, confirm the username index against existing data, restrict category creation, enable login rate limiting, review historical credentials and verify the CI/CD deployment pipeline. Administrator roles are outside the current portfolio scope.

## Project status

The local refactor and automated test suite are implemented on the `development` branch. The production release of these changes is pending CI/CD and Azure database verification.

## Learning outcomes

This project demonstrates practical experience with REST API design, layered backend architecture, relational databases, secure authentication, automated testing, cloud infrastructure and deployment automation.
