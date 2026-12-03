# memory
Version: 1.0.0 — Derived from Manual §20

Master rule: read-only, replaced with each master version (Manual §9.9). Repo-specific values (`BRAIN_SLUG`, docs folders) live only in `agents/rules/project.md`; without `project.md` no brain is configured, so skip every rsc-brain step. Workflow detail: skill `memory-and-brain`.

## Memory

**Vocabulary (user ↔ agent):** *memoria* = **Engram** (MCP `user-engram`); *cerebro* = **rsc-brain** (MCP `user-rsc-brain`, brain `{{BRAIN_SLUG}}` from `project.md`). Never mix namespaces, although both expose `mem_*` tools.

Repository files outrank working-memory tools. On conflict, **code, `docs/product/`, `docs/technical/` (when present) and `agents/rules/` win**. Memory never replaces git.

### Stores and scope

| Store | Scope | Use it for |
|---|---|---|
| Repository files | This repo, durable | Approved conventions, product behavior, anything the next developer must read in git |
| **Engram** | **This repository** | Technical decisions still open, bugs fixed here, session handoff, local context not yet promoted to a file |
| **rsc-brain** (`{{BRAIN_SLUG}}`) | **Team, cross-repo** | Shared conventions, multi-repo integration, deploy procedures, shared architecture decisions, product capability handoffs |

Never persist the **same fact** in Engram and rsc-brain. If it belongs in the repo, put it in a file instead of either store.

### Where to look

1. **Task specific to this repository**: Engram first (`mem_search` with this repo's project key), then code and `agents/rules/`.
2. **Question spans several repositories** (integration, deploy, team procedure): rsc-brain — follow `rsc-brain.md`.
3. **Norm that must survive review**: `agents/rules/`, `docs/product/` or `docs/technical/` (not in a memory tool).

### Engram workflow

- **Start of task:** `mem_current_project` (or a search scoped to this repo path) so recall is not mixed with other workspaces; then `mem_search` for recent work on the same topic.
- **During work:** promote stable conclusions to the right file (`agents/rules/` only with user approval, Manual §9.9).
- **End of task:** `mem_save` verified, durable conclusions for **this repo** (decisions, root causes, pending follow-ups). Skip noise and facts that already live in git.

Do not use Engram for team-wide procedures that belong in rsc-brain.

### Task close — brain handoff (agent convention)

Before treating a task as **done**, run this checklist (also in multi-root sessions). This is its only copy; `AGENTS.md`, `rsc-brain.md` and the skill point here.

1. **Git first.** Canonical text stays in the repo files of the promotion checklist; `docs/product/` and `docs/technical/` are canonical in git and the brain never replaces them. A repo without `docs/product/` is valid: skip the product case.
2. **Scope**
   - **Implementation-only** (refactor, wiring, local fix, no user-visible change) → Engram `mem_save` when useful; **no** rsc-brain.
   - **Product behavior** (`docs/product/`, when the repo has it) → update the capability file in the same change (Manual §17.3), then **always** step 3 with a summary or delta + `refs`, never the full page.
   - **Team / cross-repo** (contracts between repos, shared deploy, team-wide naming or architecture) → step 3.
3. **rsc-brain journal** (`user-rsc-brain`, brain `{{BRAIN_SLUG}}`): `mem_save` with:
   - `type`: `decision`, `learning` or `fact` (not `correction`; user corrections → `learning` or `preference` per tool schema); product capabilities → `fact`
   - `topic`: stable key (product: `{{PRODUCT_TOPIC_PREFIX}}/<capability>`); use `mem_suggest_topic` when unsure
   - `refs`: paths in this repo; add commit or PR when it exists
   - `content`: product → what changed or a one-paragraph gist of the behavior; decision → what, why, alternatives rejected; **always** point to git for the full text, never paste a whole `docs/product/` page
   - No secrets; wrap sensitive non-secret notes in `<private>...</private>`
4. **Skip** refactors, typos and fixes with no team-wide lesson.
5. **Wiki** (`brain_compile_pack` + `brain_propose`): only when the user asks, when this task added cross-repo journal entries and compile is overdue, or on an explicit "sync brain" request — never on every commit.
6. **Session:** if rsc-brain was used, `mem_session_summary` (goal, done, discovered, decided, pending).

### Promotion checklist

| If the fact is… | Put it in… |
|---|---|
| Repo-specific convention or integration invariant | `agents/rules/` (with approval) or the repo's decision docs (for example `docs/decisiones/`) |
| Product behavior users rely on | `docs/product/` (canonical) **and** rsc-brain journal: `fact` with `refs` + summary/delta (step 3). Without `docs/product/`: the repo's product doc, plus brain only if team-wide |
| Model, PDF, technical support detail | `docs/technical/` when present; brain only if another repo must discover it without opening this tree |
| Team-wide process, cross-repo contract, deploy (no product page) | rsc-brain journal (`rsc-brain.md`) |
| Only useful for the next session on **this** repo | Engram |

Related: `rsc-brain.md`.
