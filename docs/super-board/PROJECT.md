# Auth0 Management — project brief

Server-rendered Blazor Web App (.NET 11, C# 14, Tailwind CSS v4) that lets an Admin manage the Users and Roles of
one Auth0 Tenant, through the Auth0 Management API.

## State (2026-12-09)

Skeleton. `src/` and `tests/` are empty; no solution file yet. Planned layout: `docs/CONTRIBUTING.md` → Folder
structure.

## Stack

| Area | Choice |
|---|---|
| UI | Blazor Web App, server-rendered, Tailwind CSS v4 |
| Auth | Auth0 login + role-based authorization (Admin policy) |
| Back end | Auth0 Management API, called server-side only |
| Hosting (local, E2E) | .NET Aspire AppHost |
| Architecture | Vertical Slice — `src/UI/Components/Features/<Feature>/` |
| Errors / validation | `Result` / `Result<T>` · FluentValidation |
| Tests | xUnit v3, FluentAssertions, NSubstitute, bUnit, Playwright on Microsoft.Testing.Platform |
| Packages | Central Package Management, `Directory.Packages.props` |

## Build and verify

`dotnet restore` · `dotnet build` · `dotnet test` (SDK pinned in `global.json`).

## Risk areas

Most Users/Roles features touch Auth0 and the Admin policy, so many PRs count as auth changes, and super-board's
merge policy sends those to a human.
