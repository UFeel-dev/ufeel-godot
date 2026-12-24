# Contributing

> [<- Back to README](README.md)

Bug fixes, tests and documentation are welcome. For a new feature or a change of the public API, open an issue first so we can agree on it.

`Runtime/Core` and the native library come from [ufeel](https://github.com/UFeel-dev/ufeel). Change them there, the next update would overwrite an edit made here.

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
