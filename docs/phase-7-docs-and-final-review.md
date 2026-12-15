# Phase 7 — README, AI journey, and final review

### Goal

Make architecture, decisions, execution, trade-offs, and verification results
reviewable.

### Why

The assignment explicitly evaluates the README and AI journey as well as code.

### Estimate

25-30 minutes.

### Prerequisites

- Phases 1-6 complete.
- Real build/test results available.

### Files

```text
README.md
requests.http
ai-journey/01-plan.md
ai-journey/prompts.md
ai-journey/toolchain.md
ai-journey/judgment.md
ai-journey/review.md
```

### Task 7.1 — Write the README

- **Purpose:** Give an interviewer a short architectural and operational
  explanation.
- **Include:**
  - Module boundaries and references.
  - FastEndpoints commands and direct query handlers.
  - Read-store separation.
  - Thread-safe in-memory persistence trade-off.
  - 200-character assumptions.
  - Build, run, test, and endpoint-exercise instructions.
- **Acceptance criteria:** An interviewer can build, run, and test from the
  documented steps.
- **Depends on:** Phase 6.

### Task 7.2 — Update the AI journey

- **Purpose:** Record how AI was used and where human judgment overrode it.
- **Guidance:**
  - Preserve `01-plan.md` as the approved plan.
  - Record only prompts, tools, models, and outcomes actually used.
  - Mark absent evidence as “not recorded.”
  - Move implementation checks from “needs verification” only after evidence
    exists.
- **Acceptance criteria:** The journey contains no invented or unsupported
  success claims.
- **Depends on:** Phase 6.

### Task 7.3 — Review boundaries and scope

- **Purpose:** Catch accidental infrastructure or dependency leakage.
- **Checks:**
  - WorkItems has no Users project reference.
  - Users domain types are absent from contracts.
  - Queries use read stores and return DTOs.
  - `Task.Cqrs` contains only two interfaces.
  - No MediatR, dispatcher, work-item status, event sourcing, database package,
    or large result framework exists.
  - Endpoints remain in their owning modules.
- **Acceptance criteria:** All checks match the approved plan.
- **Depends on:** Tasks 7.1 and 7.2.

### Task 7.4 — Perform final clean verification

- **Purpose:** Prove documented commands and API examples remain valid.
- **Steps:**
  - Run restore, build, and all tests.
  - Start the API.
  - Execute representative `requests.http` flows.
  - Record actual results.
- **Expected output:** A clean, reproducible submission state.
- **Acceptance criteria:** All documented commands and primary routes work.
- **Depends on:** Tasks 7.1-7.3.

### Phase acceptance criteria

- README is concise and executable.
- AI-journey records are factual.
- All approved dependencies, boundaries, and exclusions remain true.
- Final restore/build/test/HTTP checks pass.

### Verification

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Task.Api
```

### Done when

A reviewer can clone the repository, build and run it, exercise all four
endpoints, and inspect an accurate AI journey.

### Cuts if delayed

- Extended design prose.
- Optional screenshots or diagrams.
- Optional OpenAPI polish.

### Risks

- Documentation describes planned rather than implemented behavior.
- AI-journey claims are updated without evidence.
- Final verification is skipped.
- Last-minute cleanup breaks a passing build.
