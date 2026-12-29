using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;
using static blinkpip.Tests.Program;
using Button = System.Windows.Controls.Button;
using ButtonBase = System.Windows.Controls.Primitives.ButtonBase;
using ListBox = System.Windows.Controls.ListBox;
using Size = System.Windows.Size;

namespace blinkpip.Tests;

// 단추 이름과 누르는 크기. WindowTests 가 만든 App 의 공통 모양을 쓰고, 창은 띄우지 않는다.
internal static class AccessibilityTests
{
    public static void Run(MainWindow main)
    {
        Test("모든 단추에 화면 읽기가 읽을 이름이 있다", () =>
        {
            var bookmark = new Bookmark("유튜브", "https://www.youtube.com", "▶", "#FF0000");
            var settings = new SettingsWindow(new AppSettings(), new ObservableCollection<Bookmark>(), () => new());
            settings.ConfigureShortcuts(ShortcutStore.LoadDefault());
            var roots = new (string Name, DependencyObject Root)[]
            {
                ("본 창", main),
                ("북마크 칩", Row((ItemsControl)main.FindName("BookmarkBar"), bookmark)),
                ("재생 목록 줄", Row((ListBox)main.FindName("ListItems"), new MainWindow.PlaylistRow(0, "영상", true))),
                ("설정", settings),
                ("설정 북마크 줄", Row((ItemsControl)settings.FindName("BookmarkList"), bookmark)),
                ("알림", Toast()),
                ("PIP 컨트롤", new PipControls()),
                ("PIP 단추 줄", new LockOverlay()),
                ("화면 자르기", new CropWindow(CropStore.LoadDefault(), CropValues.Full, _ => true)),
                ("자막 연습", new SubtitlePracticeWindow(new SubtitlePracticeSettings())),
                ("리모컨", new RemoteWindow(new[] { "", "", "", "", "", "" }, new[] { "", "", "", "" }, _ => new DrawingImage(), _ => null, true, false)),
            };
            var missing = new List<string>();
            foreach (var (name, root) in roots)
            {
                var buttons = Buttons(root).ToList();
                True(buttons.Count > 0, name + ": 단추를 찾지 못함");
                missing.AddRange(buttons.Where(b => !Readable(NameOf(b))).Select(b => $"{name}/{(b.Name.Length > 0 ? b.Name : b.ToolTip ?? b.Content ?? b.Command?.ToString())}"));
            }
            True(missing.Count == 0, $"이름 없는 단추 {missing.Count}개: {string.Join(", ", missing)}");
        });

        Test("알림 닫기: 누르는 자리 44 이상, 보이는 그림은 작게, 한 번 클릭", () =>
        {
            var toast = Toast();
            var close = Buttons(toast).Single(b => NameOf(b) == "닫기");
            var root = (FrameworkElement)toast.Content;
            root.Measure(new Size(toast.Width, double.PositiveInfinity));
            root.Arrange(new Rect(0, 0, toast.Width, root.DesiredSize.Height));
            True(close.ActualWidth >= 44 && close.ActualHeight >= 44, $"크기 {close.ActualWidth}×{close.ActualHeight}");
            // 네 귀퉁이와 가운데 모두 실제로 단추가 눌려야 한다(다른 요소에 가리거나 투명해서 새지 않게)
            foreach (var p in new[] { new System.Windows.Point(1, 1), new(43, 1), new(1, 43), new(43, 43), new(22, 22) })
                True(Inside(VisualTreeHelper.HitTest(root, close.TransformToAncestor(root).Transform(p))?.VisualHit, close), $"{p} 가 눌리지 않음");
            // 옆의 동작 단추를 가리지 않는다
            var action = (Button)toast.FindName("ActionBtn");
            var a = action.TransformToAncestor(root).TransformBounds(new Rect(action.RenderSize));
            var c = close.TransformToAncestor(root).TransformBounds(new Rect(close.RenderSize));
            True(!a.IntersectsWith(c), $"겹침 {a} / {c}");
            Equal(IntPtr.Zero, new WindowInteropHelper(toast).Handle, "HWND");
        });

        Test("PIP 단추 줄: 진짜 단추이고 상태에 맞는 이름, 한 번 클릭", () =>
        {
            var o = new LockOverlay();
            string Names() => string.Join("|", Buttons(o).Select(NameOf));
            Equal("잠그기|PIP 나가기|자막 읽어 주기 켜기", Names());
            o.SetLocked(true); o.SetSpeech(true);
            Equal("잠금 해제|PIP 나가기|자막 읽어 주기 끄기", Names());
            var log = new List<string>();
            o.Clicked += () => log.Add("lock"); o.ExitClicked += () => log.Add("exit"); o.SpeechClicked += () => log.Add("speech");
            foreach (var b in Buttons(o)) b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            Equal("lock,exit,speech", string.Join(",", log));
        });
    }

    private static ToastWindow Toast() => new("스크린샷 저장", "2026-12-29_21-33-26.png", null, "폴더 열기", () => { }, TimeSpan.FromSeconds(5));

    // 목록 한 줄의 틀을 실제 자료로 채운다
    private static FrameworkElement Row(ItemsControl list, object item)
    {
        var row = (FrameworkElement)list.ItemTemplate.LoadContent();
        row.DataContext = item;
        row.Measure(new Size(400, 100));
        return row;
    }

    private static string NameOf(ButtonBase b)
    {
        // 자료보다 먼저 걸린 바인딩은 디스패처가 돌아야 채워진다. 시험은 디스패처를 돌리지 않으므로 다시 건다
        var name = System.Windows.Automation.AutomationProperties.NameProperty;
        if (BindingOperations.GetBinding(b, name) is { } binding) BindingOperations.SetBinding(b, name, binding);
        return UIElementAutomationPeer.CreatePeerForElement(b).GetName();
    }

    // 기호(✕)나 아이콘 글꼴 글자만 있으면 읽을 이름이 아니다
    private static bool Readable(string name) => name.Any(char.IsLetterOrDigit);

    private static bool Inside(DependencyObject? d, DependencyObject target)
    {
        for (; d != null; d = VisualTreeHelper.GetParent(d)) if (ReferenceEquals(d, target)) return true;
        return false;
    }

    // 논리 트리와 화면 트리를 함께 훑는다(접힌 패널·팝업·슬라이더 속 단추까지). 스크롤 막대는 Windows 기본 모양이라 뺀다
    private static IEnumerable<ButtonBase> Buttons(DependencyObject root)
    {
        var seen = new HashSet<DependencyObject>();
        var found = new List<ButtonBase>();
        void Walk(DependencyObject d)
        {
            if (d is System.Windows.Controls.Primitives.ScrollBar || !seen.Add(d)) return;
            if (d is ButtonBase b) found.Add(b);
            if (d is Slider s) s.ApplyTemplate();
            foreach (object child in LogicalTreeHelper.GetChildren(d)) if (child is DependencyObject c) Walk(c);
            if (d is Visual) for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++) Walk(VisualTreeHelper.GetChild(d, i));
        }
        Walk(root);
        return found;
    }
}
