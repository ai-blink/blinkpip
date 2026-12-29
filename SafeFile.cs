using System.IO;
using System.Text;
using System.Text.Json;

namespace blinkpip;

/// <summary>
/// 저장 파일(json) 읽기·쓰기. 쓰기는 임시 파일에 다 쓴 뒤 바꿔 넣어, 도중에 꺼져도 예전 내용이 남는다.
/// 읽지 못한 파일은 지우거나 덮어쓰지 않고 «이름.broken-날짜» 로 옮겨 둔다. UI 스레드에서만 쓴다.
/// </summary>
internal static class SafeFile
{
    private static readonly HashSet<string> Unread = new(StringComparer.OrdinalIgnoreCase); // 있는데 못 읽은 파일 — 쓰기 전에 먼저 옮긴다
    private static readonly List<string> Kept = new();

    /// <summary>파일이 없거나 읽지 못하면 null</summary>
    public static T? Read<T>(string path) where T : class
    {
        try
        {
            var value = JsonSerializer.Deserialize<T>(File.ReadAllText(path)) ?? throw new JsonException("내용이 비어 있음");
            Unread.Remove(path);
            return value;
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { Unread.Remove(path); return null; }
        catch (JsonException) { if (!SetAside(path)) Unread.Add(path); return null; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Unread.Add(path); return null; }
    }

    /// <summary>실패하면 false — 예전 파일은 그대로다</summary>
    public static bool Write(string path, string text)
    {
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            using (var s = new FileStream(temp, FileMode.CreateNew, FileAccess.Write))
            {
                s.Write(Encoding.UTF8.GetBytes(text));
                s.Flush(flushToDisk: true);
            }
            if (Unread.Contains(path) && File.Exists(path) && !SetAside(path)) return false;
            File.Move(temp, path, true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
        finally { try { File.Delete(temp); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { } }
    }

    private static bool SetAside(string path)
    {
        try
        {
            string kept = path + ".broken-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
            File.Move(path, kept);
            Unread.Remove(path);
            Kept.Add(Path.GetFileName(kept));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>지난번 확인 뒤에 새로 옮겨 둔 파일 이름들(사용자에게 한 번 알린다)</summary>
    public static IReadOnlyList<string> TakeKept()
    {
        var names = Kept.ToArray();
        Kept.Clear();
        return names;
    }

    /// <summary>사용자가 «기록 지우기»를 눌렀을 때: 옮겨 둔 파일에 남은 같은 기록도 지운다</summary>
    public static void DeleteKept(string path)
    {
        try
        {
            foreach (string f in Directory.GetFiles(Path.GetDirectoryName(path)!, Path.GetFileName(path) + ".broken-*")) File.Delete(f);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
