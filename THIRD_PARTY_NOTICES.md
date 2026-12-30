# 외부 구성 요소 고지

릴리스 압축 파일(`blinkpip-<버전>-win-x64.zip`, 0.6.0은 `HybridPipPlayer-0.6.0-win-x64.zip`)에는 아래 외부 구성 요소가 함께 들어 있다. 각 구성 요소의 저작권과 라이선스는 원저작자에게 있다.

| 구성 요소 | 넣은 판(0.7.2) | 라이선스 | 출처·소스 코드 |
| --- | --- | --- | --- |
| libmpv (`libmpv-2.dll`) | `v0.41.0-1227-ge471496c5` (shinchiro 빌드 20261021, `mpv-dev-x86_64-20261021-git-e471496c56.7z`) | GPL-2.0-or-later / 이 빌드는 GPL 구성 요소를 포함해 GPL-3.0 조건 적용. mpv·FFmpeg의 라이선스 안내 원문 `licenses/mpv-Copyright.txt`, `licenses/ffmpeg-LICENSE.md`. 정적으로 들어간 나머지 라이브러리의 고지는 모으지 못했다(아래 «GPL 구성 요소의 소스 코드») | 받은 곳: <https://github.com/shinchiro/mpv-winbuild-cmake/releases/tag/20261021> · 소스는 아래 «GPL 구성 요소의 소스 코드» |
| yt-dlp (`yt-dlp.exe`) | `2026.10.26` | yt-dlp 자체는 Unlicense. 배포용 실행 파일은 GPLv3+ 코드를 포함해 전체가 GPLv3+([yt-dlp의 안내](https://github.com/yt-dlp/yt-dlp/tree/2026.10.26#licensing)). 포함된 구성 요소의 원문은 `licenses/yt-dlp-THIRD_PARTY_LICENSES.txt` | <https://github.com/yt-dlp/yt-dlp/tree/2026.10.26> |
| mpv_sponsorblock (`scripts/`) | 커밋 `7785c14` | GPL-3.0 (`scripts/LICENSE-sponsorblock.txt`) | <https://github.com/po5/mpv_sponsorblock> |
| Microsoft Edge WebView2 SDK (`Microsoft.Web.WebView2.*.dll`, `WebView2Loader.dll`) | 1.0.2792.45 | Microsoft WebView2 SDK 라이선스(BSD 형식). 원문 `licenses/WebView2-LICENSE.txt`, `licenses/WebView2-NOTICE.txt` | <https://www.nuget.org/packages/Microsoft.Web.WebView2> |
| .NET 8 런타임(자체 포함 배포) | 8.0.33 | 대부분 MIT. `coreclr.dll`·`Microsoft.DiaSymReader.Native.amd64.dll`·`PresentationNative_cor3.dll`·`vcruntime140_cor3.dll`·`wpfgfx_cor3.dll`은 .NET Library License, `D3DCompiler_47_cor3.dll`은 [Windows SDK License](https://learn.microsoft.com/legal/windows-sdk/license)([Microsoft의 구분](https://github.com/dotnet/core/blob/6c25b9da384e8d8a16fd12c79da8a8aa6bdfc6a1/license-information-windows.md)). 원문 `licenses/dotnet-*` | <https://github.com/dotnet/runtime/tree/v8.0.33> · <https://github.com/dotnet/wpf/tree/v8.0.33> · .NET Library License: <https://dotnet.microsoft.com/dotnet_library_license.htm> |
| C#/WinRT 런타임 (`WinRT.Runtime.dll`) | `Microsoft.Windows.CsWinRT` 2.2.0 | MIT. 원문 `licenses/CsWinRT-LICENSE.txt`, `licenses/CsWinRT-NOTICE.txt` | <https://www.nuget.org/packages/Microsoft.Windows.CsWinRT/2.2.0> |
| Windows SDK .NET 투영 (`Microsoft.Windows.SDK.NET.dll`) | `Microsoft.Windows.SDK.NET.Ref` 10.0.19041.57 | Microsoft Windows SDK 라이선스(오픈소스 아님). 원문 `licenses/windows-sdk-LICENSE.rtf` | <https://www.nuget.org/packages/Microsoft.Windows.SDK.NET.Ref/10.0.19041.57> · 라이선스: <https://aka.ms/WinSDKLicenseURL> |
| Tabler Icons (재생 줄 아이콘 15개, `Assets/icons/*.png` — 실행 파일 안에 포함) | `@tabler/icons` 3.51.0 (0.6.1 다음 판부터) | MIT (아래 원문) | <https://github.com/tabler/tabler-icons> |
| sherpa-onnx (`sherpa-onnx.dll`, `sherpa-onnx-c-api.dll`) — 자막 읽어 주기 | NuGet `org.k2fsa.sherpa.onnx` 2.0.1 (0.6.3부터) | Apache-2.0. 원문 `licenses/sherpa-onnx-LICENSE.txt`. 안에 들어간 구성 요소는 아래 표 | <https://github.com/k2-fsa/sherpa-onnx/tree/v2.0.1> |
| ONNX Runtime (`onnxruntime.dll`) — sherpa-onnx가 씀 | 1.28.2 (0.6.3부터) | MIT. 원문 `licenses/onnxruntime-LICENSE.txt`, `licenses/onnxruntime-ThirdPartyNotices.txt` | <https://github.com/microsoft/onnxruntime/tree/v1.28.2> · 빌드: <https://github.com/csukuangfj/onnxruntime-libs/releases/tag/v1.28.2> |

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

**이 저장소와 릴리스에는 아래 바이너리의 소스를 따로 보관하지 않는다.** 확인한 판과 원 프로젝트의 소스 위치만 적는다.

- **mpv_sponsorblock**: Lua·Python 소스가 압축 파일의 `scripts/`에 그대로 들어 있다. 원본은 <https://github.com/po5/mpv_sponsorblock/tree/7785c1477103f2fafabfd65fdcf28ef26e6d7f0d>.
- **libmpv**: `libmpv-2.dll`은 위 받은 곳의 파일과 SHA-256이 같다(`04e4d27dc385dc18ddd93fbe69c75e635b864f3c6ec53a9122df54c2f7842f4a`).
  - mpv: <https://github.com/mpv-player/mpv/tree/e471496c56f0f49c133bd88b50aed62b845f1909>
  - FFmpeg: <https://github.com/FFmpeg/FFmpeg/tree/9a861e9687d30e657d59521817cad18405995983>
  - 빌드 스크립트와 패치: <https://github.com/shinchiro/mpv-winbuild-cmake/tree/1f8d2e76255abc48f0456d9be99b4cab9c6566e6>
  - 그 밖에 정적으로 들어간 라이브러리(x264, x265, libass, libplacebo, rubberband 등): 목록과 저장소 주소는 빌드 스크립트의 `packages/*.cmake`에 있다. 대부분 빌드하는 날의 최신 커밋을 받게 되어 있고, 받은 곳의 릴리스에는 소스 묶음도 전체 커밋 목록도 없다. 그래서 이 파일에 들어간 정확한 커밋을 모두 확인하지는 못했다.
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
