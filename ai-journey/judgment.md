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
encapsulation, but the actual visibility requirement still needs runtime
verification.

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

## Needs verification

No implementation evidence exists yet. The following require verification:

- FastEndpoints package version and API compatibility.
- Endpoint discovery across the Users and WorkItems assemblies.
- Dependency injection registration for modules, repositories, read stores,
  command handlers, and query handlers.
- Repository thread-safety and atomic, case-insensitive username uniqueness
  under concurrent requests.
- Project build.
- Test execution and coverage of the planned scenarios.
- Actual HTTP response status codes, response bodies, and validation behavior.

## Current status

Planning is complete, but no application source code has been created, no
application project has been scaffolded, and no package restore, build, test,
or runtime verification has occurred.
