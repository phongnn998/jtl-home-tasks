# Prompt Record

This file records the substantive user prompts used during planning and
implementation. Runtime system reminders, IDE metadata, attachment wrappers,
and assistant/tool responses are excluded.

## 1. Assignment analysis

> Read these official assignment files directly:
>
> 1. https://raw.githubusercontent.com/jtl-software/take-home-tasks/main/senior-backend-engineer/instructions.md
> 2. https://raw.githubusercontent.com/jtl-software/take-home-tasks/main/README.md
>
> If you cannot access either URL, tell me clearly and do not guess their
> contents.
>
> Act as a senior .NET backend engineer. Do not create or modify application
> source code yet.
>
> Analyze functional requirements, technical requirements, deliverables,
> evaluation criteria, AI-journey requirements, ambiguous requirements,
> recommended architecture, CQRS approach, module boundaries, testing
> strategy, a realistic 2-4 hour implementation plan, and risks and scope
> cutting options. Keep the solution small, clear, and interview-ready.

## 2. CQRS and persistence corrections

> After reviewing draft, I would apply these corrections:
> - Database: use in-memory db for this project
> - CQRS approach:
>   - Do not use MediatR due to it commercial now
>   - We already have FastEndpoints, so I would utilize FastEndpoints command
>     bus for CQRS implementation as well
>     - Commands use FastEndpoints' command bus.
>     - Queries use custom IQuery<TResponse> and
>       IQueryHandler<TQuery, TResponse>.
>     - Query handlers are injected directly into endpoints.
>     - Do not add a custom dispatcher.

## 3. Minimal modular project structure

> Resolve the project structure using this minimal modular design:
>
> src/
>   Task.Api/
>   Task.Users/
>   Task.Users.Contracts/
>   Task.WorkItems/
>
> tests/
>   Task.Tests/
>
> Inside Task.Users and Task.WorkItems use:
> Domain/
> Application/
> Infrastructure/
> Endpoints/
>
> Do not create separate Domain, Application, and Infrastructure projects for
> every module.

## 4. Dependency direction

> Use these dependencies:
>
> Task.Api -> Task.Users
>
> Task.Api -> Task.WorkItems
>
> Task.WorkItems -> Task.Users.Contracts
>
> Task.WorkItems must not reference Task.Users.

## 5. Explicit query behavior

> Make query behavior explicit:
> - GET /users/{id} returns 404 when the user does not exist.
> - GET /work-items?assigneeId={id} returns 200 with an empty array when there
>   are no matching work items, including an unknown user ID.

## 6. Scope corrections

> - Do not add work-item status.
> - Keep architecture tests optional. Prioritize domain, handler, and
>   integration tests.

> Do not create a large SharedKernel. If shared query interfaces require a
> shared project, keep it minimal and explain why.

## 7. Create the original plan

> now create ai-journey/plan.md base on your analyze and my decisions

## 8. Persistence and package refinement

> Only the required FastEndpoints and test packages.
> Implement in-memory repositories using thread-safe collections.

## 9. HTTP status correction prompt

> I would correct http status and some missing response code:
>
> POST /users
> - 201 Created
> - 400 Invalid username
> - 409 Duplicate username
>
> GET /users/{id}
> - 200 OK
> - 404 Not Found
>
> POST /work-items
> - 201 Created
> - 400 Invalid input
> - 404 Unknown assignee
>
> GET /work-items?assigneeId={id}
> - 200 OK with an empty array when there are no matches
>
> give me a promt to update it

## 10. Public Users contract

> Define the Users contract explicitly as an interface that accepts a Guid user
> ID and does not expose the User entity or UserId domain type. Using Guid in
> the public contract avoids leaking the Users module's internal UserId type
> into WorkItems.

## 11. Final planning decisions

> The implementation plan is close to final. Update it with the following
> decisions.
>
> Do not create or modify application source code. Return only the revised
> implementation plan.

The same prompt finalized:

- Exact API status behavior for all four endpoints.
- Request and response shapes.
- Username required after trimming, maximum 200 characters, case-insensitive
  uniqueness, and no character-set restriction.
- Work-item name required after trimming with a maximum of 200 characters.
- The 200-character limits as explicit design assumptions.
- `IUserReadStore` and `IWorkItemReadStore`.
- Query handlers depending only on read stores and returning DTOs.
- Endpoint ownership and public/internal visibility.
- Explicit application results for expected business failures.
- `InternalsVisibleTo` only where needed.
- No MediatR, custom dispatcher, status/lifecycle, event sourcing, separate
  read/write databases, mandatory architecture suite, or unnecessary shared
  abstractions.

## 12. Initial AI-journey documentation

> Review the planning work completed so far for this assignment and document it
> for interviewer review.
>
> Do not modify application source code. Do not invent prompts, tools, models,
> tests, or decisions. Mark missing information as "not recorded" and
> unverified technical behavior as "needs verification."
>
> Create or update ai-journey/01-plan.md, prompts.md, toolchain.md,
> judgment.md, and review.md.

