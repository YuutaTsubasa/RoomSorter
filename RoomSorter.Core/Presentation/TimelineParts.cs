using System.Collections.Immutable;
using RoomSorter.Core.Game;

namespace RoomSorter.Core.Presentation;

public readonly record struct SlotShow(double At, Box? Box);

public readonly record struct SlotView(Box? Box, ImmutableArray<string> Packed, double At)
{
    public int Count => Packed.Length;
}

public readonly record struct Arrival(double At, string Glyph);

public readonly record struct Flight(Item Item, Rect From, Rect To, double Start, double End);

public readonly record struct LeavingBox(int Slot, Box Box, double Start);

public readonly record struct BasketEntry(Item Item, double AppearAt, double? LeaveAt)
{
    public bool IsShownAt(double now) => AppearAt <= now && !(LeaveAt <= now);

    public bool IsWaiting => LeaveAt is null;
}
