# Korean Spell Check

Development repository for the Subtitle Edit 5 Korean Spell Check plugin. See the [plugin README](se5/KoreanSpellCheck/README.md) for usage and build instructions.

The `se5` directory layout matches the Subtitle Edit plugins repository to make transferring changes easier. `Plugin-Shared` is a local copy of its shared project.

Run tests with `dotnet test se5/KoreanSpellCheck.Tests/KoreanSpellCheck.Tests.csproj`.

## CI and releases

Pushes to branches and pull requests check the shell script and manifest syntax and build the plugin on Ubuntu.

To release from GitHub, open **Actions → Release Korean Spell Check → Run workflow**, select the branch to release, and enter a version such as `0.1.0`. Check **Mark as a prerelease** if needed.

The workflow sets the version in each packaged manifest and builds self-contained ZIPs for Windows x64, Linux x64, Intel Mac, and Apple Silicon. Once all four builds succeed, it creates the matching tag and GitHub Release with the ZIPs. The selected commit stays unchanged. Use a new version for each release.

For a later transfer to the Subtitle Edit plugins repository, see [AGENTS.md](AGENTS.md).
