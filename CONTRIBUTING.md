# Contributing

> [<- Back to README](README.md)

Bug fixes, tests and documentation are welcome. For a new feature or a change of the public API, open an issue first so we can agree on it.

`Runtime/Core` and the native library come from [ufeel](https://github.com/UFeel-dev/ufeel). Change them there, the next update would overwrite an edit made here.

## What is where

| Path | Content |
| --- | --- |
| `Runtime/UFeelAPI.cs` | Autoload. It starts the session, loads the saved calibrations, evaluates the rules in `_Process` and disposes on exit |
| `Runtime/Facades/` | `UFeelAPI.Emotion`, `.EyeTracking` and the others, which read the snapshot of the frame and keep the features in use running |
| `Runtime/CameraFeed/` | Camera frames for `UFeelAPI.CameraFeed` |
| `Runtime/UFeelPackagePaths.cs` | Native folder, `native/` in the editor and `ufeel/` next to the executable in exports |
| `Runtime/Core/` | C# adapter of ufeel |
| `native/` | Native library, models and licenses of each platform, hidden from the editor by `.gdignore` |
| `UFeelPlugin.cs`, `UFeelExportPlugin.cs` | Editor plugin. It registers the autoload, checks `UFEEL_VERSION` and copies the native folder next to exports |

## Test your change

```sh
tests/run.sh           # the addon in a headless Godot project
tests/update-ufeel.sh  # the update script, with a made-up release
```

They need Linux, Godot 4.7.2 .NET (`godot`, or its path in `GODOT`), the .NET SDK 8 or later, and `zip`. No camera or microphone is used. A picture of a face and one of a hand replace the camera, and UDP port 9999 must be free for the watch test.

Add a test for every bug you fix and every feature you add.

## Send it

1. Fork the repository and create a branch from `main`.
2. Keep each commit to one change, and follow [Conventional Commits](https://www.conventionalcommits.org/), such as `fix: stop the camera when the consent is withdrawn`.
3. Update the [API reference](API.md) and `Unreleased` in the [changelog](CHANGELOG.md) when users will notice the change.
4. Open a pull request that says what changed and why.

Your contribution is licensed under [Apache 2.0](LICENSE), like the rest of the addon.
