# Korean Spell Check

A [Subtitle Edit 5](https://github.com/SubtitleEdit/subtitleedit) plugin that
checks Korean subtitles for spacing and spelling (띄어쓰기, 맞춤법). It uses the
[Kiwi](https://github.com/bab2min/Kiwi) morphological analyzer and runs
entirely offline.

| Original | Suggestion |
|---|---|
| `그떄 그시절` | `그때 그 시절` |
| `사라지는꿈을꾸곤해` | `사라지는 꿈을 꾸곤 해` |

![Korean Spell Check preview with spacing and spelling suggestions highlighted next to the original subtitles](se5/KoreanSpellCheck/docs/screenshot.png)

Each suggestion appears next to the original line, so you can check, edit
or skip it before applying. Common mistakes Kiwi gets wrong can be added to
a correction dictionary.

Download the ZIP for your platform from
[Releases](https://github.com/12si27/KoreanSpellCheck/releases). See the
[plugin README](se5/KoreanSpellCheck/README.md) for installation and usage.

## Development

This repository is where the plugin is developed before it goes to
[SubtitleEdit/plugins](https://github.com/SubtitleEdit/plugins). The `se5`
folder mirrors that repository's layout, and `Plugin-Shared` is a copy of
its shared project.

```sh
dotnet test se5/KoreanSpellCheck.Tests/KoreanSpellCheck.Tests.csproj
```

To release, first run **Actions → Release Kiwi dependencies** if Kiwi has
changed, then **Actions → Release Korean Spell Check** with a version such as
`1.0.0`. Each ZIP bundles Kiwi and works offline from first launch.
