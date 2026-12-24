#!/usr/bin/env bash

# * runs the addon in a temporary Godot project, without camera, microphone or display

set -euo pipefail

error() { printf 'error: %s\n' "$*" >&2; exit 1; }

tests_dir="$(realpath "$(dirname "$0")")"
addon_dir="$(dirname "$tests_dir")"
godot="${GODOT:-godot}"
for tool in "$godot" dotnet; do
    command -v "$tool" >/dev/null || error "$tool is required"
done
[[ "$(head -c 7 "$addon_dir/native/linux-x86_64/libufeel_wrapper.so")" != version ]] ||
    error "the native library is a Git LFS pointer, run git lfs pull"

work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
project="$work/project"
mkdir -p "$project/addons"
cp "$tests_dir"/*.cs "$tests_dir"/*.csproj "$tests_dir"/*.tscn "$tests_dir"/project.godot "$tests_dir"/*.jpg "$project/"
ln -s "$addon_dir" "$project/addons/ufeel"

dotnet build "$project" --nologo -v quiet
"$godot" --headless --path "$project" --import >"$work/import.log" 2>&1 || { cat "$work/import.log" >&2; error "Godot cannot import the project"; }

preferences()
{
    local directory="$work/$1/godot/app_userdata/UFeelGodotTests"
    mkdir -p "$directory"
    printf '[UFeel]\n\n%s\n' "$2" >"$directory/ufeel.cfg"
}

failed=0
run_suite()
{
    local suite="$1" status=0
    shift
    mkdir -p "$work/$suite"
    XDG_DATA_HOME="$work/$suite" \
        PULSE_SERVER=unix:/nonexistent/pulse \
        DBUS_SYSTEM_BUS_ADDRESS=unix:path=/nonexistent/bus \
        ALSA_CONFIG_PATH=/nonexistent/alsa.conf \
        timeout 300 env "$@" >"$work/$suite.log" 2>&1 || status=$?
    if ((status != 0)); then
        failed=1
        cat "$work/$suite.log"
        printf '%s exited with %d\n' "$suite" "$status"
    else
        grep -aE "^\[pass\]|passed, " "$work/$suite.log"
    fi
}

launch=("$godot" --headless --path "$project")
preferences DamagedPreferences 'Consent="1"
WatchPairingCode="4:21"
SpeechLanguage="57"
Microphone="unplugged"'
preferences BrokenVideo 'Consent="1"'

run_suite Fixtures "${launch[@]}" -- Fixtures
run_suite FirstRun UFEEL_VIDEO="$project/face_%03d.png" "${launch[@]}" -- FirstRun
run_suite DamagedPreferences UFEEL_VIDEO="$project/hand_%03d.jpg" "${launch[@]}" -- DamagedPreferences
run_suite BrokenVideo "${launch[@]}" -- BrokenVideo --ufeel-video="$work/missing.avi"
run_suite BlankVideo "${launch[@]}" -- BlankVideo --ufeel-video=

((failed == 0)) || error "some tests failed"
