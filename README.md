# Remember Resources

A RimWorld 1.7 mod that remembers which categories are expanded in the categorized
resource list, and restores them after loading a save or restarting the game.

The layout is shared by all saves and nothing is written into save files.
Requires [Harmony](https://steamcommunity.com/workshop/filedetails/?id=2009463077).

## Install

Subscribe on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3856470667), or download the zip from the latest [release](../../releases/latest), extract it into
`RimWorld/Mods/`, and enable **Remember Resources** below Harmony.

## Build

Needs the .NET 10 SDK. No game files are required.

    dotnet build Source/RememberResources.csproj -c Release

## Releases

A push to `main` publishes a release when it changes `Source/` or `About/`. The version bump comes from the commit
messages since the last tag (with squash merging, the pull request title):

| Title                         | Bump  |
| ----------------------------- | ----- |
| `feat!: ...`, `fix!: ...`     | major |
| `feat: ...`                   | minor |
| anything else (`fix: ...`)    | patch |

---

Portions of the materials used to create this content/mod are trademarks and/or
copyrighted works of Ludeon Studios Inc. All rights reserved by Ludeon. This
content/mod is not official and is not endorsed by Ludeon.
