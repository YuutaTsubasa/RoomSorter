using System.Collections.Immutable;

namespace RoomSorter.Core.Game;

public readonly record struct Turn(RoomState State, ImmutableArray<IGameEvent> Events)
{
    public static Turn Unchanged(RoomState state) => new(state, []);

    public Turn Then(IGameEvent gameEvent) => this with { Events = Events.Add(gameEvent) };

    public Turn With(RoomState state) => this with { State = state };
}
