using System.Collections.Immutable;
using RoomSorter.Core.Game;

namespace RoomSorter.Core.Tests;

internal static class TestLevels
{
    public const double SIZE = 10;
    public const double GAP = 100;
    public const double ROW_Y = 0;
    public const int CAPACITY = 2;
    public const int SLOTS = 2;
    private const string GLYPH = "*";
    private const string LEVEL_NAME = "test";

    public static readonly Category PENS = new(nameof(PENS), nameof(PENS), GLYPH);
    public static readonly Category BOOKS = new(nameof(BOOKS), nameof(BOOKS), GLYPH);
    public static readonly Category TOYS = new(nameof(TOYS), nameof(TOYS), GLYPH);

    public static Item ItemAt(int id, Category category, double x, int layer = 0) =>
        new(id, category, id.ToString(System.Globalization.CultureInfo.InvariantCulture), new Rect(x, ROW_Y, SIZE, SIZE), layer);

    public static Item Spaced(int id, Category category) => ItemAt(id, category, id * GAP, id);

    public static Box BoxOf(int id, Category category) => new(id, category, CAPACITY);

    public static Level LevelOf(IEnumerable<Item> items, IEnumerable<Box> boxes) =>
        new(LEVEL_NAME, [.. items], [.. boxes], SLOTS);

    public static Point CenterOf(Item item) => item.Bounds.Center;

    public static RoomState TapAll(RoomState state, IEnumerable<Item> items) =>
        items.Aggregate(state, (current, item) => current.Tap(CenterOf(item)).State);

    public static ImmutableArray<IGameEvent> EventsOf(RoomState state, Item item) => state.Tap(CenterOf(item)).Events;
}
