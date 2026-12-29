using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace blinkpip;

/// <summary>창 자리를 모니터 작업 영역(작업 표시줄을 뺀 곳) 안으로 맞춘다. 모두 픽셀이며 왼쪽·위쪽 모니터의 음수 좌표도 그대로 쓴다</summary>
internal static class WindowPlacement
{
    /// <summary>지금 연결된 모니터들의 작업 영역 안으로 맞춘 자리</summary>
    public static NativeMethods.RECT Fit(NativeMethods.RECT r) =>
        Fit(r, System.Windows.Forms.Screen.AllScreens.Select(s => s.WorkingArea).ToArray());

    /// <summary>이미 다 보이면(두 모니터에 걸친 경우 포함) 그대로 둔다. 아니면 가장 많이 겹치는 모니터로,
    /// 겹치는 곳이 없으면(모니터가 사라짐) 가장 가까운 모니터로 옮기고, 작업 영역보다 크면 그만큼 줄인다</summary>
    public static NativeMethods.RECT Fit(NativeMethods.RECT r, IReadOnlyList<Rectangle> workAreas)
    {
        var win = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
        if (win.Width <= 0 || win.Height <= 0 || workAreas.Count == 0) return r;
        long Visible(Rectangle wa) { var i = Rectangle.Intersect(win, wa); return (long)i.Width * i.Height; }
        if (workAreas.Sum(Visible) == (long)win.Width * win.Height) return r;

        static long Gap(int from, int to, int lo, int hi) => Math.Max(0, Math.Max(lo - to, from - hi));
        long Distance(Rectangle wa)
        {
            long dx = Gap(win.Left, win.Right, wa.Left, wa.Right), dy = Gap(win.Top, win.Bottom, wa.Top, wa.Bottom);
            return dx * dx + dy * dy;
        }
        var area = workAreas.OrderByDescending(Visible).ThenBy(Distance).First();
        int w = Math.Min(win.Width, area.Width), h = Math.Min(win.Height, area.Height);
        var (x, y) = ExitOverlay.Clamp(win.Left, win.Top, area, w, h);
        return new NativeMethods.RECT { Left = x, Top = y, Right = x + w, Bottom = y + h };
    }
}
