#!/bin/sh
# 빌드에 쓴 소스에서 라이선스 원문을 모은다: collect-licenses.sh <작업 폴더> <MSYS2 루트> <출력 폴더>
set -eu
S=$1/src T=$2/ucrt64/share/licenses O=$3
rm -rf "${O:?}"; mkdir -p "$O"
c() { cp "$1" "$O/$2"; }
c $S/mpv/Copyright mpv-Copyright.txt
c $S/mpv/LICENSE.GPL mpv-LICENSE.GPL.txt
c $S/mpv/LICENSE.LGPL mpv-LICENSE.LGPL.txt
c $S/ffmpeg/LICENSE.md ffmpeg-LICENSE.md
c $S/ffmpeg/COPYING.GPLv3 ffmpeg-COPYING.GPLv3.txt
c $S/ffmpeg/COPYING.LGPLv2.1 ffmpeg-COPYING.LGPLv2.1.txt
c $S/dav1d/COPYING dav1d-COPYING.txt
c $S/libass/COPYING libass-COPYING.txt
c $S/freetype/LICENSE.TXT freetype-LICENSE.txt
c $S/freetype/docs/FTL.TXT freetype-FTL.txt
c $S/fribidi/COPYING fribidi-COPYING.txt
c $S/harfbuzz/COPYING harfbuzz-COPYING.txt
c $S/libunibreak/LICENCE libunibreak-LICENCE.txt
c $S/libplacebo/LICENSE libplacebo-LICENSE.txt
c $S/libplacebo/3rdparty/glad/LICENSE glad-LICENSE.txt
c $S/libplacebo/3rdparty/fast_float/LICENSE-MIT fast_float-LICENSE-MIT.txt
c $S/libplacebo/3rdparty/Vulkan-Headers/LICENSE.md Vulkan-Headers-LICENSE.md
c $S/shaderc/LICENSE shaderc-LICENSE.txt
c $S/shaderc/third_party/glslang/LICENSE.txt glslang-LICENSE.txt
c $S/shaderc/third_party/spirv-tools/LICENSE spirv-tools-LICENSE.txt
c $S/shaderc/third_party/spirv-headers/LICENSE spirv-headers-LICENSE.txt
c $S/spirv-cross/LICENSE spirv-cross-LICENSE.txt
c $S/luajit/COPYRIGHT luajit-COPYRIGHT.txt
c $S/zlib/LICENSE zlib-LICENSE.txt
c $S/bzip2/LICENSE bzip2-LICENSE.txt
c $S/libiconv/COPYING.LIB libiconv-COPYING.LIB.txt
c $S/uchardet/COPYING uchardet-COPYING.txt
c $S/libxml2/Copyright libxml2-Copyright.txt
c $S/lcms2/LICENSE lcms2-LICENSE.txt
c $S/zimg/COPYING zimg-COPYING.txt
c $S/curl/COPYING curl-COPYING.txt
c $S/nghttp2/COPYING nghttp2-COPYING.txt
# nv-codec-headers 는 라이선스 파일이 없고 헤더 머리말이 원문이다
sed -n '1,/\*\//p' $S/nv-codec-headers/include/ffnvcodec/dynlink_loader.h > "$O/nv-codec-headers-dynlink_loader.txt"
c $T/gcc/COPYING.RUNTIME gcc-runtime-COPYING.RUNTIME.txt
c $T/gcc/COPYING3 gcc-runtime-COPYING3.txt
c $T/crt/COPYING.MinGW-w64-runtime.txt mingw-w64-runtime-COPYING.txt
c $T/winpthreads/COPYING winpthreads-COPYING.txt
