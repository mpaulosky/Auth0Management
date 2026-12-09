# AGENTS.md

Auth0 Management: server-rendered Blazor Web App (.NET 11, C# 14, Tailwind CSS v4) that lets an Admin manage the
Users and Roles of one Auth0 Tenant.

## Current state

Early skeleton. Landed: `Auth0Management.slnx`, `Directory.Packages.props`, `NuGet.config`, `src/Domain`
(`Result`, `Result<T>`, `ResultError`), `tests/Domain.Tests.Unit`, the `src/UI` app shell (interactive server
render mode, no Auth0 yet) and `tests/UI.Tests.Unit` (bUnit). Planned, not yet created: `CONTEXT.md`, `factory/`,
`.claude/rules/`, Tailwind, the Aspire projects. Create them at the paths `docs/CONTRIBUTING.md` names; update this
section as they land.

## Commands

| Task | Command | Note |
|---|---|---|
| Restore | `dotnet restore` | |
| Build | `dotnet build` | |
| Test | `dotnet test` | `global.json` pins SDK 11.0.100 + selects **Microsoft.Testing.Platform** → MTP mode |
| Test, filtered / coverage | `dotnet test -- --filter-method <name>` | MTP options go AFTER `--`, MTP syntax |
| Lint YAML | `yamllint -c .yamllint.yml .` | |

## Where things live

| What | Where |
|---|---|
| Planned folder layout, design tenets | `docs/CONTRIBUTING.md` — read BEFORE adding a project or folder |
| Standards index | `docs/CODING_STANDARDS.md` — read BEFORE adding or changing a standard |
| Per-area standards | `.claude/rules/<area>.md` (`csharp`, `blazor`, `architecture`, `testing`), each with `paths:` header so it loads only for matching files. None exist yet |
| Formatting + naming | `.editorconfig` — source of truth; wins over any rules file |
| NuGet versions | `Directory.Packages.props` (Central Package Management) |
| Features | `src/UI/Components/Features/<Feature>/` — one folder per feature |

This file holds only rules that apply everywhere.

## Conventions

| Area | Rule |
|---|---|
| Packages | Versions ONLY in `Directory.Packages.props`. A `.csproj` NEVER carries `Version=` |
| Test projects | Name `<Project>.Tests.<Kind>`, Kind = `Unit` · `Integration` · `E2E` |
| Test stack | xUnit v3, FluentAssertions, NSubstitute, bUnit, Playwright |
| Indent | Tabs (width 2) in C#, Razor, JSON, project files · spaces in Markdown, YAML |
| Types | Explicit types over `var` |
| Line endings | LF |
| Architecture | Vertical Slice Architecture: one folder per feature under `src/UI/Components/Features/` |
| Errors | Expected failures return `Result` / `Result<T>` |
| Validation | Requests validated with FluentValidation |
| Markdown | Wrap at 120 columns |
| YAML | MUST pass `yamllint` with `.yamllint.yml` |

## Auth0 and Management API security

These apply everywhere:

- Auth0 client secrets + Management API credentials live in user secrets or environment variables. NEVER in
  `appsettings*.json` or source.
- Management API token stays on the server: call the Management API ONLY from server-side code, behind the Admin
  authorization policy.
- Every page and handler that reads or changes Users or Roles REQUIRES the Admin policy.

## Boundaries

| Always | Never |
|---|---|
| Start every change from an issue | Merge a PR whose changed behaviour has no tests |
| Ship tests with every changed behaviour | Put secrets in `appsettings*.json` or source |
| Branch as `issue-<N>-<slug>` off `staging` — humans and super-board lanes alike; PRs target `staging` | Call the Management API from client-side code |

<!-- super-board:begin v3.1.2 (managed; edits inside are overwritten on upgrade) -->
## Super Board

Board: Backlog · Ready · Building · QA · Review · Blocked · Done. Labels route: `qa` skips Building · `bug`, `feature`, none → built first.

| When | Use | NEVER |
|---|---|---|
| Set up / repair the board | `/super-board onboard` | DON'T hand-edit config mid-run |
| Check tickets before a run | `/super-board lint` | NEVER run with AC-less tickets |
| Drain the board | `/super-board run` | NEVER build, test or merge from the orchestrator |
| Board state / halt | `/super-board status` · `/super-board stop` | |
| Build one ticket | `/super-build` | NEVER build outside the card's worktree |
| QA a branch, or a live URL alone | `/super-qa` · `/super-qa <url>` | NEVER mark QA pass without evidence |
| Review a PR, merge | `/super-review` | NEVER `gh pr merge` direct — merge gate only |
| File bugs from Sentry, PostHog, PRs | `/super-collect` | DON'T file without a verifier pass |
| UI polish | `/ui-refine-loop` (human runs it) | board NEVER runs it |
| Diagram / explainer page | `/visual` | |
| Commit, pull, push this branch | `/git-sync` | NEVER force push or rebase shared history |

| Rule | Value |
|---|---|
| Config | `.claude/super-board/configs/<slug>.json` |
| Isolation | 1 card · 1 worktree · 1 branch |
| Merge | auto for normal changes · money, auth, destructive schema (DROP/TRUNCATE/RENAME) → human · PR > 400 changed lines → human |
| Migrations | additive → robot migrates allowed DBs only · live DB ALWAYS → 🙋 needs you |
| Blocked card | block-template comment · last line `blocked-by:` · 🙋 = needs you |
| Secrets | NEVER read `.env`; key names via `.claude/bin/super-board-env-check.sh` |

## Writing (super-board)

| Thing | Format → `.claude/skills/super-board/references/writing-standard.md` |
|---|---|
| Commit, PR title | `<emoji> [type] scope: subject` + short bullets · ✨ feat 🐛 fix 🔧 chore ♻️ refactor 🧪 test 📝 docs |
| PR body | blocks: status · Problem · Solution · AC + proof · history · Before\|After · Risk — `super-board-pr-body.sh` |
| Ticket | Problem · Context · Fix · AC · Risk · Blocked by → `docs/agents/issue-tracker.md` |
| Comment | `[role] [label] status` · Did · ✅ Done · ❌ Not done · Next · ≤ 8 lines |
| PR author notes | file + critical inline review comments: Purpose · What changed · Why it matters → `pr-author-notes.md` |

- NEVER chain steps with arrows. One step per line, lettered under Where.
- NEVER link screenshots. Embed a raw URL pinned to a sha.
- DON'T repeat file lists in status comments. DON'T write "Not verified" or "Next" in a PR body.
<!-- super-board:end -->
