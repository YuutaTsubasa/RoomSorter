using System.Collections.Immutable;
using RoomSorter.Core.Game;
using RoomSorter.Core.Reactive;

namespace RoomSorter.Core.Presentation;

public sealed class GameView : IDisposable
{
    private const uint SEED = 20261222;
    private readonly CompositeDisposable _subscriptions = new();
    private Timeline _timeline;
    private double _now;

    public GameView(ImmutableArray<Level> levels)
    {
        Session = new GameSession(levels);
        _timeline = Timeline.Start(Session.State.Value);
        _subscriptions.Add(Session.Events.Subscribe(gameEvent => _timeline = _timeline.Apply(gameEvent, _now)));
        _subscriptions.Add(Session.Started.Subscribe(state => _timeline = Timeline.Start(state)));
    }

    public static GameView CreateDefault() =>
        new([.. Levels.Plans.Select((plan, index) => Levels.Create(plan, SEED + (uint)index))]);

    public GameSession Session { get; }

    public void Tap(Point point, double now)
    {
        _now = now;
        if (_timeline.IsSettledClear(now))
        {
            Session.NextLevel();
            return;
        }

        Session.Tap(point);
    }

    public void Draw(ICanvas canvas, double now) =>
        SceneDrawer.Draw(canvas, Session.Level, Session.State.Value, _timeline, now);

    public void Dispose()
    {
        _subscriptions.Dispose();
        Session.Dispose();
    }
}
