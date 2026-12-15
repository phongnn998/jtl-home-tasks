# Phase 5 — API behavior and error mapping

### Goal

Connect module results, validation, DI, discovery, and exact HTTP status
behavior.

### Why

Handler behavior alone does not verify transport contracts.

### Estimate

25 minutes.

### Prerequisites

- Phases 3 and 4 complete.

### Projects and files

```text
src/Task.Api/Program.cs
src/Task.Users/Endpoints/
src/Task.Users/Application/
src/Task.WorkItems/Endpoints/
src/Task.WorkItems/Application/
```

### Task 5.1 — Map Users HTTP behavior

- **Purpose:** Match the approved Users contract.
- **Guidance:**
  - `POST /users`: `201`, `400`, `409`.
  - `GET /users/{id}`: `200`, `400`, `404`.
  - Invalid route GUID produces `400`.
  - Duplicate username produces `409`.
- **Expected input:** Request and application outcome.
- **Expected output:** Exact status plus DTO where applicable.
- **Acceptance criteria:** All listed branches map deterministically.
- **Tests:** Users integration cases.
- **Depends on:** Phase 3.

### Task 5.2 — Map WorkItems HTTP behavior

- **Purpose:** Match the approved WorkItems contract.
- **Guidance:**
  - `POST /work-items`: `201`, `400`, `404`.
  - `GET /work-items?assigneeId={id}`: `200` or `400`.
  - Missing/invalid query ID produces `400`.
  - No matches or unknown user ID produces `200 []`.
- **Expected input:** Request and application result/collection.
- **Expected output:** Exact status and JSON.
- **Acceptance criteria:** Unknown assignee creation is `404`, while list is
  `200 []`.
- **Tests:** All WorkItems status branches.
- **Depends on:** Phase 4.

### Task 5.3 — Complete DI and endpoint discovery

- **Purpose:** Start all four routes with their handlers and stores.
- **Guidance:**
  - Use singleton or otherwise host-lived in-memory storage so state survives
    requests.
  - Isolate stores between test hosts.
  - Register command/query handlers according to FastEndpoints and DI.
  - Discover endpoints from both module assemblies.
- **Expected output:** A startable host with four routes.
- **Acceptance criteria:** No route or service-resolution failure.
- **Tests:** Host-start and discovery tests.
- **Depends on:** Tasks 5.1 and 5.2.

### Task 5.4 — Keep error handling minimal

- **Purpose:** Avoid exception-driven business flow.
- **Guidance:**
  - Use module-local outcome types.
  - Keep categories limited to created, invalid, duplicate, and not-found.
  - Do not add a large result framework.
- **Expected output:** Clear endpoint mappings.
- **Acceptance criteria:** Expected failures do not throw exceptions.
- **Tests:** Failure-path integration tests.
- **Depends on:** Module handlers from Phases 3 and 4.

### Phase acceptance criteria

- All four endpoints are discovered.
- Exact statuses are implemented.
- The application starts with no DI errors.
- DTO shapes and validation mappings are consistent.

### Verification

```bash
dotnet build
dotnet run --project src/Task.Api
```

Manually exercise all four routes and their failure branches.

### Done when

The running API matches the approved transport contract.

### Cuts if delayed

- Optional OpenAPI polish.
- Detailed custom problem-body extensions.

### Risks

- Invalid GUIDs becoming `404` instead of `400`.
- Missing query parameter becoming an empty collection.
- Transient stores losing data between requests.
- FastEndpoints module assembly discovery misconfiguration.
