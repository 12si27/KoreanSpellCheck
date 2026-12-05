# Korean Spell Check

Development repository for the Subtitle Edit 5 Korean Spell Check plugin. See the [plugin README](se5/KoreanSpellCheck/README.md) for usage and build instructions.

The `se5` directory layout matches the Subtitle Edit plugins repository to make transferring changes easier. `Plugin-Shared` is a local copy of its shared project.

Run tests with `dotnet test se5/KoreanSpellCheck.Tests/KoreanSpellCheck.Tests.csproj`.

## CI and releases

Pushes to `main`, pull requests, and manual workflow runs test the plugin with Kiwi on Linux and both Mac architectures, then build self-contained ZIPs for Windows x64, Linux x64, Intel Mac, and Apple Silicon. ZIPs are available as workflow artifacts. Windows is cross-published on Linux; it is not run or integration-tested on Windows in CI.

To publish a GitHub release:

1. Set `version` in `se5/KoreanSpellCheck/plugin.json` to a three-part version such as `0.1.0`, commit it, and push the commit.
2. Create and push a matching tag, for example `git tag v0.1.0` followed by `git push origin v0.1.0`.
3. The tag workflow verifies that the tag matches the manifest, runs the tests and builds, and creates a GitHub release with all four ZIPs only after they succeed. The version is not automatically bumped. A failed run can be retried from Actions; if a release already exists, check it before retrying.

The workflow needs GitHub Actions enabled and permission to write repository contents for the release job. A manual workflow run on a branch builds artifacts without publishing a release; running it on a matching tag attempts a release.

For a later transfer to the Subtitle Edit plugins repository, see [AGENTS.md](AGENTS.md).
