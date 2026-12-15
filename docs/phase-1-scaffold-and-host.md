# Phase 1 — Scaffold and host setup

### Goal

Create the .NET 8 solution, approved project graph, minimal host, and test
project.

### Why

The project graph must enforce module direction before feature work begins.
Incremental verification at this point avoids debugging both architecture and
features later.

### Estimate

20 minutes.

### Prerequisites

- .NET 8 SDK.
- No existing application projects.

### Projects and files

```text
Task.sln
src/Task.Api/Task.Api.csproj
src/Task.Api/Program.cs
src/Task.Users/Task.Users.csproj
src/Task.Users.Contracts/Task.Users.Contracts.csproj
src/Task.WorkItems/Task.WorkItems.csproj
src/Task.Cqrs/Task.Cqrs.csproj
tests/Task.Tests/Task.Tests.csproj
```

### Task 1.1 — Create the solution and projects

- **Purpose:** Establish the approved project boundaries.
- **Files:** The solution and `.csproj` files above.
- **Guidance:**
  - Target `net8.0`.
  - Make `Task.Api` the web host and the other `src` projects class libraries.
  - Use one `Task.Tests` project.
  - Do not create a separate project for any Domain, Application, or
    Infrastructure folder.
- **Expected output:** A buildable skeleton with all approved projects.
- **Acceptance criteria:** Every project targets .NET 8 and no per-layer
  projects exist.
- **Tests:** None required.
- **Depends on:** Nothing.

### Task 1.2 — Configure project references

- **Purpose:** Compile-time enforcement of module boundaries.
- **Files:** All affected `.csproj` files.
- **Guidance:**
  - `Task.Api -> Task.Users`
  - `Task.Api -> Task.WorkItems`
  - `Task.Users -> Task.Users.Contracts`
  - `Task.Users -> Task.Cqrs`
  - `Task.WorkItems -> Task.Users.Contracts`
  - `Task.WorkItems -> Task.Cqrs`
  - `Task.WorkItems` must not reference `Task.Users`.
- **Expected output:** The approved project graph.
- **Acceptance criteria:** The graph matches the list above and introduces no
  reverse dependency.
- **Tests:** Project-reference inspection.
- **Depends on:** Task 1.1.

### Task 1.3 — Add minimal packages

- **Purpose:** Support FastEndpoints and the chosen test runner without
  unnecessary dependencies.
- **Files:** Relevant `.csproj` files.
- **Guidance:**
  - Add the required FastEndpoints package(s).
  - Add only test and HTTP-host testing packages needed by `Task.Tests`.
  - Do not add MediatR, EF Core, a database provider, or another dispatcher.
- **Expected output:** A restorable dependency set.
- **Acceptance criteria:** Package references are limited to FastEndpoints and
  required test support.
- **Tests:** Package-reference inspection.
- **Depends on:** Task 1.1.

### Task 1.4 — Create a minimal host

- **Purpose:** Verify the empty composition root can start.
- **Files:** `src/Task.Api/Program.cs`.
- **Guidance:**
  - Register FastEndpoints according to the selected package API.
  - Configure routing/middleware.
  - Expose `Program` for later host integration tests.
  - Keep module registrations for the next phase.
- **Expected output:** A runnable host with no feature endpoints.
- **Acceptance criteria:** The host builds and starts without endpoint or DI
  failures.
- **Tests:** Manual host startup.
- **Depends on:** Tasks 1.2 and 1.3.

### Phase acceptance criteria

- Restore and build succeed.
- The API host starts.
- Project references match the approved direction.
- No module feature has been implemented.

### Verification

```bash
dotnet restore
dotnet build
dotnet run --project src/Task.Api
```

### Done when

The approved project graph builds and the host can start.

### Cuts if delayed

- Custom launch profiles.
- Optional analyzers or formatting configuration.
- Early test fixture setup.

### Risks

- Accidentally adding `Task.Users` to `Task.WorkItems`.
- Splitting layers into projects.
- Installing an in-memory database package.
- Moving module endpoints into `Task.Api`.
