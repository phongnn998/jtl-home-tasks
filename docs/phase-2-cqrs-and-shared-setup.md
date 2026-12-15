# Phase 2 — CQRS contracts and shared setup

### Goal

Add the minimal query contracts and one deterministic registration entry point
per module.

### Why

Both modules need the same query shape, while command dispatch remains owned by
FastEndpoints. Keeping this support small avoids a SharedKernel or custom bus.

### Estimate

15 minutes.

### Prerequisites

- Phase 1 complete.
- FastEndpoints package API selected.

### Projects and files

```text
src/Task.Cqrs/
  IQuery.cs
  IQueryHandler.cs
src/Task.Users/DependencyInjection/UsersModule.cs
src/Task.WorkItems/DependencyInjection/WorkItemsModule.cs
src/Task.Api/Program.cs
```

### Task 2.1 — Add query contracts

- **Purpose:** Provide consistent directly injected query contracts.
- **Files:** `IQuery.cs`, `IQueryHandler.cs`.
- **Guidance:**
  - Define:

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

  - Do not add dispatching, scanning, middleware, result frameworks, domain
    types, or framework dependencies.
- **Expected output:** Two minimal shared query interfaces.
- **Acceptance criteria:** `Task.Cqrs` contains no behavior besides these
  contracts.
- **Tests:** Compilation.
- **Depends on:** Phase 1.

### Task 2.2 — Add module registration extensions

- **Purpose:** Keep composition organized by module.
- **Files:** `UsersModule.cs`, `WorkItemsModule.cs`, `Program.cs`.
- **Guidance:**
  - Provide one `AddUsersModule` and one `AddWorkItemsModule` extension.
  - Have `Task.Api` call both.
  - Do not create generic module discovery infrastructure.
- **Expected output:** Explicit host composition.
- **Acceptance criteria:** `Program.cs` registers both modules and neither
  module registers the other.
- **Tests:** Host-start smoke check.
- **Depends on:** Task 2.1.

### Task 2.3 — Verify the endpoint discovery design

- **Purpose:** Decide how FastEndpoints discovers public endpoints in module
  assemblies.
- **Files:** `Program.cs` and module registration files.
- **Guidance:**
  - Follow the installed FastEndpoints package's supported assembly discovery
    configuration.
  - Keep endpoint classes public if required.
  - Keep endpoints in their module assemblies.
- **Expected output:** A discovery configuration ready for module endpoints.
- **Acceptance criteria:** The intended mechanism is explicit and requires no
  endpoint forwarding classes in `Task.Api`.
- **Tests:** Endpoint discovery integration tests in Phase 6.
- **Depends on:** Task 1.3.

### Phase acceptance criteria

- The shared project contains only the two query interfaces.
- Both modules have registration entry points.
- The host invokes both registrations.
- No custom dispatcher exists.

### Verification

```bash
dotnet build
```

### Done when

The host and module registrations compile with the minimal CQRS support.

### Cuts if delayed

- Extra registration abstractions.
- Comments not needed to understand the code.

### Risks

- Turning `Task.Cqrs` into a SharedKernel.
- Implementing reflection-based query dispatch.
- Coupling `Task.Cqrs` to FastEndpoints.
