# Project Instructions for AI Agents

This file provides instructions and context for AI coding agents working on this project.

## Build & Test

```bash
dotnet build src/Pantry.Domain/Pantry.Domain.csproj
dotnet build src/Pantry.Api/Pantry.Api.csproj

# Mobile needs the MAUI workload; on Linux only Android is possible
dotnet build src/Pantry.Mobile/Pantry.Mobile.csproj -f net10.0-android
```

`dotnet build Pantry.slnx` builds everything and therefore fails without the
`maui-android` workload (`NETSDK1147`). In that case build the projects
individually. A Mobile build that was skipped because of a missing workload does
not count as "untested but fine": state explicitly that it could not be run.

## Architecture Overview

Three projects, dependencies point in one direction:

```
Pantry.Mobile ──┐
                ├──► Pantry.Domain
Pantry.Api    ──┘
```

`Pantry.Domain` is the domain core and holds **all business logic**
(domain-driven design). It depends on neither ASP.NET Core, MAUI, EF Core, HTTP
nor UI, which makes it usable unchanged from both the API and the app.

`Pantry.Api` carries most of the work: use cases, orchestration, persistence,
mapping and endpoints. Every business decision is **delegated** here, never
re-implemented.

`Pantry.Mobile` is a pure view layer: XAML pages, view models, navigation,
platform code, local storage and sync infrastructure. No business logic, no
calculations, no rules, no validation with business meaning. The app displays
what Domain and API provide; it decides nothing on its own.

### Where does new code belong?

| Concern | Project |
| --- | --- |
| Entity, value object, aggregate, invariant, domain service, domain event | `Pantry.Domain` |
| Use case, orchestration, transaction, persistence, endpoint, DTO mapping | `Pantry.Api` |
| XAML page, view model, command, navigation, platform code | `Pantry.Mobile` |
| Local cache, outbox, sync mechanics (transport, not rules) | `Pantry.Mobile` |
| A rule that must hold offline **and** online | `Pantry.Domain` |

