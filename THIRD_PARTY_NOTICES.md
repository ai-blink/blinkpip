# 외부 구성 요소 고지

릴리스 압축 파일(`blinkpip-<버전>-win-x64.zip`, 0.6.0은 `HybridPipPlayer-0.6.0-win-x64.zip`)에는 아래 외부 구성 요소가 함께 들어 있다. 각 구성 요소의 저작권과 라이선스는 원저작자에게 있다.

| 구성 요소 | 넣은 판(0.7.2) | 라이선스 | 출처·소스 코드 |
| --- | --- | --- | --- |
| libmpv (`libmpv-2.dll`) | mpv `v0.42.0` + FFmpeg `release/9.1`, 직접 빌드 | 전체를 GPL-3.0 조건으로 배포한다(mpv GPL-2.0-or-later, FFmpeg은 GPL-3.0 설정). 정적으로 들어간 구성 요소는 아래 «libmpv에 들어간 구성 요소». 원문 `licenses/libmpv/` | 소스는 아래 «GPL 구성 요소의 소스 코드» |
| yt-dlp (`yt-dlp.exe`) | `2026.10.26` | yt-dlp 자체는 Unlicense. 배포용 실행 파일은 GPLv3+ 코드를 포함해 전체가 GPLv3+([yt-dlp의 안내](https://github.com/yt-dlp/yt-dlp/tree/2026.10.26#licensing)). 포함된 구성 요소의 원문은 `licenses/yt-dlp-THIRD_PARTY_LICENSES.txt` | <https://github.com/yt-dlp/yt-dlp/tree/2026.10.26> |
| mpv_sponsorblock (`scripts/`) | 커밋 `7785c14` | GPL-3.0 (`scripts/LICENSE-sponsorblock.txt`) | <https://github.com/po5/mpv_sponsorblock> |
| Microsoft Edge WebView2 SDK (`Microsoft.Web.WebView2.*.dll`, `WebView2Loader.dll`) | 1.0.2792.45 | Microsoft WebView2 SDK 라이선스(BSD 형식). 원문 `licenses/WebView2-LICENSE.txt`, `licenses/WebView2-NOTICE.txt` | <https://www.nuget.org/packages/Microsoft.Web.WebView2> |
| .NET 8 런타임(자체 포함 배포) | 8.0.33 | 대부분 MIT. `coreclr.dll`·`Microsoft.DiaSymReader.Native.amd64.dll`·`PresentationNative_cor3.dll`·`vcruntime140_cor3.dll`·`wpfgfx_cor3.dll`은 .NET Library License, `D3DCompiler_47_cor3.dll`은 [Windows SDK License](https://learn.microsoft.com/legal/windows-sdk/license)([Microsoft의 구분](https://github.com/dotnet/core/blob/6c25b9da384e8d8a16fd12c79da8a8aa6bdfc6a1/license-information-windows.md)). 원문 `licenses/dotnet-*` | <https://github.com/dotnet/runtime/tree/v8.0.33> · <https://github.com/dotnet/wpf/tree/v8.0.33> · .NET Library License: <https://dotnet.microsoft.com/dotnet_library_license.htm> |
| C#/WinRT 런타임 (`WinRT.Runtime.dll`) | `Microsoft.Windows.CsWinRT` 2.2.0 | MIT. 원문 `licenses/CsWinRT-LICENSE.txt`, `licenses/CsWinRT-NOTICE.txt` | <https://www.nuget.org/packages/Microsoft.Windows.CsWinRT/2.2.0> |
| Windows SDK .NET 투영 (`Microsoft.Windows.SDK.NET.dll`) | `Microsoft.Windows.SDK.NET.Ref` 10.0.19041.57 | Microsoft Windows SDK 라이선스(오픈소스 아님). 원문 `licenses/windows-sdk-LICENSE.rtf` | <https://www.nuget.org/packages/Microsoft.Windows.SDK.NET.Ref/10.0.19041.57> · 라이선스: <https://aka.ms/WinSDKLicenseURL> |
| Tabler Icons (재생 줄 아이콘 15개, `Assets/icons/*.png` — 실행 파일 안에 포함) | `@tabler/icons` 3.51.0 (0.6.1 다음 판부터) | MIT (아래 원문) | <https://github.com/tabler/tabler-icons> |
| sherpa-onnx (`sherpa-onnx.dll`, `sherpa-onnx-c-api.dll`) — 자막 읽어 주기 | NuGet `org.k2fsa.sherpa.onnx` 2.0.1 (0.6.3부터) | Apache-2.0. 원문 `licenses/sherpa-onnx-LICENSE.txt`. 안에 들어간 구성 요소는 아래 표 | <https://github.com/k2-fsa/sherpa-onnx/tree/v2.0.1> |
| ONNX Runtime (`onnxruntime.dll`) — sherpa-onnx가 씀 | 1.28.2 (0.6.3부터) | MIT. 원문 `licenses/onnxruntime-LICENSE.txt`, `licenses/onnxruntime-ThirdPartyNotices.txt` | <https://github.com/microsoft/onnxruntime/tree/v1.28.2> · 빌드: <https://github.com/csukuangfj/onnxruntime-libs/releases/tag/v1.28.2> |

### libmpv에 들어간 구성 요소

`libmpv-2.dll`에 정적으로 들어 있다. 원문 파일은 `licenses/libmpv/`에 있다. 받는 주소와 SHA-256은 `tools/libmpv/sources.lock`에 있다(저장소와 대응 소스 묶음에 있음).

| 구성 요소 | 판 | 라이선스 | 원문(`licenses/libmpv/…`) | 소스 |
| --- | --- | --- | --- | --- |
| mpv | v0.42.0 | GPL-2.0-or-later (일부 파일 LGPL·BSD·MIT 등) | `mpv-*` | <https://github.com/mpv-player/mpv/archive/refs/tags/v0.42.0.tar.gz> |
| FFmpeg | `release/9.1` 커밋 `8cae55430ea9` | GPL-3.0-or-later (이 설정) | `ffmpeg-*` | <https://github.com/FFmpeg/FFmpeg/archive/8cae55430ea92043a11c43772bb6b8c47d2a6fde.tar.gz> |
| dav1d | 1.6.0 | BSD-2-Clause | `dav1d-*` | <https://downloads.videolan.org/pub/videolan/dav1d/1.6.0/dav1d-1.6.0.tar.xz> |
| libass | 0.17.5 | ISC | `libass-*` | <https://github.com/libass/libass/releases/download/0.17.5/libass-0.17.5.tar.xz> |
| FreeType | 2.14.3 | FreeType License(FTL) | `freetype-*` | <https://download.savannah.gnu.org/releases/freetype/freetype-2.14.3.tar.xz> |
| FriBidi | 1.0.18 | LGPL-2.1-or-later | `fribidi-*` | <https://github.com/fribidi/fribidi/releases/download/v1.0.18/fribidi-1.0.18.tar.xz> |
| HarfBuzz | 15.2.0 | MIT 계열(Old MIT) | `harfbuzz-*` | <https://github.com/harfbuzz/harfbuzz/releases/download/15.2.0/harfbuzz-15.2.0.tar.xz> |
| libunibreak | 8.0.1 | zlib | `libunibreak-*` | <https://github.com/adah1972/libunibreak/releases/download/libunibreak_8_0_1/libunibreak-8.0.1.tar.gz> |
| libplacebo | v7.387.0 | LGPL-2.1-or-later | `libplacebo-*` | <https://github.com/haasn/libplacebo/archive/refs/tags/v7.387.0.tar.gz> |
| glad(생성한 OpenGL 로더 코드) | 커밋 `73db193f853e` | MIT 및 Khronos(Apache-2.0) | `glad-*` | <https://github.com/Dav1dde/glad/archive/73db193f853e2ee079bf3ca8a64aa2eaf6459043.tar.gz> |
| fast_float | 커밋 `97b54ca9e75f` | MIT 선택 | `fast_float-*` | <https://github.com/fastfloat/fast_float/archive/97b54ca9e75f5303507699d27c6b4f4efe4641a1.tar.gz> |
| Vulkan-Headers(빌드 헤더) | 커밋 `74d8a6cb930c` | Apache-2.0 또는 MIT | `Vulkan-Headers-*` | <https://github.com/KhronosGroup/Vulkan-Headers/archive/74d8a6cb930c68ef617b202c3ff3c59d919e086b.tar.gz> |
| shaderc | v2026.5 | Apache-2.0 | `shaderc-*` | <https://github.com/google/shaderc/archive/refs/tags/v2026.5.tar.gz> |
| glslang | 커밋 `d1af4663be4a` | BSD·MIT·Apache-2.0, 생성 파서는 GPL-3.0(Bison 예외) | `glslang-*` | <https://github.com/KhronosGroup/glslang/archive/d1af4663be4afac702c852479b233a93272165b9.tar.gz> |
| SPIRV-Tools | 커밋 `bae21b0eccf2` | Apache-2.0 | `spirv-tools-*` | <https://github.com/KhronosGroup/SPIRV-Tools/archive/bae21b0eccf2959ae63addd37723403a30eb1070.tar.gz> |
| SPIRV-Headers | 커밋 `fb1379425b16` | MIT | `spirv-headers-*` | <https://github.com/KhronosGroup/SPIRV-Headers/archive/fb1379425b16e58dcbdda7be0f8604a7f5cdce78.tar.gz> |
| SPIRV-Cross | vulkan-sdk-1.4.370.0 | Apache-2.0 또는 MIT | `spirv-cross-*` | <https://github.com/KhronosGroup/SPIRV-Cross/archive/refs/tags/vulkan-sdk-1.4.370.0.tar.gz> |
| LuaJIT | 커밋 `b82d612fe6d4` | MIT | `luajit-*` | <https://github.com/LuaJIT/LuaJIT/archive/b82d612fe6d4d9901e63cb9fb9d7ddd201b03180.tar.gz> |
| zimg | 3.0.6 | WTFPL | `zimg-*` | <https://github.com/sekrit-twc/zimg/archive/refs/tags/release-3.0.6.tar.gz> |
| zlib | 1.4 | zlib | `zlib-*` | <https://github.com/madler/zlib/releases/download/v1.4/zlib-1.4.tar.gz> |
| bzip2 | 1.0.8 | bzip2 라이선스 | `bzip2-*` | <https://sourceware.org/pub/bzip2/bzip2-1.0.8.tar.gz> |
| GNU libiconv | 1.19 | LGPL-2.1-or-later | `libiconv-*` | <https://ftp.gnu.org/gnu/libiconv/libiconv-1.19.tar.gz> |
| uchardet | 0.0.8 | LGPL-2.1-or-later 선택(MPL-1.1·GPL-2.0+ 중 택일) | `uchardet-*` | <https://www.freedesktop.org/software/uchardet/releases/uchardet-0.0.8.tar.xz> |
| libxml2 | 2.15.4 | MIT | `libxml2-*` | <https://download.gnome.org/sources/libxml2/2.15/libxml2-2.15.4.tar.xz> |
| Little CMS 2 | 2.19.1 | MIT | `lcms2-*` | <https://github.com/mm2/Little-CMS/releases/download/lcms2.19.1/lcms2-2.19.1.tar.gz> |
| libcurl | 8.24.0 | curl 라이선스 | `curl-*` | <https://curl.se/download/curl-8.24.0.tar.xz> |
| nghttp2 | 1.72.0 | MIT | `nghttp2-*` | <https://github.com/nghttp2/nghttp2/releases/download/v1.72.0/nghttp2-1.72.0.tar.xz> |
| nv-codec-headers | n13.0.19.1 | MIT | `nv-codec-headers-*` | <https://github.com/FFmpeg/nv-codec-headers/archive/refs/tags/n13.0.19.1.tar.gz> |
| GCC 런타임(libstdc++·libgcc) | 16.2.0-9 | GPL-3.0 + GCC Runtime Library Exception | `gcc-runtime-*` | <https://repo.msys2.org/mingw/sources/mingw-w64-gcc-16.2.0-9.src.tar.zst> |
| mingw-w64 CRT | 14.0.0.r861.g1ab7bf398-1 | ZPL-2.1·퍼블릭 도메인 등 | `mingw-w64-runtime-*` | <https://repo.msys2.org/mingw/sources/mingw-w64-crt-14.0.0.r861.g1ab7bf398-1.src.tar.zst> |
| mingw-w64 헤더 | 14.0.0.r861.g1ab7bf398-1 | ZPL-2.1·퍼블릭 도메인 등 | `mingw-w64-runtime-*` | <https://repo.msys2.org/mingw/sources/mingw-w64-headers-14.0.0.r861.g1ab7bf398-1.src.tar.zst> |
| winpthreads | 14.0.0.r861.g1ab7bf398-1 | MIT·BSD-3-Clause | `winpthreads-*` | <https://repo.msys2.org/mingw/sources/mingw-w64-winpthreads-14.0.0.r861.g1ab7bf398-1.src.tar.zst> |

Windows의 시스템 DLL(TLS는 Schannel, 화면은 Direct3D 11 등) 말고 따로 필요한 런타임 DLL은 없다. 빌드할 때만 쓰고 DLL에 들어가지 않는 도구(jinja, MarkupSafe 등)는 표에서 뺐다.

### sherpa-onnx 안에 들어간 구성 요소

`sherpa-onnx-c-api.dll`에 정적으로 들어 있다. 판은 sherpa-onnx 2.0.1의 빌드 스크립트(`cmake/*.cmake`)에 적힌 것이다. 원문 파일 이름은 모두 `licenses/sherpa-onnx-`로 시작한다.

| 구성 요소 | 판 | 라이선스 | 원문(`licenses/sherpa-onnx-…`) | 출처·소스 코드 |
| --- | --- | --- | --- | --- |
| kaldi-native-fbank | 1.22.4 | Apache-2.0 | `kaldi-native-fbank-LICENSE.txt` | <https://github.com/csukuangfj/kaldi-native-fbank/tree/v1.22.4> |
| KISS FFT | 커밋 `febd4ca` | BSD-3-Clause(일부 파일 Unlicense) | `kissfft-*.txt` | <https://github.com/mborgerding/kissfft/tree/febd4caeed32e33ad8b2e0bb5ea77542c40f18ec> |
| kaldi-decoder | 0.3.0 | Apache-2.0 | `kaldi-decoder-LICENSE.txt` | <https://github.com/k2-fsa/kaldi-decoder/tree/v0.3.0> |
| kaldifst | 1.8.0 | Apache-2.0. `basic-filebuf.h`는 LLVM libc++ 코드(MIT / UIUC) | `kaldifst-LICENSE.txt`, `kaldifst-basic-filebuf-NOTICE.txt` | <https://github.com/k2-fsa/kaldifst/tree/v1.8.0> |
| OpenFst | 1.8.5-2026-07-09 | Apache-2.0 | `openfst-COPYING.txt`, `openfst-AUTHORS.txt` | <https://github.com/csukuangfj/openfst/tree/v1.8.5-2026-07-09> |
| simple-sentencepiece | 0.7 | Apache-2.0. `darts.h`는 BSD-2-Clause(Susumu Yata), `threadpool.h`는 zlib 형식(Jakob Progsch, Václav Zeman) | `simple-sentencepiece-*.txt` | <https://github.com/pkufool/simple-sentencepiece/tree/v0.7> |
| hclust-cpp(fastcluster) | 2026-02-25 | BSD-2-Clause 형식 | `hclust-cpp-LICENSE.txt` | <https://github.com/csukuangfj/hclust-cpp/tree/2026-02-25> |
| utf8proc | 2.12.0 | MIT 및 Unicode 데이터 라이선스 | `utf8proc-LICENSE.md` | <https://github.com/JuliaStrings/utf8proc/tree/v2.12.0> |
| Eigen | 5.0.1(빌드 스크립트 기준. DLL에서 직접 확인하지는 못함) | MPL-2.0(일부 파일 BSD·Apache-2.0·MINPACK) | `eigen-COPYING.*.txt` | <https://gitlab.com/libeigen/eigen/-/tree/5.0.1> |
| JSON for Modern C++ | 3.12.0 | MIT | `nlohmann-json-LICENSE.txt` | <https://github.com/nlohmann/json/tree/v3.12.0> |

못 찾음: sherpa-onnx의 `base64-decode.cc`는 [cpp-base64](https://github.com/ReneNyffenegger/cpp-base64)를 참고했다고 적혀 있으나, 코드를 옮겨 온 것인지와 따로 붙일 고지가 있는지는 확인하지 못했다.

**GPU로 합성을 켤 때 받는 것**(압축 파일에 없음, `%LocalAppData%\blinkpip\tts-gpu\`): sherpa-onnx 2.0.1 CUDA 판(`sherpa-onnx-c-api.dll`·`onnxruntime*.dll`, Apache-2.0·MIT, <https://github.com/k2-fsa/sherpa-onnx/releases/tag/v2.0.1>), NVIDIA cuBLAS 13.0.2.14(`nvidia-cublas`)·cuDNN 9.24.0.43(`nvidia-cudnn-cu13`) — NVIDIA가 PyPI에 올린 재배포 패키지에서 DLL만 꺼낸다. NVIDIA 소프트웨어 라이선스: <https://docs.nvidia.com/cuda/eula/> · <https://docs.nvidia.com/deeplearning/cudnn/latest/reference/eula.html>

**압축 파일에 넣지 않고 처음 쓸 때 받는 것**: 자막 읽어 주기의 여자·남자 목소리 모델 Supertonic 3(Supertone Inc., sherpa-onnx int8 변환본 `sherpa-onnx-supertonic-3-tts-int8-2026-05-11`)은 OpenRAIL-M 라이선스(쓰임새 제한 포함)라 GPL 배포물에 섞지 않는다. 앱이 <https://github.com/k2-fsa/sherpa-onnx/releases/tag/tts-models> 에서 `%LocalAppData%\blinkpip\tts\`로 받는다. 모델 라이선스: <https://huggingface.co/Supertone/supertonic-3> · 원 저장소(2026-07-23 개발 종료·보관): <https://github.com/supertone-inc/supertonic>

## GPL 구성 요소의 소스 코드

- **libmpv**: 릴리스에 `blinkpip-<버전>-win-x64.zip`과 함께 **대응 소스 묶음** `libmpv-2-source-blinkpip-<버전>.tar`를 올린다. `libmpv-2.dll`에 들어간 모든 구성 요소의 소스 묶음, FFmpeg에 덧붙인 패치, 빌드 스크립트와 고정 목록이 들어 있다. 빌드 방법은 묶음의 `tools/libmpv/README.md`(저장소의 `tools/libmpv/`)에 있다.
  - FFmpeg 패치: 상위 저장소 커밋 `e97a942a2324`, `5bd100db87ca`, `27063220bfe8`(`libavformat/dashdec.c`).
  - 컴파일러(GCC 16.2.0, MSYS2 UCRT64) 자체는 묶음에 넣지 않고, DLL에 들어가는 런타임의 MSYS2 소스 패키지를 넣었다.
- **mpv_sponsorblock**: Lua·Python 소스가 압축 파일의 `scripts/`에 그대로 들어 있다. 원본은 <https://github.com/po5/mpv_sponsorblock/tree/7785c1477103f2fafabfd65fdcf28ef26e6d7f0d>.
- **yt-dlp**: `yt-dlp.exe`는 공식 릴리스 파일과 SHA-256이 같다(`f5389d3698ecde4ef06f4e6b1ce0294fe9ac1396228c8990b8d3416d6d177a7d`).
  - yt-dlp: <https://github.com/yt-dlp/yt-dlp/releases/download/2026.10.26/yt-dlp.tar.gz>
  - 함께 묶인 파이썬 패키지의 판: <https://github.com/yt-dlp/yt-dlp/tree/2026.10.26/bundle/requirements>. 이 가운데 Mutagen 1.48.1은 GPL-2.0-or-later다(<https://pypi.org/project/mutagen/1.48.1/#files>).

## Tabler Icons 라이선스 원문

SVG 원본을 흰 선 64×64 PNG로 바꿔 쓴다(모양은 바꾸지 않음).

```
MIT License

Copyright (c) 2020-2026 Paweł Kuna

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## 서비스 이용 약관

넷플릭스·디즈니+ 등 OTT는 각 서비스의 웹 페이지를 그대로 띄워 재생한다. 복제 방지(DRM)를 우회하지 않는다. 각 서비스의 이용 약관은 이용자가 따로 확인해야 한다.
