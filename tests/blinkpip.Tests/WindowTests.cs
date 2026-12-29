using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows;
using System.Windows.Interop;
using static blinkpip.Tests.Program;
using Button = System.Windows.Controls.Button;
using ButtonBase = System.Windows.Controls.Primitives.ButtonBase;
using CheckBox = System.Windows.Controls.CheckBox;

namespace blinkpip.Tests;

// 창 객체만 만들고 Show 하지 않는다(HWND 없음 — Win32 창 함수는 모두 실패하고 끝난다). 상태 전환과 설정 창의 새 항목만 본다.
internal static class WindowTests
{
    private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private static object? Get(object o, string field) => o.GetType().GetField(field, Any)!.GetValue(o);
    private static void Set(object o, string field, object? v) => o.GetType().GetField(field, Any)!.SetValue(o, v);
    private static void Call(object o, string method, params object[] args) => o.GetType().GetMethod(method, Any)!.Invoke(o, args);
    private static void NoHwnd(Window w) => Equal(IntPtr.Zero, new WindowInteropHelper(w).Handle, "HWND");

    // Application 은 만들어질 때 시작 절차(OnStartup: 저장 폴더 옮기기·창 띄우기)를 디스패처에 예약한다.
    // 시험 도중 디스패처가 한 번이라도 돌면 진짜 앱이 사용자 화면에 뜨므로 예약을 바로 취소한다.
    private static App NewAppWithoutStartup()
    {
        var hooks = System.Windows.Threading.Dispatcher.CurrentDispatcher.Hooks;
        int aborted = 0;
        void Abort(object? _, System.Windows.Threading.DispatcherHookEventArgs e) { if (e.Operation!.Abort()) aborted++; }
        hooks.OperationPosted += Abort;
        try
        {
            var app = new App();
            if (aborted == 0) throw new InvalidOperationException("앱 시작 예약을 취소하지 못했습니다. 창이 뜰 수 있어 시험을 멈춥니다.");
            return app;
        }
        finally { hooks.OperationPosted -= Abort; }
    }

    public static void Run()
    {
        var app = NewAppWithoutStartup();
        app.InitializeComponent();
        var main = new MainWindow();

        Test("전체 화면에서 PIP 로 가면 전체 화면 상태가 끝난다", () =>
        {
            Call(main, "EnterFullscreen");
            Equal(true, (bool)Get(main, "_isFullscreen")!, "준비");
            Call(main, "EnterPip");
            Equal(true, (bool)Get(main, "_isPipMode")!);
            Equal(false, (bool)Get(main, "_isFullscreen")!, "_isFullscreen");
            Equal(false, ((System.Windows.Threading.DispatcherTimer)Get(main, "_fsTimer")!).IsEnabled, "전체 화면 타이머");
            Equal(Visibility.Collapsed, ((UIElement)Get(main, "ControlRow")!).Visibility, "PIP 의 재생 줄");
            Call(main, "ExitPip");
            Equal(Visibility.Visible, ((UIElement)Get(main, "TopBar")!).Visibility, "PIP 뒤 위쪽 줄");
            Equal(false, main.Topmost, "항상 위");
            NoHwnd(main);
        });

        Test("앱을 다시 실행하면 클릭 투과가 꺼지고 PIP 는 남는다", () =>
        {
            Call(main, "EnterPip");
            Set(main, "_isClickThrough", true);
            Call(main, "BringToFront");
            Equal(false, (bool)Get(main, "_isClickThrough")!);
            Equal(true, (bool)Get(main, "_isPipMode")!);
            Call(main, "ExitPip");
            NoHwnd(main);
        });

        Test("앱을 다시 실행하면 배경화면이 끝난다", () =>
        {
            Set(main, "_isWallpaperMode", true);
            Call(main, "BringToFront");
            Equal(false, (bool)Get(main, "_isWallpaperMode")!);
            NoHwnd(main);
        });

        Test("거절된 요청은 클릭 투과를 끄지 않고 안내만 한다", () =>
        {
            Set(main, "_isClickThrough", true);
            Call(main, "ShowRejectedRequest");
            Equal(true, (bool)Get(main, "_isClickThrough")!);
            Equal(App.RejectedMessage, ((System.Windows.Controls.TextBlock)Get(main, "StatusText")!).Text);
            Set(main, "_isClickThrough", false);
        });

        Test("끄기 단추: 두 모드에서만, 44 이상, 한 번 클릭", () =>
        {
            Equal(null, ExitOverlay.LabelFor(false, false));
            True(ExitOverlay.LabelFor(true, false) != null && ExitOverlay.LabelFor(false, true) != null, "글자");
            True(ExitOverlay.ButtonHeight >= 44 && ExitOverlay.ButtonWidth >= 44, "크기");
            var o = new ExitOverlay();
            int clicks = 0;
            o.ExitClicked += () => clicks++;
            o.ExitButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            Equal(1, clicks);
            NoHwnd(o);
        });

        Test("끄기 단추는 늘 화면 안에 있고 PIP 와 겹치지 않는다(자리가 있을 때)", () =>
        {
            var wa = new System.Drawing.Rectangle(-1920, 0, 1920, 1040); // 왼쪽 모니터
            NativeMethods.RECT R(int l, int t, int r, int b) => new() { Left = l, Top = t, Right = r, Bottom = b };
            Equal((-500, 696), ExitOverlay.PlaceNear(R(-500, 748, -20, 1018), wa, 184, 48, 4), "위");
            Equal((-1900, 294), ExitOverlay.PlaceNear(R(-1900, 20, -1420, 290), wa, 184, 48, 4), "아래");
            Equal((-1920, 4), ExitOverlay.PlaceNear(R(-1920, 0, 0, 1040), wa, 184, 48, 4), "안쪽");
            Equal((-184, 696), ExitOverlay.PlaceNear(R(-50, 748, 400, 1018), wa, 184, 48, 4), "오른쪽 끝");
        });

        Test("설정 창: 새 스위치와 지우기 단추", () =>
        {
            var s = new AppSettings();
            var changed = new List<string>();
            var win = new SettingsWindow(s, new ObservableCollection<Bookmark>(), () => new());
            win.SettingChanged += changed.Add;
            var sponsor = (CheckBox)win.FindName("SponsorBlockToggle");
            var record = (CheckBox)win.FindName("SubTtsRecordToggle");
            var clear = (Button)win.FindName("SubTtsRecordClear");
            Equal<bool?>(true, sponsor.IsChecked); Equal<bool?>(false, record.IsChecked);
            sponsor.IsChecked = false; record.IsChecked = true;
            Equal(false, s.SponsorBlock); Equal(true, s.SubTtsRecord);
            Equal("SponsorBlock,SubTtsRecord", string.Join(",", changed));
            Equal(false, AppSettings.Load().SponsorBlock, "저장");
            foreach (FrameworkElement e in new FrameworkElement[] { sponsor, record, clear })
            {
                e.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
                True(e.DesiredSize.Height >= 44 && e.DesiredSize.Width >= 44, $"{e.Name} 크기 {e.DesiredSize}");
            }
            SubtitleRecords.Enabled = true; SubtitleRecords.Log("자막"); SubtitleRecords.Enabled = false;
            clear.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            Equal("남아 있는 기록이 없습니다.", SubtitleRecords.Describe());
            NoHwnd(win);
        });

        AccessibilityTests.Run(main);

        Test("시험 중 화면에 뜬 창이 없다", () =>
        {
            foreach (Window w in app.Windows) { NoHwnd(w); Equal(false, w.IsVisible, w.GetType().Name); }
        });
    }
}
