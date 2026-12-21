using System.Collections.Immutable;
using RoomSorter.Core.Game;
using RoomSorter.Core.Reactive;

namespace RoomSorter.Core.Presentation;

public sealed class GameSession(ImmutableArray<Level> levels) : IDisposable
{
    private const int FIRST = 0;
    private readonly Subject<IGameEvent> _events = new();
    private readonly Subject<RoomState> _started = new();

    public ImmutableArray<Level> Levels { get; } = levels;

    public ReactiveProperty<RoomState> State { get; } = new(GameRules.Start(levels[FIRST]));

    public ReactiveProperty<int> LevelIndex { get; } = new(FIRST);

    public IObservable<IGameEvent> Events => _events;

    public IObservable<RoomState> Started => _started;

    public Level Level => Levels[LevelIndex.Value];

    public void Tap(Point point)
    {
        var turn = State.Value.Tap(point);
        State.Value = turn.State;
        turn.Events.ToList().ForEach(_events.OnNext);
    }

    public void NextLevel()
    {
        var next = (LevelIndex.Value + 1) % Levels.Length;
        State.Value = GameRules.Start(Levels[next]);
        LevelIndex.Value = next;
        _started.OnNext(State.Value);
    }

    public void Dispose()
    {
        _events.OnCompleted();
        _started.OnCompleted();
    }
}
