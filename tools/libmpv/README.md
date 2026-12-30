# libmpv-2.dll 직접 빌드

blinkpip 에 넣는 `libmpv-2.dll` 을 소스에서 만든다. 들어가는 모든 구성 요소의 판·받는 곳·SHA-256·라이선스는 `sources.lock` 에 있다.

| 파일 | 내용 |
| --- | --- |
| `sources.lock` | 라이브러리와 툴체인(정적으로 들어가는 gcc 런타임·mingw-w64·winpthreads)의 소스 묶음 |
| `toolchain.lock` | 빌드에 쓴 MSYS2 패키지의 판과 패키지 파일 SHA-256 |
| `patches/` | FFmpeg 에 덧붙인 상위 저장소 커밋 3개(`libavformat/dashdec.c`) |
| `build.sh` | 빌드 |
| `collect-licenses.sh` | 소스에서 라이선스 원문 모으기(`licenses/libmpv/`) |
| `make-source-bundle.sh` | 릴리스에 함께 올리는 «대응 소스» 묶음 만들기 |
| `test_dll.py` | 창·소리 없이 DLL 을 직접 부르는 시험 |

## 준비

관리자 권한과 시스템 설치가 필요 없는 휴대용 MSYS2 를 쓴다.

1. <https://repo.msys2.org/distrib/x86_64/> 에서 `msys2-base-x86_64-20261216.tar.xz` 와 `.sig` 를 받는다.
   서명 키 지문은 `0EBF 782C 5D53 F7E5 FB02 A667 46BD 761F 7A49 B0EC`, SHA-256 은 `toolchain.lock` 첫 줄에 있다.
2. 빈 새 폴더에 풀고 `msys64\usr\bin\bash.exe -lc` 를 `MSYSTEM=UCRT64` 로 실행한다.
3. 패키지를 설치한다.

   ```sh
   pacman -Syuu        # 셸이 닫히면 한 번 더
   pacman -S --needed make patch diffutils autoconf-wrapper automake-wrapper \
     mingw-w64-ucrt-x86_64-{gcc,meson,ninja,nasm,cmake,pkgconf,python,autotools}
   ```

   MSYS2 는 계속 새 판으로 바뀐다. 같은 판이 필요하면 `toolchain.lock` 의 판을 <https://repo.msys2.org/> 에서 받아 `pacman -U` 로 설치한다.

## 빌드

작업 폴더는 공백 없는 짧은 경로의 새 폴더로 한다. `-lc` 셸에서:

```sh
bash <저장소>/tools/libmpv/build.sh <작업 폴더>          # 소스 받기·확인부터 전부 (JOBS=6)
bash <저장소>/tools/libmpv/build.sh <작업 폴더> mpv      # 한 단계만
```

결과는 `<작업 폴더>/out/libmpv-2.dll`, 링크 지도는 `<작업 폴더>/logs/libmpv.map` 이다. 지도에 나오는 `.a` 는
직접 빌드한 `prefix/lib` 와 툴체인(gcc·crt·winpthreads)뿐이어야 한다. `dl/` 에 파일이 이미 있으면 내려받지 않고 SHA-256 만 확인한다.

## 고른 것

- mpv `v0.42.0` — 전에 쓰던 커밋 `e471496c56` 을 포함한다.
- FFmpeg `release/9.1` 가지의 고정 커밋 + `patches/`. 이 패치가 없으면 DASH 를 받는 도중에 닫을 때 끝없이 돈다.
- 재생에 쓰지 않는 인코더(x264·x265 등), Vulkan, ANGLE, JavaScript, Blu-ray·DVD, 압축 파일 재생, rubberband, subrandr 는 넣지 않는다.
- https 는 Windows 의 TLS(Schannel)를 쓴다.

## 시험

```powershell
python -I tools/libmpv/test_dll.py <libmpv-2.dll> <시험 폴더> <결과.json> --yt-dlp yt-dlp.exe --scripts scripts --net
```

`ffmpeg`(x264·x265·SVT-AV1·libvpx 포함 빌드)이 `PATH` 에 있어야 시험 파일을 만든다. `--net` 은 공개 시험 영상과 YouTube 에 접속한다.
창이 필요한 화면 출력(d3d11)·소리·화면에 직접 그리는 하드웨어 디코딩은 이 시험에 없다.
