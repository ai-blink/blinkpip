using System.Collections.Concurrent;
using System.IO;
using System.Text.Json;
using static blinkpip.Tests.Program;

namespace blinkpip.Tests;

internal static class RequestTests
{
    private const string Good = "hybridpip://play?v=1&url=https%3A%2F%2Fexample.test%2Fvideo";
    private const string Bad = "hybridpip://open?v=1&url=https%3A%2F%2Fexample.test%2Fvideo";

    public static void Run()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "handoff-contract.json")));
        foreach (var c in doc.RootElement.GetProperty("dtoCases").EnumerateArray())
            Test("확장과 같은 판정 DTO " + c.GetProperty("id"), () =>
                Equal(c.GetProperty("accept").GetBoolean(), HandoffParser.TryParseJson(c.GetProperty("input").GetRawText(), out _)));
        foreach (var c in doc.RootElement.GetProperty("urlCases").EnumerateArray())
            Test("확장과 같은 판정 URL " + c.GetProperty("id"), () =>
                Equal(c.GetProperty("accept").GetBoolean(), HandoffParser.TryPublicUrl(c.GetProperty("input").GetString(), out _)));
        foreach (var c in doc.RootElement.GetProperty("rawEnvelopeCases").EnumerateArray())
            Test("확장과 같은 판정 " + c.GetProperty("id"), () =>
            {
                string input = c.GetProperty("input").GetString()!;
                bool ok = c.GetProperty("transport").GetString() == "protocol"
                    ? HandoffParser.TryParseProtocol(input, out _, out _) : HandoffParser.TryParseJson(input, out _);
                Equal(c.GetProperty("accept").GetBoolean(), ok);
            });

        Test("실행 인자 판정", () =>
        {
            Equal((null, null), App.ParseArguments(Array.Empty<string>()));
            Equal((@"C:\a.mp4", null), App.ParseArguments(new[] { @"C:\a.mp4" }));
            Equal((Good, null), App.ParseArguments(new[] { Good }));
            Equal((null, App.RejectedMessage), App.ParseArguments(new[] { Bad }));
            Equal((null, App.RejectedMessage), App.ParseArguments(new[] { Good, "extra" }));
        });

        // 이름을 바꾼 파이프라 켜져 있는 진짜 앱과 섞이지 않는다(Program.Main)
        Test("켜진 창이 있으면 잘못된 주소도 넘기고 새 창을 띄우지 않는다", () =>
        {
            Equal(false, SingleInstance.TryHandOver(null, null), "켜진 앱이 없을 때");
            using var app = new SingleInstance();
            using var got = new BlockingCollection<string>();
            app.StartServer(r => got.Add("열기 " + r), () => got.Add("앞으로"), () => got.Add("거절"));
            string Send(string[] args)
            {
                var (arg, error) = App.ParseArguments(args);
                bool sent = false;
                for (int i = 0; i < 10 && !sent; i++) { sent = SingleInstance.TryHandOver(arg, error); if (!sent) Thread.Sleep(100); }
                True(sent, "넘기지 못해 새 창이 뜬다: " + string.Join(" ", args));
                return got.TryTake(out var r, 3000) ? r : "소식 없음";
            }
            Equal("거절", Send(new[] { Bad }));
            Equal("앞으로", Send(Array.Empty<string>()));
            Equal("열기 " + Good, Send(new[] { Good }));
        });
    }
}
