# QA v1 - issue 21 (remove CodeQL scanning)

- AC1: `.github/workflows/` contains only `ci.yml`. PASS
- AC2: `grep -ic codeql README.md` returns 0. PASS
- AC3: PR #22 checks list only `build-and-test` (SUCCESS); no CodeQL check. PASS
- AC4: `yamllint -c .yamllint.yml .` exit 0 (document-start warnings only, in `.claude/skills`). PASS
