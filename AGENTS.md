# Agent guidance

## Project

This repository is the development home for the Subtitle Edit 5 Korean Spell Check plugin. Keep the `se5/` layout so changes can be transferred to `../subtitleedit-plugins` later. `se5/Plugin-Shared` is a snapshot of the upstream shared project, not a KSC-only library.

## Transferring changes to Subtitle Edit plugins

Perform a transfer only when the user asks. Work in the requested target checkout and branch; do not push, create a PR, release, or commit unless the user requests it.

1. Inspect both repositories' status, branches, and recent commits. Preserve uncommitted changes in both checkouts and identify the intended source revision and target baseline. The initial standalone commit is `0fe4cb8`; it is a starting reference, not proof that the target still matches it.
2. Compare `se5/KoreanSpellCheck` and `se5/KoreanSpellCheck.Tests` against the target and determine which changes belong to the requested transfer. Port those changes deliberately, including necessary additions and deletions; do not blindly overwrite either tree. The standalone README and release setup may describe this repository and should be adapted to the target.
3. Compare `se5/Plugin-Shared` separately. It is used by other plugins in the target: bring over only changes actually needed, preserving newer target changes and compatibility. If a conflict requires a product decision, explain it before choosing a destructive resolution.
4. Check the target's existing CI, plugin manifest, licenses, and release/index conventions. Keep standalone workflows, this guidance, repository-specific links, and release metadata out of the target unless explicitly requested. Do not assume standalone release assets or version numbers belong in the upstream plugin index.
5. Run suitable focused checks against the target, subject to the user's testing instructions. Review the resulting diff and report what was transferred, what was intentionally left out, and what was not verified.

## Releases

Manual release instructions are documented in the root README. Never create or push tags or publish releases unless explicitly requested. Preserve the bundled Kiwi and third-party licenses and the version/hash checks when updating Kiwi. Treat the standalone offline packaging and dependency release as a separate change when transferring plugin work upstream.
