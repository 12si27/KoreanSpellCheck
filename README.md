# Korean Spell Check

Development repository for the Subtitle Edit 5 Korean Spell Check plugin. See the [plugin README](se5/KoreanSpellCheck/README.md) for usage and build instructions.

The `se5` directory layout matches the Subtitle Edit plugins repository to make transferring changes easier. `Plugin-Shared` is a local copy of its shared project.

Run tests with `dotnet test se5/KoreanSpellCheck.Tests/KoreanSpellCheck.Tests.csproj`.

## CI and releases

Pushes to branches and pull requests check the Python script and manifest syntax and build the plugin on Ubuntu.

Run **Actions → Release Kiwi dependencies** to build and publish six Kiwi ZIPs to `kiwi-deps-v0.25.0`. Running it again replaces that release's ZIPs and checksum file after all builds and integration tests pass. Both macOS builds target macOS 14.0. Start the plugin release after the dependency workflow finishes.

To release from GitHub, open **Actions → Release Korean Spell Check → Run workflow**, select the branch to release, and enter a version such as `0.1.0`. Check **Mark as a prerelease** if needed.

The plugin workflow sets the version in each packaged manifest, downloads and verifies the matching Kiwi dependency ZIP, and bundles it with the self-contained .NET build. The release includes six ZIPs for Windows, Linux, and macOS (x64 and ARM64). Each ZIP works offline from first launch.

For a later transfer to the Subtitle Edit plugins repository, see [AGENTS.md](AGENTS.md).
