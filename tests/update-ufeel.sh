#!/usr/bin/env bash

# * runs tools/update-ufeel.sh on a copy of the addon with a made-up release

set -euo pipefail

error() { printf 'error: %s\n' "$*" >&2; exit 1; }

addon_dir="$(realpath "$(dirname "$0")/..")"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
export UFEEL_RELEASES_URL="file://$work/releases"

addon="$work/addon"
native="$addon/native"
core="$addon/Runtime/Core"
mkdir -p "$addon/tools" "$core/Rules" "$native/linux-x86_64/dependencies" "$native/linux-x86_64/models"
cp "$addon_dir/tools/update-ufeel.sh" "$addon/tools/"
cp "$addon_dir/plugin.cfg" "$addon/"
echo old >"$core/Old.cs"
echo old >"$core/Old.cs.uid"
echo kept >"$core/Rules/RuleSet.cs.uid"
echo old >"$native/linux-x86_64/dependencies/libold.so.1"
echo old >"$native/linux-x86_64/models/old.onnx"

release="$work/releases/v9.8.7"
source="$work/ufeel-v9.8.7/adapters/csharp"
mkdir -p "$release" "$source/linux/dependencies" "$source/windows" "$source/UFeel.Core/Rules"
for platform in linux windows; do
    mkdir -p "$source/$platform/models" "$source/$platform/licenses"
    echo model >"$source/$platform/models/new.onnx"
    echo license >"$source/$platform/licenses/LICENSE"
    echo license >"$source/$platform/LICENSE"
    echo notice >"$source/$platform/THIRD_PARTY_NOTICES.md"
done
echo linux >"$source/linux/libufeel_wrapper.so"
echo dependency >"$source/linux/dependencies/libnew.so.1.2.3"
ln -s libnew.so.1.2.3 "$source/linux/dependencies/libnew.so.1"
echo windows >"$source/windows/ufeel_wrapper.dll"
echo notes >"$source/windows/ufeel_wrapper.pdb"
echo rules >"$source/UFeel.Core/Rules/RuleSet.cs"
archive=ufeel-v9.8.7-adapter-csharp-x86_64.zip
(cd "$work" && zip -qry "$release/$archive" ufeel-v9.8.7)
(cd "$release" && sha256sum "$archive" >SHA256SUMS)

update() { "$addon/tools/update-ufeel.sh" >"$work/log" 2>&1; }

refuses()
{
    ! update || error "the update accepted $1"
    grep -q "$2" "$work/log" || { cat "$work/log" >&2; error "the refusal of $1 does not say '$2'"; }
    [[ -f "$core/Old.cs" ]] || error "the refusal of $1 changed the addon"
}

echo latest >"$addon/UFEEL_VERSION"
refuses "a version that is not one" "not a ufeel version"
echo 9.9.9 >"$addon/UFEEL_VERSION"
refuses "a version without a release" "cannot download"
echo 9.8.7 >"$addon/UFEEL_VERSION"
cp "$release/SHA256SUMS" "$work/sums"
echo "$(printf '0%.0s' {1..64})  $archive" >"$release/SHA256SUMS"
refuses "a damaged archive" "does not match"
cp "$work/sums" "$release/SHA256SUMS"

update || { cat "$work/log" >&2; error "the update failed"; }

expect() { [[ "$(cat "$1")" == "$2" ]] || error "$1 does not hold '$2'"; }
gone() { [[ ! -e "$1" ]] || error "$1 is left over"; }
expect "$native/linux-x86_64/libufeel_wrapper.so" linux
expect "$native/linux-x86_64/dependencies/libnew.so.1" dependency
expect "$native/linux-x86_64/models/new.onnx" model
expect "$native/windows-x86_64/ufeel_wrapper.dll" windows
expect "$native/windows-x86_64/licenses/LICENSE" license
expect "$core/Rules/RuleSet.cs" rules
expect "$core/Rules/RuleSet.cs.uid" kept
[[ ! -L "$native/linux-x86_64/dependencies/libnew.so.1" ]] || error "the dependencies hold a link"
gone "$native/linux-x86_64/dependencies/libnew.so.1.2.3"
gone "$native/linux-x86_64/dependencies/libold.so.1"
gone "$native/linux-x86_64/models/old.onnx"
gone "$native/windows-x86_64/ufeel_wrapper.pdb"
gone "$core/Old.cs"
gone "$core/Old.cs.uid"
grep -q '^version="9.8.7"$' "$addon/plugin.cfg" || error "plugin.cfg does not name the new version"

echo "The update script works."
