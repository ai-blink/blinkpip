using System.Drawing;
using static blinkpip.Tests.Program;

namespace blinkpip.Tests;

// 창 자리 계산만 본다(창·모니터 없음). 좌표는 픽셀.
internal static class PlacementTests
{
    private static readonly Rectangle Small = new(0, 0, 1024, 720);        // 1024×768, 작업 표시줄 48
    private static readonly Rectangle Full = new(0, 0, 1920, 1032);
    private static readonly Rectangle Left = new(-1920, -200, 1920, 1032); // 왼쪽 위 모니터(음수 좌표)

    private static void Fit(string expected, (int X, int Y, int W, int H) r, params Rectangle[] areas)
    {
        var f = WindowPlacement.Fit(new NativeMethods.RECT { Left = r.X, Top = r.Y, Right = r.X + r.W, Bottom = r.Y + r.H }, areas);
        Equal(expected, $"{f.Left},{f.Top},{f.Right - f.Left},{f.Bottom - f.Top}");
    }

    public static void Run()
    {
        Test("창 자리: 1024×768 에서 첫 창이 화면 안에 들어온다", () => Fit("64,120,960,600", (130, 130, 960, 600), Small));

        Test("창 자리: 이미 화면 안이면 그대로", () =>
        {
            Fit("130,130,960,600", (130, 130, 960, 600), Full);
            Fit("960,432,960,600", (960, 432, 960, 600), Full); // 가장자리에 딱 붙은 창
            Fit("-1500,-150,960,600", (-1500, -150, 960, 600), Full, Left);
        });

        Test("창 자리: 배율이 커서 작업 영역보다 크면 줄인다", () => Fit("0,0,1024,720", (130, 130, 1440, 900), Small));

        Test("창 자리: 음수 좌표 모니터에 걸친 창은 많이 보이는 쪽으로", () =>
        {
            Fit("-1920,-200,960,600", (-2000, -300, 960, 600), Full, Left);
            Fit("-960,232,960,600", (-900, 500, 960, 600), Full, Left); // 아래로 나감
        });

        Test("창 자리: 두 모니터에 걸쳐 다 보이는 창은 그대로", () =>
        {
            Fit("-400,50,960,600", (-400, 50, 960, 600), Full, Left);
            Fit("1500,100,960,600", (1500, 100, 960, 600), Full, new Rectangle(1920, 0, 2560, 1392));
        });

        Test("창 자리: 사라진 모니터의 창은 가장 가까운 모니터로", () =>
        {
            Fit("960,100,960,600", (2500, 100, 960, 600), Full);
            Fit("0,100,960,600", (-1500, 100, 960, 600), Full);
            Fit("-1920,-200,960,600", (-4000, -900, 960, 600), Full, Left);
        });

        Test("창 자리: 크기를 모르거나 모니터가 없으면 손대지 않는다", () =>
        {
            Fit("0,0,0,0", (0, 0, 0, 0), Full);
            Fit("130,130,960,600", (130, 130, 960, 600));
        });
    }
}
