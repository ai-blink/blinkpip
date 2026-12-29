using static blinkpip.Tests.Program;

namespace blinkpip.Tests;

internal static class ResumeTests
{
    private static ResumeTracker At(double pos, double dur, bool seeking = false)
    {
        var t = new ResumeTracker();
        t.Begin("a", seeking);
        t.Sample("a", pos, dur);
        return t;
    }

    public static void Run()
    {
        Test("이어 보기: 가운데는 저장, 처음과 끝 근처는 지움", () =>
        {
            Equal(ResumeAction.Save, At(60, 600).Decide());
            Equal(ResumeAction.Remove, At(2, 600).Decide());
            Equal(ResumeAction.Remove, At(595, 600).Decide());
        });
        Test("이어 보기: 다음 영상의 위치로 앞 영상 기록을 바꾸지 않는다", () =>
        {
            var t = At(300, 600);
            t.Sample("b", 0, 1200); // 목록 다음 항목이 이미 시작됐다
            Equal(300.0, t.Position);
            Equal(ResumeAction.Save, t.Decide());
        });
        Test("이어 보기: 정지돼 위치를 못 읽어도 마지막 위치를 쓴다", () =>
        {
            var t = At(300, 600);
            t.Sample(null, null, null);
            Equal(ResumeAction.Save, t.Decide());
        });
        Test("이어 보기: 여는 중이거나 저장 위치로 옮기는 중에는 기록을 지우지 않는다", () =>
        {
            var opening = new ResumeTracker();
            opening.Begin("a", seeking: false);
            Equal(ResumeAction.Keep, opening.Decide(), "길이를 모름");
            var t = At(0, 600, seeking: true);
            Equal(ResumeAction.Keep, t.Decide(), "옮기는 중");
            t.Sample("a", 200, 600);
            t.Sample("a", 0, 600); // 도착한 뒤 사용자가 정지로 처음에 돌아갔다
            Equal(ResumeAction.Remove, t.Decide(), "처음으로");
        });
        Test("이어 보기: 5초마다, 움직였을 때만 저장한다", () =>
        {
            var now = new DateTime(2026, 1, 1);
            var t = At(60, 600);
            Equal(true, t.IsDue(now)); 
            t.Sample("a", 63, 600);
            Equal(false, t.IsDue(now.AddSeconds(3)), "3초");
            t.Sample("a", 65, 600);
            Equal(true, t.IsDue(now.AddSeconds(5)), "5초");
            Equal(false, t.IsDue(now.AddSeconds(60)), "일시정지");
        });
        Test("이어 보기: 끝난 뒤에는 저장하지 않는다", () => { var t = At(60, 600); t.End(); Equal(ResumeAction.Keep, t.Decide()); });
    }
}
