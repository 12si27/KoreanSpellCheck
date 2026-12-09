# Korean Spell Check (Subtitle Edit 5 plugin)

Checks Korean subtitles for spacing and spelling (띄어쓰기, 맞춤법) with the
[Kiwi](https://github.com/bab2min/Kiwi) morphological analyzer, and shows each
suggestion next to the original text for review. Works offline.

| Original | Suggestion |
|---|---|
| `그떄 그시절` | `그때 그 시절` |
| `사라지는꿈을꾸곤해` | `사라지는 꿈을 꾸곤 해` |

![Korean Spell Check preview with spacing and spelling suggestions highlighted next to the original subtitles](docs/screenshot.png)

Built on Avalonia and the shared [`Plugin-Shared`](../Plugin-Shared/) library.

## Use

Open **Plugins → Korean Spell Check** and choose **All lines** or
**Selected lines** when prompted. The preview lists every subtitle with a
suggestion and highlights the changed parts in the original and the
suggestion.

- Filter by type: **All**, **Spacing** or **Spelling · typos**.
- **Suggestion details** below the list explains each change in the selected
  row.
- Double-click the suggestion text to edit it before applying. Right-click a
  row to edit it or to add an expression to the dictionary exclusions.
- **Exclude ambiguous suggestions** hides suggestions where Kiwi's analysis is
  uncertain. It is on by default.
- **Export CSV** saves all generated suggestions, including those hidden by
  the ambiguity setting or the type filter. The CSV has the selection and
  edit state, rule and ambiguity decisions, Kiwi scores and token analyses
  for offline review.
- **Apply selected** applies the checked rows as one undo step. Timing,
  styles, tags and line breaks are kept.

The window follows Subtitle Edit's UI language. English and Korean are
included in [`Localization`](Localization/); other languages fall back to
English until a `<Language>.json` translation is added.

## How it works

- Spacing and typo suggestions come from Kiwi. Fuzzy typo matching also
  considers single-jamo edits when the original form is not already in the
  dictionary.
- Before checking, the plugin collects the proper nouns Kiwi recognizes across
  the whole subtitle and protects matching words from fuzzy-only corrections.
- A precision-first filter skips uncertain spacing edits, such as splitting
  names, accepted auxiliary-verb spellings and common lexical compounds.

These rules are heuristic: they can miss names or suppress valid corrections.

## Correction dictionary

**Manage dictionary** opens the correction dictionary. An entry either
excludes an expression from suggestions or proposes a replacement, with a
correction type and an optional explanation.

- **Built-in** entries can be turned on or off. They are maintained in
  `default-dictionary.json` and embedded in the plugin, so new built-in
  entries reach existing users with plugin updates.
- **Custom** entries can be added, edited and deleted. A custom entry with the
  same action and expression takes precedence over the built-in one.
- **Export** saves your custom entries, including disabled ones, to a JSON
  file. **Import** adds entries from such a file and keeps the local entry
  when the action and expression match. Select **Save** to apply the result.
- The rule count checkbox turns the entries in both tabs on or off and shows
  how many rules are in use.

Replacements appear in the preview for review. Matching is case-sensitive. By
default it starts at an expression boundary and allows a following particle
or ending when Kiwi recognizes it; a built-in entry can opt into matching
inside an expression with `MatchInsideWord`. An exclusion hides suggestions
that change the expression, including spaces inserted inside it, but not
spaces at its edges. **Apply correction dictionary** turns both exclusions and
replacements on or off.

The dictionary, window position and preview options are stored in
`Subtitle Edit/KoreanSpellCheck/` in the local application data folder
(`%LOCALAPPDATA%` on Windows, `~/.local/share` on Linux,
`~/Library/Application Support` on macOS).

## Install

Download the ZIP for your OS and architecture from the
[releases](https://github.com/12si27/KoreanSpellCheck/releases) and extract
the `KoreanSpellCheck` folder into Subtitle Edit's `Plugins` directory. Enable
**Show Plugins menu** under **Options → Settings → Appearance**.

- Requires Subtitle Edit 5.4.0 or later on Windows, Linux or macOS 14 or
  later (x64 or ARM64).
- Each ZIP includes the .NET runtime, the Kiwi engine and its base model:
  about a 140 to 170 MB download and 250 to 360 MB installed, depending on
  the platform.

## Build

Build with the .NET 10 SDK from the repository root, for example for Linux
x64 (this also works with Subtitle Edit installed through Flatpak):

```sh
dotnet publish se5/KoreanSpellCheck -c Release -r linux-x64 --self-contained -o out/KoreanSpellCheck
```

To run the build, extract the matching archive from the
[`kiwi-deps-v0.25.0`](https://github.com/12si27/KoreanSpellCheck/releases/tag/kiwi-deps-v0.25.0)
prerelease into `kiwi-0.25.0/` next to the executable. You can instead point
`KOREAN_SPELL_CHECK_KIWI_LIBRARY` at a Kiwi library and
`KOREAN_SPELL_CHECK_KIWI_MODEL` at its base model directory. The Kiwi
integration tests in `KoreanSpellCheck.Tests` run only when both variables
are set.

Kiwi's license and third-party notices are in [`kiwi-licenses`](kiwi-licenses/)
and are copied into every ZIP.

## Release

See the [release instructions](../../README.md) for this repository. When
updating Kiwi, change these together:

- the version and native ABI in `Kiwi.cs`
- the model checksums in `KiwiAssets.cs`
- the version and model archive checksum in
  [`scripts/build-kiwi.py`](../../scripts/build-kiwi.py)
- the pinned Kiwi source commit and dependency release tag in the workflows
- the license notices in `kiwi-licenses`

The upstream release workflow and plugin index are maintained in the
[Subtitle Edit plugins repository](https://github.com/SubtitleEdit/plugins).
Transfer the plugin changes there before preparing an upstream release.
