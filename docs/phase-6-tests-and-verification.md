# Phase 6 — Tests and endpoint verification

### Goal

Verify domain rules, handlers, concurrency, DI, endpoint discovery, and the
HTTP contract.

### Why

The assignment evaluates maintainability and testability, and architecture
decisions require observable evidence.

### Estimate

35-45 minutes.

### Prerequisites

- Phases 1-5 complete.
- API starts.

### Projects and files

```text
tests/Task.Tests/
  Domain/
  Handlers/
  Repositories/
  Integration/
requests.http
```

### Task 6.1 — Add domain tests

- **Purpose:** Verify aggregate/value-object rules independently from HTTP.
- **Tests:**
  - Username/work-item names reject empty and whitespace.
  - Values are trimmed.
  - 200 characters pass.
  - 201 characters fail.
  - Username permits characters outside a restrictive allowlist.
- **Acceptance criteria:** All approved string rules are covered.
- **Depends on:** Phases 3 and 4.

### Task 6.2 — Add handler and repository tests

- **Purpose:** Verify application outcomes and CQRS separation.
- **Guidance:**
  - Use fakes only where a focused handler test benefits.
  - Inject read-store fakes into query handlers.
  - Verify write repository use belongs to commands.
  - Add a concurrent case-insensitive duplicate test.
- **Tests:**
  - User create and duplicate.
  - User get and not-found.
  - Work-item create, invalid input, and unknown assignee.
  - Matching and empty work-item queries.
  - Exactly one concurrent duplicate username succeeds.
- **Acceptance criteria:** Expected outcomes are distinct and no query test
  requires a domain aggregate.
- **Depends on:** Tasks 3.2-3.5 and 4.2-4.4.

### Task 6.3 — Add endpoint integration tests

- **Purpose:** Verify discovery, DI, binding, serialization, and exact HTTP
  behavior.
- **Guidance:**
  - Use a fresh or isolated host/store per relevant test scope.
  - Do not depend on test execution order.
- **Tests:**
  - `POST /users`: `201`, `400`, `409`.
  - `GET /users/{id}`: `200`, `400`, `404`.
  - `POST /work-items`: `201`, `400`, `404`.
  - `GET /work-items`: matching `200`, no-match `200 []`, missing/invalid
    query `400`.
  - Complete create-user → create-work-item → list flow.
- **Acceptance criteria:** All routes are discovered and all approved status
  branches pass.
- **Depends on:** Phase 5.

### Task 6.4 — Add manual requests

- **Purpose:** Let reviewers exercise the API without writing requests.
- **Files:** `requests.http`.
- **Guidance:** Include all four operations and key failure cases.
- **Acceptance criteria:** A reviewer can run every operation after reading the
  top-level host URL.
- **Depends on:** Phase 5.

### Phase acceptance criteria

- Focused domain, handler, store, and integration tests pass.
- Concurrent uniqueness is demonstrated.
- All endpoints are discovered and callable.
- `dotnet test` passes.

### Verification

```bash
dotnet build
dotnet test
```

Optional focused runs:

```bash
dotnet test --filter "Users"
dotnet test --filter "WorkItems"
dotnet test --filter "Integration"
```

### Done when

The full build/test sequence and representative HTTP checks pass.

### Cuts if delayed

- Optional architecture tests.
- Duplicate validation variants.
- Exhaustive response-body assertions.

### Risks

- Shared state makes tests order-dependent.
- A concurrency test is accidentally serialized.
- Integration tests miss module endpoint discovery.
- Excessive test code consumes the final-review time.
