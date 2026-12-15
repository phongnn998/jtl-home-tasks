# Toolchain

## AI tools

- **GitHub Copilot in VS Code**
  - Used to analyze the assignment, create the implementation plan, implement
    each phase, generate tests, and review the implementation.

- **OpenAI Codex**
  - Used to review the plan, challenge architectural decisions, review phase
    results, and prepare the final submission checklist.

## Models

- MAI Code 2

## Skills and MCP servers

- No additional AI skills were used.
- No MCP servers were used.

## Tools used

- Web URL retrieval for the two official assignment documents.
- NuGet package pages and package indexes to select a .NET 8-compatible
  FastEndpoints version.
- Workspace file inspection and search.
- Patch-based source and documentation editing.
- Bash for:
  - `dotnet new`
  - `dotnet sln`
  - `dotnet add reference`
  - `dotnet add package`
  - `dotnet restore`
  - `dotnet build`
  - `dotnet test`
  - `dotnet run`
  - `curl`
  - a temporary Python HTTP probe during API verification

## Project toolchain

- .NET SDK used for final verification: available SDK includes `8.0.428`.
- Target framework: `net8.0`.
- FastEndpoints: `7.2.0`.
- Test framework: xUnit `2.5.3`.
- Test SDK: `Microsoft.NET.Test.Sdk 17.8.0`.
- Test runner adapter: `xunit.runner.visualstudio 2.5.3`.
- HTTP integration testing: `Microsoft.AspNetCore.Mvc.Testing 8.0.34`.

## Final verification commands

```text
dotnet restore
dotnet build --no-restore -m:1
dotnet test --no-restore -m:1
dotnet run --no-build --project src/Task.Api/Task.Api.csproj --urls http://127.0.0.1:5092
curl --silent --show-error --output /tmp/jtl-final-phase7.txt --write-out '%{http_code}\n' http://127.0.0.1:5092/users/00000000-0000-0000-0000-000000000001
```

Actual final results:

- Restore: all projects up to date.
- Build: 0 warnings, 0 errors.
- Tests: 46 passed, 0 failed, 0 skipped.
- Startup: FastEndpoints registered 4 endpoints and the host started.
- Probe: the unknown user request returned `404`.

`requests.http` was created but not executed manually through a VS Code
HTTP-client extension; automated integration tests and direct HTTP probes
covered the API contract.
