# Engineering Judgment

## What AI helped with

AI helped me:

- Analyze the official assignment requirements.
- Compare modular-monolith project structures.
- Compare CQRS implementation options.
- Identify module-boundary risks, especially dependencies from WorkItems back
  into Users internals.
- Suggest API status codes and focused test scenarios.
- Review the plan for overengineering, inconsistent behavior, and unnecessary
  abstractions.
- Organize the implementation into practical phases for a 2-4 hour time box.

I treated these contributions as proposals and review input, not as final
design authority.

## Decisions I made

I decided to:

- Use separate Users and WorkItems modules.
- Use `Task.Users.Contracts` as the cross-module boundary.
- Use the FastEndpoints command bus for commands.
- Use custom `IQuery<TResponse>` and
  `IQueryHandler<TQuery, TResponse>` contracts for read-only queries.
- Inject query handlers directly into endpoints.
- Use in-memory repositories backed by thread-safe collections.
- Require usernames and work-item names after trimming and cap both at 200
  characters.
- Enforce case-insensitive username uniqueness.
- Avoid artificial username character-set restrictions.
- Return `404` when work-item creation references an unknown assignee.
- Return `200` with `[]` when a work-item query has no matches, including when
  the queried user ID is unknown.
- Exclude work-item status, MediatR, custom dispatchers, and unnecessary
  infrastructure.

The 200-character limits are explicit design assumptions because the
assignment does not specify maximum lengths.

## AI suggestions accepted

I accepted AI suggestions that were proportionate to the assignment:

- A modular monolith was appropriate because the assignment explicitly
  requires two genuinely separated modules without the deployment and
  operational overhead of separate services.
- DDD-oriented aggregates and value objects were appropriate where they
  express real username, work-item-name, and assignee rules.
- Thin FastEndpoints endpoints were appropriate because validation, domain
  decisions, and persistence should remain outside the transport layer.
- `Task.Users.Contracts` was appropriate for preventing WorkItems from
  depending on the Users implementation.
- Read-store interfaces were appropriate because query handlers should return
  DTOs without using write repositories or loading domain aggregates.
- Thread-safe collections were appropriate for compact, process-local
  persistence without adding a database package.
- Explicit application results were appropriate for expected failures because
  they make the `400`, `404`, and `409` mappings reviewable without a large
  result framework.
- Focused domain, handler, and integration tests were appropriate; mandatory
  architecture-test coverage would add more ceremony than value in this time
  box.

## AI suggestions changed or rejected

I made these concrete overrides:

- I rejected restrictive username rules requiring 3-32 characters and a fixed
  character set. The assignment only requires a username, so I chose trimming,
  a 200-character maximum, case-insensitive uniqueness, and no artificial
  character-set restriction.
- I rejected MediatR and other external dispatchers. The FastEndpoints command
  bus is already part of the chosen API framework.
- I rejected treating queries as FastEndpoints commands. Queries use custom
  query contracts and directly injected handlers so they remain explicitly
  read-only.
- I rejected adding work-item status because the assignment does not request a
  lifecycle and it would expand the model and API unnecessarily.
- I rejected architecture-test-heavy and over-engineered infrastructure. A
  small set of behavior-focused tests is more valuable within the time box.
- I changed the project structure from separate projects for every layer to a
  small number of module projects with `Domain/`, `Application/`,
  `Infrastructure/`, and `Endpoints/` folders inside each module.

I also rejected a large SharedKernel. `Task.Cqrs` is justified only to hold the
two shared query interfaces.

## Trade-offs

### In-memory persistence

I chose thread-safe collection-backed repositories to avoid a database package
and keep the implementation small. This makes local execution and isolated tests
simple, but it provides no durability, distribution, migration story, or
production transactional guarantees.

### Hybrid command/query dispatch

Commands use FastEndpoints' command bus, while queries use directly injected
custom handlers. This avoids MediatR or a custom dispatcher and keeps both
flows explicit, but it introduces two delivery mechanisms that must be
documented consistently.

### Public endpoint classes and internal implementations

Endpoint classes may need to be public for FastEndpoints discovery, while
domain, application, repository, read-store, and infrastructure implementations
remain internal where practical. This balances framework discovery with module
encapsulation. The endpoint classes are public, integration tests discovered and
called all four routes, and internal module implementation types remain hidden
where practical.

### Small `Task.Cqrs` project

A separate `Task.Cqrs` project avoids defining incompatible copies of the two
query contracts in both modules. It adds one project reference, so its contents
must remain limited to `IQuery<TResponse>` and
`IQueryHandler<TQuery, TResponse>` rather than becoming a shared abstraction
dump.

