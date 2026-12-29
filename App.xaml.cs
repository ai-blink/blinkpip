using System;
using System.Linq;
using System.Windows;

namespace blinkpip;

public partial class App : System.Windows.Application
{
    /// <summary>실행 인자로 받은 파일·주소(없으면 null). MainWindow 가 준비되면 연다.</summary>
    public static string? StartupArg { get; private set; }

    public SingleInstance Instance { get; } = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        // 첫 번째 인자(옵션이 아닌 것)를 열 대상으로 본다. 연결 프로그램은 "%1" 로 경로 하나를 넘긴다.
        PrepareStartupArgument(e.Args);
        // 이미 떠 있는 창이 있으면 넘기고 끝낸다: 열 대상, 거절한 요청의 안내, 대상이 없으면 창을 앞으로.
        // 창을 하나 더 띄우면 전역 단축키가 오류 1409로 겹치고 설정 파일을 서로 덮어쓴다
        if (SingleInstance.TryHandOver(StartupArg, StartupError))
        {
            Shutdown();
            return;
        }
        AppPaths.MigrateLegacy(); // 예전 이름(HybridPipPlayer) 저장 폴더를 blinkpip 으로 옮긴다 — 창(설정 읽기)보다 먼저
        FileAssociation.RepairStale(); // 예전·사라진 실행 파일을 가리키는 확장 연결·연결 프로그램 등록을 지금 실행 파일로
        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Instance.Dispose();
        base.OnExit(e);
    }
}
