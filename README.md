# JTL Senior Backend Take-Home

.NET 8 modular monolith using FastEndpoints, DDD-oriented modules, CQRS, and
thread-safe in-memory repositories.

## Architecture

```text
src/
  Task.Api/                 Composition root
  Task.Users/               Users domain, application, persistence, endpoints
  Task.Users.Contracts/     IUserLookup(Guid) cross-module contract
  Task.WorkItems/           WorkItems domain, application, persistence, endpoints
  Task.Cqrs/                IQuery<TResponse>, IQueryHandler<TQuery,TResponse>

tests/
  Task.Tests/               Domain, handler, store, concurrency, and HTTP tests
```

`Task.Api` references both modules. `Task.WorkItems` depends on
`Task.Users.Contracts`, not `Task.Users`, so Users entities and `UserId` do not
leak across the boundary.

Commands are handled by FastEndpoints' command bus. Queries are handled by
directly injected `IQueryHandler<TQuery,TResponse>` implementations. Query
handlers depend only on read-store interfaces and return DTOs; write
repositories remain command-side dependencies.

Each module uses a singleton-backed thread-safe in-memory store. This keeps the
exercise small and testable but intentionally provides no durability. Username
and work-item-name limits of 200 characters are explicit design assumptions
because the assignment does not specify limits.

## API

| Operation | Behavior |
|---|---|
| `POST /users` | `201`; `400` for invalid username; `409` for duplicate username |
| `GET /users/{id}` | `200`; `400` for invalid GUID; `404` for unknown user |
| `POST /work-items` | `201`; `400` for invalid input; `404` for unknown assignee |
| `GET /work-items?assigneeId={id}` | `200` with matches or `[]`; `400` for missing/invalid ID |

List work-item queries do not verify user existence. A valid unknown assignee
therefore returns `200 []`, while work-item creation for an unknown assignee
returns `404`.

## Build and test

```bash
dotnet restore
dotnet build --no-restore -m:1
dotnet test --no-restore -m:1
```

Last verification:

```text
Build: 0 warnings, 0 errors
Tests: 46 passed, 0 failed, 0 skipped
```

## Run and exercise

```bash
dotnet run --project src/Task.Api/Task.Api.csproj
```

Set the port if needed:

```bash
dotnet run --project src/Task.Api/Task.Api.csproj --urls http://localhost:5000
```

Use [requests.http](./requests.http) for all four operations and representative
failure cases.

## Trade-offs and future work

With more time, persistent storage, stronger production error contracts,
observability, authentication, and broader concurrency stress testing could be
added. They are intentionally outside this take-home scope.

The [AI journey](./ai-journey/) records the plan, prompts, toolchain, engineering
judgment, and verification evidence.
