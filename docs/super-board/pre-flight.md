# Pre-flight — Auth0Management board #7

Written by `/super-board lint` on 2026-12-09. Each `[ ]` is a halt gate for `super-board run`.

## 🔑 Credentials

- [✓] None needed by the current Ready cards (#3, #5–#11). Auth0 tenant and Management API keys arrive with the
  first auth batch and go in user secrets, never in the repo.

## 🛠 Tools

- [✓] gh CLI, signed in as `mpaulosky` with `project` scope and repo admin (verified)
- [✓] .NET SDK 11.0.100, matching `global.json` (verified)
- [✓] Node v24, for the Tailwind CSS v4 build in #7 (verified)
- [✓] git, yamllint (verified)
- [✓] Docker present, for Aspire in #8 if a resource needs it (verified)
- [✓] GitHub Actions enabled on the repo (verified), for #3, #9, #10

## 🌐 Environment

- [✓] Base branch `staging` exists and matches `main` at `b5ec5a7` (verified)

## 🙋 Human steps

- #3: put the `code_scanning` rule back on ruleset `main-rules` (repo admin). The card parks in Blocked with 🙋 until
  you do it and comment "done".
