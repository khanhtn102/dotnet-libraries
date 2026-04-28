---
name: new-library
description: Scaffolds a new .NET class library with its test project, adds both to the solution, and sets up the folder structure
user-invocable: true
allowed-tools: Bash Read Write
argument-hint: "<LibraryName>"
---

# Scaffold New Library

Create a new .NET class library and its corresponding test project.

**Library name:** $ARGUMENTS

## Steps

1. Validate the name is PascalCase and non-empty.
2. Create the class library:

   ```bash
   dotnet new classlib -o src/$ARGUMENTS
   ```

3. Create the xUnit test project:

   ```bash
   dotnet new xunit -o tests/$ARGUMENTS.Tests
   ```

4. Add project reference from tests to source:

   ```bash
   dotnet add tests/$ARGUMENTS.Tests reference src/$ARGUMENTS
   ```

5. Add both projects to the solution:

   ```bash
   dotnet sln add src/$ARGUMENTS tests/$ARGUMENTS.Tests
   ```

6. Remove the auto-generated `Class1.cs` from the class library.
7. Verify the solution builds:

   ```bash
   dotnet build
   ```

8. Report what was created and confirm the build succeeded.
