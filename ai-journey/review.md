# Planning Review

## Current state

Phases 1 through 7 have been implemented and verified at the documented
levels.

- The solution and approved projects have been scaffolded.
- The Users module, Users contract, Users endpoints, and focused Users tests
  have been implemented.
- The WorkItems module, create/list flows, and focused WorkItems tests have
  been implemented.
- The final README and AI-journey evidence are present.
- Manual `requests.http` execution remains unverified.

`01-plan.md` is preserved as the approved pre-implementation plan. It is not a
current status document; the phase evidence below records implemented and
verified outcomes.

## Phase 1 evidence

- **Verified — .NET 8 solution and structure:** `dotnet --list-sdks` reported
  SDKs `8.0.428` and `11.0.101`. `dotnet sln Task.sln list` listed:
  `Task.Api`, `Task.Users`, `Task.Users.Contracts`, `Task.WorkItems`,
  `Task.Cqrs`, and `Task.Tests`. Each project targets `net8.0`.
- **Verified — project references:** `dotnet list` confirmed:
  - `Task.Api -> Task.Users`
  - `Task.Api -> Task.WorkItems`
  - `Task.Users -> Task.Users.Contracts`
  - `Task.Users -> Task.Cqrs`
  - `Task.WorkItems -> Task.Users.Contracts`
  - `Task.WorkItems -> Task.Cqrs`
  - `Task.WorkItems` has no reference to `Task.Users`.
- **Verified — test references:** `Task.Tests` directly references `Task.Api`,
  `Task.Users`, and `Task.WorkItems`.
- **Verified — packages:**
  - `FastEndpoints 7.2.0` in `Task.Api`, `Task.Users`, and `Task.WorkItems`.
  - `Microsoft.AspNetCore.Mvc.Testing 8.0.34`.
  - `Microsoft.NET.Test.Sdk 17.8.0`.
  - `xunit 2.5.3`.
  - `xunit.runner.visualstudio 2.5.3`.
- **Verified — build:** `dotnet build Task.sln` completed in 2.14 seconds with
  0 warnings and 0 errors.
- **Verified — host start:** `dotnet run --no-build --project
  src/Task.Api/Task.Api.csproj --urls http://127.0.0.1:5090` started the host.
  FastEndpoints reported 2 registered endpoints and “Application started.”
  `curl ... /users/00000000-0000-0000-0000-000000000001` returned `404`,
  confirming that the host accepted and routed a request.

## Phase 2 evidence

- **Verified — CQRS support:** `Task.Cqrs` contains only `IQuery.cs` and
  `IQueryHandler.cs`.
- **Verified — module registration:** `UsersModule.AddUsersModule` and
  `WorkItemsModule.AddWorkItemsModule` exist. `Program.cs` calls both.
- **Verified — endpoint discovery:** `Program.cs` disables automatic discovery
  and explicitly configures the Users and WorkItems assemblies in
  `EndpointDiscoveryOptions.Assemblies`.
- **Verified — scope exclusions:** Source and project inspection found no
  MediatR package/reference, custom command/query dispatcher, or
  reflection-based query dispatcher.
- **Verified — WorkItems endpoint discovery:** WorkItems integration tests
  exercised the WorkItems routes through the configured assembly discovery.

## Phase 3 evidence

- **Verified — username trimming and required value:** focused tests passed for
  whitespace input and trimming.
- **Verified — 200-character maximum:** tests verified that 200 characters are
  accepted and 201 are rejected.
- **Verified — no artificial character-set restriction:** tests passed for email
  punctuation, Unicode, and an internal space.
- **Verified — case-insensitive uniqueness:** the Users duplicate endpoint and
  store tests passed for differently cased usernames.
- **Verified — atomic concurrent duplicate protection:** the concurrency test
  produced exactly one successful creation and 19 duplicate outcomes.
- **Verified — read and contract interfaces:** `IUserReadStore` exists inside
  `Task.Users`; `IUserLookup` exposes only `Guid` and `CancellationToken`.
- **Verified — command flow:** `CreateUserCommand` uses FastEndpoints'
  `ICommand<CreateUserResult>` and `ExecuteAsync`; the command integration
  path passed.
- **Verified — query flow:** `GetUserByIdQueryHandler` depends only on
  `IUserReadStore` and returns `UserDto?`.
- **Verified — DI evidence:** Users integration tests started the host and
  resolved the command handler, read store, `IUserLookup`, and query handler.
- **Verified — endpoint integration behavior:** the Users endpoint subset
  passed 5/5 tests for create/get, invalid input, duplicate username, missing
  user, and invalid GUID.

## Phase 4 evidence

- **Verified — WorkItem domain:** `WorkItem`, `WorkItemId`, and `WorkItemName`
  are implemented inside `Task.WorkItems`.
