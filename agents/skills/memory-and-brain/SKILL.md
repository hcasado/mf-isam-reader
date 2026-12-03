---
name: memory-and-brain
description: Engram (memoria, per repository) and rsc-brain (cerebro, team-wide, cross-repo) workflow - resolve the brain, search, save journal entries with refs, product capability handoff, session summary, wiki compile. Read at the start of a multi-repo task and before closing a task that changed docs/product/, a cross-repo contract or a team decision.
---

# memory-and-brain
Version: 1.0.0 — Derived from Manual §20, §17

The rules live in `agents/rules/memory.md` (stores, scope, **Task close — brain handoff** checklist, promotion checklist) and `agents/rules/rsc-brain.md`. This skill adds the how; it never repeats or overrides the checklist.

## Preconditions

- Read `agents/rules/project.md` for `BRAIN_SLUG`, `PRODUCT_TOPIC_PREFIX` and the docs folders present. No `project.md`, or no `BRAIN_SLUG` → no brain configured: use only Engram and repository files, no handoff.
- Repository files win over both stores (Manual §20). Never store the same fact in both.

## Start

1. Engram: `mem_current_project` (or a search scoped to this repo path), then `mem_search` on the topic.
2. Brain (team-wide or unclear scope): `brain_resolve` with `git remote get-url origin` or `BRAIN_SLUG`, then `mem_context`, then `mem_search` before deciding on shared process or architecture.

## During

- Promote stable conclusions to files first (`agents/rules/` only with approval, Manual §9.9; `docs/product/` in the same change, Manual §17.3).
- Brain `mem_save` only for team-wide decisions and learnings, not for repo-local fixes.

## Close

1. Run the **Task close — brain handoff** checklist in `memory.md`, in order.
2. Product handoff: after creating or materially updating `docs/product/<capability>.md`, `mem_save` with `type` `fact`, `topic` `<PRODUCT_TOPIC_PREFIX>/<capability>`, a short summary or delta and `refs` to the Markdown path — never the full page.
3. Unsure topic → `mem_suggest_topic`. User corrections → `learning` or `preference`, not `correction`.
4. Wiki: `brain_compile_pack` + `brain_propose` only on request, when the uncompiled backlog grows, or on "sync brain"; never per commit.
5. If the brain was used: `mem_session_summary` (goal, done, discovered, decided, pending).

## Never

- Paste whole `docs/product/`, `docs/technical/` or `agents/rules/` pages into either store.
- Save secrets, tokens, passwords or customer PII; wrap sensitive non-secret notes in `<private>...</private>`.
- Configure MCP servers or hooks; that is out of scope for agents.
