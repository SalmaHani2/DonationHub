
# DonationHub

A RESTful Donation Management Platform built with **ASP.NET Core Web API and .NET 10**, following **Clean Architecture**, **Domain-Driven Design (DDD)**, and **CQRS** principles.

DonationHub provides a structured backend for managing donation campaigns, organizing categories, handling user authentication, processing donations, and generating donation receipts.

The project focuses on maintainability, separation of concerns, security, testability, data consistency, and reliable business logic through modern .NET development practices.

---

## Table of Contents

- [Features](#features)
- [Architecture Layers](#architecture-layers)
- [Technologies Used](#technologies-used)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Database Setup](#database-setup)
- [Default Admin Account](#default-admin-account)
- [JWT Configuration](#jwt-configuration)
- [Authentication and Authorization](#authentication-and-authorization)
- [API Endpoints](#api-endpoints)
- [Development Practices](#development-practices)
- [Caching Strategy](#caching-strategy)
- [Localization](#localization)
- [Rate Limiting](#rate-limiting)
- [Concurrency and Data Consistency](#concurrency-and-data-consistency)
- [Donation and Receipt Management](#donation-and-receipt-management)
- [Unit Testing](#unit-testing)
- [Error Handling](#error-handling)
- [Design Decisions and Trade-offs](#design-decisions-and-trade-offs)
- [Security Considerations](#security-considerations)
- [License](#license)

---

## Features

- RESTful API built with ASP.NET Core 10.
- Clean Architecture and Domain-Driven Design.
- CQRS using MediatR.
- JWT authentication and refresh token rotation.
- Role-based authorization and resource ownership validation.
- Campaign and category management.
- Donation processing and campaign raised amount tracking.
- Optimistic concurrency using SQL Server RowVersion.
- Concurrent donation handling with retry logic.
- Unique receipt number generation using SQL Server Sequence.
- Dynamic PDF receipt generation using QuestPDF.
- Distributed caching using IDistributedCache.
- In-memory caching using IMemoryCache.
- English and Arabic localization.
- Configurable rate limiting policies.
- URL-based API versioning.
- FluentValidation with MediatR pipeline behaviors.
- Result Pattern and centralized ProblemDetails error handling.
- Soft Delete and EF Core global query filters.
- Unit testing using xUnit, Moq, and FluentAssertions.

---

## Architecture Layers

DonationHub follows Clean Architecture, organizing the application into independent layers with clearly defined responsibilities.

| Layer | Responsibility |
|---|---|
| Domain | Contains entities, value objects, enums, and business rules. |
| Application | Contains application logic, CQRS requests, handlers, abstractions, and validation. |
| Infrastructure | Implements persistence, repositories, Identity, caching, and external concerns. |
| API | Exposes RESTful endpoints and handles HTTP requests and responses. |
| UnitTests | Tests domain behavior and application logic. |

### Dependency Direction

The architecture follows the Dependency Rule:

- Domain is independent of other layers.
- Application depends on Domain.
- Infrastructure implements abstractions defined by Application.
- API acts as the entry point and composition root.

This keeps business logic independent of infrastructure and presentation concerns.

### Vertical Slice Architecture

Features are organized around their functionality rather than grouping all code by technical type.

Each feature contains the operations and related components needed to implement its use case.

This improves feature discoverability, maintainability, and separation of concerns.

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
| Caching | IMemoryCache & IDistributedCache |
| Localization | ASP.NET Core Localization |
| API Versioning | Asp.Versioning |
| PDF Generation | QuestPDF |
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

The project uses ASP.NET Core User Secrets to store sensitive configuration values outside the source code.

Navigate to the API project directory:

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

Configure JWT settings:

```bash
dotnet user-secrets set "Jwt:Secret" "YOUR_LONG_RANDOM_SECRET_KEY"
dotnet user-secrets set "Jwt:Issuer" "DonationHub"
dotnet user-secrets set "Jwt:Audience" "DonationHub"
dotnet user-secrets set "Jwt:AccessTokenExpirationMinutes" "15"
```

Configure the default administrator credentials:

```bash
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com"
dotnet user-secrets set "SeedAdmin:Password" "YOUR_STRONG_PASSWORD"
```

Configure other required settings according to the application's option classes.

**Important:** Never commit passwords, database credentials, or JWT signing keys to source control.

### 3. Apply Database Migrations

From the solution directory:

```bash
dotnet ef database update --project path/to/DonationHub.Infrastructure.csproj --startup-project path/to/DonationHub.Api.csproj
```

This applies the existing Entity Framework Core migrations and creates or updates the database schema.

### 4. Build the Project

```bash
dotnet build
```

### 5. Run the API

```bash
dotnet run --project path/to/DonationHub.Api.csproj
```

### 6. Explore the API

Once the application is running, access Scalar:

```text
/scalar/v1
```

Scalar provides an interactive interface for exploring and testing the available API endpoints.

---

## Configuration

DonationHub uses strongly typed configuration options to manage application settings.

Sensitive values should be provided through User Secrets during local development or environment variables in production.

### Main Configuration Sections

| Configuration | Purpose |
|---|---|
| ConnectionStrings | Database connection settings. |
| Jwt | JWT authentication and token settings. |
| SeedAdmin | Default administrator credentials. |
| DonationOptions | Donation-related configuration values. |
| CacheOptions | Cache configuration and expiration settings. |
| RateLimitOptions | Rate limiting policies and limits. |
| CorsOptions | Allowed origins and CORS policies. |

### Configuration Validation

The application validates important configuration options during startup using `ValidateOnStart`.

This helps identify missing or invalid configuration values before processing requests.

---

## Database Setup

Entity Framework Core is used as the ORM for SQL Server.

The application uses:

- Code-First Migrations.
- Fluent API configurations.
- Repository Pattern.
- Unit of Work.
- Global Query Filters where appropriate.
- SQL Server RowVersion for optimistic concurrency.
- SQL Server Sequence for receipt number generation.

Database schema changes are managed through EF Core migrations.

---

## Default Admin Account

DonationHub supports creating a default administrator account during application initialization.

### Configure Admin Credentials

Provide the default administrator credentials through User Secrets:

```bash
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

After successful initialization, authenticate through:

```http
POST /api/v1/auth/login
```

**Security Note:** The default administrator password must be stored securely and should never be committed to the repository.

---

## JWT Configuration

DonationHub uses JSON Web Tokens (JWT) for securing authenticated API requests.

### Required Settings

| Setting | Description |
|---|---|
| Secret | Secret signing key used to sign and validate tokens. |
| Issuer | Identifies the token issuer. |
| Audience | Identifies the intended token recipient. |
| AccessTokenExpirationMinutes | Defines the access token lifetime. |

### Configure JWT Using User Secrets

```bash
dotnet user-secrets set "Jwt:Secret" "YOUR_LONG_RANDOM_SECRET_KEY"
dotnet user-secrets set "Jwt:Issuer" "DonationHub"
dotnet user-secrets set "Jwt:Audience" "DonationHub"
dotnet user-secrets set "Jwt:AccessTokenExpirationMinutes" "15"
```

### Token Management

The authentication system supports:

- Access token generation.
- Refresh token generation.
- Refresh token rotation.
- Token validation.
- Authenticated user identification.
- Logout functionality.

Access tokens have a configured lifetime of 15 minutes, while refresh tokens have a lifetime of 7 days.

Refresh token rotation replaces the previously issued refresh token with a new one.

---

## Authentication and Authorization

DonationHub uses ASP.NET Core Identity and JWT to secure API access.

### User Roles

The application defines three main roles:

- **Admin:** Administrative access.
- **CampaignManager:** Campaign management permissions.
- **Donor:** Donation-related permissions.

### Role-Based Authorization

Role-based authorization determines whether a user has permission to perform a particular category of operation.

However, having the required role does not automatically grant access to every resource.

### Resource Ownership Authorization

For ownership-restricted operations, DonationHub checks whether the authenticated user owns the requested resource.

For example, a CampaignManager should not be allowed to update another manager's campaign simply because both users share the same role.

The authorization process considers:

1. Whether the user is authenticated.
2. Whether the user has the required role.
3. Whether the user owns the requested resource.

This provides an additional authorization layer beyond role checks.

### Why Return 404 Instead of 403?

For ownership-restricted resources, DonationHub uses 404 Not Found when the requested resource is not accessible to the current user.

This avoids revealing whether another user's resource exists.

Returning 403 Forbidden can reveal that a resource exists even though the current user cannot access it.

A 403 response remains appropriate when the application intentionally exposes the resource's existence but denies the requested operation.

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
| GET | `/campaigns/mine` | Get campaigns owned by the current user. |
| GET | `/campaigns/success-stories` | Get successful campaigns. |
| GET | `/campaigns/{id}` | Get campaign details. |
| POST | `/campaigns` | Create a campaign. |
| PUT | `/campaigns/{id}` | Update a campaign. |
| DELETE | `/campaigns/{id}` | Delete a campaign. |

### Donations

Donation operations support:

- Creating donations.
- Updating campaign raised amounts.
- Handling concurrent donation requests.
- Generating unique receipt numbers.
- Maintaining donation and campaign consistency.
- Generating donation receipts.

Refer to Scalar API documentation for the exact donation routes and request contracts.

---

## Development Practices

### Clean Architecture

Separates the application into independent layers with clear responsibilities and dependency rules.

### Vertical Slices

Organizes application features around their functionality rather than grouping all code by technical type.

### CQRS

Separates operations that modify application state from operations that retrieve information.

- Commands represent operations that change application state.
- Queries represent operations that retrieve information without modifying application state.

MediatR dispatches commands and queries to their corresponding handlers.

### Repository Pattern & Unit of Work

Manages persistence operations through repository abstractions and a Unit of Work.

This provides a consistent approach to data access and transaction management.

### Rich Domain Model

Keeps business rules and domain behavior inside domain entities rather than placing all business logic in application handlers.

### Value Objects

Uses value objects such as Money to represent domain concepts and encapsulate their validation and behavior.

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

## Caching Strategy

DonationHub uses a cache-aside strategy to improve the performance of frequently accessed read operations.

The caching implementation uses:

- **IMemoryCache:** In-process caching.
- **IDistributedCache:** Shared caching abstraction for distributed environments.

### Cache-Aside Pattern

The cache-aside workflow works as follows:

1. Check whether the requested data exists in the cache.
2. If it exists, return the cached value.
3. Otherwise, retrieve the data from the database.
4. Store the retrieved result in the cache.
5. Return the result to the client.

### Why Use IDistributedCache?

IMemoryCache stores cached data inside the memory of a single application instance.

When multiple application instances are running, each instance maintains its own memory cache.

IDistributedCache provides a shared caching abstraction, allowing multiple application instances to access the same cached entries.

This makes distributed caching more appropriate for applications running across multiple instances.

### Why Include Language in Cache Keys?

DonationHub supports both English and Arabic localization.

The same campaign or category can return different data depending on the requested language.

For example:

- English campaign response.
- Arabic campaign response.

If language is not included in the cache key, an English response could be returned to a user requesting Arabic.

Therefore, the requested language is included in the cache key.

Cache keys also account for relevant query parameters such as:

- Pagination.
- Search terms.
- Filters.
- Sorting options.
- Requested language.

This prevents different requests from accidentally sharing incompatible cached responses.

### Cache Invalidation

Cached data must be invalidated when the underlying database data changes.

DonationHub invalidates related cache entries after successful write operations, including:

- Campaign creation.
- Campaign updates.
- Campaign deletion.
- Category changes.
- Successful donation operations that affect campaign totals.

For example, when a donation succeeds, cached campaign lists may contain an outdated RaisedAmount.

Invalidating the related entries ensures that subsequent requests retrieve updated information.

**Important:** Cache invalidation should happen after the database operation succeeds, not before it.

This prevents unsuccessful operations from unnecessarily invalidating valid cached data.

---

## Localization

DonationHub supports:

- English (`en`).
- Arabic (`ar`).

Localization is implemented using ASP.NET Core localization services, `IStringLocalizer`, and `.resx` resource files.

### Language Selection

The application uses the `Accept-Language` HTTP header to determine the requested language.

English is the default language when no supported language is specified.

### Localized Content

Localization supports:

- Application messages.
- Validation messages.
- Business error messages.
- Campaign content.
- Category content.

Campaign and category data support language-specific fields through their corresponding Arabic and English columns.

This allows the API to return localized content without duplicating business logic.

---

## Rate Limiting

DonationHub uses ASP.NET Core Rate Limiting middleware to control request frequency and reduce abuse.

### Rate Limiting Policies

| Policy | Limit | Partitioning |
|---|---|---|
| Global | 100 requests/minute | IP address |
| Authentication | 10 requests/minute | IP address |
| Donations | 20 requests/minute | Authenticated user |

Webhook endpoints are excluded from normal rate limiting policies where required.

### Why Different Partitioning Strategies?

**Authentication: Per IP Address**

Authentication endpoints such as login and registration are vulnerable to automated abuse and repeated credential attempts.

Partitioning by IP address helps limit excessive requests originating from the same network address.

It also works for unauthenticated users because an identity is not required to determine the partition.

**Donations: Per User**

Donation operations are associated with authenticated users.

Partitioning by user ID allows the application to control how frequently an individual account can submit donation requests.

This is more appropriate than relying exclusively on IP addresses because multiple users may share the same public IP address.

It also helps prevent a single authenticated account from generating excessive donation requests across different network addresses.

### Why Use Both?

- IP-based limits help control unauthenticated traffic and network-level abuse.
- User-based limits help control excessive activity associated with individual accounts.

Rate limiting is an additional protective layer, not a replacement for authentication, authorization, or business validation.

---

## Concurrency and Data Consistency

Concurrency control is important in donation systems because multiple users may interact with the same campaign simultaneously.

DonationHub uses SQL Server RowVersion to detect conflicting modifications.

### How RowVersion Works

When an entity is retrieved, EF Core tracks its original RowVersion.

During an update, EF Core includes that value in the SQL update condition.

Conceptually:

```sql
UPDATE Campaigns
SET RaisedAmount = @newAmount
WHERE Id = @id
AND RowVersion = @originalRowVersion;
```

If another request modifies the same record first, SQL Server generates a new RowVersion.

The original update no longer matches the database row, and EF Core reports a DbUpdateConcurrencyException.

The application can then handle the conflict instead of silently overwriting another request's changes.

### Handling Concurrent Donations

Consider a campaign with:

```text
RaisedAmount = 100
```

Two donors submit donations simultaneously:

```text
Donor A = 50
Donor B = 30
```

Both requests might initially read the same campaign amount.

Without concurrency protection:

```text
Request A: 100 + 50 = 150
Request B: 100 + 30 = 130
```

The final value could become 130, losing the first donation's update.

The correct result should be:

```text
100 + 50 + 30 = 180
```

DonationHub uses RowVersion-based optimistic concurrency with retry handling.

The workflow is:

1. Retrieve the campaign and its current RowVersion.
2. Calculate the new RaisedAmount.
3. Attempt to persist the donation and campaign update.
4. If a concurrency conflict occurs, reload the latest campaign values.
5. Recalculate the new RaisedAmount using the latest database value.
6. Retry the operation within a bounded retry policy.
7. Return a concurrency failure if the operation cannot succeed after the allowed attempts.

The retry must preserve the identity of the original donation and receipt number.

It must not create another donation or add the same donation amount more than once.

### RowVersion + Retry vs ExecuteUpdateAsync

An alternative is to use EF Core ExecuteUpdateAsync for atomic database-side increments.

Example:

```csharp
await context.Campaigns
    .Where(c => c.Id == campaignId)
    .ExecuteUpdateAsync(setters =>
        setters.SetProperty(
            c => c.RaisedAmount,
            c => c.RaisedAmount + donationAmount));
```

| Approach | Advantages | Trade-offs |
|---|---|---|
| RowVersion + Retry | Preserves optimistic concurrency and entity-based domain behavior. | Requires conflict handling, reloading, and retry logic. |
| ExecuteUpdateAsync | Performs atomic database-side updates with fewer round trips. | Bypasses normal change tracking and entity behavior. |

DonationHub uses RowVersion with retry handling because the campaign update is part of a domain operation involving business rules and related persistence changes.

ExecuteUpdateAsync can be a better choice for simple atomic database updates where bypassing entity tracking and domain methods is acceptable.

Neither approach is universally better; the decision depends on consistency requirements and business logic.

---

## Donation and Receipt Management

### Donation Processing

The donation workflow coordinates the creation of a donation and the update of its associated campaign.

The operation must preserve the relationship between:

- The donation record.
- The campaign receiving the donation.
- The campaign's RaisedAmount.
- The generated receipt number.

A successful donation must be reflected accurately in the campaign total.

### Transaction Management

EF Core automatically uses a database transaction for a single SaveChangesAsync operation when the database provider supports transactions.

This means multiple changes tracked by the same DbContext can be persisted atomically.

For example, a donation operation may require:

1. Inserting a Donation record.
2. Updating the Campaign RaisedAmount.

When both changes are persisted through one SaveChangesAsync operation, EF Core ensures that they succeed or fail together.

### When Is an Explicit Transaction Needed?

An explicit transaction is appropriate when multiple database operations must form one atomic unit and cannot be handled by a single SaveChangesAsync call.

Examples include:

- Multiple SaveChangesAsync operations that must succeed or fail together.
- Several database operations that must maintain a shared consistency boundary.
- Workflows requiring explicit transaction isolation or transaction boundaries.

For ordinary changes tracked within one DbContext and persisted through one SaveChangesAsync, the implicit transaction is generally sufficient.

### Receipt Number Generation

DonationHub uses a SQL Server Sequence to generate receipt numbers.

A receipt number may follow a format similar to:

```text
DN-2026-000042
```

The generated number consists of:

- A receipt prefix.
- The relevant year.
- A sequential numeric identifier.

### Why Use SQL Server Sequence?

Generating receipt numbers in application memory using the current maximum database value is unsafe under concurrent requests.

Two requests could read the same maximum number and generate the same next value.

A SQL Server Sequence generates identifiers at the database level and supports concurrent requests without relying on application-side synchronization.

### How Is Uniqueness Guaranteed?

DonationHub uses two complementary mechanisms:

1. SQL Server Sequence generates sequential values.
2. A unique database index on ReceiptNumber prevents duplicate receipt numbers from being persisted.

The database constraint is the final guarantee of uniqueness.

Application-level checks alone are insufficient because two requests can pass the same check before either request saves its record.

SQL Server Sequences may produce gaps when transactions fail or allocated values are not committed. This is expected and does not affect uniqueness.

### PDF Receipt Generation

QuestPDF can be used to generate dynamic PDF receipts from persisted donation information.

A generated receipt can contain:

- Receipt number.
- Donor information.
- Campaign information.
- Donation amount.
- Donation date.
- Receipt details.

Receipt data should be obtained from the persisted donation record rather than trusting values supplied by the client.

PDF generation is a document-generation concern and should remain separate from the core domain rules responsible for donation validity and receipt identity.

---

## Unit Testing

The project includes a dedicated unit testing project:

```text
DonationHub.UnitTests
```

Tests follow the Arrange – Act – Assert (AAA) pattern.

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

From the solution directory:

```bash
dotnet test
```

This builds the test projects and executes the available automated tests.

---

## Error Handling

DonationHub uses a unified error-handling strategy combining the Result Pattern, centralized exception handling, and RFC 9457 ProblemDetails.

### Expected Failures

Expected application and business failures are represented using Result and Result<T>.

Examples include:

```text
Campaign.NotFound
Category.NotFound
Campaign.GoalBelowRaised
Campaign.ConcurrencyConflict
Validation.Failed
```

These failures are mapped to appropriate HTTP status codes based on their ErrorType.

### ValidationBehavior

FluentValidation is integrated with MediatR through a custom ValidationBehavior.

The behavior:

1. Runs registered validators before the request handler.
2. Collects validation failures.
3. Stops execution if validation fails.
4. Returns a validation failure containing field-level errors.
5. Allows the handler to execute only when validation succeeds.

### Global Exception Handling

The application uses IExceptionHandler to handle unexpected exceptions.

Unexpected exceptions are logged internally and returned to clients as generic HTTP 500 ProblemDetails responses without exposing internal exception messages or stack traces.

### Standardized Error Responses

Error responses include:

- HTTP status.
- Error code.
- Trace identifier.
- Field-level errors when applicable.

This provides consistent error handling across the API.

---

## Design Decisions and Trade-offs

This section explains the reasoning behind important architectural and implementation decisions made in DonationHub.

### 1. Why Do Read Operations Use AsNoTracking()?

DonationHub uses Entity Framework Core queries with AsNoTracking() for read-only operations.

This decision was made because:

- Read operations do not need to modify retrieved entities.
- AsNoTracking() prevents EF Core from tracking entities that will not be updated.
- It reduces change-tracking overhead and can improve query performance.
- It makes the intention of read-only operations explicit.
- It avoids unnecessary tracking when retrieving data for DTO projections.

Write operations use the Repository and Unit of Work abstractions to manage entity modifications and persistence.

### 2. Why Use Result Pattern Instead of Exceptions?

The Result Pattern is used to handle expected business and validation failures.

This decision was made because:

- Business failures are expected outcomes of application operations, not exceptional situations.
- Result and Result<T> explicitly represent success or failure.
- Centralized error codes make error handling consistent.
- Errors can be mapped to appropriate HTTP status codes.
- Exceptions remain reserved for unexpected failures.

For example, a campaign that does not exist should return a Campaign.NotFound failure rather than throwing an exception.

### 3. Why Use Clean Architecture?

Clean Architecture separates the application into independent layers with clear responsibilities.

This provides:

- Separation of concerns.
- Better maintainability and testability.
- Reduced coupling between business logic and infrastructure.
- The ability to change infrastructure implementations without changing domain rules.

### 4. Why Use TimeProvider?

TimeProvider is used instead of directly depending on the system clock.

This makes time-dependent business rules easier to test because tests can provide a controlled time rather than relying on the actual current date.

It also makes tests deterministic by allowing time to be fixed or advanced when testing expiration dates and other time-dependent behavior.

### 5. Why Use Value Objects?

Value Objects represent domain concepts such as Money.

They encapsulate validation and business rules, prevent invalid values from entering the domain, and compare values based on their contents rather than object identity.

For example, the Money value object ensures that monetary values follow the defined domain constraints.

### 6. Why Separate Commands and Queries?

DonationHub follows CQRS to separate operations that change application state from operations that retrieve information.

A Command represents an intention to perform an action, such as creating or updating a campaign.

A Query retrieves information without modifying application state.

This separation makes responsibilities clearer, simplifies testing, and helps organize application features.

### 7. How Does MediatR Pipeline Work?

MediatR provides a request-response mechanism that dispatches commands and queries to their respective handlers.

Pipeline Behaviors allow cross-cutting concerns to run before and after handlers without duplicating logic.

For example, the ValidationBehavior runs registered FluentValidation validators before the handler.

When validation fails, the behavior returns a failure result immediately, preventing the handler from executing.

When multiple behaviors are registered, their execution order depends on their registration order and nesting.

### 8. Why Use Optimistic Concurrency with RowVersion?

DonationHub uses SQL Server RowVersion to detect concurrent modifications.

When an entity is retrieved, its current RowVersion is used as the original concurrency value.

During an update, EF Core includes that value in the update condition.

If another request modifies the same record first, the RowVersion changes, and the original update affects no matching row.

EF Core then reports a concurrency conflict, allowing the application to handle it instead of silently overwriting another user's changes.

Optimistic concurrency is suitable when conflicting updates are relatively uncommon.

### 9. Why Use RowVersion with Retry Instead of ExecuteUpdateAsync?

ExecuteUpdateAsync is useful for simple atomic database-side updates.

However, it bypasses normal EF Core change tracking and does not automatically execute domain entity methods.

RowVersion with retry fits workflows where domain invariants and multiple related changes must be preserved.

The trade-off is additional retry and concurrency-conflict handling.

The appropriate approach depends on whether the operation is a simple database increment or a larger domain operation.

### 10. When Is One SaveChangesAsync Enough?

EF Core automatically wraps a single SaveChangesAsync operation in a transaction when supported by the database provider.

This ensures that all tracked changes in that save operation succeed or fail together.

Using an explicit transaction for a single SaveChangesAsync operation generally adds unnecessary complexity.

Explicit transactions are more appropriate when several separate database operations must share one atomic boundary.

### 11. Why Use SQL Server Sequence for Receipt Numbers?

Application-side generation based on the maximum existing receipt number is vulnerable to race conditions.

Two concurrent requests could calculate the same next value.

A SQL Server Sequence provides database-level sequential number generation.

A unique index on ReceiptNumber provides an additional database constraint to guarantee that duplicate receipt numbers cannot be persisted.

### 12. Why Return 404 Instead of 403 for Another User's Resource?

Returning 404 can prevent unauthorized users from discovering whether another user's resource exists.

For ownership-restricted resources, this avoids exposing unnecessary information about another user's data.

A 403 response is appropriate when the application intentionally reveals that the resource exists but denies access.

### 13. Why Is Role Authorization Not Enough?

A role identifies the general permissions assigned to a user.

It does not establish ownership of an individual resource.

For example, two users can both have the CampaignManager role while owning different campaigns.

Therefore, updating a campaign requires checking both the user's role and ownership of the requested campaign.

This prevents one campaign manager from modifying another manager's campaign.

### 14. Why Include Language in Cache Keys?

The same resource can return different representations depending on the requested language.

If language is omitted from the cache key, one user's localized response may be returned to another user requesting a different language.

Including language ensures that cached responses remain consistent with the requested localization.

### 15. Why Invalidate Cached Lists After Write Operations?

Cached campaign lists may contain outdated information after a campaign update or successful donation.

DonationHub invalidates related cache entries after successful operations that change the underlying data.

This prevents users from continuing to receive stale campaign information.

With IDistributedCache, invalidation must be handled explicitly because distributed cached entries are not automatically synchronized with database changes.

### 16. Why Use Different Rate Limiting Partition Keys?

Different operations have different abuse scenarios.

Authentication endpoints use IP-based partitioning because they must protect unauthenticated requests.

Donation endpoints use user-based partitioning because donations are associated with authenticated accounts.

This allows the system to limit excessive activity from individual accounts without treating multiple users sharing one IP address as the same donor.

### 17. Why Is CORS Not a Replacement for API Security?

CORS controls whether browser-based JavaScript from a particular origin is allowed to access a server's responses.

It is a browser security mechanism, not an authentication or authorization mechanism.

Non-browser clients such as curl, Postman, and other backend services are not restricted by browser CORS enforcement.

Therefore, allowing or denying an origin does not establish whether a request is authenticated or authorized.

DonationHub uses JWT authentication, role authorization, and resource ownership checks to protect API resources.

CORS is configured separately to control which browser origins are permitted to access the API.

The application avoids combining unrestricted origins with credentialed requests.

### 18. Why Use Dependency Injection?

Dependency Injection reduces direct coupling between classes.

Application components depend on abstractions rather than concrete infrastructure implementations.

This improves testability, supports independent implementations, and makes application dependencies explicit.

### 19. Why Use FluentValidation?

FluentValidation keeps request validation separate from business logic.

It allows validation rules to be organized into dedicated validators and executed through the MediatR pipeline.

This avoids duplicating validation logic across handlers and makes invalid requests fail before executing the use case.

### 20. Why Use Centralized Exception Handling?

Centralized exception handling provides consistent responses for unexpected failures.

Instead of handling every unexpected exception independently in each controller, IExceptionHandler processes them centrally.

This reduces duplicated error-handling code and prevents internal implementation details from leaking into API responses.

### 21. Why Use Soft Delete?

Soft Delete preserves historical records instead of permanently removing them.

This is particularly useful in donation management systems, where campaign and donation history may be important for auditing and reporting.

Global query filters help ensure that logically deleted records are excluded from normal queries.

### 22. Why Pin Dependency Versions?

Explicit dependency versions help maintain a predictable development and testing environment.

DonationHub pins MediatR to 12.5.0 and FluentAssertions to 7.0.0 to avoid unexpected changes caused by automatic dependency upgrades.

This also helps maintain compatibility with the APIs and behavior expected by the implementation.

### 23. What Happens When a Request Is Cancelled?

ASP.NET Core provides CancellationToken to represent a request to cancel an operation.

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
- Resource ownership checks.
- Rate limiting for excessive requests.
- CORS configuration for browser-origin access control.
- Secure configuration through User Secrets and environment variables.
- Protected administrator credentials.
- Centralized error handling that avoids exposing internal implementation details.
- Database constraints to protect data integrity.

Sensitive configuration values must never be committed to source control.

---

## License

This project was developed as part of the **Tawjeh .NET Level 2 Training Program**.
