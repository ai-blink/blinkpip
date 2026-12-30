#!/bin/bash
# libmpv-2.dll 재현 빌드. MSYS2 UCRT64 셸 안에서 실행한다(run-build.ps1 참고).
#   build.sh <작업 폴더> [단계 ...]     단계를 안 주면 전부 순서대로
# 작업 폴더: dl/ (원본 묶음) → src/ (푼 것) → prefix/ (정적 라이브러리) → out/libmpv-2.dll
set -euo pipefail

W=$(cd "${1:?작업 폴더}" && pwd); shift
HERE=$(cd "$(dirname "$0")" && pwd)
LOCK=$HERE/sources.lock
DL=$W/dl SRC=$W/src P=$W/prefix OUT=$W/out LOG=$W/logs
J=${JOBS:-6}
mkdir -p "$DL" "$SRC" "$P/lib/pkgconfig" "$P/include" "$P/bin" "$OUT" "$LOG"

export PKG_CONFIG_LIBDIR=$P/lib/pkgconfig:$P/share/pkgconfig
export PKG_CONFIG_PATH=
export CFLAGS="-O2 -pipe -ffile-prefix-map=$(cygpath -m "$W")=. -ffile-prefix-map=$W=."
export CXXFLAGS="$CFLAGS"
export CPPFLAGS="-I$P/include"
export LDFLAGS="-L$P/lib"
# MSYS2 가 도구용으로 설치한 라이브러리(ucrt64/lib)보다 직접 빌드한 것을 먼저 찾게 한다
LIBRARY_PATH=$(cygpath -m "$P/lib"); CPATH=$(cygpath -m "$P/include"); export LIBRARY_PATH CPATH
export SOURCE_DATE_EPOCH=1793833200   # 2026-11-05 (mpv v0.42.0 공개 시각 근처, 결과 고정용)

field() { awk -F'|' -v n="$1" -v c="$2" '$1==n{print $c}' "$LOCK"; }

fetch() {
    grep -v '^#' "$LOCK" | while IFS='|' read -r name ver file url sha lic; do
        [ -s "$DL/$file" ] || curl -fsSL --retry 3 -o "$DL/$file" "$url"
        echo "$sha *$DL/$file" | sha256sum -c --quiet -
    done
}

# 원본 묶음을 빈 새 폴더에 푼다. 결과 경로: $SRC/<이름>
unpack() {
    local name=$1 dest=${2:-$SRC/$1} file
    file=$(field "$name" 3)
    [ -n "$file" ] || { echo "목록에 없음: $name" >&2; exit 1; }
    rm -rf "${dest:?}"; mkdir -p "$dest"
    tar -xf "$DL/$file" -C "$dest" --strip-components=1
}

