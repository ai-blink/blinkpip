using System.Windows;
using System.Windows.Automation;
using System.Windows.Interop;
using System.Windows.Media;
using Button = System.Windows.Controls.Button;

namespace blinkpip;

/// <summary>
/// 클릭 투과·배경화면 중에 떠 있는 «끄기» 단추. 두 모드에서는 본 창이 마우스를 받지 않으므로 한 번 클릭으로 나올 자리를 따로 둔다.
/// LockOverlay 처럼 활성화되지 않는 별도 최상위 창이다. 배경화면 중에는 본 창이 바탕화면의 자식이 되므로 Owner 를 두지 않고 MainWindow 가 닫는다.
/// </summary>
internal sealed class ExitOverlay : Window
{
    public const int ButtonWidth = 184, ButtonHeight = 48;

    internal Button ExitButton { get; }
    public event Action? ExitClicked;

    public ExitOverlay()
    {
        Title = "blinkpip";
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = System.Windows.Media.Brushes.Transparent;
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        ResizeMode = ResizeMode.NoResize;
        Focusable = false;
        Width = ButtonWidth;
        Height = ButtonHeight;

        ExitButton = new Button { FontSize = 15, MinHeight = ButtonHeight, Focusable = false, Opacity = 0.75 };
        ExitButton.Click += (_, _) => ExitClicked?.Invoke();
        ExitButton.MouseEnter += (_, _) => ExitButton.Opacity = 1;
        ExitButton.MouseLeave += (_, _) => ExitButton.Opacity = 0.75;
        AutomationProperties.SetAutomationId(ExitButton, "ExitMode");
        Content = ExitButton;

        SourceInitialized += (_, _) =>
        {
            int ex = NativeMethods.GetWindowLong(Hwnd, NativeMethods.GWL_EXSTYLE);
            NativeMethods.SetWindowLong(Hwnd, NativeMethods.GWL_EXSTYLE, ex | NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOOLWINDOW);
        };
    }

    public IntPtr Hwnd => new WindowInteropHelper(this).Handle;

    public void SetLabel(string label)
    {
        ExitButton.Content = "✕  " + label;
        AutomationProperties.SetName(ExitButton, label);
    }

    /// <summary>지금 모드에서 보일 단추 글자. null 이면 단추가 필요 없다</summary>
    public static string? LabelFor(bool clickThrough, bool wallpaper) =>
        wallpaper ? "배경화면 끝내기" : clickThrough ? "클릭 투과 끄기" : null;

    /// <summary>클릭 투과: 영상(과 아래 자막 줄)을 가리지 않게 바로 위 → 아래 → 안쪽 위 순서로 둔다(모두 픽셀)</summary>
    public static (int X, int Y) PlaceNear(NativeMethods.RECT r, System.Drawing.Rectangle wa, int w, int h, int gap)
    {
        int y = r.Top - gap - h >= wa.Top ? r.Top - gap - h
              : r.Bottom + gap + h <= wa.Bottom ? r.Bottom + gap
              : r.Top + gap;
        return Clamp(r.Left, y, wa, w, h);
    }

    public static (int X, int Y) Clamp(int x, int y, System.Drawing.Rectangle wa, int w, int h) =>
        (Math.Clamp(x, wa.Left, Math.Max(wa.Left, wa.Right - w)), Math.Clamp(y, wa.Top, Math.Max(wa.Top, wa.Bottom - h)));
}
