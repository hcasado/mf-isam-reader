---
name: product-docs-bootstrap
description: Create the initial `docs/product/` product source of truth for an existing repository - read the code and tests, propose the capability list and files, and write them only after the user approves. Use only when the user explicitly asks to bootstrap or create product documentation (`docs/product/`).
disable-model-invocation: true
---

# Product docs bootstrap
Version: 1.0.1 — Derived from Manual §17

## Workflow

1. **Check.** If `docs/product/` already exists, stop and ask whether to extend it (only missing capabilities) instead of recreating it. Never overwrite existing files without approval.
2. **Read.** Read the code and the tests (entry points, controllers/routes, modules, jobs, migrations, configuration, UI screens) and `project.md` / README for context. Tests are evidence of intended behavior; where code and tests disagree, flag it.
3. **Propose.** Show the user a capability list: for each one, the kebab-case file name `docs/product/<capability>.md`, a one-line purpose, the modules it covers, and the evidence (files/tests). List open questions and anything ambiguous. Write nothing yet.
4. **Approval.** Wait for explicit approval. Apply requested changes to the list and show it again.
5. **Write.** Only after approval, create:
   - `docs/product/README.md`: index table `Capability | Status | Summary | File`.
   - `docs/product/<capability>.md` per approved capability, with frontmatter `capability`, `status` (`active` | `deprecated` | `removed`), `since` (version or `unknown`), `updated` (`yyyy-MM-dd`), `modules` (list), and sections `## Purpose`, `## Current behavior`, `## Data and endpoints`, `## Constraints`, `## Decisions`.
   - `docs/product/releases/` (empty, with a `.gitkeep`); release notes are created later by `release-version`.
6. **Review.** Show the diff. Never commit unless the user asks.

## Rules

- Document current behavior from code and tests, not intentions; mark unverified statements as `To confirm`.
- Internal team documentation: technical detail (endpoints, tables, configuration keys) is allowed; never include secrets or real customer data.
- `project.md` stays technical context only; don't move it into `docs/product/`.
