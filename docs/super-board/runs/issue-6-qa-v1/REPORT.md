# QA report: issue #6, v1

Branch `issue-6-blazor-app-shell`, builder head `f1bdb07`, staging `892eef4` merged in.

| AC | Result | Proof |
|---|---|---|
| 1. `src/UI` in `Auth0Management.slnx`, interactive server only | ✅ | `Auth0Management.slnx:4` · `Program.cs` registers only `AddInteractiveServerComponents` · `App.razor` sets `InteractiveServer` on `Routes` and `HeadOutlet` · browser opened a `_blazor` WebSocket on all 3 viewports · `tests/UI.Tests.Unit/Hosting/RenderModeTests.cs` |
| 2. Layout has MainLayout, NavMenu, ReconnectModal; Pages has Error, NotFound | ✅ | files in `src/UI/Components/Layout/` and `src/UI/Components/Pages/` · `#components-reconnect-modal` present in the page |
| 3. bUnit renders MainLayout and finds NavMenu; renders NotFound and finds heading | ✅ | `MainLayoutTests.cs`, `NotFoundTests.cs` pass |
| 4. `dotnet build` and `dotnet test` pass from the root | ✅ | `verify.log`: 0 warnings, 0 errors, 11/11 tests pass |

## Live checks (Playwright, `playwright-results.json`)

- `/` returns 200 with the `Auth0 Management` heading and the main nav, at 1920, 1024 and 375 wide.
- `/does-not-exist` returns 404 and renders the NotFound page inside MainLayout.
- `/Error` returns 200 with the `Error.` heading.

## Tests added by QA

- `tests/UI.Tests.Unit/Hosting/RenderModeTests.cs`: the UI assembly references Components.Server and nothing WebAssembly.
- `tests/UI.Tests.Unit/Components/Pages/ErrorTests.cs`: Error renders its heading and hides an empty request ID.

## Test gaps (not written)

- Low: no automated e2e for the 404 route; checked by hand with Playwright above.
- Low: Chromium asks for `/favicon.ico` (404) on a cold load; the page declares `favicon.png`. Harmless.
