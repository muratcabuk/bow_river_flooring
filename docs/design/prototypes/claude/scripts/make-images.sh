#!/usr/bin/env bash
# Converts downloaded placeholder photos into WebP at three widths.
# Usage: make-images.sh <raw-dir> <out-dir> name=rawfile [name=rawfile ...]
set -euo pipefail
raw="$1"; out="$2"; shift 2
mkdir -p "$out"
for pair in "$@"; do
  name="${pair%%=*}"; src="$raw/${pair#*=}"
  for w in 480 960 1440; do
    magick "$src" -auto-orient -strip -resize "${w}x>" -quality 76 -define webp:method=6 "$out/$name-$w.webp"
  done
done
