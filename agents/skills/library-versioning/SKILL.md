---
name: library-versioning
description: Library versioning - version properties, semver and branch-pinned variants. Read before changing a version, a public API in a breaking way, a CHANGELOG entry, or a release branch.
---

# library-versioning
Version: 1.0.2 — Derived from Manual §8, §9.14

## Versioning and compatibility

Each repository declares its versioning variant in `agents/rules/release-and-versioning.md` (`Versioning: semver | branch-pinned`); without it, `semver` applies.

Version properties, for every package and assembly:

- The version is set by hand in each package's `.csproj` as `<VersionPrefix>`. Edit it as the variant requires; the user may edit it too. Don't use Nerdbank.GitVersioning, MinVer, or tag-derived versions.
- `Directory.Build.props` derives the rest from `<VersionPrefix>`: `AssemblyVersion` = `X.0.0.0` (`semver`) or `X.Y.0.0` (`branch-pinned`, so it changes only with the line and .NET Framework consumers need no binding redirects); `FileVersion` = `X.Y.Z.0`; `InformationalVersion` = `X.Y.Z+<commit sha>` (the SDK/SourceLink default for the sha is fine).
- Enable `EnablePackageValidation` with `PackageValidationBaselineVersion` set to the last published version (of the line, for `branch-pinned`), so breaking changes fail the build. On publishing, move the entries of `PublicAPI.Unshipped.txt` to `PublicAPI.Shipped.txt`.
- Target the .NET version our consumers use; multi-target only when a consumer actually needs another framework.

## Versioning variant: semver (default)

We follow Semantic Versioning, but keep major versions long-lived:

- Initial development stays on `0.y.z`: breaking changes bump the minor version (`0.3.x` to `0.4.0`) and fixes bump the patch. Move to `1.0.0` only when the API is considered stable and more than one solution uses it in production.
- From `1.0.0` on, a major version is planned, not triggered by each breaking change. Add the new API next to the old one and mark the old member `[Obsolete]` with the replacement in the message, so most work ships as minor versions.
- Breaking changes are batched: collect them on a branch or in prereleases (`2.0.0-preview.1`, `2.0.0-preview.2`, …) and release them together in a single major version.
- Never bump the major version on your own. If a change would break compatibility, propose a non-breaking alternative or flag it for the user to decide.
- Releases follow the `release-version` skill: it sets `<VersionPrefix>`, adds the CHANGELOG entry, and tags `vX.Y.Z` (or `<PackageId>/vX.Y.Z` per package). CHANGELOG is updated only on release.

## Versioning variant: branch-pinned

This is not Semantic Versioning: a patch may add new backward-compatible API. Each `X.Y` line lives on its own branch.

- Branches are named `release/X.Y`, and a branch publishes only `X.Y.z`. Before changing a version, check `git branch --show-current`; if the branch and `<VersionPrefix>` don't match, stop and ask.
- Every change bumps the patch of each touched package's `<VersionPrefix>` and adds an entry to that package's CHANGELOG.
- Breaking changes never enter an existing line. Propose a backward-compatible alternative (new API next to the old one, old member `[Obsolete]`), or flag it for the user to decide on a new line (`X.(Y+1)` or `(X+1).0`). Never create `release/X.Y` branches yourself (this is an exception to Manual §9.14).
- Prereleases of a new line use `X.Y.0-preview.N`.
- Fixes go to the oldest supported line first, then are merged or cherry-picked forward; each branch gets its own patch bump and CHANGELOG entry (resolve version conflicts by hand). Ask before touching another branch.
- Tags are created per package on publish (for example `DS.Foundation.Data/v8.4.3`) as a record; they are not the source of the version.
