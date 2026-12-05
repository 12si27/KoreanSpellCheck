# Korean Spell Check

Development repository for the Subtitle Edit 5 Korean Spell Check plugin. See the [plugin README](se5/KoreanSpellCheck/README.md) for usage and build instructions.

The `se5` directory layout matches the Subtitle Edit plugins repository to make transferring changes easier. `Plugin-Shared` is a local copy of its shared project.

Run tests with `dotnet test se5/KoreanSpellCheck.Tests/KoreanSpellCheck.Tests.csproj`.

## CI and releases

Pushes to branches and pull requests check the Python script and manifest syntax and build the plugin on Ubuntu.

Before the first plugin release, run **Actions → Release Kiwi dependencies → Run workflow**. It builds the pinned Kiwi source on Windows, macOS, and Linux for x64 and ARM64, checks the published base model, and runs the Kiwi integration tests. Once all six builds pass, the workflow publishes the ZIPs and SHA-256 manifest to the separate prerelease `kiwi-deps-v0.25.0-r1`. Reuse that release for subsequent plugin versions.

To release from GitHub, open **Actions → Release Korean Spell Check → Run workflow**, select the branch to release, and enter a version such as `0.1.0`. Check **Mark as a prerelease** if needed.

The plugin workflow sets the version in each packaged manifest, downloads and verifies the matching Kiwi dependency ZIP, and bundles it with the self-contained .NET build. The release includes six ZIPs for Windows, Linux, and macOS (x64 and ARM64). Each ZIP works offline from first launch.

For a later transfer to the Subtitle Edit plugins repository, see [AGENTS.md](AGENTS.md).
