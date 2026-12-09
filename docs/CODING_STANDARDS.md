# Coding Standards

The coding standards live in `.claude/rules/`, one file per area. Claude Code loads each file only when it works on the
paths in the file's `paths:` header, and people read the same files, so there is one copy of every rule.

- [csharp.md](../.claude/rules/csharp.md): style, language, errors, validation, logging, packages.
  Loads for `*.cs`, `*.razor`, `*.csproj`, `*.props`, `*.slnx`.
- [blazor.md](../.claude/rules/blazor.md): components, render modes, Tailwind, Theme and Palette styling.
  Loads for `*.razor`, `*.razor.cs`, `*.razor.css`, `src/UI/Styles/`.
- [architecture.md](../.claude/rules/architecture.md): vertical slices, project references, boundaries.
  Loads for `src/`, `tests/`.
- [testing.md](../.claude/rules/testing.md): frameworks, naming, Arrange/Act/Assert, coverage.
  Loads for `tests/`, `factory/tests/`.

Rules that apply everywhere, such as Auth0 and Management API security, are in [AGENTS.md](../AGENTS.md).
`.editorconfig` is the source of truth for formatting and naming, and wins where a rules file disagrees with it.

To change a standard, edit its rules file. Add a new file when an area doesn't fit an existing one, and give it a
`paths:` header so it loads only where it applies.
