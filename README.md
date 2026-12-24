# UFeel for Godot

Lets a Godot game read the player's emotions, gaze, hands, body, face, voice and heart rate, with the [UFeel](https://github.com/UFeel-dev/ufeel) library. Everything is computed on the player's computer.

Needs Godot 4.7 .NET with a C# project, Linux x86_64 or Windows x86_64, and Git LFS (native library and models).

## Install

As a submodule of your project, in `addons/ufeel`:

```sh
git submodule add https://github.com/UFeel-dev/ufeel-godot.git addons/ufeel
```

Clone a project that uses it with `git clone --recurse-submodules`, or run `git submodule update --init` after cloning. Then build the C# project and enable **UFeel** in **Project Settings > Plugins**.

## Use

UFeel opens no camera or microphone before the player agrees. Ask them first, then read what you need:

```csharp
UFeelAPI.Consent.Give(); // once the player agreed, saved for the next starts

if (UFeelAPI.Emotion.Dominant == EmotionType.Happy)
    OpenTheDoor();
```

The [API reference](API.md) covers every feature. Pin the ufeel version your game is written for with [`UFeelAPI.RequireVersion`](API.md#version).

## Update the native library

The addon is pinned to the ufeel version in `UFEEL_VERSION`. Set the new version there, then run:

```sh
tools/update-ufeel.sh
```

The script downloads that version from the [ufeel releases](https://github.com/UFeel-dev/ufeel/releases), checks its hash, and replaces `native/`, `Runtime/Core` and the version in `plugin.cfg`. It needs `curl`, `unzip`, `sha256sum` and `rsync`. To try a release before it is published, put its archives in a `v<VERSION>/` folder and set `UFEEL_RELEASES_URL=file:///path/to/that/folder`.

## Contribute

[Contributing](CONTRIBUTING.md) explains how to run the tests and send a change. See also the [changelog](CHANGELOG.md) and how to [report a security problem](SECURITY.md).

## License

[Apache 2.0](LICENSE). The native library and its dependencies come with their licenses in `native/linux-x86_64` and `native/windows-x86_64`. The emotion model is for non-commercial use only.