meson_lib() { # 이름 옵션...
    local n=$1; shift
    meson setup "$SRC/$n/_b" "$SRC/$n" --prefix="$P" --libdir=lib --buildtype=release \
        --default-library=static --prefer-static --wrap-mode=nodownload "$@"
    meson compile -C "$SRC/$n/_b" -j "$J"
    meson install -C "$SRC/$n/_b"
    # meson 이 시스템 라이브러리를 절대 경로로 적으면 링크 순서가 깨진다 → -l 이름으로 바꾼다
    sed -i -E "s#[^ ]*/ucrt64/lib/lib([A-Za-z0-9_+-]+)(\.dll)?\.a#-l\1#g" "$P"/lib/pkgconfig/*.pc
}

cmake_lib() { # 이름 옵션...
    local n=$1; shift
    cmake -S "$SRC/$n" -B "$SRC/$n/_b" -G Ninja -Wno-dev \
        -DCMAKE_BUILD_TYPE=Release -DCMAKE_INSTALL_PREFIX="$(cygpath -m "$P")" \
        -DCMAKE_PREFIX_PATH="$(cygpath -m "$P")" -DCMAKE_INSTALL_LIBDIR=lib -DBUILD_SHARED_LIBS=OFF "$@"
    cmake --build "$SRC/$n/_b" -j "$J"
    cmake --install "$SRC/$n/_b"
}

s_zlib() {
    unpack zlib
    cd "$SRC/zlib"
    make -j "$J" -f win32/Makefile.gcc libz.a CFLAGS="$CFLAGS"
    make -f win32/Makefile.gcc install SHARED_MODE=0 BINARY_PATH="$P/bin" \
        INCLUDE_PATH="$P/include" LIBRARY_PATH="$P/lib" prefix="$P"
}
s_bzip2() {
    unpack bzip2
    cd "$SRC/bzip2"
    make -j "$J" libbz2.a CC=gcc CFLAGS="$CFLAGS -D_FILE_OFFSET_BITS=64"
    cp libbz2.a "$P/lib/"; cp bzlib.h "$P/include/"
    printf 'Name: bzip2\nDescription: bzip2\nVersion: 1.0.8\nLibs: -L%s -lbz2\nCflags: -I%s\n' "$P/lib" "$P/include" > "$P/lib/pkgconfig/bzip2.pc"
}
s_libiconv() {
    unpack libiconv
    mkdir -p "$SRC/libiconv/_b"; cd "$SRC/libiconv/_b"
    ../configure --build=x86_64-w64-mingw32 --prefix="$P" --enable-static --disable-shared --disable-nls
    make -j "$J"; make install
    printf 'Name: iconv\nDescription: GNU libiconv\nVersion: 1.19\nLibs: -L%s -liconv\nCflags: -I%s\n' "$P/lib" "$P/include" > "$P/lib/pkgconfig/iconv.pc"
}
s_uchardet() {
    unpack uchardet
    cmake_lib uchardet -DBUILD_BINARY=OFF -DCMAKE_POLICY_VERSION_MINIMUM=3.5
}
s_libxml2() {
    unpack libxml2
    meson_lib libxml2 -Dpython=disabled -Diconv=disabled -Dzlib=enabled
}
s_lcms2() {
    unpack lcms2
    meson_lib lcms2 -Dtests=disabled -Dutils=false -Dversionedlibs=false
}
s_freetype() {
    unpack freetype
    meson_lib freetype -Dharfbuzz=disabled -Dpng=disabled -Dbrotli=disabled -Dzlib=system -Dbzip2=enabled -Dtests=disabled
}
s_fribidi() {
    unpack fribidi
    meson_lib fribidi -Dtests=false -Ddocs=false -Dbin=false
}
s_harfbuzz() {
    unpack harfbuzz
    meson_lib harfbuzz -Dauto_features=disabled -Dfreetype=enabled -Dtests=disabled -Ddocs=disabled -Dutilities=disabled
}
s_libunibreak() {
    unpack libunibreak
    cd "$SRC/libunibreak"
    ./configure --build=x86_64-w64-mingw32 --prefix="$P" --enable-static --disable-shared
    make -j "$J"; make install
}
s_zimg() {
    unpack zimg
    cd "$SRC/zimg"
    ./autogen.sh
    ./configure --build=x86_64-w64-mingw32 --prefix="$P" --enable-static --disable-shared
    make -j "$J"; make install
}
s_libass() {
    unpack libass
    meson_lib libass -Dfontconfig=disabled -Ddirectwrite=enabled -Dasm=enabled -Dlibunibreak=enabled -Drequire-system-font-provider=true -Dtest=disabled
}
s_dav1d() {
    unpack dav1d
    meson_lib dav1d -Denable_tools=false -Denable_tests=false
}
s_shaderc() {
    unpack shaderc
    unpack glslang "$SRC/shaderc/third_party/glslang"
    unpack spirv-tools "$SRC/shaderc/third_party/spirv-tools"
    unpack spirv-headers "$SRC/shaderc/third_party/spirv-headers"
    cmake_lib shaderc -DSHADERC_SKIP_TESTS=ON -DSHADERC_SKIP_EXAMPLES=ON -DSHADERC_SKIP_COPYRIGHT_CHECK=ON -DSPIRV_SKIP_EXECUTABLES=ON
    # libplacebo·mpv 는 'shaderc' 를 찾는다 → 정적 합본을 가리키게 한다
    cp "$P/lib/pkgconfig/shaderc_combined.pc" "$P/lib/pkgconfig/shaderc.pc"
    rm -f "$P/lib/libshaderc_shared.dll.a" "$P/bin/libshaderc_shared.dll"
}
s_spirv_cross() {
    unpack spirv-cross
    cmake_lib spirv-cross -DSPIRV_CROSS_SHARED=OFF -DSPIRV_CROSS_STATIC=ON -DSPIRV_CROSS_CLI=OFF -DSPIRV_CROSS_ENABLE_TESTS=OFF
    local v
    v=$(awk '/set\(spirv-cross-abi-(major|minor|patch) /{gsub(/\)/,"");printf "%s%s",s,$2;s="."}' "$SRC/spirv-cross/CMakeLists.txt")
    printf 'Name: spirv-cross-c-shared\nDescription: SPIRV-Cross C API (static)\nVersion: %s\nLibs: -L%s -lspirv-cross-c -lspirv-cross-hlsl -lspirv-cross-msl -lspirv-cross-glsl -lspirv-cross-cpp -lspirv-cross-reflect -lspirv-cross-util -lspirv-cross-core -lstdc++\nCflags: -I%s/include/spirv_cross\n' \
        "$v" "$P/lib" "$P" > "$P/lib/pkgconfig/spirv-cross-c-shared.pc"
}
s_libplacebo() {
    unpack libplacebo
    local t=$SRC/libplacebo/3rdparty
    unpack glad "$t/glad"; unpack jinja "$t/jinja"; unpack markupsafe "$t/markupsafe"
    unpack fast_float "$t/fast_float"; unpack vulkan-headers "$t/Vulkan-Headers"
    meson_lib libplacebo -Ddemos=false -Dd3d11=enabled -Dshaderc=enabled -Dopengl=enabled -Dlcms=enabled \
        -Dvulkan=disabled -Dglslang=disabled -Dxxhash=disabled -Dunwind=disabled -Dlibdovi=disabled
}
s_nvcodec() {
    unpack nv-codec-headers
    make -C "$SRC/nv-codec-headers" install PREFIX="$P"
}
s_nghttp2() {
    unpack nghttp2
    cmake_lib nghttp2 -DENABLE_LIB_ONLY=ON -DBUILD_STATIC_LIBS=ON -DENABLE_DOC=OFF -DBUILD_TESTING=OFF
}
s_curl() {
    unpack curl
    cmake_lib curl -DCMAKE_C_FLAGS="$CFLAGS -DNGHTTP2_STATICLIB" -DCURL_USE_SCHANNEL=ON -DCURL_ZLIB=ON -DUSE_NGHTTP2=ON -DCURL_DISABLE_LDAP=ON \
        -DCURL_USE_LIBPSL=OFF -DCURL_USE_LIBSSH2=OFF -DUSE_LIBIDN2=OFF -DUSE_WIN32_IDN=ON \
        -DCURL_BROTLI=OFF -DCURL_ZSTD=OFF -DBUILD_CURL_EXE=OFF -DBUILD_TESTING=OFF -DCURL_USE_PKGCONFIG=ON
}
s_luajit() {
    unpack luajit
    cd "$SRC/luajit"
    make -j "$J" amalg BUILDMODE=static TARGET_SYS=Windows Q= TARGET_CFLAGS="$CFLAGS"
    local inc=$P/include/luajit-2.1
    mkdir -p "$inc"
    cp src/lua.h src/luaconf.h src/lualib.h src/lauxlib.h src/lua.hpp src/luajit.h "$inc/"
    cp src/libluajit.a "$P/lib/libluajit-5.1.a"
    printf 'Name: LuaJIT\nDescription: LuaJIT\nVersion: 2.1.0\nLibs: -L%s -lluajit-5.1\nCflags: -I%s\n' "$P/lib" "$inc" > "$P/lib/pkgconfig/luajit.pc"
}
s_ffmpeg() {
    unpack ffmpeg
    local p
    for p in "$HERE"/patches/ffmpeg-*.patch; do patch -d "$SRC/ffmpeg" -p1 --no-backup-if-mismatch -i "$p"; done
    mkdir -p "$SRC/ffmpeg/_b"; cd "$SRC/ffmpeg/_b"
    ../configure --prefix="$P" --arch=x86_64 --target-os=mingw32 --pkg-config=pkg-config --pkg-config-flags=--static \
        --enable-static --disable-shared --enable-gpl --enable-version3 --disable-programs --disable-doc --disable-debug \
        --disable-autodetect --enable-w32threads --enable-schannel --enable-libdav1d --enable-libxml2 \
        --enable-zlib --enable-bzlib --enable-iconv --enable-lcms2 \
        --enable-d3d11va --enable-d3d12va --enable-dxva2 --enable-ffnvcodec --enable-nvdec --enable-cuvid \
        --extra-cflags=-DLIBXML_STATIC --extra-ldflags=-static --extra-libs=-lstdc++
    make -j "$J"; make install
}
s_mpv() {
    unpack mpv
    meson setup "$SRC/mpv/_b" "$SRC/mpv" --prefix=/mpv --buildtype=release --wrap-mode=nodownload \
        --default-library=shared --prefer-static \
        -Dc_link_args="-static -Wl,-Map,libmpv.map" -Dcpp_link_args=-static \
        -Dc_args="-DCURL_STATICLIB -DLIBXML_STATIC" \
        -Dlibmpv=true -Dcplayer=false -Dgpl=true -Dbuild-date=false \
        -Dlua=luajit -Dlibcurl=enabled -Diconv=enabled -Duchardet=enabled -Dlcms2=enabled -Dzlib=enabled \
        -Dd3d11=enabled -Dshaderc=enabled -Dspirv-cross=enabled -Dcuda-hwaccel=enabled -Dcuda-interop=enabled \
        -Dd3d-hwaccel=enabled -Dwasapi=enabled -Dlibavdevice=enabled \
        -Djavascript=disabled -Dlibarchive=disabled -Dlibbluray=disabled -Ddvdnav=disabled -Ddvda=disabled -Dcdda=disabled \
        -Drubberband=disabled -Dvapoursynth=disabled -Dzimg=enabled -Djpeg=disabled -Dvulkan=disabled \
        -Dopenal=disabled -Dsubrandr=disabled -Damf=disabled -Dmanpage-build=disabled
    meson compile -C "$SRC/mpv/_b" -j "$J"
    cp "$SRC/mpv/_b/libmpv-2.dll" "$OUT/libmpv-2.dll"
    cp "$SRC/mpv/_b/libmpv.map" "$LOG/libmpv.map"
    strip -s "$OUT/libmpv-2.dll"
    ls -l "$OUT/libmpv-2.dll"; sha256sum "$OUT/libmpv-2.dll"
    objdump -p "$OUT/libmpv-2.dll" | grep 'DLL Name' | sort
}

ALL="zimg zlib bzip2 libiconv uchardet libxml2 lcms2 freetype fribidi harfbuzz libunibreak libass dav1d shaderc spirv_cross libplacebo nvcodec nghttp2 curl luajit ffmpeg mpv"
[ $# -gt 0 ] || { fetch; set -- $ALL; }
for step in "$@"; do
    [ "$step" = fetch ] && { fetch; continue; }
    echo "=== $step $(date +%T)"
    # if 조건 안에서는 set -e 가 꺼지므로 조건 밖에서 돌리고 결과를 본다
    set +e
    ( set -e; "s_$step" ) > "$LOG/$step.log" 2>&1
    rc=$?
    set -e
    [ $rc -eq 0 ] || { echo "FAIL $step"; tail -30 "$LOG/$step.log"; exit 1; }
done
echo "=== done $(date +%T)"
