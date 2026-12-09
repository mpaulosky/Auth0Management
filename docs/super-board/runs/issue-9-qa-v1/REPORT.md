# QA v1 - issue #9 ci: build-and-test workflow

| AC | Result | Proof |
|---|---|---|
| Triggers pull_request + push on main, staging | pass | `ci.yml` lines 3-7 |
| SDK from global.json; restore, build, test | pass | `global-json-file: global.json`; 3 run steps |
| yamllint passes | pass | `yamllint -c .yamllint.yml .github/workflows/ci.yml` exit 0 |
| PR CI check passes; badge resolves | pass | run 48398229081 success at 109f4e8; workflow "Build and Test Suite" registered, matches README badge name |

Local: `dotnet restore`, `dotnet build`, `dotnet test` green, 7/7 passed.
Note: the badge tracks main, so it shows status only after the workflow reaches main.
