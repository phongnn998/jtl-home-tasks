# Approved Pre-Implementation Plan

## Status

This file preserves the approved plan as it existed before implementation.
It is a historical planning artifact, not a description of the repository's
current status.

The planned work has since been implemented and verified where documented in
`review.md`. Future-tense instructions below are retained intentionally to show
the original engineering plan and judgment.

## Goal

Build a small .NET 8 modular-monolith service using FastEndpoints, DDD, CQRS,
and in-memory repositories backed by thread-safe collections. Keep the
solution small, clear, and proportionate to a 2-4 hour interview assignment.

## Final API Contract

| Operation | Success | Failure |
|---|---|---|
| `POST /users` | `201 Created` | `400` for an invalid username; `409` for a duplicate username |
| `GET /users/{id}` | `200 OK` when the user exists | `400` for an invalid GUID; `404` when the user does not exist |
| `POST /work-items` | `201 Created` | `400` for invalid input; `404` when the assignee user does not exist |
| `GET /work-items?assigneeId={id}` | `200 OK` with matching work items; `200 OK` with `[]` when none match, including an unknown user ID | `400` when `assigneeId` is missing or invalid |

The WorkItems list query does not verify user existence.

### `POST /users`

Request:

```json
{
  "username": "alex"
}
```

`201 Created` response:

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "username": "alex"
}
```

### `GET /users/{id}`

`200 OK` response:

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "username": "alex"
}
```

### `POST /work-items`

Request:

