namespace KefkaSays.Core.Services;

public enum ClockState
{
    Armed,
    Running,
    Paused
}

public interface IMonotonicClock
{
    TimeSpan Elapsed { get; }
}

public interface IFightClock
{
    ClockState State { get; }
    TimeSpan LogicalTime { get; }
    void Start();
    void Reset();
    void ScheduleCorrection(TimeSpan correction);
}

public sealed class FightClock : IFightClock
{
    private readonly IMonotonicClock _monotonicClock;
    private readonly TimeSpan _initialTime;
    private readonly TimeSpan _correctionSpeedPerSecond;
    private TimeSpan _startedAt;
    private TimeSpan _lastObservedLogicalTime;
    private TimeSpan _appliedCorrection;
    private TimeSpan _pendingCorrection;
    private TimeSpan _lastCorrectionSample;

    public FightClock(IMonotonicClock monotonicClock, TimeSpan initialTime, double correctionSpeedPerSecond)
    {
        _monotonicClock = monotonicClock;
        _initialTime = initialTime;
        _correctionSpeedPerSecond = TimeSpan.FromSeconds(correctionSpeedPerSecond);
        _lastObservedLogicalTime = initialTime;
        _lastCorrectionSample = monotonicClock.Elapsed;
    }

    public ClockState State { get; private set; } = ClockState.Armed;

    public TimeSpan LogicalTime
    {
        get
        {
            ApplySmoothCorrection();

            var logical = State == ClockState.Running
                ? _initialTime + (_monotonicClock.Elapsed - _startedAt) + _appliedCorrection
                : _initialTime;

            if (logical < _lastObservedLogicalTime)
            {
                return _lastObservedLogicalTime;
            }

            _lastObservedLogicalTime = logical;
            return logical;
        }
    }

    public void Start()
    {
        if (State != ClockState.Armed)
        {
            return;
        }

        _startedAt = _monotonicClock.Elapsed;
        _lastCorrectionSample = _startedAt;
        State = ClockState.Running;
    }

    public void Reset()
    {
        State = ClockState.Armed;
        _startedAt = default;
        _lastObservedLogicalTime = _initialTime;
        _appliedCorrection = default;
        _pendingCorrection = default;
        _lastCorrectionSample = _monotonicClock.Elapsed;
    }

    public void ScheduleCorrection(TimeSpan correction)
    {
        if (correction == TimeSpan.Zero)
        {
            return;
        }

        ApplySmoothCorrection();
        _pendingCorrection += correction;
    }

    private void ApplySmoothCorrection()
    {
        if (State != ClockState.Running || _pendingCorrection == TimeSpan.Zero)
        {
            _lastCorrectionSample = _monotonicClock.Elapsed;
            return;
        }

        var elapsed = _monotonicClock.Elapsed - _lastCorrectionSample;
        if (elapsed <= TimeSpan.Zero)
        {
            return;
        }

        var maxStep = TimeSpan.FromSeconds(elapsed.TotalSeconds * _correctionSpeedPerSecond.TotalSeconds);
        var step = Abs(_pendingCorrection) <= maxStep
            ? _pendingCorrection
            : TimeSpan.FromTicks(Math.Sign(_pendingCorrection.Ticks) * maxStep.Ticks);

        _appliedCorrection += step;
        _pendingCorrection -= step;
        _lastCorrectionSample = _monotonicClock.Elapsed;
    }

    private static TimeSpan Abs(TimeSpan value) => value < TimeSpan.Zero ? -value : value;
}

public sealed class SystemMonotonicClock : IMonotonicClock
{
    private readonly long _start = Environment.TickCount64;

    public TimeSpan Elapsed => TimeSpan.FromMilliseconds(Environment.TickCount64 - _start);
}

public sealed class ManualMonotonicClock : IMonotonicClock
{
    public TimeSpan Elapsed { get; private set; }

    public void Advance(TimeSpan amount)
    {
        if (amount < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Manual time cannot move backward.");
        }

        Elapsed += amount;
    }
}
