---
name: release-version
description: Cut a new release - pick the next Semantic Version, write its `docs/product/releases/<version>.md` release notes and CHANGELOG.md index line (or, without `docs/product/`, its full CHANGELOG.md entry), update the project version, and commit and tag after approval. Use only when the user explicitly asks to cut or release a new version or to update CHANGELOG.md or release notes, and only in repositories with the `semver` versioning variant (the default); `branch-pinned` repositories bump the version and CHANGELOG with every change instead.
disable-model-invocation: true
---

# Release
Version: 1.4.0 — Derived from Manual §8.2, §9.9, §9.10, §17.4

## Workflow

0. **Variant.** Read `agents/rules/release-and-versioning.md`. If it declares `Versioning: branch-pinned`, stop: this skill doesn't apply; follow the branch-pinned rules instead.

1. **Version.** Read the latest tag (or `<PackageId>/v*` tag) with `git describe --tags --abbrev=0`. If there are no tags, this is the first release: ask the user which version to use. Otherwise, read the commits since that tag (`git log <tag>..HEAD`) and propose the next Semantic Version:
   - breaking change: major
   - new feature: minor
   - fixes only: patch

   For libraries, apply the library versioning rules: on `0.y.z`, a breaking change bumps the minor version, and never propose a major version on your own (only a person decides it). Flag breaking changes instead. The user can override the proposed version.
2. **Release notes.** Mode depends on whether `docs/product/` exists.
   - **With `docs/product/`:** `docs/product/releases/<x.y.z>.md` is the single source of change details (step 2b). In `CHANGELOG.md` add only one index line at the top of the entries: `- [x.y.z](docs/product/releases/x.y.z.md) - yyyy-MM-dd`. Don't duplicate details in CHANGELOG.md and don't rewrite existing entries; older full entries stay as they are.
   - **Without `docs/product/`:** add a single `## [x.y.z] - yyyy-MM-dd` entry at the top, in Keep a Changelog style, with group headings in Spanish. If the file doesn't exist, create it with the standard header first. Summarize the commits since the previous tag under `### Agregado`, `### Cambiado`, `### Corregido`, and `### Eliminado`, omitting empty groups. Write for readers (what changed and why it matters), not raw commit messages. Skip noise: merges, chores, formatting.
2b. **Release notes file (only with `docs/product/`).** Create `docs/product/releases/<x.y.z>.md` from the diff of `docs/product/` against the previous tag (`git diff <tag>..HEAD -- docs/product/`; on the first release, from its current content) plus the commits since that tag. Frontmatter `version` and `date`; sections `Agregado`, `Cambiado`, `Corregido`, `Obsoleto`, `Eliminado` (omit empty ones); behavior changes link their `docs/product/<capability>.md`; write for readers, not raw commits. If `docs/product/` doesn't exist, skip this step and mention the `product-docs-bootstrap` skill.
3. **Project version.** Update the version in the project:
   - .NET: `<VersionPrefix>` in each released package's `.csproj` (or in `Directory.Build.props` when all packages share one version). `AssemblyVersion`, `FileVersion`, and `InformationalVersion` are derived in `Directory.Build.props`; don't set them by hand.
   - Node.js: `"version"` in `package.json`, with `npm version <x.y.z> --no-git-tag-version`.
4. **Review.** Show the diff (`git diff`) and wait for explicit confirmation. Apply any requested changes and show the diff again.
5. **Commit and tag.** Only after approval: commit with the message `release: vX.Y.Z` (commit messages are in Spanish, Manual §9.9; the existing `release:` prefix is kept) and create an annotated tag `vX.Y.Z` (`git tag -a vX.Y.Z -m "vX.Y.Z"`), or `<PackageId>/vX.Y.Z` per package when packages are versioned separately. Never push unless the user explicitly asks.

## Rules

- Never edit past CHANGELOG entries or past `docs/product/releases/` files.
- Never release with uncommitted changes unrelated to the release: stop and report them.
- Release dates use the `America/Argentina/Buenos_Aires` time zone.