- **Verified — name validation:** focused tests passed for required
  whitespace/empty input, trimming, acceptance at 200 characters, and rejection
  at 201 characters.
- **Verified — in-memory store:** `InMemoryWorkItemStore` uses a
  `ConcurrentDictionary<Guid, WorkItemDto>` and is registered through module
  DI for shared in-memory state.
- **Verified — assignee contract:** `CreateWorkItemCommandHandler` uses
  `IUserLookup` and does not depend on Users domain or infrastructure types.
- **Verified — unknown assignee:** command tests and the `POST /work-items`
  integration test passed for the assignee-not-found application outcome;
  the endpoint maps that outcome to `404`.
- **Verified — list query boundary:** `GetWorkItemsByAssigneeQueryHandler`
  depends only on `IWorkItemReadStore` and does not call `IUserLookup`.
- **Verified — empty results:** store, query, and endpoint tests passed for no
  matching work items; the endpoint returns `200` with an empty collection.
- **Verified — `POST /work-items` integration behavior:** tests passed for
  `201`, `400`, and unknown-assignee `404`.
- **Verified — `GET /work-items` integration behavior:** tests passed for
  matching work items, `200` with no matches, and `400` for a missing or invalid
  `assigneeId`.
- **Verified — project references:** `dotnet list
  src/Task.WorkItems/Task.WorkItems.csproj reference` listed only
  `Task.Users.Contracts` and `Task.Cqrs`; there is no `Task.Users` reference.
- **Verified — full test result:** `dotnet test --no-restore -m:1` passed 45/45
  tests with 0 failures and 0 skipped.

## Phase 5 evidence

- **Verified — framework version:** FastEndpoints `7.2.0` is used by the API
  and module projects.
- **Verified — build:** `dotnet build --no-restore -m:1` succeeded with 0
  warnings and 0 errors.
- **Verified — tests:** `dotnet test --no-restore -m:1` passed 45/45 tests with
  0 failures and 0 skipped.
- **Verified — endpoint discovery:** FastEndpoints startup reported 4
  registered endpoints, covering both Users routes and both WorkItems routes.
- **Verified — dependency injection:** the integration host resolved module
  registrations, command handlers, directly injected query handlers, singleton
  stores, read-store interfaces, and `IUserLookup`.
- **Verified — store lifetimes:** `InMemoryUserStore` and
  `InMemoryWorkItemStore` and their interface mappings are singleton
  registrations; handlers and `IUserLookup` are scoped.
- **Verified — `POST /users`:** tests and startup HTTP checks observed `201`
  for success, `400` for invalid username, and `409` for a duplicate
  case-insensitive username.
- **Verified — `GET /users/{id}`:** tests and startup HTTP checks observed `200`
  for an existing user, `400` for an invalid GUID, and `404` for an unknown
  valid GUID.
- **Verified — `POST /work-items`:** tests and startup HTTP checks observed
  `201` for success, `400` for invalid input, and `404` for an unknown
  assignee.
- **Verified — `GET /work-items`:** matching queries returned `200` with items;
  no matches and unknown users returned `200` with `[]`; missing or invalid
  `assigneeId` returned `400`.
- **Verified — response shapes:** integration tests assert successful User
  responses contain exactly `id` and `username`; successful WorkItem responses
  contain exactly `id`, `name`, and `assigneeId`; list items use the WorkItem
  DTO shape.
- **Verified — expected business outcomes:** invalid, duplicate, and not-found
  paths use application outcomes and endpoint mapping rather than exceptions.
- **Verified — module boundary:** `Task.WorkItems` references
  `Task.Users.Contracts` and `Task.Cqrs`; it does not reference `Task.Users`.

## Phase 6 evidence

- **Verified — build:** `dotnet build --no-restore -m:1` succeeded with 0
  warnings and 0 errors.
- **Verified — full test suite:** `dotnet test --no-restore -m:1` passed 46/46
  tests with 0 failures and 0 skipped.
- **Verified — request collection:** `requests.http` exists at the repository
  root and contains exercises for all four routes and representative failure
  cases.
- **Verified — test categories:** domain, handler, repository, concurrency, and
  HTTP integration tests all passed in the full suite.
- **Verified — state isolation:** an integration test starts separate API hosts
  and verifies a user created in one host is not present in the other.
- **Verified — order independence:** integration tests use generated usernames
  and IDs and create their required state within each scenario rather than
  relying on prior test execution.
- **Verified — route and status coverage:** all four routes and all required
  `201`, `200`, `400`, `404`, and `409` branches are covered by the passing
  suite.

## Phase 7 evidence

