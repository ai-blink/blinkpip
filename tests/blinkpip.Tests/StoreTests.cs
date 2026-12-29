using System.IO;
using static blinkpip.Tests.Program;

namespace blinkpip.Tests;

internal static class StoreTests
{
    private static string P(string name) => AppPaths.DataFile(name);
    private static string[] Broken(string name) => Directory.GetFiles(Dir, name + ".broken-*");

    public static void Run()
    {
        Test("시험은 임시 폴더만 쓴다", () => True(P("settings.json").StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase), P("")));

        Test("파일이 없으면 기본값이고 보관 알림도 없다", () =>
        {
            Equal(100, AppSettings.Load().DefaultVolume);
            Equal(Bookmark.Defaults().Count, BookmarkStore.Load().Count);
            Equal(0, RecentStore.Load().Count);
            Equal(0, SafeFile.TakeKept().Count);
        });

        Test("0.7.1 설정 파일을 그대로 읽는다(새 항목은 기본값)", () =>
        {
            File.WriteAllText(P("settings.json"), """{"DefaultVolume":37,"SubTts":true,"Theme":"A","PipWidth":640}""");
            var s = AppSettings.Load();
            Equal(37, s.DefaultVolume); Equal(true, s.SubTts); Equal("A", s.Theme); Equal(640, s.PipWidth);
            Equal(false, s.SubTtsRecord); Equal(true, s.SponsorBlock);
        });

        Test("0.7.1 북마크·최근·이어 보기 파일을 그대로 읽는다", () =>
        {
            File.WriteAllText(P("bookmarks.json"), """[{"Name":"가","Url":"https://example.test/","Mark":"G","Hex":"#112233"}]""");
            File.WriteAllText(P("recent.json"), """["C:\\a.mp4"]""");
            File.WriteAllText(P("resume.json"), """[{"Path":"C:\\a.mp4","Pos":61.5}]""");
            Equal("가", BookmarkStore.Load().Single().Name);
            Equal(@"C:\a.mp4", RecentStore.Load().Single());
            Equal<double?>(61.5, ResumeStore.Get(@"c:\A.mp4"));
        });

        Test("저장하면 다시 읽히고 임시 파일이 남지 않는다", () =>
        {
            var s = new AppSettings { DefaultVolume = 12, SubTtsRecord = true, SponsorBlock = false };
            s.Save();
            BookmarkStore.Save(new[] { new Bookmark("나", "https://example.test/", "N", "#445566") });
            RecentStore.Add(@"C:\b.mp4");
            ResumeStore.Set(@"C:\b.mp4", 42);
            ResumeStore.ForgetCacheForTests();
            var back = AppSettings.Load();
            Equal(12, back.DefaultVolume); Equal(true, back.SubTtsRecord); Equal(false, back.SponsorBlock);
            Equal("나", BookmarkStore.Load().Single().Name);
            Equal(@"C:\b.mp4", RecentStore.Load().Single());
            Equal<double?>(42, ResumeStore.Get(@"C:\b.mp4"));
            Equal(0, Directory.GetFiles(Dir, "*.tmp").Length, "임시 파일");
        });

        foreach (string content in new[] { "", "{\"DefaultVolume\":", "null" })
            Test("깨진 설정을 보관하고 기본값으로 시작한다: «" + content + "»", () =>
            {
                File.WriteAllText(P("settings.json"), content);
                AppSettings.Load().Save();
                Equal(1, Broken("settings.json").Length, "보관 파일");
                Equal(content, File.ReadAllText(Broken("settings.json")[0]));
                Equal(1, SafeFile.TakeKept().Count, "알림");
                AppSettings.Load();
                Equal(1, Broken("settings.json").Length, "두 번째 보관은 없어야 함");
            });

        Test("깨진 북마크·최근·이어 보기를 덮어쓰지 않고 보관한다", () =>
        {
            foreach (string f in new[] { "bookmarks.json", "recent.json", "resume.json" }) File.WriteAllText(P(f), "[{\"Name\":\"소중한 것");
            BookmarkStore.Save(BookmarkStore.Load());
            RecentStore.Add(@"C:\c.mp4");
            ResumeStore.Set(@"C:\c.mp4", 30);
            foreach (string f in new[] { "bookmarks.json", "recent.json", "resume.json" })
                Equal("[{\"Name\":\"소중한 것", File.ReadAllText(Broken(f).Single()), f);
            Equal(@"C:\c.mp4", RecentStore.Load().Single());
        });

        Test("잠겨서 못 읽은 파일은 다음 저장 때 덮어쓰지 않고 보관한다", () =>
        {
            BookmarkStore.Save(new[] { new Bookmark("잠김", "https://example.test/", "L", "#445566") });
            string before = File.ReadAllText(P("bookmarks.json"));
            using (new FileStream(P("bookmarks.json"), FileMode.Open, FileAccess.Read, FileShare.None))
            {
                Equal(Bookmark.Defaults().Count, BookmarkStore.Load().Count);
                BookmarkStore.Save(Bookmark.Defaults()); // 아직 잠겨 있다 — 저장을 포기해야 한다
            }
            Equal(before, File.ReadAllText(P("bookmarks.json")), "잠긴 동안");
            BookmarkStore.Save(Bookmark.Defaults());
            Equal(before, File.ReadAllText(Broken("bookmarks.json").Single()), "보관본");
            Equal(Bookmark.Defaults().Count, BookmarkStore.Load().Count);
        });

        Test("바꿔 넣지 못하면 예전 파일이 그대로다", () =>
        {
            new AppSettings { DefaultVolume = 21 }.Save();
            using (new FileStream(P("settings.json"), FileMode.Open, FileAccess.Read, FileShare.Read))
                new AppSettings { DefaultVolume = 99 }.Save();
            Equal(21, AppSettings.Load().DefaultVolume);
            Equal(0, Directory.GetFiles(Dir, "*.tmp").Length, "임시 파일");
        });

        Test("기록 지우기는 보관본에 남은 같은 기록도 지운다", () =>
        {
            File.WriteAllText(P("resume.json"), "깨짐"); File.WriteAllText(P("recent.json"), "깨짐"); File.WriteAllText(P("bookmarks.json"), "깨짐");
            ResumeStore.Get("x"); RecentStore.Load(); BookmarkStore.Load();
            ResumeStore.Clear(); RecentStore.Clear();
            Equal(0, Broken("resume.json").Length + Broken("recent.json").Length);
            Equal(1, Broken("bookmarks.json").Length, "북마크 보관본은 남는다");
        });
    }
}
