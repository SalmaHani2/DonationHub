# DonationHub

A RESTful Donation Management API built with **ASP.NET Core 10**, **C#**, and **SQL Server**. The project follows Clean Architecture and Domain-Driven Design principles, with CQRS, secure authentication, authorization, caching, localization, and concurrency handling.

## Table of Contents

- [Features](#features)
- [Architecture](#architecture)
- [Technologies Used](#technologies-used)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Database Setup](#database-setup)
- [Authentication and Authorization](#authentication-and-authorization)
- [API Endpoints](#api-endpoints)
- [Caching Strategy](#caching-strategy)
- [Localization](#localization)
- [Rate Limiting](#rate-limiting)
- [Concurrency and Data Consistency](#concurrency-and-data-consistency)
- [Donation and Receipt Management](#donation-and-receipt-management)
- [Error Handling](#error-handling)
- [Testing](#testing)
- [Design Decisions and Trade-offs](#design-decisions-and-trade-offs)
- [Security Considerations](#security-considerations)

---

## Features

- **Clean Architecture:** Separation of concerns across Domain, Application, Infrastructure, and API layers.
- **Domain-Driven Design:** Rich domain models and encapsulated business rules.
- **CQRS:** Separation of commands and queries using MediatR.
- **RESTful API:** Versioned API endpoints following REST conventions.
- **Authentication:** JWT-based authentication with access and refresh tokens.
- **Refresh Token Rotation:** Secure refresh token lifecycle management.
- **Role-Based Authorization:** Admin, CampaignManager, and Donor roles.
- **Resource Ownership:** Users can only manage resources they are authorized to access.
- **Campaign Management:** Create, update, retrieve, and manage donation campaigns.
- **Category Management:** Organize campaigns through categories.
- **Donation Management:** Support donation operations with business validation.
- **Concurrency Handling:** Protect campaign raised amounts against concurrent donation updates using SQL Server RowVersion and retry handling.
- **Caching:** Cache-aside strategy using IMemoryCache and IDistributedCache.
- **Localization:** English and Arabic support.
- **Rate Limiting:** Different rate-limiting policies for general API requests, authentication, and donations.
- **API Versioning:** URL-based API versioning.
- **Validation:** Request validation using FluentValidation.
- **Result Pattern:** Explicit handling of successful and failed application operations.
- **Problem Details:** Consistent API error responses.
- **Soft Delete:** Preserve records while preventing deleted entities from appearing in normal queries.
- **Unit Testing:** Test application behavior using xUnit, Moq, and FluentAssertions.

---

## Architecture

The project follows **Clean Architecture**, ensuring that business rules remain independent of infrastructure and presentation concerns.

### Project Structure

```text
DonationHub/
│
├── DonationHub.Domain/
│   ├── Common/
│   ├── Entities/
│   ├── Enums/
│   ├── Exceptions/
│   └── ValueObjects/
│
├── DonationHub.Application/
│   ├── Abstractions/
│   ├── Behaviors/
│   ├── Common/
│   ├── Features/
│   │   ├── Auth/
│   │   ├── Campaigns/
│   │   ├── Categories/
│   │   └── Donations/
│   └── DependencyInjection.cs
│
├── DonationHub.Infrastructure/
│   ├── Identity/
│   ├── Persistence/
│   ├── Repositories/
│   ├── Services/
│   └── DependencyInjection.cs
│
├── DonationHub.Api/
│   ├── Controllers/
│   ├── Extensions/
│   ├── Middleware/
│   ├── Options/
│   ├── Resources/
│   └── Program.cs
│
└── DonationHub.UnitTests/
    ├── Application/
    ├── Domain/
    └── ...
```

*The structure above illustrates the main architectural areas; individual folders may contain additional files and features.*

### Architecture Layers

| Layer | Responsibility |
|---|---|
| **Domain** | Contains entities, value objects, enums, and core business rules. |
| **Application** | Contains use cases, CQRS handlers, DTOs, validators, and abstractions. |
| **Infrastructure** | Implements persistence, repositories, Identity, and external service integrations. |
| **API** | Exposes HTTP endpoints, configures middleware, authentication, authorization, and dependency injection. |

### Dependency Direction

The dependency direction follows the Clean Architecture principle:

```text
API
 │
 ▼
Infrastructure ─────► Application
                         │
                         ▼
                       Domain
```

The Domain layer does not depend on infrastructure or API implementation details.

### CQRS and Vertical Slice Architecture

The application uses CQRS to separate operations that modify application state from operations that retrieve data.

- **Commands:** Represent operations that change application state.
- **Queries:** Represent operations that retrieve data.
- **Handlers:** Execute the corresponding command or query.
- **Validators:** Validate incoming requests before execution.

MediatR is used to dispatch commands and queries to their handlers.

This approach keeps related request logic organized and reduces coupling between API endpoints and business operations.

---

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 10 | Development platform |
| ASP.NET Core Web API | API development |
| SQL Server | Relational database |
| Entity Framework Core | ORM and database access |
| ASP.NET Core Identity | User and role management |
| JWT | Authentication |
| MediatR | CQRS implementation |
| FluentValidation | Request validation |
| Scalar / OpenAPI | API documentation |
| IMemoryCache | In-memory caching |
| IDistributedCache | Distributed caching |
| ASP.NET Core Localization | Arabic and English localization |
| Asp.Versioning | API versioning |
| xUnit | Unit testing |
| Moq | Mocking dependencies |
| FluentAssertions | Readable test assertions |

---

## Getting Started

### Prerequisites

Make sure you have the following installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server)
- [Git](https://git-scm.com/)
- Visual Studio or Visual Studio Code (optional)

### 1. Clone the Repository

```bash
git clone https://github.com/SalmaHani2/DonationHub.git
cd DonationHub
```

### 2. Configure Application Settings

Configure the required connection string and application settings using User Secrets or environment variables.

Do not commit passwords, JWT signing keys, or other sensitive configuration values.

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Apply Database Migrations

```bash
dotnet ef database update --project DonationHub.Infrastructure --startup-project DonationHub.Api
```

### 5. Build the Solution

```bash
dotnet build
```

### 6. Run the API

```bash
dotnet run --project DonationHub.Api
```

Once the application is running, open the Scalar API documentation endpoint configured by the application.

---

## Configuration

The application uses strongly typed configuration options to organize settings and validate configuration at startup.

Main configuration sections include:

| Section | Purpose |
|---|---|
| `ConnectionStrings` | SQL Server database connection |
| `Jwt` | JWT authentication settings |
| `SeedAdmin` | Initial administrator account configuration |
| `DonationOptions` | Donation business constraints |
| `CacheOptions` | Cache configuration |
| `RateLimitOptions` | Rate-limiting policies |
| `CorsOptions` | Allowed cross-origin origins |

### Donation Options

Donation configuration includes business constraints such as:

- Minimum donation amount: `1.00`
- Maximum donation amount: `10000.00`
- Supported donation currency: `USD`

Configuration options are validated during application startup using `ValidateOnStart` where configured.

### JWT Configuration

The authentication configuration includes:

- Access token lifetime: 15 minutes.
- Refresh token lifetime: 7 days.
- Signing key and issuer/audience validation settings.

Sensitive values should be provided through environment variables or User Secrets.

---

## Database Setup

DonationHub uses SQL Server with Entity Framework Core.

The Infrastructure layer is responsible for database access and persistence.

### Entity Framework Core

EF Core is used for:

- Entity configuration.
- Database migrations.
- Relationships and constraints.
- Query execution.
- Persistence operations.

### Repository and Unit of Work

The application uses Repository and Unit of Work abstractions to separate business logic from database implementation details.

- Repositories provide data access operations.
- Unit of Work coordinates persistence operations.
- Application handlers depend on abstractions rather than directly depending on the database context.

### Soft Delete

Soft deletion allows records to be marked as deleted without physically removing them from the database.

This helps preserve historical data while ensuring deleted records are excluded from normal application queries.

---

## Authentication and Authorization

DonationHub uses ASP.NET Core Identity and JWT authentication.

### Authentication Flow

The authentication system supports:

- User registration.
- User login.
- Access token generation.
- Refresh token generation.
- Refresh token rotation.
- Logout.
- Retrieving the authenticated user's profile.

### Token Lifetimes

| Token | Lifetime |
|---|---|
| Access Token | 15 minutes |
| Refresh Token | 7 days |

Refresh tokens are managed separately from access tokens, allowing clients to obtain new access tokens without repeatedly submitting their credentials.

### Role-Based Authorization

The application defines the following roles:

| Role | Responsibility |
|---|---|
| Admin | Administrative operations |
| CampaignManager | Campaign management |
| Donor | Donation-related operations |

### Resource Ownership

Role-based authorization alone is not sufficient for protecting user-owned resources.

For example, two users may both have the `CampaignManager` role, but one should not automatically be allowed to update the other user's campaign.

Therefore, authorization also considers resource ownership.

The application checks whether the authenticated user is authorized to access or modify the requested resource.

### Why Return 404 Instead of 403?

When a user attempts to access a resource belonging to another user, returning `404 Not Found` can prevent revealing whether that resource exists.

This avoids exposing information about resources the current user does not own.

---

## API Endpoints

The API uses URL-based versioning with the `/api/v1` prefix.

### Authentication

Base route:

```text
/api/v1/auth
```

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/auth/register` | Register a new user |
| POST | `/api/v1/auth/login` | Authenticate a user |
| POST | `/api/v1/auth/refresh` | Refresh authentication tokens |
| POST | `/api/v1/auth/logout` | Logout |
| GET | `/api/v1/auth/me` | Get current authenticated user |

### Campaigns

Campaign endpoints support campaign creation, retrieval, updating, and management according to the caller's authorization.

### Categories

Category endpoints support creating, retrieving, updating, and managing campaign categories according to the caller's permissions.

### Donations

Donation endpoints support donation-related operations and apply the relevant business rules and authorization requirements.

For the complete list of available routes and request schemas, refer to the API documentation exposed through Scalar.

---

## Caching Strategy

DonationHub uses a **Cache-Aside** caching strategy to reduce unnecessary database queries and improve read performance.

### Caching Technologies

| Technology | Responsibility |
|---|---|
| IMemoryCache | In-memory caching |
| IDistributedCache | Distributed caching |

### Cache-Aside Pattern

The application follows this general flow:

1. Check whether the requested data exists in the cache.
2. If it exists, return the cached data.
3. If it does not exist, retrieve the data from the database.
4. Store the retrieved data in the cache.
5. Return the result.

### Cache Key Design

Cache keys include relevant request parameters, such as:

- Language.
- Search terms.
- Pagination information.
- Filtering and sorting parameters.

Including the language in the cache key is important because the same resource can have different representations in Arabic and English.

Without language-specific cache keys, a response cached in one language could incorrectly be returned to a user requesting another language.

### Cache Invalidation

Cached data must be invalidated when the underlying data changes.

Relevant write operations include:

- Campaign creation and updates.
- Category creation and updates.
- Successful donation operations.

Invalidation is important because cached list pages may contain outdated information even when the individual updated entity is refreshed.

For distributed caching, invalidation must account for the shared cache rather than relying only on the current application's local memory.

---

## Localization

DonationHub supports:

- English (`en`)
- Arabic (`ar`)

### Implementation

Localization is implemented using:

- `IStringLocalizer`
- Resource files (`.resx`)
- ASP.NET Core localization middleware
- `Accept-Language` request header

### Language Selection

The application uses the request's language information to determine the response language.

Examples:

```http
Accept-Language: en
```

```http
Accept-Language: ar
```

English is the default language when no supported language is specified.

### Localized Data

Campaign and category data support Arabic and English values through separate localized fields.

This allows the application to return content in the requested language without relying exclusively on translating static resource strings.

---

## Rate Limiting

Rate limiting protects the API from excessive requests and helps prevent abuse.

DonationHub applies different policies depending on the operation.

| Policy | Limit | Partition |
|---|---|---|
| Global | 100 requests/minute | Client IP |
| Authentication | 10 requests/minute | Client IP |
| Donations | 20 requests/minute | Authenticated User |

### Why Different Partitions?

Authentication endpoints are limited by IP because unauthenticated users do not have a reliable authenticated identity.

Donation operations are limited by user because the system needs to control how frequently each authenticated account can perform donation operations.

This prevents one user from consuming the donation endpoint's available request capacity without unnecessarily grouping unrelated authenticated users together.

Webhook endpoints are excluded from the configured rate-limiting policies where required.

---

## Concurrency and Data Consistency

One of the important challenges in donation systems is handling concurrent donations safely.

### The RaisedAmount Problem

Consider a campaign with:

```text
RaisedAmount = 100
```

Two donations are submitted concurrently:

```text
Donation A = 50
Donation B = 30
```

Both operations may read the original value before either update is saved.

If both updates calculate the new amount independently, one update could overwrite the other.

The expected result is:

```text
100 + 50 + 30 = 180
```

The system must ensure that both successful donations are counted.

### RowVersion and Optimistic Concurrency

SQL Server RowVersion is used as a concurrency token.

EF Core includes the original RowVersion value in the update condition.

If another operation updates the campaign first, the previous RowVersion becomes outdated and the second update detects a concurrency conflict.

### Retry Handling

When a concurrency conflict occurs:

1. Detect the concurrency exception.
2. Reload the latest campaign values.
3. Recalculate the raised amount.
4. Retry the update using the latest RowVersion.
5. Persist the successful operation.

This prevents a successful donation from being lost because of a concurrent update.

### Why RowVersion Instead of ExecuteUpdateAsync?

`ExecuteUpdateAsync` can perform efficient direct database updates, but it bypasses the normal EF Core change-tracking workflow.

RowVersion-based optimistic concurrency is useful when the operation needs to preserve the application's domain behavior and explicitly handle conflicting updates.

The choice depends on the operation's requirements:

| Approach | Advantages | Trade-offs |
|---|---|---|
| RowVersion | Detects conflicting updates and supports retry logic | Requires handling concurrency exceptions |
| ExecuteUpdateAsync | Efficient direct database updates | Bypasses change tracking and requires explicit concurrency handling when needed |

For donation operations, correctness is more important than simply reducing the number of database operations.

---

## Donation and Receipt Management

Donation operations must preserve data consistency and enforce the relevant business rules.

### Data Consistency

When a donation succeeds, the donation record and the campaign's raised amount must remain consistent.

Related changes should be persisted together.

### SaveChangesAsync vs Explicit Transactions

EF Core automatically wraps a single `SaveChangesAsync` call in a transaction when the database provider supports transactions.

This means that multiple database changes included in the same `SaveChangesAsync` operation are committed together or rolled back together if the operation fails.

An explicit transaction is useful when a business operation requires multiple separate database save operations or needs transaction control across multiple operations.

Using an explicit transaction unnecessarily can add complexity without providing additional consistency when one `SaveChangesAsync` call is sufficient.

### Receipt Number Uniqueness

Receipt numbers must uniquely identify donation receipts.

Application-level checks alone are not sufficient because two concurrent operations could attempt to generate the same value.

A database-level uniqueness constraint provides the final guarantee that duplicate receipt numbers cannot be persisted.

If a uniqueness conflict occurs, the operation must handle it appropriately rather than assuming the generated value is always unique.

---

## Error Handling

DonationHub uses the **Result Pattern** and **Problem Details** to provide consistent error handling.

### Result Pattern

Application operations return explicit success or failure results rather than relying on exceptions for normal business failures.

This makes application behavior easier to understand and test.

### Problem Details

The API maps application errors to appropriate HTTP responses.

Common response statuses include:

| Status Code | Meaning |
|---|---|
| 400 | Bad Request |
| 401 | Unauthorized |
| 403 | Forbidden |
| 404 | Not Found |
| 409 | Conflict |
| 422 | Unprocessable Entity |
| 429 | Too Many Requests |

This provides clients with consistent error responses.

---

## Testing

The project uses:

- **xUnit** for unit testing.
- **Moq** for mocking dependencies.
- **FluentAssertions** for readable assertions.

Tests help verify application behavior independently from infrastructure implementation details.

Important areas for testing include:

- Command and query handlers.
- Domain business rules.
- Request validation.
- Authorization and ownership rules.
- Error handling.
- Concurrency-related behavior.

Run the tests using:

```bash
dotnet test
```

---

## Design Decisions and Trade-offs

This section summarizes important architectural and implementation decisions.

### 1. Why Clean Architecture?

Clean Architecture separates business rules from frameworks, databases, and presentation concerns.

This makes the application easier to maintain, test, and extend.

The main trade-off is additional project structure and abstractions compared with a simpler layered application.

### 2. Why CQRS?

CQRS separates read operations from write operations.

This makes commands and queries easier to organize and allows each operation to have its own validation and execution logic.

The trade-off is additional handlers and request classes.

### 3. Why MediatR?

MediatR provides a clean way to dispatch commands and queries without directly coupling controllers to their handlers.

It also supports pipeline behaviors for cross-cutting concerns.

### 4. Why Repository and Unit of Work?

These abstractions separate application logic from persistence implementation.

Repositories handle data access, while Unit of Work coordinates persistence operations.

The trade-off is additional abstraction that should be justified by the application's persistence requirements.

### 5. Why Result Pattern?

The Result Pattern makes expected business failures explicit.

Instead of using exceptions for normal validation or business-rule failures, operations return structured results that can be mapped to HTTP responses.

### 6. Why TimeProvider?

Using `TimeProvider` avoids directly depending on system time.

It makes time-dependent logic easier to test because tests can control the current time.

### 7. Why Value Objects?

Value Objects represent concepts defined by their values rather than their identity.

They help encapsulate validation and domain-specific behavior.

### 8. Why RowVersion and Retry?

Concurrent donation operations may update the same campaign.

RowVersion detects stale updates, while retry handling allows an operation to recalculate its changes using the latest database state.

This prevents lost updates to `RaisedAmount`.

### 9. Why Not Use ExecuteUpdateAsync for Everything?

`ExecuteUpdateAsync` is useful for efficient direct database updates, but it bypasses EF Core change tracking.

When an operation requires domain behavior and explicit optimistic concurrency handling, RowVersion-based updates can provide a clearer approach.

### 10. Why Use a Single SaveChangesAsync?

When all related changes can be tracked and persisted in one `SaveChangesAsync` call, EF Core provides transactional behavior for that call.

An explicit transaction is more appropriate when the operation requires multiple separate saves or additional transaction control.

### 11. Why Enforce ReceiptNumber Uniqueness in the Database?

Application-level validation cannot guarantee uniqueness under concurrent requests.

A database uniqueness constraint ensures that duplicate receipt numbers cannot be stored, even when multiple operations execute simultaneously.

### 12. Why Return 404 Instead of 403 for Another User's Resource?

Returning 404 can prevent revealing the existence of resources that the current user is not allowed to access.

This is particularly useful for user-owned resources.

### 13. Why Is Role Authorization Not Enough?

A role determines what category of operations a user can perform.

It does not necessarily determine which specific resource the user can modify.

Ownership checks are therefore required in addition to role-based authorization.

### 14. Why Include Language in Cache Keys?

The same resource may have different localized representations.

Including the language in the cache key prevents returning cached content in the wrong language.

### 15. Why Invalidate Cached Lists?

Updating an entity can affect multiple cached lists and filtered results.

Invalidating relevant cached data prevents stale information from being returned after successful write operations.

### 16. Why Use IDistributedCache?

In-memory caching is local to one application instance.

Distributed caching allows multiple instances to share cached data, which is important when an application is deployed across multiple servers.

### 17. Why Rate Limit Donations by User?

Donation requests are associated with authenticated users.

Partitioning by user helps prevent one account from consuming the donation request allowance of other users.

### 18. Why Rate Limit Authentication by IP?

Authentication requests can occur before a user is authenticated.

The client IP provides a partition key that can be used to limit repeated login and registration attempts.

### 19. Why Is CORS Not a Security Boundary?

CORS is a browser-enforced mechanism that controls whether browser-based JavaScript can access responses from another origin.

It does not prevent direct HTTP requests from tools, scripts, or other servers.

Therefore, CORS does not replace authentication, authorization, input validation, or rate limiting.

---

## Security Considerations

The application applies several security practices:

- JWT authentication.
- Refresh token management.
- Role-based authorization.
- Resource ownership checks.
- Strongly typed configuration options.
- Secret management through environment variables or User Secrets.
- Request validation using FluentValidation.
- Rate limiting.
- Restricted CORS configuration.
- Database-level constraints for data integrity.

### CORS Configuration

CORS is configured through named policies and explicit allowed origins.

The application avoids unrestricted wildcard origins, especially when credentials are involved.

CORS should be treated as a browser access-control mechanism, not as a replacement for server-side security.

---

## License

This project is developed as part of the Tawjeh .NET Level 2 learning program.