## 13. Engineering judgment structure

> Update ai-journey/judgment.md so it clearly documents both AI assistance and
> my own engineering judgment.
>
> Do not modify application source code.
> Do not invent decisions, tools, prompts, tests, or verification results.
>
> Use these sections:
>
> # Engineering Judgment
> ## What AI helped with
> ## Decisions I made
> ## AI suggestions accepted
> ## AI suggestions changed or rejected
> ## Trade-offs
> ## What remains unverified
> ## Current status

## 14. Requested verification update

> - FastEndpoints API compatibility — verified by successful build and endpoint
>   integration tests.
> - Endpoint discovery — verified by HTTP integration tests for all four routes.
> - DI registration — verified when the application starts and all integration
>   tests resolve their handlers and stores.
> - Username uniqueness — verified by duplicate-name tests and a concurrent
>   repository test.
> - Build — dotnet build passed.
> - Tests — dotnet test passed.
> - HTTP behavior — verified through integration tests and requests.http.

This claim was later corrected by the explicit planning-only verification
instructions.

## 15. AI-journey contradiction audit

> Review the entire ai-journey/ folder for contradictions and inaccurate
> verification claims.
>
> Apply these corrections:
> 1. The project is still in the planning phase.
> 2. No application source code has been created.
> 3. No application project has been scaffolded.
> 4. No package restore, build, tests, or runtime verification has occurred.
> 5. Move success claims into a Needs verification section.
> 6. Do not claim implementation has completed.
> 7. Fix the IQuery<TResponse> C# example.
> 8. Replace references to deleted plan.md with 01-plan.md.
> 9. Update toolchain.md to list only tools actually used.
> 10. Record Codex only if it was actually used.
> 11. Record MCP servers and skills as None used if none were used.
> 12. Remove Location header conventions unless approved.
> 13. Preserve approved decisions.

## 16. Detailed phase plan request

> Read ai-journey/01-plan.md and inspect the current repository.
>
> Act as a senior .NET backend engineer. Do not create or modify application source code yet.
> Break the approved implementation plan into 5-7 practical phases. Each phase
> must produce a small, independently verifiable increment and stay within the
> overall 2-4 hour time box.

The prompt required phase names, goals, rationale, estimates, prerequisites,
files, implementation tasks, observable acceptance criteria, tests,
verification, done criteria, scope cuts, and risks.

> Create detail implementation plan for each phase, and update it to docs/
> folder

> each phase should be in a seprate file

## 17. Phase 1 implementation

> Implement Phase 1 only from docs/phase-1-scaffold-and-host.md.
>
> Before editing:
> - Read ai-journey/01-plan.md
> - Read docs/implementation-plan.md
> - Read the complete Phase 1 document
> - Verify the installed .NET SDK and FastEndpoints package/API requirements
>
> Create only:
> - The solution
> - The approved .NET 8 projects
> - Correct project references
> - Minimal package references
> - The minimal API host
>
> Do not implement users, work items, commands, queries, repositories, or
> business logic.
>
> After implementation, run restore and build, verify the project reference
> graph, verify the host starts, show changed files, and report actual
> commands and results.

## 18. Phase 2 implementation

> Implement Phase 2 only from docs/phase-2-cqrs-and-shared-setup.md.
>
> Create:
> - IQuery<TResponse>
> - IQueryHandler<TQuery, TResponse>
> - UsersModule registration
> - WorkItemsModule registration
> - Explicit host registration
> - FastEndpoints assembly-discovery configuration
>
> Do not implement domain entities, repositories, endpoints, or business
> behavior.
>
> Run the planned build verification and report actual results.
> Do not modify the AI journey yet.

## 19. Phase 3 implementation

> Implement Phase 3 only from docs/phase-3-users-module.md.
>
> Preserve username trimming, required username, maximum 200 characters, no
> artificial character-set restriction, case-insensitive uniqueness,
> thread-safe atomic duplicate protection, and IUserLookup as the only public
> cross-module contract.
>
> Use FastEndpoints command bus for create-user.
> Use a directly injected query handler for get-user.
> Query handlers must depend only on IUserReadStore and return DTOs.
>
> Do not implement WorkItems.
>
> Run focused Users tests and build verification. Report only actual results.

## 20. Missing Phase 3 tests

> Review the completed Phase 3 implementation.
>
> Do not change production code.
>
> Add only the missing focused tests:
> 1. Verify GetUserByIdQueryHandler returns null when the read store has no
>    user.
> 2. Verify UsersLookup.ExistsAsync returns true for an existing user.
> 3. Verify UsersLookup.ExistsAsync returns false for an unknown user.
>
> Run the Users tests afterward and report the actual result.
> Do not modify WorkItems or implement Phase 4.

## 21. Phase 3 boundary review

