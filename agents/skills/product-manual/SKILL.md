---
name: product-manual
description: Assemble the internal product manual for a given version X into one Markdown file (optionally PDF) from `docs/product/` at tag X plus `docs/product/releases/`. Read-only on git. Use only when the user explicitly asks for the product manual of a version.
disable-model-invocation: true
---

# Product manual
Version: 1.0.2 — Derived from Manual §17, §9.14

## Workflow

1. **Version.** Resolve the tag for version X (`vX` or `<PackageId>/vX`) with `git tag --list`. If it doesn't exist, stop and list the available tags. If the user asks for the working tree instead of a tag, say so in the manual's header.
2. **Read at the tag, never check out.** Read files with `git show <tag>:docs/product/README.md`, `git ls-tree -r --name-only <tag> -- docs/product/` and `git show <tag>:<path>`, or extract with `git archive <tag> docs/product | tar -x -C artifacts/product-manual/<X>/src`. Never run `git checkout`, `git switch`, `git stash`, `git reset`, or anything that changes the working tree, the index, or the current branch. Manual §9.14 does not apply to this skill: it never creates or switches branches.
3. **Assemble.** Write `artifacts/product-manual/<X>/product-manual-<X>.md`: title, version, tag date, a table of contents, the index, each capability with `status: active` (then `deprecated`, marked as such; `removed` only in an appendix), and the release notes from `docs/product/releases/` for versions up to X, newest first.
4. **PDF (optional).** Only if the user asks: convert with a locally available tool (for example `pandoc`); if none is installed, don't install one; report it and deliver the Markdown.
5. **Report.** Give the output path and any capability missing frontmatter or sections.

## Rules

- Output goes under `artifacts/` (gitignored); never commit it and never write into `docs/product/`.
- Internal document: keep technical detail; never add content that isn't in `docs/product/` at the tag.
