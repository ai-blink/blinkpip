using System.IO;
using System.Runtime.CompilerServices;

namespace blinkpip.Tests;

internal static class Program
{
    private static int _passed, _failed;
    internal static string Dir { get; private set; } = "";

    [STAThread]
    private static int Main()
    {
        Dir = Path.Combine(Path.GetTempPath(), "blinkpip-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Dir);
        AppPaths.UseForTests(Dir); // 어떤 저장소보다 먼저 — 사용자의 진짜 파일을 건드리지 않는다
        SingleInstance.Suffix = "tests." + Guid.NewGuid().ToString("N");
        try { RunAll(); }
        finally { try { Directory.Delete(Dir, true); } catch (IOException) { } }
        Console.WriteLine($"통과 {_passed}, 실패 {_failed}");
        return _failed == 0 ? 0 : 1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void RunAll()
    {
        StoreTests.Run();
        ResumeTests.Run();
        RequestTests.Run();
        PrivacyTests.Run();
        PlacementTests.Run();
        ReleaseTests.Run();
        WindowTests.Run(); // WPF Application 을 만들므로 마지막
    }

    internal static void Test(string name, Action body)
    {
        foreach (string f in Directory.GetFiles(Dir)) File.Delete(f);
        SafeFile.TakeKept();
        ResumeStore.ForgetCacheForTests();
        try { body(); _passed++; Console.WriteLine("PASS " + name); }
        catch (Exception ex) { if (ex is System.Reflection.TargetInvocationException { InnerException: { } inner }) ex = inner; _failed++; Console.WriteLine($"FAIL {name}: {ex.GetType().Name} {ex.Message}"); }
    }

    internal static void Equal<T>(T expected, T actual, string what = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception($"{what} 기대 {expected}, 실제 {actual}");
    }

    internal static void True(bool condition, string what) { if (!condition) throw new Exception(what); }
}
