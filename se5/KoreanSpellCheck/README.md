# Korean Spell Check (Subtitle Edit 5 plugin)

Shows spelling and spacing suggestions from [Kiwi](https://github.com/bab2min/Kiwi) for Korean subtitles.

| Original | Suggestion |
| --- | --- |
| `그떄 그시절` | `그때 그 시절` |
| `가는길이있습니다` | `가는 길이 있습니다` |

## Use

Open **Plugins → Korean Spell Check** and choose **All lines** or **Selected lines** when prompted. The preview shows the full subtitle before and after, with the changes highlighted. Check the subtitles you want to correct. Subtitle Edit applies all changes on those rows as one undo step and preserves timing, styles, tags, and line breaks.

The plugin uses Kiwi’s built-in typo and spacing suggestions. Fuzzy typo matching also considers single-jamo edits when the original form is not already in the dictionary. Before checking, the plugin collects proper nouns recognized by Kiwi's basic analysis across the subtitle and protects matching words from fuzzy-only corrections. This is heuristic and may miss names or suppress valid corrections. A precision-first filter also skips uncertain spacing edits, such as splitting names, accepted auxiliary-verb spellings and common lexical compounds.
The preview UI follows Subtitle Edit’s Korean or English UI language.

## Install

Requires Subtitle Edit 5.4.0 or later. Pick the ZIP for your OS and architecture (x64 or ARM64 on Windows, Linux, and macOS). Each ZIP includes the .NET runtime, Kiwi engine, and base model, and works offline from first launch.

For a manual install, extract the `KoreanSpellCheck` folder from the ZIP into Subtitle Edit’s `Plugins` directory. Enable **Show Plugins menu** under **Options → Settings → Appearance**.

## Build

For a local Linux x64 build, including Subtitle Edit installed through Flatpak, run this command from the repository root with the .NET 10 SDK.

```sh
dotnet publish se5/KoreanSpellCheck -c Release -r linux-x64 --self-contained -o /tmp/KoreanSpellCheck
```

For local development, extract the matching Kiwi dependency ZIP alongside the built executable into `kiwi-0.25.0/`. You can also point `KOREAN_SPELL_CHECK_KIWI_LIBRARY` at a local library and `KOREAN_SPELL_CHECK_KIWI_MODEL` at its base model directory.

When updating Kiwi, update the pinned source commit, build script, dependency release tag, native ABI, model checksums, and license notices together. See the [release instructions](../../README.md).

Kiwi’s license and third-party notices are included in [`kiwi-licenses`](kiwi-licenses/) and copied into the ZIP.

## Upstream release

The upstream release workflow and plugin index are maintained in the Subtitle Edit plugins repository. Transfer the plugin changes there before preparing an upstream release.

## Correction dictionary

The correction dictionary can exclude expressions from suggestions or propose replacements with a correction type and an optional explanation. It starts with a few common corrections; edits and removals are stored in the user's local Subtitle Edit settings and are not restored on restart. The dictionary toggle enables both exclusions and replacements. Replacements are proposed for review, not applied automatically. Matching is case-sensitive, starts at an expression boundary, and allows a following particle or ending when Kiwi recognizes it; exclusions protect overlapping suggestions. Changing the dictionary reruns the check.
