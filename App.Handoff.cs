namespace blinkpip;
public partial class App
{
    internal const string RejectedMessage = "열기 요청을 거절했습니다. 주소 형식·길이·로그인 정보 포함 여부를 확인하세요.";
    public static string? StartupError { get; private set; }
    private void PrepareStartupArgument(string[] arguments) => (StartupArg, StartupError) = ParseArguments(arguments);
    internal static (string? Argument, string? Error) ParseArguments(string[] arguments)
    {
        string? target = arguments.FirstOrDefault(a => !a.StartsWith("--") && a.Trim().Length > 0);
        if (target == null) return (null, null);
        return !SingleInstance.ValidRequest(target) || (HandoffParser.IsProtocol(target) && arguments.Length != 1)
            ? (null, RejectedMessage) : (target, null);
    }
}