> Verify Phase 3 boundaries without changing files.
>
> Check and report:
> 1. Task.Users references only Task.Users.Contracts and Task.Cqrs.
> 2. Task.WorkItems does not reference Task.Users.
> 3. Domain types, repositories, stores, and handlers are internal where
>    practical.
> 4. IUserLookup exposes only Guid and CancellationToken.
> 5. GetUserByIdQueryHandler depends only on IUserReadStore.
> 6. Queries return DTOs and never expose User or UserId.
> 7. The in-memory store is registered as a singleton.
> 8. Users endpoints are discovered through the Users assembly.
>
> Return findings only.

## 22. Record Phase 3 evidence

> Update ai-journey/review.md and ai-journey/judgment.md with the actual Phase 3
> evidence.
>
> Record only verified facts and do not claim the full assignment is complete.

The prompt specified recording FastEndpoints version, build result, test count,
Users endpoint tests, duplicate and concurrent uniqueness tests, DI evidence,
and endpoint discovery, while leaving WorkItems and final verification pending.

## 23. Record Phase 1-3 evidence

> Record verified implementation evidence for Phases 1, 2, and 3.
>
> Before editing, inspect the repository and run the necessary verification
> commands. Use only actual command output and existing tests.
>
> Update only ai-journey/review.md and ai-journey/judgment.md.
>
> Record each requested phase item as Verified, Not yet verified, or Not
> applicable, including exact commands and actual results.
>
> Do not modify application source code.

## 24. Phase 4 implementation

> Implement Phase 4 only from docs/phase-4-workitems-module.md.
>
> Preserve work-item name trimming, required name, maximum 200 characters,
> assignee stored as Guid, unknown-assignee application not-found outcome,
> WorkItems references to Task.Users.Contracts only, list queries without user
> existence checks, and no status/lifecycle.
>
> Use FastEndpoints command bus for creation and a directly injected query
> handler depending only on IWorkItemReadStore for listing.
>
> Run focused WorkItems tests and build verification. Report actual results
> only.

## 25. Record Phase 4 evidence

> Update only ai-journey/review.md and ai-journey/judgment.md.
>
> Record actual verified Phase 4 evidence for the domain, validation,
> thread-safe store, IUserLookup command flow, unknown assignee, read-store-only
> query, empty behavior, endpoint integration tests, project references, and
> the result of dotnet test --no-restore -m:1.
>
> Do not claim the full assignment is complete. Keep final review,
> README, requests.http, and final HTTP verification pending.

## 26. Phase 5 implementation and verification

> Implement Phase 5 only from docs/phase-5-api-and-error-mapping.md.
>
> Verify the exact POST/GET Users and WorkItems status behaviors.
>
> Verify endpoint discovery, dependency injection, response DTO shapes, no
> exception-based business outcomes, and correct store lifetimes.
>
> Run build and API startup verification. Report actual results only.

## 27. Complete prompt record

> Recod all prompt that i did use so far and store it to ai-journey/prompts.md,
> so that i can show it to interviewer

## 28. Phase 5 final evidence

> Update only ai-journey/review.md and ai-journey/judgment.md.
>
> Record actual Phase 5 evidence for build/test results, FastEndpoints version,
> endpoint discovery, DI, exact HTTP behavior, response DTO shapes, empty list
> behavior, GUID errors, duplicate usernames, unknown assignees, and the
> WorkItems reference boundary.
>
> Do not claim manual requests.http verification unless it was performed.
> Do not claim the entire assignment is complete.

## 29. Exact GET response-shape test

> Do not change production code.
>
> Update only the Users integration tests.
>
> Add an exact JSON property assertion for the successful GET /users/{id}
> response. The response must contain exactly id and username.
>
> Run dotnet build --no-restore -m:1 and dotnet test --no-restore -m:1.

## 30. Phase 6 implementation

> Implement Phase 6 only from docs/phase-6-tests-and-verification.md.
>
> Add or complete requests.http, missing domain/handler/integration tests, and
> complete HTTP contract coverage. Verify all routes and statuses, exact
> response fields, empty results, invalid/missing assigneeId, duplicate
> usernames, unknown resources, concurrent uniqueness, isolated state, and no
> test-order dependency.
>
> Run dotnet restore, dotnet build --no-restore -m:1, and
> dotnet test --no-restore -m:1.

## 31. Record Phase 6 evidence

> Update only ai-journey/review.md and ai-journey/judgment.md.
>
> Record the 46-test result, root requests.http, domain/handler/repository/
> concurrency/integration coverage, test-state isolation, and route/status
> coverage.
>
> Keep manual requests.http execution pending unless it was performed.
> Do not claim the final assignment is complete.

## 32. Phase 7 documentation and final review

> Implement Phase 7 only from docs/phase-7-docs-and-final-review.md.
>
> Update README.md, ai-journey/prompts.md, ai-journey/toolchain.md,
> ai-journey/judgment.md, and ai-journey/review.md.
>
> Use only evidence from executed commands and tests.
>
> Document what AI suggested, what I decided, what was rejected, actual
> commands and results, and known limitations.