### 200-character validation assumptions

The limits prevent unbounded string values and make both modules predictable,
but the assignment did not specify them. They are design assumptions rather
than discovered requirements and should be called out in the README and
reconsidered if real product constraints are provided.

## Implementation evidence

### Phase 1

- **Verified:** The .NET 8 solution contains the approved five source projects
  and `Task.Tests`.
- **Verified:** The direct project references match the approved dependency
  direction.
- **Verified:** `Task.Tests` references `Task.Api`, `Task.Users`, and
  `Task.WorkItems`.
- **Verified:** FastEndpoints is `7.2.0`; HTTP tests use
  `Microsoft.AspNetCore.Mvc.Testing 8.0.34`, `Microsoft.NET.Test.Sdk 17.8.0`,
  `xunit 2.5.3`, and `xunit.runner.visualstudio 2.5.3`.
- **Verified:** `dotnet build Task.sln` succeeded with 0 warnings and 0 errors.
- **Verified:** The host started on port 5090, registered two endpoints, and
  answered a Users request with `404`.

### Phase 2

- **Verified:** `Task.Cqrs` contains only `IQuery<TResponse>` and
  `IQueryHandler<TQuery, TResponse>`.
- **Verified:** `UsersModule` and `WorkItemsModule` registration extensions
  exist and are both called by `Program.cs`.
- **Verified:** FastEndpoints assembly discovery is explicitly configured for
  the Users and WorkItems assemblies with automatic discovery disabled.
- **Verified:** No MediatR package/reference, custom dispatcher, or
  reflection-based query dispatcher exists.
- **Verified:** WorkItems endpoints were discovered and exercised by the
  WorkItems integration tests.

### Phase 3

- **Verified:** Username trimming and required-value validation passed focused
  tests.
- **Verified:** The 200-character maximum passed boundary tests; 201
  characters were rejected.
- **Verified:** Tests accepted Unicode, punctuation, and internal spaces,
  confirming no artificial character-set restriction.
- **Verified:** Case-insensitive duplicate tests passed.
- **Verified:** A concurrent duplicate test produced one success and 19
  duplicate outcomes, demonstrating atomic duplicate protection for that
  scenario.
- **Verified:** `IUserReadStore` and the public `IUserLookup` exist; the latter
  exposes only `Guid` and `CancellationToken`.
- **Verified:** User creation uses the FastEndpoints command bus, while user
  retrieval uses the directly injected custom query handler.
- **Verified:** The query handler depends only on `IUserReadStore` and returns
  `UserDto?`.
- **Verified:** The focused Users suite passed 23/23 tests.
- **Verified:** The Users endpoint integration subset passed 5/5 tests.
- **Verified:** The integration host resolved the Users services and discovered
  the two Users endpoints.

### Phase 4

- **Verified:** The WorkItem domain contains `WorkItem`, `WorkItemId`, and
  `WorkItemName`, with the assignee stored as `Guid`.
- **Verified:** Work-item names are required after trimming and limited to 200
  characters; focused tests accepted 200 characters and rejected 201.
- **Verified:** `InMemoryWorkItemStore` uses `ConcurrentDictionary` and is
  registered through WorkItems module DI as shared in-memory state.
- **Verified:** `CreateWorkItemCommandHandler` uses the `IUserLookup` contract
  and the write repository.
- **Verified:** An unknown non-empty assignee produces the explicit
  assignee-not-found outcome and maps to `404` in `POST /work-items`
  integration tests.
- **Verified:** `GetWorkItemsByAssigneeQueryHandler` depends only on
  `IWorkItemReadStore` and does not call `IUserLookup`.
- **Verified:** Empty list store/query behavior and HTTP behavior return an
  empty collection with `200`, including for an unknown user ID.
- **Verified:** `POST /work-items` integration tests cover `201`, `400`, and
  `404`.
- **Verified:** `GET /work-items` integration tests cover matching results,
  empty results, and missing/invalid `assigneeId` with `400`.
- **Verified:** `Task.WorkItems` references only `Task.Users.Contracts` and
  `Task.Cqrs`; no `Task.Users` reference exists.
- **Verified:** `dotnet test --no-restore -m:1` passed 45/45 tests, with 0
  failures and 0 skipped, in 608 ms.

### Phase 5

- **Verified:** FastEndpoints `7.2.0` is used by the host and module projects.
- **Verified:** `dotnet build --no-restore -m:1` succeeded with 0 warnings and
  0 errors.
- **Verified:** `dotnet test --no-restore -m:1` passed 45/45 tests with 0
  failures and 0 skipped.
- **Verified:** A real host startup reported 4 registered endpoints and
  executed all four routes.
