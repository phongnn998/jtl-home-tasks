# Phase 4 — WorkItems module and cross-module contract

### Goal

Implement WorkItems while depending only on `Task.Users.Contracts`.

### Why

This phase proves the main modular boundary by validating assignees without
loading Users internals.

### Estimate

40 minutes.

### Prerequisites

- Phase 3 complete.
- `IUserLookup` registered by the Users module.

### Projects and files

```text
src/Task.WorkItems/
  Domain/WorkItem.cs
  Domain/WorkItemId.cs
  Domain/WorkItemName.cs
  Application/Commands/CreateWorkItemCommand.cs
  Application/Commands/CreateWorkItemCommandHandler.cs
  Application/Commands/CreateWorkItemResult.cs
  Application/Queries/GetWorkItemsByAssigneeQuery.cs
  Application/Queries/GetWorkItemsByAssigneeQueryHandler.cs
  Application/Queries/WorkItemDto.cs
  Application/IWorkItemWriteRepository.cs
  Application/IWorkItemReadStore.cs
  Infrastructure/InMemoryWorkItemStore.cs
  Endpoints/CreateWorkItemEndpoint.cs
  Endpoints/GetWorkItemsEndpoint.cs
  DependencyInjection/WorkItemsModule.cs
```

### Task 4.1 — Implement WorkItems domain

- **Purpose:** Enforce work-item name rules.
- **Guidance:**
  - Trim names.
  - Reject null, empty, or whitespace-only values.
  - Reject trimmed values longer than 200 characters.
  - Store assignee as a `Guid`.
  - Add no status or lifecycle fields.
- **Expected input:** Name and assignee ID.
- **Expected output:** Valid `WorkItem` or invalid outcome.
- **Acceptance criteria:** Rules hold and no status exists.
- **Tests:** Whitespace, trimming, 200 characters, and 201 characters.
- **Depends on:** Phase 3.

### Task 4.2 — Implement WorkItems storage

- **Purpose:** Write work items and provide assignee-filtered read DTOs.
- **Guidance:**
  - Use thread-safe collections.
  - Index by ID; filter reads by assignee.
  - Return DTOs from `IWorkItemReadStore`.
  - Return an empty collection for no matches.
- **Expected input:** `WorkItem` for writes or assignee `Guid` for reads.
- **Expected output:** Stored item or a DTO collection.
- **Acceptance criteria:** Reads contain only the requested assignee's items
  and never domain aggregates.
- **Tests:** One/multiple matches, another assignee, and no matches.
- **Depends on:** Task 4.1.

### Task 4.3 — Implement create-work-item command

- **Purpose:** Validate assignees across the module boundary.
- **Guidance:**
  - Call `IUserLookup.ExistsAsync` with the `Guid`.
  - Return not-found if false.
  - Persist only after successful lookup and domain creation.
  - Do not use a `User`, `UserId`, repository, or Users implementation.
- **Expected input:** Name and assignee ID.
- **Expected output:** Created DTO, invalid outcome, or assignee-not-found.
- **Acceptance criteria:** Unknown assignee produces not-found and nothing is
  persisted.
- **Tests:** Existing assignee, unknown assignee, and invalid name.
- **Depends on:** Tasks 4.1-4.2 and `IUserLookup`.

### Task 4.4 — Implement assigned-work-items query

- **Purpose:** Read assignments without checking user existence.
- **Guidance:**
  - Inject `IWorkItemReadStore` directly.
  - Do not call `IUserLookup`.
  - Never return null.
  - A valid unknown assignee returns an empty collection.
- **Expected input:** Assignee `Guid`.
- **Expected output:** Matching DTO collection or `[]`.
- **Acceptance criteria:** Query handler has no lookup, write repository, or
  domain aggregate dependency.
- **Tests:** Matches, no matches, and unknown user ID.
- **Depends on:** Task 4.2 and Phase 2.

### Task 4.5 — Add WorkItems endpoints and registrations

- **Purpose:** Expose create and list operations from the WorkItems module.
- **Guidance:**
  - Implement `POST /work-items`.
  - Implement `GET /work-items?assigneeId={id}`.
  - Use the FastEndpoints command bus for creation.
  - Inject the query handler for listing.
- **Expected input:** HTTP body or assignee query value.
- **Expected output:** WorkItem DTO or collection.
- **Acceptance criteria:** No direct Users assembly dependency exists.
- **Tests:** Integration tests in Phase 6.
- **Depends on:** Tasks 4.1-4.4.

### Phase acceptance criteria

- Work-item creation validates assignees.
- Unknown assignee creation has a not-found outcome.
- Listing never calls `IUserLookup`.
- No matches return an empty collection.
- `Task.WorkItems` does not reference `Task.Users`.

### Verification

```bash
dotnet build
dotnet test --filter "WorkItems"
```

### Done when

WorkItems is complete and only depends on the Users contract.

### Cuts if delayed

- Extra projection abstractions.
- Unsupported filtering or sorting.

### Risks

- Checking Users during list queries.
- Persisting before assignee validation.
- Leaking `UserId`.
- Adding status opportunistically.
- Returning `404` for an empty list.
