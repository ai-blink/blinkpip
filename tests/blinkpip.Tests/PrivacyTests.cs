using System.IO;
using System.Security.Cryptography;
using static blinkpip.Tests.Program;

namespace blinkpip.Tests;

internal static class PrivacyTests
{
    public static void Run()
    {
        string clips = AppPaths.DataFile("tts-clips"), log = AppPaths.DataFile("tts-log.txt");

        Test("자막 읽기 기록은 기본으로 남지 않는다", () =>
        {
            Equal(false, new AppSettings().SubTtsRecord);
            SubtitleRecords.Enabled = new AppSettings().SubTtsRecord;
            SubtitleRecords.Log("비밀 자막");
            SubtitleRecords.KeepClip(1, "비밀 자막", new byte[] { 1 });
            Equal(false, File.Exists(log)); Equal(false, Directory.Exists(clips));
        });

        Test("켜면 남고, 끄면 예전 기록은 그대로 두며, 지우기를 눌러야 지워진다", () =>
        {
            SubtitleRecords.Enabled = true;
            SubtitleRecords.Log("자막");
            for (int i = 0; i < 33; i++) SubtitleRecords.KeepClip(i, "자막", new byte[] { 1 });
            SubtitleRecords.Enabled = false;
            Equal(30, Directory.GetFiles(clips, "*.wav").Length);
            Equal("남아 있는 기록: 소리 30개, 글 기록 31개", SubtitleRecords.Describe());
            string other = Path.Combine(clips, "내 메모.docx");
            File.WriteAllText(other, "x");
            Equal(true, SubtitleRecords.Clear());
            Equal(false, File.Exists(log));
            Equal(other, Directory.GetFiles(clips).Single(), "기록이 아닌 파일은 지우지 않는다");
            Equal("남아 있는 기록이 없습니다.", SubtitleRecords.Describe());
        });

        Test("광고 건너뛰기는 건너뛴 기록을 보내지 않는다", () =>
        {
            var lines = MpvPlayer.SponsorBlockConf(@"C:\Python314\python.exe").Split('\n');
            True(lines.Contains("report_views=no"), "report_views");
            True(lines.Contains("auto_upvote=no"), "auto_upvote");
            True(lines.Contains(@"python_path=C:\Python314\python.exe"), "python_path");
        });

        Test("광고 구간 조회는 영상 번호 대신 지문 앞 4자리만 보낸다(스크립트 기본값 확인)", () =>
        {
            string lua = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "scripts", "sponsorblock.lua"));
            True(lua.Contains("sha256_length = 4,"), "sha256_length");
            True(lua.Contains("server_address = \"https://sponsor.ajay.app\""), "server_address");
            // 막아야 할 «보내는 키»가 스크립트에 새로 생기면 여기서 걸린다
            var keys = System.Text.RegularExpressions.Regex.Matches(lua, "mp\\.add_key_binding\\(\"([^\"]+)\"").Select(m => m.Groups[1].Value);
            Equal(string.Join(",", keys), string.Join(",", MpvPlayer.SponsorBlockSendKeys));
        });

        Test("목소리 모델: 지문이 맞으면 통과, 바뀌었으면 지우고 거절한다", () =>
        {
            Equal(64, SubtitleSpeaker.ModelSha256.Length);
            string file = AppPaths.DataFile("model.part");
            File.WriteAllText(file, "모델");
            string sha = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant();
            SubtitleSpeaker.RequireSha256Async(file, sha).GetAwaiter().GetResult();
            Equal(true, File.Exists(file));
            File.AppendAllText(file, "!");
            try { SubtitleSpeaker.RequireSha256Async(file, sha).GetAwaiter().GetResult(); throw new Exception("바뀐 파일이 통과함"); }
            catch (IOException) { }
            Equal(false, File.Exists(file));
        });
    }
}