- **Verified:** DI resolved the modules, command handlers, directly injected
  query handlers, singleton stores, read-store interfaces, and `IUserLookup`.
- **Verified:** Both in-memory stores and their interface mappings are
  singleton-backed; handlers and `IUserLookup` are scoped.
- **Verified:** Users creation returns `201`, invalid username returns `400`,
  and duplicate username returns `409`.
- **Verified:** Users retrieval returns `200`, `400` for an invalid GUID, and
  `404` for an unknown valid GUID.
- **Verified:** Work-item creation returns `201`, invalid input returns `400`,
  and an unknown assignee returns `404`.
- **Verified:** Work-item listing returns `200` for matches and `200 []` for no
  matches or an unknown user; missing or invalid `assigneeId` returns `400`.
- **Verified:** Integration tests assert exact successful User and WorkItem DTO
  property sets.
- **Verified:** Expected invalid, duplicate, and not-found business outcomes do
  not use exceptions.
- **Verified:** `Task.WorkItems` does not reference `Task.Users`.

### Phase 6

- **Verified:** `dotnet build --no-restore -m:1` succeeded with 0 warnings and
  0 errors.
- **Verified:** `dotnet test --no-restore -m:1` passed 46/46 tests with 0
  failures and 0 skipped.
- **Verified:** A root `requests.http` file exists with all four operations and
  representative failure cases.
- **Verified:** The passing suite includes domain, handler, repository,
  concurrency, and integration coverage.
- **Verified:** Test-state isolation was demonstrated with separate hosts,
  where a user created in one host was absent from another.
- **Verified:** Tests create their own generated inputs and do not depend on
  prior test order.
- **Verified:** All four routes and required success/error status codes are
  covered.

### Phase 7

- **Verified:** Final `dotnet restore` reported all projects up to date.
- **Verified:** Final `dotnet build --no-restore -m:1` succeeded with 0 warnings
  and 0 errors.
- **Verified:** Final `dotnet test --no-restore -m:1` passed 46/46 tests.
- **Verified:** Final host startup registered 4 endpoints and returned `404`
  for an unknown user probe.
- **Verified:** The final source/reference review found `Task.Cqrs` limited to
  two interfaces, no `Task.Users` reference from `Task.WorkItems`, no MediatR,
  no EF Core, no custom dispatcher, and no work-item status implementation.
- **Verified:** `README.md` documents the architecture, API, run/build/test
  commands, trade-offs, and `requests.http`.

### Known limitations

- The singleton in-memory stores are process-local and lose all data on
  restart; they are not a production persistence design.
- The query/command delivery style is intentionally hybrid.
- `requests.http` was created but was not executed manually through a VS Code
  HTTP-client extension. Its contract was covered by automated integration
  tests and direct HTTP probing.
- The AI model name is not recorded.
- Authentication, authorization, durable storage, metrics, tracing,
  containerization, and work-item lifecycle management are outside scope.

## Commands used

```text
dotnet --list-sdks
dotnet sln Task.sln list
dotnet list src/Task.Api/Task.Api.csproj reference
dotnet list src/Task.Users/Task.Users.csproj reference
dotnet list src/Task.WorkItems/Task.WorkItems.csproj reference
dotnet list tests/Task.Tests/Task.Tests.csproj reference
dotnet build Task.sln
dotnet test tests/Task.Tests/Task.Tests.csproj --filter "FullyQualifiedName~Task.Tests.Users" --no-restore
dotnet test tests/Task.Tests/Task.Tests.csproj --filter "FullyQualifiedName~Task.Tests.Users.UsersEndpointTests" --no-restore
dotnet run --no-build --project src/Task.Api/Task.Api.csproj --urls http://127.0.0.1:5090
curl --silent --show-error --output /tmp/jtl-users-phase3.txt --write-out '%{http_code}\n' http://127.0.0.1:5090/users/00000000-0000-0000-0000-000000000001
dotnet test --no-restore -m:1
dotnet list src/Task.WorkItems/Task.WorkItems.csproj reference
dotnet build --no-restore -m:1
dotnet restore
dotnet test --no-restore -m:1
dotnet run --no-build --project src/Task.Api/Task.Api.csproj --urls http://127.0.0.1:5092
curl --silent --show-error --output /tmp/jtl-final-phase7.txt --write-out '%{http_code}\n' http://127.0.0.1:5092/users/00000000-0000-0000-0000-000000000001
```

## Current status

The implementation, automated verification, and documentation are complete for
the requested take-home scope. Manual execution of `requests.http` remains
unverified; the same endpoint contract is covered by integration tests and a
direct final startup probe.
