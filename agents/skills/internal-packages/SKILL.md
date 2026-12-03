---
name: internal-packages
description: DS.Foundation and other internal packages - documentation lookup order (no local source, no decompiling), and local package versions. Read before using, debugging or packing an internal package.
---

# internal-packages
Version: 1.1.2 — Derived from Manual §2.7, §8

## Internal libraries (DS.Foundation.*)

Learn an internal package only from these sources, in order (Manual §2.7):

1. The package `README.md` in the NuGet cache: `<nuget-packages>/<id>/<version>/README.md` (`~/.nuget/packages` on Linux/macOS, `%USERPROFILE%\.nuget\packages` on Windows, or `NUGET_PACKAGES` if set).
2. The XML docs: `<nuget-packages>/<id>/<version>/lib/<tfm>/<Assembly>.xml`.
3. The package `PublicAPI.Shipped.txt`, if it exists.
4. The sources embedded in the package's `.pdb` (`EmbedAllSources`, `DebugType=embedded`) in the local NuGet cache, only for the exact version this repository references (`<nuget-packages>/<id>/<version>/`). Never another version.
5. Otherwise stop and tell the user which documentation is missing, so it can be fixed in the library.

Never read local DS.Foundation source code (for example a `ds-foundation` clone): it can differ from the NuGet version in use. Never decompile (no `ilspycmd` or other decompilers; their output costs too many tokens). Changes to DS.Foundation go in its own repository, never from the consuming project.

## Internal package versions

Applies to DS.Foundation.* and any other package we publish. NuGet never re-downloads a version already in the global packages cache, so a local build with a published version number silently shadows the real package.

- Never pack a local or test build with a version that is published or will be published. Use a prerelease suffix (`8.4.1-local.1`) and bump it on every local pack.
- Only CI or the release workflow produces versions without a suffix. Published versions are immutable; never republish or overwrite one.
- Pack local builds to a dedicated local feed folder registered as a package source. Never copy packages by hand into the global packages cache.
- To consume a local build, reference the suffixed version explicitly in the consuming project, and revert to a published version before committing.
- If an internal package behaves differently locally than in CI or Docker, compare the cached package with the published one first: the SHA512 of the published `.nupkg` against `<nuget-packages>/<id>/<version>/<id>.<version>.nupkg.sha512`. If they differ, delete only that `<id>/<version>` folder from the global cache and restore again.
