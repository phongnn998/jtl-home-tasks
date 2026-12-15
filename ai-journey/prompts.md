# Key Prompts

The entries below are curated excerpts from prompts actually provided during
the planning conversation. They are organized by design decision rather than
presented as a complete raw transcript.

## Assignment source review

> Read these official assignment files directly ... If you cannot access either
> URL, tell me clearly and do not guess their contents.

> Act as a senior .NET backend engineer. Do not create or modify application
> source code yet.

The requested analysis covered functional requirements, technical
requirements, deliverables, evaluation criteria, AI-journey requirements,
ambiguities, architecture, CQRS, boundaries, tests, a 2-4 hour plan, and risks.

## CQRS and persistence corrections

> Database: use in-memory db for this project

> Do not use MediatR due to it commercial now

> We already have FastEndpoints, so I would ultilize FastEndpoints command bus
> for CQRS implementation as well

> Commands use FastEndpoints' command bus.

> Queries use custom IQuery<TResponse> and IQueryHandler<TQuery, TResponse>.
>
> Query handlers are injected directly into endpoints.
>
> Do not add a custom dispatcher.

The prompt was later clarified:

> Only the required FastEndpoints and test packages.
> Implement in-memory repositories using thread-safe collections.

## Project structure and references

> Resolve the project structure using this minimal modular design:
>
> Task.Api, Task.Users, Task.Users.Contracts, Task.WorkItems

> Do not create separate Domain, Application, and Infrastructure projects for
> every module.

The required dependency direction was then stated explicitly:

> Task.Api -> Task.Users
>
> Task.Api -> Task.WorkItems
>
> Task.WorkItems -> Task.Users.Contracts
>
> Task.WorkItems must not reference Task.Users.

## API behavior

> GET /users/{id} returns 404 when the user does not exist.
>
> GET /work-items?assigneeId={id} returns 200 with an empty array when there
> are no matching work items, including an unknown user ID.

The final HTTP contract prompt added `400` behavior and duplicate/unknown
assignee mappings:

> POST /users: 201 Created, 400 for an invalid username, 409 for a duplicate
> username

> GET /users/{id}: 200 OK, 400 for an invalid GUID, 404 when the user does not
> exist

> POST /work-items: 201 Created, 400 for invalid input, 404 when the assignee
> user does not exist

> GET /work-items?assigneeId={id}: 200 OK with matching work items, 400 when
> assigneeId is missing or invalid, 200 OK with an empty array when there are
> no matches, including an unknown user ID

## Contract and scope corrections

> Define the Users contract explicitly as an interface that accepts a Guid user
> ID and does not expose the User entity or UserId domain type.

> Do not add work-item status.
>
> Keep architecture tests optional. Prioritize domain, handler, and integration
> tests.

> Do not create a large SharedKernel. If shared query interfaces require a
> shared project, keep it minimal and explain why.

## Final documentation prompt

> Review the planning work completed so far for this assignment and document it
> for interviewer review.
>
> Do not modify application source code. Do not invent prompts, tools, models,
> tests, or decisions. Mark missing information as “not recorded” and unverified
> technical behavior as “needs verification.”

No implementation prompts have been recorded because implementation has not
started.
