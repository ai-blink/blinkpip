using System.Diagnostics;
using System.IO;
using static blinkpip.Tests.Program;

namespace blinkpip.Tests;

// 배포물에 들어가는 문서와 버전 표기. 출력 폴더의 파일만 읽는다.
internal static class ReleaseTests
{
    public static void Run()
    {
        string Out(string name) => Path.Combine(AppContext.BaseDirectory, name);

        Test("배포 폴더에 라이선스와 제3자 고지가 들어간다", () =>
        {
            foreach (string f in new[] { "LICENSE", "THIRD_PARTY_NOTICES.md", "README.md", "CHANGELOG.md", @"scripts\LICENSE-sponsorblock.txt",
                         @"licenses\WebView2-LICENSE.txt", @"licenses\WebView2-NOTICE.txt", @"licenses\dotnet-runtime-LICENSE.txt",
                         @"licenses\dotnet-runtime-THIRD-PARTY-NOTICES.txt", @"licenses\dotnet-windowsdesktop-LICENSE.txt", @"licenses\yt-dlp-THIRD_PARTY_LICENSES.txt",
                         @"licenses\sherpa-onnx-LICENSE.txt", @"licenses\sherpa-onnx-kaldi-native-fbank-LICENSE.txt", @"licenses\sherpa-onnx-kissfft-COPYING.txt",
                         @"licenses\sherpa-onnx-kissfft-BSD-3-Clause.txt", @"licenses\sherpa-onnx-kissfft-Unlicense.txt", @"licenses\sherpa-onnx-kaldi-decoder-LICENSE.txt",
                         @"licenses\sherpa-onnx-kaldifst-LICENSE.txt", @"licenses\sherpa-onnx-kaldifst-basic-filebuf-NOTICE.txt", @"licenses\sherpa-onnx-openfst-COPYING.txt",
                         @"licenses\sherpa-onnx-openfst-AUTHORS.txt", @"licenses\sherpa-onnx-simple-sentencepiece-LICENSE.txt", @"licenses\sherpa-onnx-simple-sentencepiece-darts-NOTICE.txt",
                         @"licenses\sherpa-onnx-simple-sentencepiece-threadpool-NOTICE.txt", @"licenses\sherpa-onnx-hclust-cpp-LICENSE.txt", @"licenses\sherpa-onnx-utf8proc-LICENSE.md",
                         @"licenses\sherpa-onnx-eigen-COPYING.MPL2.txt", @"licenses\sherpa-onnx-eigen-COPYING.BSD.txt", @"licenses\sherpa-onnx-eigen-COPYING.APACHE.txt",
                         @"licenses\sherpa-onnx-eigen-COPYING.MINPACK.txt", @"licenses\sherpa-onnx-eigen-COPYING.README.txt", @"licenses\sherpa-onnx-nlohmann-json-LICENSE.txt",
                         @"licenses\onnxruntime-LICENSE.txt", @"licenses\onnxruntime-ThirdPartyNotices.txt", @"licenses\CsWinRT-LICENSE.txt",
                         @"licenses\CsWinRT-NOTICE.txt", @"licenses\windows-sdk-LICENSE.rtf", @"licenses\dotnet-library-LICENSE.htm",
                         @"licenses\dotnet-license-information-windows.md", @"licenses\dotnet-wpf-THIRD-PARTY-NOTICES.txt", @"licenses\libmpv\mpv-Copyright.txt",
                         @"licenses\libmpv\ffmpeg-LICENSE.md", @"licenses\libmpv\libiconv-COPYING.LIB.txt",
                         @"licenses\libmpv\gcc-runtime-COPYING.RUNTIME.txt", @"licenses\libmpv\mingw-w64-runtime-COPYING.txt" })
                True(File.Exists(Out(f)) && new FileInfo(Out(f)).Length > 0, f + " 없음");
            True(File.ReadAllText(Out("LICENSE")).Contains("GNU GENERAL PUBLIC LICENSE"), "LICENSE 내용");
        });

        Test("앱·파일 속성·README·변경 기록의 버전이 같다", () =>
        {
            string version = typeof(App).Assembly.GetName().Version!.ToString(3);
            Equal(version + ".0", FileVersionInfo.GetVersionInfo(typeof(App).Assembly.Location).FileVersion, "파일 속성");
            True(File.ReadLines(Out("README.md")).Take(5).Any(l => l.StartsWith($"**버전 {version}**")), "README");
            True(File.ReadLines(Out("CHANGELOG.md")).First(l => l.StartsWith("## ")).StartsWith($"## {version} "), "CHANGELOG");
        });
    }
}
