#!/usr/bin/env bash

# * syncs a ufeel release folder (package/release, or the extracted ufeel-v<VERSION> archives) into this addon

set -euo pipefail

error() { printf 'error: %s\n' "$*" >&2; exit 1; }

(($# == 1)) || error "usage: $0 <ufeel release directory holding linux/ and adapters/>"

release_dir="$(realpath "$1")"
source_dir="$release_dir/linux"
adapter_dir="$release_dir/adapters/csharp/UFeel.Core"
addon_dir="$(realpath "$(dirname "$0")/..")"
native_dir="$addon_dir/native/linux-x86_64"
core_dir="$addon_dir/Runtime/Core"

[[ -f "$source_dir/libufeel_wrapper.so" ]] || error "$source_dir/libufeel_wrapper.so not found"
[[ -d "$source_dir/licenses" ]] || error "$source_dir/licenses not found, rebuild the package"
[[ -d "$adapter_dir" ]] || error "$adapter_dir not found, build with --adapter csharp or extract the adapter-csharp archive"

sync() { rsync -a --delete --exclude='*.asmdef' --exclude='*.uid' "$@"; }

mkdir -p "$native_dir"
sync "$source_dir/libufeel_wrapper.so" "$native_dir/"
sync --copy-links --exclude='*.so.*.*.*' "$source_dir/dependencies/" "$native_dir/dependencies/"
sync "$source_dir/models/" "$native_dir/models/"
sync "$source_dir/licenses/" "$native_dir/licenses/"
sync "$source_dir/LICENSE" "$source_dir/THIRD_PARTY_NOTICES.md" "$native_dir/"
sync "$adapter_dir/" "$core_dir/"

find "$core_dir" -name '*.uid' -print0 |
    while IFS= read -r -d '' uid; do
        [[ -e "${uid%.uid}" ]] || rm -- "$uid"
    done

printf 'Updated %s from %s\n' "$addon_dir" "$release_dir"
