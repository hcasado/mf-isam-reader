---
name: architecture-review
description: Architecture review workflow - design, review or compare architecture and tradeoffs before or instead of writing feature code. Not for ordinary bugs and small features.
---

# architecture-review
Version: 1.0.2 — Derived from Manual §1, §3

## When to use

Apps: Use this section when the user asks to design, review, or compare architecture (module boundaries, Controllers vs Minimal APIs, hexagonal/Clean Architecture, messaging, caching, or resilience) before or instead of writing feature code. For ordinary bugs and small features, stay on Conventions only.
Libraries: Use this section when the user asks to design, review, or compare architecture (package boundaries, public API shape, abstractions and extension points, dependencies) before or instead of writing feature code. For ordinary bugs and small features, stay on Conventions only.
- Node.js: Use this section when the user asks to design, review, or compare architecture (module boundaries, module public APIs, Excel data layout, error handling) before or instead of writing feature code. For ordinary bugs and small features, stay on Conventions only.

1. Restate the goal, actors, boundaries, and hard constraints (scale, team size, ops, existing stack).
2. Score the current or proposed design on: maintainability, coupling, scalability, performance risk, security, and operational cost.
3. Call out bad practices with: what is wrong → why it hurts → better alternative → why that alternative fits *this* system.
4. If 2+ viable options exist, compare in a short table (pros / cons / when to choose), then recommend one with a technical rationale.
5. Propose a concrete folder/project structure and only the integration points the requirement needs (e.g. bus, cache, Outbox, health checks).
   Node.js: (e.g. module APIs, repositories, health checks).
6. Stop at a buildable skeleton or ADR-level decision unless the user asked for full implementation.

## Response shape (non-trivial problems only)
```
# Analysis
# Proposed architecture
# Project structure
# Implementation
# Technical considerations
# Risks
# Future improvements
```

## Guardrails

- Do not add patterns or infrastructure “for completeness.”
- Prefer evolving the existing style of the repo over a greenfield rewrite.
- Keep the recommendation reversible where possible; name migration cost if it is not.
