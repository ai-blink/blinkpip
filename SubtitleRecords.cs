using System.IO;

namespace blinkpip;

/// <summary>
/// 자막 읽기 진단 기록: 읽은 소리와 글자(tts-clips), 줄마다의 기록(tts-log.txt). 자막이 빠지거나 끊기는 원인을 찾는 용도다.
/// 본 영상의 자막이 그대로 남으므로 기본은 끔이고, 설정에서 켠 동안에만 남긴다.
/// </summary>
internal static class SubtitleRecords
{
    private const int KeepClips = 30;
    private static readonly string RunTag = DateTime.Now.ToString("HHmmss");
    private static readonly object Gate = new();
    private static string ClipDir => AppPaths.DataFile("tts-clips");
    private static string LogFile => AppPaths.DataFile("tts-log.txt");

    public static bool Enabled { get; set; } // 설정 SubTtsRecord

    /// <summary>512KB 를 넘으면 새로 시작한다</summary>
    public static void Log(string msg)
    {
        if (!Enabled) return;
        try
        {
            lock (Gate)
            {
                if (File.Exists(LogFile) && new FileInfo(LogFile).Length > 512 * 1024) File.Delete(LogFile);
                File.AppendAllText(LogFile, DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + Environment.NewLine);
            }
        }
        catch (Exception) { /* 기록 실패는 무시 */ }
    }

    /// <summary>파일 이름 = 앱 시작 시각_줄 번호, 옆 .txt 에 글자. 가장 최근 KeepClips 개만 둔다</summary>
    public static void KeepClip(int id, string text, byte[] wav)
    {
        if (!Enabled) return;
        try
        {
            lock (Gate)
            {
                Directory.CreateDirectory(ClipDir);
                string b = Path.Combine(ClipDir, $"{RunTag}_{id:0000}");
                File.WriteAllBytes(b + ".wav", wav);
                File.WriteAllText(b + ".txt", DateTime.Now.ToString("HH:mm:ss.fff") + " " + text);
                foreach (var old in new DirectoryInfo(ClipDir).GetFiles("*.wav").OrderByDescending(f => f.LastWriteTimeUtc).Skip(KeepClips))
                {
                    old.Delete();
                    File.Delete(Path.ChangeExtension(old.FullName, ".txt"));
                }
            }
        }
        catch (Exception) { /* 진단용이라 실패해도 읽기는 계속 */ }
    }

    private static List<string> Files()
    {
        var files = Directory.Exists(ClipDir)
            ? Directory.GetFiles(ClipDir).Where(f => Path.GetExtension(f).ToLowerInvariant() is ".wav" or ".txt").ToList()
            : new List<string>();
        if (File.Exists(LogFile)) files.Add(LogFile);
        return files;
    }

    /// <summary>설정 창에 보일 «지금 남아 있는 기록»</summary>
    public static string Describe()
    {
        try
        {
            var files = Files();
            if (files.Count == 0) return "남아 있는 기록이 없습니다.";
            int clips = files.Count(f => f.EndsWith(".wav", StringComparison.OrdinalIgnoreCase));
            return $"남아 있는 기록: 소리 {clips}개, 글 기록 {files.Count - clips}개";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return "남아 있는 기록을 확인하지 못했습니다."; }
    }

    /// <summary>쌓인 기록을 모두 지운다. 지우지 못한 파일이 있으면 false</summary>
    public static bool Clear()
    {
        lock (Gate)
        {
            bool all = true;
            try
            {
                foreach (string f in Files())
                    try { File.Delete(f); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { all = false; }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { all = false; }
            return all;
        }
    }
}
