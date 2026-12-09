# Korean Spell Check (Subtitle Edit 5 plugin)

Shows spelling and spacing suggestions from [Kiwi](https://github.com/bab2min/Kiwi) for Korean subtitles.

| Original | Suggestion |
| --- | --- |
| `그떄 그시절` | `그때 그 시절` |
| `사라지는꿈을꾸곤해` | `사라지는 꿈을 꾸곤 해` |

![Korean Spell Check preview with spacing and spelling suggestions highlighted next to the original subtitles](docs/screenshot.png)

## Use

Open **Plugins → Korean Spell Check** and choose **All lines** or **Selected lines** when prompted. The preview shows the full subtitle before and after, with the changes highlighted. Check the subtitles you want to correct. Subtitle Edit applies all changes on those rows as one undo step and preserves timing, styles, tags, and line breaks.

The plugin uses Kiwi’s built-in typo and spacing suggestions. Fuzzy typo matching also considers single-jamo edits when the original form is not already in the dictionary. Before checking, the plugin collects proper nouns recognized by Kiwi's basic analysis across the subtitle and protects matching words from fuzzy-only corrections. This is heuristic and may miss names or suppress valid corrections. A precision-first filter also skips uncertain spacing edits, such as splitting names, accepted auxiliary-verb spellings and common lexical compounds.
The preview UI follows Subtitle Edit’s Korean or English UI language.

Use **Export CSV** in the preview to save all generated suggestions, including ambiguous suggestions hidden by the current setting or category filter. The CSV includes the original and suggested subtitle text, selection/edit state, rule and ambiguity decisions, plus Kiwi scores and token analyses for offline review.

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

The correction dictionary can exclude expressions or propose replacements with a correction type and an optional explanation. Built-in entries can be enabled or disabled, and the Custom tab supports adding, editing, and deleting entries. The rule count checkbox toggles entries in both tabs and shows how many rules are active. Save applies the changes and stores them in the user's local Subtitle Edit settings.

Use **Export** on the Custom tab to save your custom entries, including disabled entries, to a JSON file. **Import** adds entries from that file and keeps the local entry when the action and expression match. Select **Save** to apply the merged dictionary.

The bundled entries are maintained in `default-dictionary.json` and embedded in the plugin. New bundled entries become available to existing users. A custom entry with the same action and expression takes precedence over the built-in entry.

Replacements appear in the preview for review. Matching is case-sensitive. By default it starts at an expression boundary and allows a following particle or ending when Kiwi recognizes it. A bundled entry can opt into matching inside an expression with `MatchInsideWord`. Exclusions protect overlapping suggestions. The dictionary toggle controls both exclusions and replacements.
