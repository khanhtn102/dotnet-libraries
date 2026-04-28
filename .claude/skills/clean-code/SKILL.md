---
name: clean-code
description: Analyzes C# code for clean code violations, SOLID principle breaches, and refactoring opportunities
user-invocable: true
allowed-tools: Read Grep Glob
argument-hint: "[file-or-folder-path]"
---

# Clean Code Analysis

Analyze the specified C# files for clean code violations and SOLID principle breaches.

**Target:** $ARGUMENTS (if empty, analyze all files under `src/`)

## What to Check

1. **Single Responsibility** — classes/methods doing more than one thing
2. **Naming** — unclear names, wrong casing, missing conventions (_prefix, I-prefix, Async suffix)
3. **Complexity** — methods longer than 20 lines, deep nesting (3+ levels), high branching
4. **Magic values** — hardcoded numbers or strings that should be constants/enums
5. **Dead code** — unused methods, variables, commented-out blocks, unreachable code
6. **Duplication** — copy-pasted logic across files
7. **Dependency Inversion** — concrete instantiation (`new ServiceX()`) inside business logic
8. **Interface Segregation** — fat interfaces forcing empty implementations
9. **Nullable misuse** — null-forgiving operator (`!`) without justification, missing null checks at boundaries
10. **Resource management** — missing `using`/`await using`, undisposed `IDisposable`

## How to Report

For each violation found:

| Severity | Location | Issue | Fix |
|----------|----------|-------|-----|
| CRITICAL/MAJOR/MINOR | `file:line` | What's wrong | How to fix it |

End with a one-line summary of overall code health.
