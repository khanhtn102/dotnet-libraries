---
name: code-review
description: Reviews recent code changes (staged, unstaged, or between branches) for quality, correctness, and standards compliance
user-invocable: true
allowed-tools: Read Grep Glob Bash
argument-hint: "[base-branch or commit-range]"
---

# Code Review

Review code changes for quality, correctness, and adherence to project standards.

## Steps

1. **Determine the diff to review:**
   - If `$ARGUMENTS` is provided, use it as the base (e.g., `git diff $ARGUMENTS`).
   - Otherwise, check for staged changes (`git diff --cached`), then unstaged (`git diff`), then compare against `main` (`git diff main...HEAD`).
2. **Read each changed file in full** to understand context around the diff.
3. **Apply the review checklist** below to every change.

## Review Checklist

- **Correctness**: Does the code do what it claims? Edge cases handled?
- **Naming**: PascalCase types/members, _camelCase private fields, camelCase locals, I-prefix interfaces, Async suffix
- **SOLID**: Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion
- **Clean Code**: No magic values, no dead code, short methods, guard clauses over nesting
- **Security**: No hardcoded secrets, parameterized queries, input validation at boundaries
- **Async patterns**: CancellationToken on I/O methods, proper `await using`, no sync-over-async
- **Nullable**: Correct use of nullable reference types, no unjustified `!` operator
- **Tests**: Are new code paths covered? Do test names describe the scenario?

## Output Format

```
**[SEVERITY]** file_path:line_number
Issue: <what's wrong>
Suggestion: <how to fix>
```

Severities: **CRITICAL** (bugs, security) | **MAJOR** (design, SOLID) | **MINOR** (style, naming)

End with: issues count by severity + one sentence on overall quality.
