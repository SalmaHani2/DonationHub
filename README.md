
# DonationHub

A RESTful Donation Management Platform built with **ASP.NET Core Web API and .NET 10**, following Clean Architecture and Domain-Driven Design principles.

DonationHub provides a structured backend for managing donation campaigns, organizing categories, handling user authentication, and supporting secure campaign management.

The project focuses on maintainability, separation of concerns, testability, and reliable business logic through modern .NET development practices.

---

## Table of Contents

- [Architecture Layers](#architecture-layers)
- [Technologies Used](#technologies-used)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Database Setup](#database-setup)
- [Default Admin Account](#default-admin-account)
- [JWT Configuration](#jwt-configuration)
- [API Endpoints](#api-endpoints)
- [Development Practices](#development-practices)
- [Unit Testing](#unit-testing)
- [Error Handling](#error-handling)
- [Design Decisions](#design-decisions)

---

## Architecture Layers

DonationHub follows **Clean Architecture**, organizing the application into independent layers with clearly defined responsibilities and dependencies.

| Layer | Responsibility |
|---|---|
| Domain | Contains entities, value objects, enums, and business rules. |
| Application | Contains application logic, abstractions, validation, and use cases. |
| Infrastructure | Implements persistence, repositories, Identity, and external concerns. |
| API | Exposes RESTful endpoints and handles HTTP requests and responses. |
| UnitTests | Tests domain behavior and application logic. |

### Dependency Direction

The architecture follows the Dependency Rule:

- Domain is independent of other layers.
- Application depends on Domain.
- Infrastructure implements abstractions defined by Application.
- API acts as the entry point and composition root.

This keeps business logic independent of infrastructure and presentation concerns.

---

## Technologies Used

| Category | Technology |
|---|---|
| Language | C# |
| Framework | .NET 10 |
| Backend | ASP.NET Core Web API |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity & JWT |
| Mediation | MediatR 12.5.0 |
| Validation | FluentValidation |
| API Documentation | OpenAPI & Scalar |
| Testing | xUnit |
| Mocking | Moq 4.18.4 |
| Assertions | FluentAssertions 7.0.0 |

---

## Getting Started

### Prerequisites

Make sure you have the following installed:

- .NET 10 SDK
- SQL Server
- Visual Studio 2022 or Visual Studio Code
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/SalmaHani2/DonationHub.git
cd DonationHub
```

### 2. Configure User Secrets

The project uses **ASP.NET Core User Secrets** to store sensitive configuration values outside the source code.

Before running the application, configure the required settings in the API project.

First, navigate to the API project directory:

```bash
cd path/to/DonationHub.Api
```

Initialize User Secrets if they have not already been initialized:

```bash
dotnet user-secrets init
```

Configure the database connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"
```

Configure the remaining required settings:

- JWT signing key and token settings.
- Default Admin email.
- Default Admin password.

Refer to the JWT Configuration and Default Admin Account sections below.

**Important:** Never commit passwords, database credentials, or JWT signing keys to source control.

### 3. Apply Database Migrations

From the solution directory, execute:

```bash
dotnet ef database update --project path/to/DonationHub.Infrastructure.csproj --startup-project path/to/DonationHub.Api.csproj
```

This applies the existing Entity Framework Core migrations and creates or updates the database schema.

### 4. Build the Project

From the solution directory:

```bash
dotnet build
```

### 5. Run the API

```bash
dotnet run --project path/to/DonationHub.Api.csproj
```

### 6. Explore the API

Once the application is running, access the Scalar API documentation at:

```text
/scalar/v1
```

Scalar provides an interactive interface for exploring and testing the available API endpoints.

---

## Configuration

DonationHub uses configuration options to manage application settings.

Sensitive values should be provided through User Secrets during local development or environment variables in production.

The main configuration sections include:

| Configuration | Purpose |
|---|---|
| ConnectionStrings | Database connection settings. |
| Jwt | JWT authentication and token settings. |
| SeedAdmin | Default administrator account credentials. |
| DonationOptions | Donation-related configuration values. |

### Configuration Management

Configuration values are loaded through ASP.NET Core configuration providers.

The application validates important configuration options during startup using `ValidateOnStart`, helping identify missing or invalid settings before processing requests.

---

## Default Admin Account

DonationHub supports creating a default administrator account during application initialization through the admin seeding process.

This account provides initial administrative access to the application.

### Configure Admin Credentials

Provide the default administrator credentials through User Secrets.

For example, if the project uses `SeedAdmin:Email` and `SeedAdmin:Password` as its configuration keys:

```powershell
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"

dotnet user-secrets set "SeedAdmin:Password" "YOUR_STRONG_PASSWORD"
```

Use the exact configuration keys defined by the project's SeedAdmin options.

### How It Works

1. Configure the administrator email and password.
2. Start the application.
3. The admin seeding process checks whether the default administrator already exists.
4. If the account does not exist, it creates the administrator account with the appropriate administrative role.
5. If the account already exists, it avoids creating a duplicate account.

After successful initialization, use the configured administrator credentials to authenticate through:

```http
POST /api/v1/auth/login
```

**Security Note:** The default administrator password must be stored securely and should never be committed to the repository.

---

## JWT Configuration

DonationHub uses **JSON Web Tokens (JWT)** for securing authenticated API requests.

The application uses JWT settings to generate and validate access tokens.

### Required Settings

The JWT configuration includes:

| Setting | Description |
|---|---|
| Secret | Secret signing key used to sign and validate tokens. |
| Issuer | Identifies the token issuer. |
| Audience | Identifies the intended token recipient. |
| AccessTokenExpirationMinutes | Defines the access token lifetime. |

### Configure JWT Using User Secrets

For example, if the application uses the `Jwt` configuration section:

```powershell
dotnet user-secrets set "Jwt:Secret" "YOUR_LONG_RANDOM_SECRET_KEY"

dotnet user-secrets set "Jwt:Issuer" "DonationHub"

dotnet user-secrets set "Jwt:Audience" "DonationHub"

dotnet user-secrets set "Jwt:AccessTokenExpirationMinutes" "15"
```

Use the exact configuration property names and values expected by the application's JWT options.

### Token Management

The authentication system supports:

- Access token generation.
- Refresh token generation.
- Refresh token rotation.
- Token validation.
- Authenticated user identification.
- Logout functionality.

**Security Considerations:**

- Never expose the JWT signing key.
- Never store production secrets in `appsettings.json`.
- Use User Secrets for local development.
- Use environment variables or a secure secrets manager in production.

---

## API Endpoints

All API endpoints use the following base route:

```text
/api/v1
```

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/auth/register` | Register a new user. |
| POST | `/auth/login` | Authenticate a user. |
| POST | `/auth/refresh` | Refresh access token. |
| POST | `/auth/logout` | Logout the current user. |
| GET | `/auth/me` | Get the current authenticated user. |
| GET | `/admin/staff` | Get staff members. |

### Categories

| Method | Endpoint | Description |
|---|---|---|
| GET | `/categories` | Get all categories. |
| GET | `/categories/{id}` | Get category details. |
| POST | `/categories` | Create a category. |
| PUT | `/categories/{id}` | Update a category. |
| DELETE | `/categories/{id}` | Delete a category. |

### Campaigns

| Method | Endpoint | Description |
|---|---|---|
| GET | `/campaigns` | Get campaigns. |
| GET | `/campaigns/success-stories` | Get successful campaigns. |
| GET | `/campaigns/{id}` | Get campaign details. |
| POST | `/campaigns` | Create a campaign. |
| PUT | `/campaigns/{id}` | Update a campaign. |
| DELETE | `/campaigns/{id}` | Delete a campaign. |

**Authorization:**

Some endpoints require authentication and specific roles.

The API enforces authorization rules to ensure that users can only perform operations permitted by their assigned roles.

---

## Development Practices

The project follows several software engineering principles and architectural patterns.

### Clean Architecture

Separates the application into independent layers with clear responsibilities and dependency rules.

### Vertical Slices

Organizes application features around their functionality rather than grouping all code by technical type.

Each feature contains the operations and related components needed to implement its use case.

### CQRS

Separates operations that modify application state from operations that retrieve data.

- Commands represent operations that change application state.
- Queries represent operations that retrieve data without modifying application state.

MediatR is used to dispatch commands and queries to their corresponding handlers.

### Repository Pattern & Unit of Work

Manages persistence operations through repository abstractions and a Unit of Work.

This provides a consistent approach to data access and transaction management.

### Rich Domain Model

Keeps business rules and domain behavior inside domain entities rather than placing all business logic in application handlers.

### Value Objects

Uses value objects such as `Money` to represent domain concepts and encapsulate their validation and behavior.

### Result Pattern

Handles expected business failures explicitly without relying on exceptions for normal application flow.

### ProblemDetails

Provides standardized HTTP error responses using the RFC 9457 Problem Details specification.

### Dependency Injection

Manages application dependencies through constructor injection and the built-in ASP.NET Core dependency injection container.

### TimeProvider

Abstracts access to the current system time, making time-dependent business logic easier to test.

### Optimistic Concurrency

Uses SQL Server RowVersion to detect conflicting updates and prevent accidental overwriting of concurrent changes.

### Soft Delete

Supports logical deletion where required, preserving records in the database instead of physically removing them.

---

## Unit Testing

The project includes a dedicated unit testing project:

```text
DonationHub.UnitTests
```

Tests follow the **Arrange – Act – Assert (AAA)** pattern.

### Testing Libraries

- **xUnit:** Test execution and organization.
- **Moq:** Mocking dependencies.
- **FluentAssertions:** Readable and expressive assertions.

### Testing Scope

The tests cover important domain and application behaviors, including:

- Domain entity creation and update rules.
- Value object validation.
- Campaign business rules.
- Category business rules.
- FluentValidation validators.
- Application handlers.
- MediatR pipeline behaviors.
- Authentication-related application logic.

### Run Tests

From the solution directory, execute:

```bash
dotnet test
```

This builds the test projects and executes the available automated tests.

---

## Error Handling

DonationHub uses a unified error-handling strategy combining the Result Pattern, centralized exception handling, and RFC 9457 ProblemDetails.

### Expected Failures

Expected application and business failures are represented using `Result` and `Result<T>`.

Examples include:

- Campaign.NotFound
- Category.NotFound
- Campaign.GoalBelowRaised
- Campaign.ConcurrencyConflict
- Validation.Failed

These failures are mapped to appropriate HTTP status codes based on their ErrorType.

### ValidationBehavior

FluentValidation is integrated with MediatR through a custom `ValidationBehavior`.

The behavior:

1. Runs registered validators before the request handler.
2. Collects validation failures.
3. Stops execution if validation fails.
4. Returns a validation failure containing field-level errors.
5. Allows the handler to execute only when validation succeeds.

### Global Exception Handling

The application uses `IExceptionHandler` to handle unexpected exceptions.

Unexpected exceptions are logged internally and returned to clients as generic HTTP 500 ProblemDetails responses without exposing internal exception messages or stack traces.

### Standardized Error Responses

Error responses use:

```text
application/problem+json
```

They include:

- HTTP status.
- Error code.
- Trace identifier.
- Field-level errors when applicable.

This provides consistent error handling across the API.

---

## Design Decisions

This section explains the reasoning behind some of the architectural and implementation decisions made in DonationHub.

### 1. Why Do Read Operations Use AsNoTracking()?

DonationHub uses Entity Framework Core queries with `AsNoTracking()` for read-only operations.

This decision was made because:

- Read operations do not need to modify the retrieved entities.
- `AsNoTracking()` prevents EF Core from tracking entities that will not be updated.
- It reduces change-tracking overhead and can improve query performance.
- It makes the intention of read-only operations explicit.
- It avoids unnecessary tracking when retrieving data for DTO projections.

Write operations use the Repository and Unit of Work abstractions to manage entity modifications and persistence.

This separates read-only data retrieval from operations that modify application state.

### 2. Why Use Result Pattern Instead of Exceptions?

The Result Pattern is used to handle expected business and validation failures.

This decision was made because:

- Business failures are expected outcomes of application operations, not exceptional situations.
- `Result` and `Result<T>` explicitly represent success or failure.
- Centralized error codes make error handling consistent across the application.
- Errors can be mapped to appropriate HTTP status codes.
- Exceptions remain reserved for unexpected failures and exceptional situations.

For example, a campaign that does not exist should return a `Campaign.NotFound` failure rather than throwing an exception.

### 3. Why Use Clean Architecture?

Clean Architecture separates the application into independent layers with clear responsibilities.

This provides:

- Separation of concerns.
- Better maintainability and testability.
- Reduced coupling between business logic and infrastructure.
- The ability to change infrastructure implementations without changing domain rules.

### 4. Why Use TimeProvider?

`TimeProvider` is used instead of directly depending on the system clock.

This makes time-dependent business rules easier to test because tests can provide a controlled time rather than relying on the actual current date and time.

It also makes tests deterministic by allowing time to be advanced or fixed when testing expiration dates and other time-dependent behavior.

### 5. Why Use Value Objects?

Value Objects represent domain concepts such as `Money`.

They encapsulate validation and business rules, prevent invalid values from entering the domain, and compare values based on their contents rather than object identity.

For example, the `Money` value object ensures that monetary values follow the defined domain constraints.

### 6. Why Separate Commands and Queries?

DonationHub follows CQRS to separate operations that change application state from operations that retrieve information.

- A Command represents an intention to perform an action, such as creating or updating a campaign.
- A Query retrieves information without modifying application state.

This separation makes responsibilities clearer, simplifies testing, and helps organize application features.

### 7. How Does MediatR Pipeline Work?

MediatR provides a request-response mechanism that dispatches commands and queries to their respective handlers.

Pipeline Behaviors allow cross-cutting concerns to run before and after handlers without duplicating logic.

For example, the `ValidationBehavior` runs registered FluentValidation validators before the handler.

When validation fails, the behavior returns a failure result immediately, preventing the handler from executing.

When multiple behaviors are registered, their execution order depends on their registration order and nesting.

### 8. Why Use Optimistic Concurrency with RowVersion?

DonationHub uses SQL Server RowVersion to detect concurrent modifications.

When an entity is retrieved, its current RowVersion is used as the original concurrency value.

During an update, EF Core includes that value in the update condition.

If another request modifies the same record first, the RowVersion changes, and the original update affects no matching row.

EF Core then reports a concurrency conflict, allowing the application to return an appropriate error instead of silently overwriting another user's changes.

Optimistic concurrency is suitable when conflicting updates are relatively uncommon.

Pessimistic locking may be preferred when contention is high and preventing simultaneous access is more important than allowing concurrent operations.

### 9. Why Pin MediatR to Version 12.5.0?

The project explicitly uses MediatR 12.5.0 to maintain a known and consistent dependency version.

Pinning the version avoids unexpected changes caused by automatic dependency upgrades and ensures that the application uses the API and behavior expected by the implementation.

### 10. Why Pin FluentAssertions to Version 7.0.0?

FluentAssertions is pinned to version 7.0.0 to keep the testing environment consistent and predictable.

Explicit versioning helps avoid unexpected changes in assertion behavior and reduces compatibility issues across development environments.

### 11. What Happens When a Request Is Cancelled?

ASP.NET Core provides a `CancellationToken` that represents a request to cancel an operation.

Passing this token to asynchronous operations allows them to observe cancellation and stop unnecessary work.

For example:

```csharp
await repository.GetByIdAsync(
    request.Id,
    cancellationToken);
```

Without passing the token, the underlying operation may continue even after the client disconnects or the request is cancelled.

Passing the token helps conserve resources and improves application responsiveness.

---

## Security Considerations

DonationHub uses several mechanisms to protect application resources:

- ASP.NET Core Identity for user management.
- JWT authentication for secured API access.
- Role-based authorization.
- Secure configuration through User Secrets and environment variables.
- Protected administrator credentials.
- Centralized error handling that avoids exposing internal implementation details.

Sensitive configuration values must never be committed to source control.

---

## License

This project was developed as part of the Tawjeh .NET Level 2 training program.
