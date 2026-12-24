# UFeel for Godot

Godot addon for the [UFeel](https://github.com/UFeel-dev/ufeel) native library: emotion detection, eye tracking, hand tracking, body tracking, face recognition, speech to text and heart rate as gameplay inputs.

Needs Godot 4.7 .NET with a C# project, Linux x86_64 or Windows x86_64, and Git LFS (native library and models).

## Install

As a submodule of your project, in `addons/ufeel`:

```sh
git submodule add https://github.com/UFeel-dev/ufeel-godot.git addons/ufeel
```

Clone a project that uses it with `git clone --recurse-submodules`, or run `git submodule update --init` after cloning. Then build the C# project and enable **UFeel** in **Project Settings > Plugins**.

## Use

See the [API reference](API.md). Pin the ufeel version of your game with `UFeelAPI.RequireVersion` (see [Version](API.md#version)).

## Update the native library

The addon is pinned to the ufeel version in `UFEEL_VERSION`. Set the new version there, then run:

```sh
tools/update-ufeel.sh
```

The script downloads `ufeel-v<VERSION>-adapter-csharp-x86_64.zip` from the [ufeel releases](https://github.com/UFeel-dev/ufeel/releases), checks it against the release `SHA256SUMS`, replaces `native/linux-x86_64`, `native/windows-x86_64` and the C# adapter in `Runtime/Core`, and sets `version` in `plugin.cfg`. It needs `curl`, `unzip`, `sha256sum` and `rsync`. `UFEEL_RELEASES_URL` replaces the download URL, for example `file:///path/to/archives` with the archives of a release dry run in `v<VERSION>/`.

## License

[Apache 2.0](LICENSE). The native library and its dependencies come with their licenses in `native/linux-x86_64` and `native/windows-x86_64`. The emotion model is for non-commercial use only.
