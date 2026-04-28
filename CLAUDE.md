# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository Purpose

This is a mono-repo of reusable .NET class libraries. Each library lives in its own project under `src/` with corresponding tests under `tests/`.

## Requirements

- **.NET 10** is required for all projects. The SDK version is pinned in `global.json`.
- All projects inherit shared settings from `Directory.Build.props` (target framework, nullable, warnings-as-errors, code analysis level).

## Build & Test Commands

```bash
# Restore + build everything
dotnet build

# Run all tests
dotnet test

# Run tests for a single project
dotnet test tests/MyLib.Tests

# Run a single test by fully-qualified name
dotnet test --filter "FullyQualifiedName~MyNamespace.MyClass.MyTest"

# Build a specific project
dotnet build src/MyLib

# Pack a library as NuGet package
dotnet pack src/MyLib -c Release
```

## Project Layout

```
src/
  <LibraryName>/          # Each library is its own .csproj
tests/
  <LibraryName>.Tests/    # xUnit test project, mirrors src/ structure
```

When adding a new library:
1. Create the project: `dotnet new classlib -o src/<Name>`
2. Create the test project: `dotnet new xunit -o tests/<Name>.Tests`
3. Add reference: `dotnet add tests/<Name>.Tests reference src/<Name>`
4. Add both to the solution: `dotnet sln add src/<Name> tests/<Name>.Tests`

## Code Style & Conventions

Enforced via `.editorconfig` and `Directory.Build.props` (warnings-as-errors + `AnalysisLevel=latest-all`). Key rules:

### Naming
| Element | Style | Example |
|---|---|---|
| Types, public members | PascalCase | `UserService`, `GetById` |
| Private fields | _camelCase | `_logger` |
| Locals, parameters | camelCase | `userId` |
| Interfaces | I-prefix | `IUserRepository` |
| Async methods | Async suffix | `SaveAsync` |
| Constants | PascalCase | `MaxRetryCount` |

### Style
- **File-scoped namespaces** (enforced — `namespace Foo;` not `namespace Foo { }`)
- **Primary constructors** preferred for dependency injection
- `var` only when the type is apparent from the right-hand side
- Braces required on all control flow blocks
- System usings sorted first, outside namespace

### SOLID Principles

These are actively enforced during code review:

- **Single Responsibility** — one class, one reason to change. Don't mix data access, business logic, and presentation.
- **Open/Closed** — extend behavior through abstractions (interfaces, strategy pattern), not by modifying existing code.
- **Liskov Substitution** — subtypes must honor the base contract. Never throw `NotSupportedException` from an override.
- **Interface Segregation** — keep interfaces small and focused. Split fat interfaces.
- **Dependency Inversion** — depend on abstractions. No `new ServiceX()` inside business logic; inject via constructor.

### Clean Code Guidelines

- Methods do one thing and are short
- No magic numbers/strings — use constants or enums
- No dead code or commented-out code
- Prefer early returns / guard clauses over deep nesting
- Use `readonly` on fields that don't change after construction
- Prefer `record` for immutable DTOs
- Use `CancellationToken` in async I/O methods
- Dispose resources with `using` / `await using`
- No null-forgiving operator (`!`) without a justifying comment

## Agents

| Agent | Location | Purpose |
|---|---|---|
| `code-reviewer` | `.claude/agents/code-reviewer.md` | Full code review: SOLID, naming, clean code, security, architecture |

Claude auto-delegates to agents based on task context. You can also invoke them directly via `/agents`.

## Skills (Slash Commands)

| Command | Purpose |
|---|---|
| `/clean-code [path]` | Analyze C# files for clean code violations and SOLID breaches |
| `/code-review [base]` | Review recent code changes (staged, unstaged, or vs a branch) |
| `/new-library <Name>` | Scaffold a new class library + test project and add to solution |

## Project Settings

`.claude/settings.json` auto-allows `dotnet *` and `git *` bash commands and disables .NET CLI telemetry.