Rule of thumb: if a rule can be phrased as a question about domain objects ("may
this stock level go negative?", "is this barcode already taken in the
household?"), it belongs in `Pantry.Domain` — even when the app checks it
offline.

### Offline-first is binding

The app must stay fully usable without a reachable API. A missing connection is
the normal case, not an error state.

- **Local storage is the primary source** for everything the UI displays. The
  API is the sync target, not a precondition for rendering.
- **Writes go local first** and are queued in an outbox; sending happens
  afterwards, retried and idempotent.
- **No operation may require a network round-trip** to complete. No blocking
  spinner, no empty screen, no dead end of "server unreachable, please try again
  later" as the only option.
- **Stale data is displayed**, marked as such, instead of being hidden.
- **New features are designed offline-first**: what happens without the API? Who
  wins a conflict? That answer belongs in the implementation, not in a later
  refactoring.
- **Business rules must hold offline.** That is why they live in
  `Pantry.Domain` and not in the API. Server-side checks remain in addition
  (trust is not validation), but they must never be the only implementation of a
  rule.

### DDD rules for Pantry.Domain

- An aggregate has exactly one root; external access goes only through the root,
  which enforces the invariants of the whole aggregate.
- Value objects are immutable, validate in their constructor and compare by value
  (`Money`, `Quantity`, `Barcode`, `ProductId`, …).
- Primitives are wrapped for domain concepts, never passed through raw.
- Invariants live in the aggregate. The API validates input (shape, required
  fields, authorization) and then calls the domain — it does not duplicate
  business rules.
- Domain stays persistence- and infrastructure-agnostic: no EF Core attributes,
  no `DbContext`, no HTTP clients, no serialization attributes.
- Error cases are expressive types or exceptions with business meaning, not
  `bool` returns and not magic strings.

## Conventions & Patterns

- Code (identifiers, namespaces, comments), documentation (`README.md`,
  `docs/`) and agent instructions: English. UI texts: German.
- Namespace follows the folder (`Pantry.Api.*`, `Pantry.Domain.*`).
- One type per file, file name = type name.
- Inject dependencies through constructors (DI), no service-locator calls.
- Async APIs use the `Async` suffix and a `CancellationToken`.
- Tests: test behaviour, not implementation. Domain rules first as unit tests,
  without a database and without HTTP.
- The implementation plan in [docs/implementation-plan.md](../docs/implementation-plan.md)
  describes the order of the stages; the architecture decisions here take
  precedence over the plan.

# Agent Instructions

This project uses **bd** (beads) for issue tracking. Run `bd prime` for full workflow context.

> **Architecture in one line:** Issues live in a local Dolt database
> (`.beads/dolt/`); cross-machine sync uses `bd dolt push/pull` (a
> git-compatible protocol), stored under `refs/dolt/data` on your git
> remote — separate from `refs/heads/*` where your code lives.
> `.beads/issues.jsonl` is a passive export, not the wire protocol.
>
> See [sync-concepts](https://github.com/gastownhall/beads/blob/main/docs/core-concepts/sync-concepts.md)
> for the one-screen overview and anti-patterns (don't treat JSONL as the
> source of truth; don't `bd import` during normal operation; don't
> reach for third-party Dolt hosting before trying the default).

## Quick Reference

```bash
bd ready              # Find available work
bd show <id>          # View issue details
bd update <id> --claim  # Claim work atomically
bd close <id>         # Complete work
bd dolt push          # Push beads data to remote
```

## Non-Interactive Shell Commands

**ALWAYS use non-interactive flags** with file operations to avoid hanging on confirmation prompts.

Shell commands like `cp`, `mv`, and `rm` may be aliased to include `-i` (interactive) mode on some systems, causing the agent to hang indefinitely waiting for y/n input.

**Use these forms instead:**
```bash
# Force overwrite without prompting
cp -f source dest           # NOT: cp source dest
mv -f source dest           # NOT: mv source dest
rm -f file                  # NOT: rm file

# For recursive operations
rm -rf directory            # NOT: rm -r directory
cp -rf source dest          # NOT: cp -r source dest
```

**Other commands that may prompt:**
- `scp` - use `-o BatchMode=yes` for non-interactive
- `ssh` - use `-o BatchMode=yes` to fail instead of prompting
- `apt-get` - use `-y` flag
- `brew` - use `HOMEBREW_NO_AUTO_UPDATE=1` env var

<!-- BEGIN BEADS INTEGRATION v:1 profile:minimal hash:1105d646 -->
## Beads Issue Tracker

This project uses **bd (beads)** for issue tracking. Run `bd prime` to see full workflow context and commands.

### Quick Reference

```bash
bd ready              # Find available work
bd show <id>          # View issue details
bd update <id> --claim  # Claim work
bd close <id>         # Complete work
```

### Rules

- Use `bd` for ALL task tracking — do NOT use TodoWrite, TaskCreate, or markdown TODO lists
- Run `bd prime` for detailed command reference and session close protocol
- Use `bd remember` for persistent knowledge — do NOT use MEMORY.md files

**Architecture in one line:** issues live in a local Dolt DB; sync uses `refs/dolt/data` on your git remote; `.beads/issues.jsonl` is a passive export. See https://github.com/gastownhall/beads/blob/main/docs/core-concepts/sync-concepts.md for details and anti-patterns.

## Agent Context Profiles

The managed Beads block is task-tracking guidance, not permission to override repository, user, or orchestrator instructions.

- **Conservative (default)**: Use `bd` for task tracking. Do not run git commits, git pushes, or Dolt remote sync unless explicitly asked. At handoff, report changed files, validation, and suggested next commands.
- **Minimal**: Keep tool instruction files as pointers to `bd prime`; use the same conservative git policy unless active instructions say otherwise.
- **Team-maintainer**: Only when the repository explicitly opts in, agents may close beads, run quality gates, commit, and push as part of session close. A current "do not commit" or "do not push" instruction still wins.

## Session Completion

This protocol applies when ending a Beads implementation workflow. It is subordinate to explicit user, repository, and orchestrator instructions.

1. **File issues for remaining work** - Create beads for anything that needs follow-up
2. **Run quality gates** (if code changed) - Tests, linters, builds
3. **Update issue status** - Close finished work, update in-progress items
4. **Handle git/sync by active profile**:
   ```bash
   # Conservative/minimal/default: report status and proposed commands; wait for approval.
   git status

   # Team-maintainer opt-in only, unless current instructions forbid it:
   git pull --rebase
   git push
   git status
   ```
5. **Hand off** - Summarize changes, validation, issue status, and any blocked sync/commit/push step

**Critical rules:**
- Explicit user or orchestrator instructions override this Beads block.
- Do not commit or push without clear authority from the active profile or the current user request.
- If a required sync or push is blocked, stop and report the exact command and error.
<!-- END BEADS INTEGRATION -->

<!-- BEGIN BEADS CODEX SETUP: generated by bd setup codex -->
## Beads Issue Tracker

Use Beads (`bd`) for durable task tracking in repositories that include it. Use the `beads` skill at `.agents/skills/beads/SKILL.md` (project install) or `~/.agents/skills/beads/SKILL.md` (global install) for Beads workflow guidance, then use the `bd` CLI for issue operations.

### Quick Reference

```bash
bd ready                # Find available work
bd show <id>            # View issue details
bd update <id> --claim  # Claim work
bd close <id>           # Complete work
bd prime                # Refresh Beads context
```

### Rules

- Use `bd` for all task tracking; do not create markdown TODO lists.
- Run `bd prime` when Beads context is missing or stale. Codex 0.129.0+ can load Beads context automatically through native hooks; use `/hooks` to inspect or toggle them.
- Keep persistent project memory in Beads via `bd remember`; do not create ad hoc memory files.

**Architecture in one line:** issues live in a local Dolt DB; sync uses `refs/dolt/data` on your git remote; `.beads/issues.jsonl` is a passive export. See https://github.com/gastownhall/beads/blob/main/docs/core-concepts/sync-concepts.md for details and anti-patterns.
<!-- END BEADS CODEX SETUP -->
