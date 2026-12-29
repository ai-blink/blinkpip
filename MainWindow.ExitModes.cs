namespace blinkpip;

// 클릭 투과·배경화면에서 나오는 길: 단축키(Ctrl+Alt+C, B) 말고도 화면의 «끄기» 단추 한 번 클릭과 앱 다시 실행으로 나올 수 있다.
public partial class MainWindow
{
    private ExitOverlay? _exitOverlay;
    private bool _exitOverlayVisible;
    private int _exitX, _exitY;

    /// <summary>두 모드를 모두 끈다(클릭 투과만 끄면 PIP 는 남는다)</summary>
    private void LeaveUntouchableModes()
    {
        if (_isWallpaperMode) ExitWallpaper();
        if (_isClickThrough) SetClickThroughMode(false);
    }

    // 모드가 바뀔 때마다 부른다. 단추 자리는 켜는 순간에 정하고 옮기지 않는다 — 커서를 피해 움직이는 PIP 를 따라가면 누를 수 없다
    private void UpdateExitOverlay()
    {
        string? label = _closing ? null : ExitOverlay.LabelFor(_isClickThrough, _isWallpaperMode);
        if (label == null)
        {
            if (_exitOverlayVisible) { _exitOverlay!.Hide(); _exitOverlayVisible = false; }
            return;
        }
        if (_exitOverlay == null)
        {
            _exitOverlay = new ExitOverlay();
            _exitOverlay.ExitClicked += LeaveUntouchableModes;
        }
        _exitOverlay.SetLabel(label);

        double s = Scale;
        int w = (int)(ExitOverlay.ButtonWidth * s), h = (int)(ExitOverlay.ButtonHeight * s);
        var wa = System.Windows.Forms.Screen.FromHandle(_hwnd).WorkingArea;
        if (_isWallpaperMode) (_exitX, _exitY) = (wa.Left + SnapMarginPx, wa.Bottom - h - SnapMarginPx);
        else
        {
            NativeMethods.GetWindowRect(_hwnd, out var r);
            if (_stripVisible && _subStrip != null && NativeMethods.GetWindowRect(_subStrip.Hwnd, out var strip))
            {
                r.Top = Math.Min(r.Top, strip.Top);
                r.Bottom = Math.Max(r.Bottom, strip.Bottom);
            }
            (_exitX, _exitY) = ExitOverlay.PlaceNear(r, wa, w, h, (int)(4 * s));
        }
        if (!_exitOverlayVisible) { _exitOverlay.Show(); _exitOverlayVisible = true; }
        KeepExitOverlayOnTop();
    }

    // 150ms 타이머: PIP·자막 줄이 위로 올라오거나 모니터 구성이 바뀌어도 단추가 가려지거나 화면 밖에 남지 않게
    private void KeepExitOverlayOnTop()
    {
        if (!_exitOverlayVisible || _exitOverlay == null) return;
        double s = Scale;
        int w = (int)(ExitOverlay.ButtonWidth * s), h = (int)(ExitOverlay.ButtonHeight * s);
        var wa = System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point(_exitX, _exitY)).WorkingArea;
        (_exitX, _exitY) = ExitOverlay.Clamp(_exitX, _exitY, wa, w, h);
        NativeMethods.SetWindowPos(_exitOverlay.Hwnd, NativeMethods.HWND_TOPMOST, _exitX, _exitY, w, h, NativeMethods.SWP_NOACTIVATE);
    }
}
