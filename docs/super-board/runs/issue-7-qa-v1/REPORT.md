# QA report: issue #7 Tailwind CSS v4 build (v1)

Tested `b2f24dc` from a fresh worktree (no `node_modules`, no `tailwind.css`).

| AC | Result | Proof |
|---|---|---|
| 1. `dotnet build` writes the compiled CSS to `src/UI/wwwroot/` | ✅ | `build-and-test.log`; also regenerated after delete (`edge-cases.log`) |
| 2. Compiled CSS has a class MainLayout uses | ✅ | all 7 MainLayout classes found (`ac-checks.log`); live page computes `bg-slate-50` and `min-h-screen` |
| 3. A test asserts the file exists and has that class | ✅ | `TailwindBuildTests` 2 builder tests green |
| 4. Compiled CSS is git-ignored | ✅ | `git check-ignore` hits `.gitignore:71`; new test `CompiledTailwindCss_IsGitIgnored` red without the line, green with it |

Extra checks:

- `dotnet publish` ships `tailwind.css` plus `.br` and `.gz`.
- Live app serves `tailwind.<hash>.css` 200 `text/css`, linked before `app.css`.

Test gaps (not written):

- Medium: no check that `dotnet build` fails with a clear message when Node/npm is missing.
- Low: no browser test of computed styles; checked by hand with Playwright for the screenshots.