- **Verified — restore/build/tests:** final `dotnet restore` reported projects
  up to date, `dotnet build --no-restore -m:1` succeeded with 0 warnings and 0
  errors, and `dotnet test --no-restore -m:1` passed 46/46 tests.
- **Verified — final startup:** `dotnet run --no-build --project
  src/Task.Api/Task.Api.csproj --urls http://127.0.0.1:5092` started the
  application and FastEndpoints registered 4 endpoints.
- **Verified — final probe:** an unknown-user GET returned `404`.
- **Verified — final source review:** `Task.Cqrs` contains two interfaces;
  `Task.WorkItems` has no `Task.Users` project reference; no MediatR, EF Core,
  custom dispatcher, work-item status, or lifecycle implementation was found.
- **Verified — documentation:** root `README.md` now records architecture,
  build/run/test commands, API behavior, assumptions, limitations, and the AI
  journey.

## Commands and actual results

```text
dotnet --list-sdks
```

Reported .NET `8.0.428` and `11.0.101`.

```text
dotnet sln Task.sln list
```

Listed the five source projects and `Task.Tests`.

```text
dotnet list src/Task.Api/Task.Api.csproj reference
dotnet list src/Task.Users/Task.Users.csproj reference
dotnet list src/Task.WorkItems/Task.WorkItems.csproj reference
dotnet list tests/Task.Tests/Task.Tests.csproj reference
```

Matched the approved direct-reference graph.

```text
dotnet build Task.sln
```

Succeeded with 0 warnings and 0 errors.

```text
dotnet test tests/Task.Tests/Task.Tests.csproj --filter "FullyQualifiedName~Task.Tests.Users" --no-restore
```

Passed 23/23 tests with 0 failures and 0 skipped.

```text
dotnet test tests/Task.Tests/Task.Tests.csproj --filter "FullyQualifiedName~Task.Tests.Users.UsersEndpointTests" --no-restore
```

Passed 5/5 endpoint integration tests with 0 failures and 0 skipped.

```text
dotnet run --no-build --project src/Task.Api/Task.Api.csproj --urls http://127.0.0.1:5090
curl --silent --show-error --output /tmp/jtl-users-phase3.txt --write-out '%{http_code}\n' http://127.0.0.1:5090/users/00000000-0000-0000-0000-000000000001
```

The host started, FastEndpoints registered 2 endpoints, and the request
returned `404`.

```text
dotnet test --no-restore -m:1
```

Passed 45/45 tests with 0 failures and 0 skipped in 608 ms.

```text
dotnet list src/Task.WorkItems/Task.WorkItems.csproj reference
```

Listed only `Task.Users.Contracts` and `Task.Cqrs`.

```text
dotnet restore
dotnet build --no-restore -m:1
dotnet test --no-restore -m:1
```

Restore found all projects up to date. Build succeeded with 0 warnings and 0
errors. Tests passed 46/46 with 0 failures and 0 skipped.

```text
dotnet run --no-build --project src/Task.Api/Task.Api.csproj --urls http://127.0.0.1:5092
curl --silent --show-error --output /tmp/jtl-final-phase7.txt --write-out '%{http_code}\n' http://127.0.0.1:5092/users/00000000-0000-0000-0000-000000000001
```

FastEndpoints registered 4 endpoints, the host started, and the probe returned
`404`.

## Plan completeness

The recorded plan includes:

- All four endpoint routes and exact status behavior.
- Request and response shapes.
- Minimal modular project structure and dependency direction.
- Users and WorkItems ownership.
- Public `IUserLookup(Guid, ...)` without `User` or `UserId` leakage.
- FastEndpoints command bus for commands.
- Custom query contracts and directly injected query handlers.
- `IUserReadStore` and `IWorkItemReadStore`.
- Domain rules, including documented 200-character assumptions.
- Internal/public visibility guidance.
- Explicit application-result error mapping.
- Domain, handler, and integration test priorities.
- A 2-4 hour implementation schedule.
- Scope exclusions and AI toolchain limitations.

## Not yet verified

- Manual execution of `requests.http` through a VS Code HTTP-client extension.

## Explicit limitations

- Persistence is process-local in-memory storage and is lost when the
  application process restarts.
- The AI model name is not recorded.

## Missing records

- AI model name: not recorded.
- MCP servers: None used.
- AI skills: None used.
- Test-framework/package decision: xUnit plus `Microsoft.AspNetCore.Mvc.Testing`
  is recorded with versions in the Phase 1 evidence.

## Reviewer notes

Phases 1-7 demonstrate implemented Users and WorkItems behavior, automated
verification, final startup evidence, and completed documentation. Only
manual execution of `requests.http` remains unverified; automated integration
tests and direct HTTP probes cover the endpoint contract.
