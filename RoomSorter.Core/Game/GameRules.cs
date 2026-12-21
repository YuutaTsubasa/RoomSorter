using System.Collections.Immutable;

namespace RoomSorter.Core.Game;

public static class GameRules
{
    private const int NO_SLOTS = 0;

    public static RoomState Start(Level level)
    {
        var opened = level.Boxes.Take(level.SlotCount).Select(box => (Box?)box);
        var empty = Enumerable.Repeat((Box?)null, Math.Max(NO_SLOTS, level.SlotCount - level.Boxes.Length));
        return new RoomState(
            [.. level.Items],
            [],
            [.. opened.Concat(empty)],
            [.. level.Boxes.Skip(level.SlotCount)]);
    }
}
