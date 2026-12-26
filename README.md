# UFeel for Godot

[![Discord](https://img.shields.io/discord/1461581735631523900.svg)](https://discord.gg/TxYTDXMJkM)
[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](LICENSE)
![Godot](https://img.shields.io/badge/Godot-%23478CBF.svg?logo=godotengine&logoColor=white)
![Linux](https://img.shields.io/badge/Linux-FCC624?logo=linux&logoColor=black)
![Windows](https://img.shields.io/badge/Windows-0078D6?logo=windows&logoColor=white)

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
using UFeel;

UFeelAPI.Consent.Give(); // once the player agreed, saved for the next starts

if (UFeelAPI.Emotion.Dominant == EmotionType.Happy)
    OpenTheDoor();
```

Every feature is in the [API reference](API.md). Pin the ufeel version your game is written for with [`UFeelAPI.RequireVersion`](API.md#version).

## Update the native library

The addon is pinned to the ufeel version in `UFEEL_VERSION`. Set the new version there, then run:

```sh
tools/update-ufeel.sh
```

The script downloads `ufeel-v<VERSION>-adapter-csharp-x86_64.zip` from the [ufeel releases](https://github.com/UFeel-dev/ufeel/releases), checks it against the `SHA256SUMS` of the release, and replaces `native/`, `Runtime/Core` and the version in `plugin.cfg`. It needs `curl`, `unzip`, `sha256sum` and `rsync`. To try a release before it is published, put its archives in a `v<VERSION>/` folder and set `UFEEL_RELEASES_URL` to the folder that contains it, such as `file:///path/to/releases`.

## Contribute

See [Contributing](CONTRIBUTING.md) to run the tests and send a change, the [changelog](CHANGELOG.md), and [Security](SECURITY.md) to report a vulnerability.

## License

[Apache 2.0](LICENSE). The native library and its dependencies come with their licenses in `native/linux-x86_64` and `native/windows-x86_64`. The emotion model is for non-commercial use only.
