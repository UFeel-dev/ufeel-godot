# UFeel for Godot

Godot addon for the [UFeel](https://github.com/UFeel-dev/ufeel) native library: emotion detection, eye tracking, speech to text and heart rate as gameplay inputs.

Needs Godot 4.7 .NET with a C# project, Linux x86_64 and Git LFS (native library and models).

## Install

As a submodule of your project, in `addons/ufeel`:

```sh
git submodule add https://github.com/UFeel-dev/ufeel-godot.git addons/ufeel
```

Clone a project that uses it with `git clone --recurse-submodules`, or run `git submodule update --init` after cloning. Then build the C# project and enable **UFeel** in **Project Settings > Plugins**.

## Use

See the [API reference](API.md).

## Update the native library

```sh
tools/update-ufeel.sh path/to/release
```

`path/to/release` is `package/release` of a ufeel build (`./build.sh all --adapter csharp`), or the folder where `ufeel-v<VERSION>-linux-x86_64.zip` and `ufeel-v<VERSION>-adapter-csharp.zip` are extracted. The script replaces `native/linux-x86_64` and the C# adapter in `Runtime/Core`. Then set `version` in `plugin.cfg` to the ufeel version.

## License

[Apache 2.0](LICENSE). The native library and its dependencies come with their licenses in `native/linux-x86_64`.
