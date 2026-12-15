# Phase 3 — Users module

### Goal

Deliver the Users domain, storage, command/query flows, endpoints, and
cross-module lookup.

### Why

Users supplies both two public APIs and the existence check required by the
WorkItems creation command.

### Estimate

45 minutes.

### Prerequisites

- Phases 1 and 2 complete.

### Projects and files

```text
src/Task.Users/
  Domain/User.cs
  Domain/UserId.cs
  Domain/Username.cs
  Application/Commands/CreateUserCommand.cs
  Application/Commands/CreateUserCommandHandler.cs
  Application/Commands/CreateUserResult.cs
  Application/Queries/GetUserByIdQuery.cs
  Application/Queries/GetUserByIdQueryHandler.cs
  Application/Queries/UserDto.cs
  Application/IUserWriteRepository.cs
  Application/IUserReadStore.cs
  Infrastructure/InMemoryUserStore.cs
  Infrastructure/UsersLookup.cs
  Endpoints/CreateUserEndpoint.cs
  Endpoints/GetUserEndpoint.cs
  DependencyInjection/UsersModule.cs
src/Task.Users.Contracts/IUserLookup.cs
```

### Task 3.1 — Implement Users domain

- **Purpose:** Enforce username rules in the domain.
- **Guidance:**
  - Trim username input.
  - Reject null, empty, or whitespace-only values.
  - Reject trimmed values longer than 200 characters.
  - Do not impose a character-set restriction.
  - Keep `User`, `UserId`, and `Username` internal where practical.
- **Expected input:** Raw username.
- **Expected output:** Valid `User`, or a small explicit invalid outcome.
- **Acceptance criteria:** Trimming, required-value, and 200-character rules
  are enforced; Unicode and punctuation are not artificially rejected.
- **Tests:** Blank, whitespace, trimmed value, 200 characters, 201 characters,
  and non-ASCII/punctuation.
- **Depends on:** Phase 2.

### Task 3.2 — Implement thread-safe Users storage

- **Purpose:** Persist and query users while enforcing atomic uniqueness.
- **Guidance:**
  - Use thread-safe collection types.
  - Maintain an atomic case-insensitive uniqueness check/index.
  - Keep one implementation capable of serving the module's write repository
    and read store without exposing the collection.
  - `IUserReadStore` returns DTOs or null, not `User`.
- **Expected input:** `User` for writes or `Guid` for reads.
- **Expected output:** Created/duplicate result or a User DTO.
- **Acceptance criteria:** One case-insensitive user can exist; concurrent
  duplicates cannot both succeed.
- **Tests:** Create/read, `"Alex"` versus `"alex"`, and concurrent duplicates.
- **Depends on:** Task 3.1.

### Task 3.3 — Define and implement the Users contract

- **Purpose:** Let WorkItems test user existence without referencing Users.
- **Files:** `IUserLookup.cs`, `UsersLookup.cs`.
- **Contract:**

  ```csharp
  public interface IUserLookup
  {
      Task<bool> ExistsAsync(
          Guid userId,
          CancellationToken cancellationToken);
  }
  ```

- **Expected input:** Public `Guid`.
- **Expected output:** Whether the user exists.
- **Acceptance criteria:** The contract exposes neither `User` nor `UserId`.
- **Tests:** Existing and unknown IDs.
- **Depends on:** Task 3.2.

### Task 3.4 — Implement the create-user command

- **Purpose:** Use FastEndpoints' command bus for user creation.
- **Guidance:**
  - The endpoint sends `CreateUserCommand`.
  - The handler creates the domain entity and calls the write repository.
  - Return small explicit outcomes for created, invalid, and duplicate.
  - Do not use exceptions for normal outcomes.
- **Expected input:** Raw username.
- **Expected output:** User DTO or an invalid/duplicate outcome.
- **Acceptance criteria:** Valid data creates; invalid data and duplicates do
  not enter persistence.
- **Tests:** Valid, invalid, duplicate, and case-insensitive duplicate.
- **Depends on:** Tasks 3.1 and 3.2.

### Task 3.5 — Implement the get-user query

- **Purpose:** Use the custom direct-injection query path.
- **Guidance:**
  - `GetUserByIdQuery` implements `IQuery<...>`.
  - Its handler depends only on `IUserReadStore`.
  - Return a User DTO or an explicit not-found outcome.
  - Do not use the write repository or return an aggregate.
- **Expected input:** Valid `Guid`.
- **Expected output:** User DTO or not-found.
- **Acceptance criteria:** Existing users return; unknown valid IDs do not.
- **Tests:** Existing and missing IDs.
- **Depends on:** Tasks 2.1 and 3.2.

### Task 3.6 — Add Users endpoints and registrations

- **Purpose:** Expose `POST /users` and `GET /users/{id}` from the module.
- **Guidance:**
  - Endpoints bind input, dispatch/invoke the application handler, and map the
    result.
  - Return DTOs, never domain entities.
  - Register store, query handler, command handler, and `IUserLookup`.
- **Expected input:** HTTP request data.
- **Expected output:** User DTO or documented status.
- **Acceptance criteria:** Both endpoint classes reside in `Task.Users`.
- **Tests:** Integration tests in Phase 6.
- **Depends on:** Tasks 3.3-3.5.

### Phase acceptance criteria

- Valid users are created and retrieved.
- Duplicate casing conflicts.
- Unknown valid IDs produce a not-found outcome.
- `IUserLookup` accepts only a `Guid`.
- The query handler depends only on `IUserReadStore`.

### Verification

```bash
dotnet build
dotnet test --filter "Users"
```

### Done when

The Users flows compile and focused Users tests pass.

### Cuts if delayed

- Separate files for trivially small request/response types.
- Nonessential value-object helpers.

### Risks

- Non-atomic uniqueness checks.
- Returning domain entities from queries.
- Exposing `UserId`.
- Throwing for duplicate usernames.
