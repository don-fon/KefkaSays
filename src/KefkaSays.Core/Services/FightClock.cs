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
    void FastForwardTo(TimeSpan logicalTime);
    void HoldAt(TimeSpan logicalTime);
    void ReleaseHold();
}

public sealed class FightClock : IFightClock
{
    private readonly IMonotonicClock _monotonicClock;
    private readonly TimeSpan _initialTime;
    private TimeSpan _startedAt;
    private TimeSpan _lastObservedLogicalTime;
    private TimeSpan? _heldLogicalTime;

    public FightClock(IMonotonicClock monotonicClock, TimeSpan initialTime)
    {
        _monotonicClock = monotonicClock;
        _initialTime = initialTime;
        _lastObservedLogicalTime = initialTime;
    }

    public ClockState State { get; private set; } = ClockState.Armed;

    public TimeSpan LogicalTime
    {
        get
        {
            var logical = State == ClockState.Running
                ? _initialTime + (_monotonicClock.Elapsed - _startedAt)
                : _initialTime;

            if (_heldLogicalTime is { } held)
            {
                _lastObservedLogicalTime = held;
                return held;
            }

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
        State = ClockState.Running;
    }

    public void Reset()
    {
        State = ClockState.Armed;
        _startedAt = default;
        _lastObservedLogicalTime = _initialTime;
        _heldLogicalTime = null;
    }

    public void FastForwardTo(TimeSpan logicalTime)
    {
        if (State != ClockState.Running || logicalTime <= LogicalTime)
        {
            return;
        }

        var now = _monotonicClock.Elapsed;
        _heldLogicalTime = null;
        _startedAt = now + _initialTime - logicalTime;
        _lastObservedLogicalTime = logicalTime;
    }

    public void HoldAt(TimeSpan logicalTime)
    {
        if (State != ClockState.Running)
        {
            return;
        }

        _heldLogicalTime = logicalTime > _lastObservedLogicalTime
            ? logicalTime
            : _lastObservedLogicalTime;
        _lastObservedLogicalTime = _heldLogicalTime.Value;
    }

    public void ReleaseHold()
    {
        if (_heldLogicalTime is not { } held)
        {
            return;
        }

        var now = _monotonicClock.Elapsed;
        _startedAt = now + _initialTime - held;
        _lastObservedLogicalTime = held;
        _heldLogicalTime = null;
    }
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
