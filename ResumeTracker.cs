namespace blinkpip;

internal enum ResumeAction { Keep, Save, Remove }

/// <summary>
/// 이어 보기 위치를 언제 저장하고 지울지 정한다. 영상이 끝나거나 바뀐 뒤에는 mpv 가 이미 다음 영상의 위치를 돌려주므로,
/// 재생 중에 받아 둔 마지막 위치를 쓴다.
/// </summary>
internal sealed class ResumeTracker
{
    private double _duration, _written;
    private bool _seeking;
    private DateTime _lastWrite;

    public string? Path { get; private set; }
    public double Position { get; private set; }

    /// <param name="seeking">저장된 위치로 옮기는 중 — 도착하기 전의 0초를 «처음부터 본다»로 착각해 기록을 지우지 않게</param>
    public void Begin(string path, bool seeking)
    {
        Path = path;
        Position = _duration = 0;
        _written = -1;
        _seeking = seeking;
        _lastWrite = DateTime.MinValue;
    }

    public void End() => Path = null;

    /// <param name="playing">위치를 잰 영상. 다른 영상으로 넘어갔으면 무시한다</param>
    public void Sample(string? playing, double? position, double? duration)
    {
        if (Path == null || playing != Path || position is not { } p || duration is not > 0) return;
        Position = p;
        _duration = duration.Value;
        if (p > 5) _seeking = false;
    }

    public ResumeAction Decide()
    {
        if (Path == null || _duration <= 0) return ResumeAction.Keep; // 길이를 아직 모른다(여는 중·생방송)
        if (Position > 5 && Position < _duration - 10) return ResumeAction.Save;
        return _seeking ? ResumeAction.Keep : ResumeAction.Remove;    // 처음이나 끝 근처
    }

    /// <summary>재생 중 자동 저장: 5초마다, 위치가 움직였을 때만</summary>
    public bool IsDue(DateTime now)
    {
        if (Decide() == ResumeAction.Keep || Math.Abs(Position - _written) < 1 || (now - _lastWrite).TotalSeconds < 5) return false;
        _written = Position;
        _lastWrite = now;
        return true;
    }
}