```json
{
  "name": "Prepare release",
  "assigneeId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

`201 Created` response:

```json
{
  "id": "2edff0ea-cf5e-4d7a-bb0a-6bc2ed65f8d2",
  "name": "Prepare release",
  "assigneeId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

### `GET /work-items?assigneeId={id}`

`200 OK` response with matches:

```json
[
  {
    "id": "2edff0ea-cf5e-4d7a-bb0a-6bc2ed65f8d2",
    "name": "Prepare release",
    "assigneeId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
  }
]
```

`200 OK` without matches:

```json
[]
```

Error bodies may use FastEndpoints' standard validation/problem responses.
The implemented invalid-GUID paths were verified through integration tests and
startup HTTP checks recorded in `review.md`.

## Architecture

### Project structure

```text
src/
  Task.Api/
  Task.Users/
  Task.Users.Contracts/
  Task.WorkItems/
  Task.Cqrs/

tests/
  Task.Tests/
```

Each module contains:

```text
Domain/
Application/
Infrastructure/
Endpoints/
```

Domain, Application, and Infrastructure remain folders rather than separate
projects.

### Dependencies

```text
Task.Api
  -> Task.Users
  -> Task.WorkItems

Task.Users
  -> Task.Users.Contracts
  -> Task.Cqrs

Task.WorkItems
  -> Task.Users.Contracts
  -> Task.Cqrs
```

`Task.WorkItems` must not reference `Task.Users`.

### Module boundaries

`Task.Users` owns:

- `User`
- Username rules and case-insensitive uniqueness
- User write repository and read store
- User endpoints
- Implementation of the public Users contract

`Task.WorkItems` owns:

- `WorkItem`
- Work-item name rules
- Work-item write repository and read store
- Work-item endpoints
- Assignee validation through the Users contract

The Users public contract is:

```csharp
public interface IUserLookup
{
    Task<bool> ExistsAsync(
        Guid userId,
        CancellationToken cancellationToken);
}
```

The contract uses `Guid` so `User` and the internal `UserId` domain type do not
leak into WorkItems.

`Task.Cqrs` contains only:

- `IQuery<TResponse>`
- `IQueryHandler<TQuery, TResponse>`

It is not a SharedKernel and should not accumulate unrelated abstractions.

## CQRS

Commands use the FastEndpoints command bus:

```text
Endpoint
  -> FastEndpoints command bus
  -> command handler
  -> domain/write repository
```

Queries use directly injected, custom query handlers:

```text
Endpoint
  -> IQueryHandler<TQuery, TResponse>
  -> read store
  -> DTO
```

Query contracts:

```csharp
public interface IQuery<TResponse>
{
}

public interface IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<TResponse> HandleAsync(
        TQuery query,
        CancellationToken cancellationToken);
}
```

Module-owned read-store interfaces are:

- `IUserReadStore`
- `IWorkItemReadStore`

Query handlers depend only on read stores and return DTOs. They do not use write
repositories or load domain aggregates.

## Domain rules and assumptions

### Username

- Required after trimming.
- Maximum 200 characters.
- Case-insensitive uniqueness.
- No artificial character-set restriction.

### Work-item name

- Required after trimming.
- Maximum 200 characters.

The 200-character limits are explicit design assumptions because the assignment
does not specify maximum lengths.

No work-item status or lifecycle is included.

## Persistence

- Implement in-memory repositories with thread-safe collections such as
  `ConcurrentDictionary`.
- Do not add a database provider package.
- Keep write and read access behind module-owned interfaces.
- Preserve state across requests within an application host.
- Isolate state between integration-test hosts.
- Handle case-insensitive username uniqueness atomically.

Implementation outcome: both modules use singleton-backed, thread-safe
process-local collections. Case-insensitive username uniqueness and concurrent
duplicate protection were verified. This persistence is not durable and loses
state when the application process restarts.

## Error handling

- Expected business failures use small, explicit application results.
- Duplicate username maps to `409`.
- Missing user or assignee maps to `404`.
- Invalid input maps to `400`.
- Do not use exceptions for normal business outcomes.
- Do not introduce a large result framework.

## Visibility and endpoint discovery

- Users endpoints belong to `Task.Users`.
- WorkItems endpoints belong to `Task.WorkItems`.
- Endpoint classes may be public if FastEndpoints discovery requires it.
- Domain, application, repository, read-store, and infrastructure
  implementations remain internal where practical.
- Use `InternalsVisibleTo` only where focused tests genuinely require it;
  otherwise test behavior through public endpoints.
- Integration tests should verify endpoint discovery.

Implementation outcome: endpoint classes are public, discovery explicitly
scans the Users and WorkItems assemblies, and integration/startup checks
verified all four routes.

## Implementation sequence

1. Create projects, references, API DTOs, and minimal query contracts.
2. Implement Users domain rules, stores, handlers, endpoints, and contract.
3. Implement WorkItems domain rules, stores, handlers, and endpoints.
4. Implement exact validation and HTTP result mappings.
5. Add focused domain and handler tests.
6. Add integration tests for discovery, contracts, and the complete flow.
7. Add README and `.http` examples.
8. Build, test, and review dependencies and endpoint behavior.

## Test priorities

1. Domain tests for trimming, required values, lengths, and uniqueness.
2. Handler tests for command results and read-store-based query behavior.
3. Integration tests for all four HTTP contracts and endpoint discovery.

Architecture tests remain optional. The planned domain, handler, repository,
concurrency, integration, response-shape, and state-isolation coverage was
implemented. The full suite passed 46/46 tests as recorded in `review.md`.

## Time box

| Time | Focus |
|---|---|
| 0:00-0:20 | Projects, references, contracts, and routes |
| 0:20-0:55 | Users module |
| 0:55-1:35 | WorkItems module |
| 1:35-2:10 | Validation and HTTP behavior |
| 2:10-2:45 | Domain, handler, and integration tests |
| 2:45-3:25 | README, `.http` examples, and AI journey |
| 3:25-4:00 | Build, test, and final review |

## Scope exclusions

- MediatR
- Custom command/query dispatcher
- Work-item status or lifecycle
- Event sourcing
- Separate read/write databases
- EF Core or persistence-provider packages
- Mandatory architecture-test suite
- Large result framework
- Unnecessary shared abstractions
- Authentication, authorization, CI/CD, containerization, production
  observability infrastructure, UI, and exhaustive coverage
