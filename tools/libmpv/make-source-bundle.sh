#!/bin/sh
# 대응 소스 묶음: make-source-bundle.sh <작업 폴더> <출력 .tar>
# 안에는 dl/(sources.lock 의 소스 묶음 전부)과 tools/libmpv/(빌드 스크립트·패치·고정 목록)가 들어간다.
set -eu
W=$(cd "$1" && pwd)
HERE=$(cd "$(dirname "$0")" && pwd)
OUT=$2
T=$(mktemp -d "$W/bundle.XXXXXX")
R=$T/libmpv-source
mkdir -p "$R/dl" "$R/tools/libmpv/patches"
grep -v '^#' "$HERE/sources.lock" | while IFS='|' read -r name ver file url sha lic; do
    echo "$sha *$W/dl/$file" | sha256sum -c --quiet -
    cp "$W/dl/$file" "$R/dl/"
done
cp "$HERE"/README.md "$HERE"/*.lock "$HERE"/*.sh "$HERE"/*.py "$R/tools/libmpv/"
cp "$HERE"/patches/*.patch "$R/tools/libmpv/patches/"
tar -C "$T" --sort=name --owner=0 --group=0 --numeric-owner --mtime=@1793833200 -cf "$OUT" libmpv-source
rm -rf "${T:?}"
ls -l "$OUT"; sha256sum "$OUT"
