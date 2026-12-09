# QA report: issue 3, v1

| AC | Result | Proof |
|---|---|---|
| Workflow exists, analyses `actions`, runs on PR and push for `main` and `staging` | pass | `.github/workflows/codeql-analysis.yml` lines 3-7, 25; yamllint clean |
| PR shows a passing CodeQL check | pass | run 48396928838, conclusion success, head a48e72c |
| `main-rules` includes `code_scanning` | not verified | human step, needs repo-admin |
| README badge resolves to the new workflow | pass | README.md line 6 targets `codeql-analysis.yml`; workflow file now exists and has run |
