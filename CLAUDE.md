# CLAUDE.md

Auth0 Management is a server-rendered Blazor Web App (.NET 11, C# 14, Tailwind CSS v4) that lets an Admin manage the
Users and Roles of one Auth0 Tenant. `docs/CONTRIBUTING.md` holds the planned folder layout and design tenets; read it
before adding a project or folder.

## Current state

The repository is a skeleton. `src/` and `tests/` are empty, and the solution, `CONTEXT.md`, `factory/`,
`Directory.Packages.props` and `.claude/rules/` are planned but not yet created. Create them at the paths
`docs/CONTRIBUTING.md` names, and update this section as they land.

## Build and test

- `global.json` pins SDK 11.0.100 and selects **Microsoft.Testing.Platform** as the test runner, so `dotnet test` runs
  in MTP mode: filter and coverage options go after `--`, using MTP syntax (for example `-- --filter-method`).
- NuGet versions go in `Directory.Packages.props` (Central Package Management); a `.csproj` carries no `Version=`.
- Test projects are named `<Project>.Tests.<Kind>`, Kind being `Unit`, `Integration` or `E2E`, and use xUnit v3,
  FluentAssertions, NSubstitute, bUnit and Playwright.

## Code standards

`docs/CODING_STANDARDS.md` indexes the standards: one `.claude/rules/<area>.md` per area (`csharp`, `blazor`,
`architecture`, `testing`), each with a `paths:` header so it loads only for matching files. Read it before adding or
changing a standard; this file holds only the rules that apply everywhere. None of those rules files exist yet.

`.editorconfig` is the source of truth for formatting and naming, and wins over any rules file. The rules most easily
missed: tabs (width 2) in C#, Razor, JSON and project files; spaces in Markdown and YAML; explicit types over `var`; LF
line endings.

Code is organised by Vertical Slice Architecture: one folder per feature under `src/UI/Components/Features/`. Expected
failures return `Result`/`Result<T>`; requests are validated with FluentValidation.

## Auth0 and Management API security

These apply everywhere:

- Auth0 client secrets and Management API credentials live in user secrets or environment variables, never in
  `appsettings*.json` or source.
- The Management API token stays on the server: call the Management API only from server-side code, behind the Admin
  authorization policy.
- Every page and handler that reads or changes Users or Roles requires the Admin policy.

## Workflow

- Every change starts from an issue. Branch as `feature/{issue}-{slug}` or `fix/{issue}-{slug}` off `main`.
- Every changed behaviour ships with tests; a PR without them is not merged.
- Markdown wraps at 120 columns; YAML must pass `yamllint` with `.yamllint.yml`.
