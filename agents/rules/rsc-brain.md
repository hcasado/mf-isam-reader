# rsc-brain
Version: 1.0.0 — Derived from Manual §20

Master rule: read-only, replaced with each master version (Manual §9.9). Brain id: `BRAIN_SLUG` in `agents/rules/project.md`; without `project.md` no brain is configured, so skip this file.

## rsc-brain (team brain)

Shared team knowledge across repositories. **Not** for facts that belong only to this repository — use Engram (`memory.md`).

### When to use the brain

- Conventions or architecture shared with **other team repositories**.
- Deploy, environments or procedures the whole team follows.
- Product capability handoffs from `docs/product/` (summary or delta + `refs`, per `memory.md`).
- Learnings from the user that should help **other developers**, not just the next agent turn on this repo.

When the task is local (one screen, one endpoint, one migration, one branch fix), search and save in **Engram**, not here.

### When not to write here

- A full duplicate of a `docs/product/`, `docs/technical/`, `agents/rules/` or README page (journal entry: **summary + `refs`** only).
- The same note you already saved in Engram.
- Secrets, tokens, passwords or customer PII; operational client notes only when generic and non-sensitive.

### Workflow

- **Start** (team-wide or unclear scope): `brain_resolve` with `git remote get-url origin`, or the brain id `{{BRAIN_SLUG}}`; then `mem_context`. Use `mem_search` before deciding on shared process or architecture.
- **During work:** `mem_save` only **team-wide** decisions, corrections and durable learnings — not every repo-local fix.
- **End:** mandatory **Task close — brain handoff** checklist in `memory.md`. If rsc-brain was used this session: `mem_session_summary` with goal, done, discovered, decided, pending.

For Engram timing and the file-vs-memory hierarchy, see `memory.md`.
