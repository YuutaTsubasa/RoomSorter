using System.Collections.Immutable;

namespace RoomSorter.Core.Game;

public readonly record struct LevelPlan(string Name, int Capacity, ImmutableArray<Category> BoxOrder, int SlotCount);

public static class Levels
{
    private const int SLOTS = 3, SMALL_BOX = 3, BIG_BOX = 4;
    private const string FIRST_ROOM = "小房間", SECOND_ROOM = "書房", THIRD_ROOM = "大掃除";

    public static ImmutableArray<LevelPlan> Plans { get; } =
    [
        new(FIRST_ROOM, SMALL_BOX,
            [Catalog.STATIONERY, Catalog.BOOKS, Catalog.ELECTRONICS, Catalog.TOYS,
             Catalog.BOOKS, Catalog.STATIONERY, Catalog.TOYS, Catalog.ELECTRONICS], SLOTS),
        new(SECOND_ROOM, BIG_BOX,
            [Catalog.BOOKS, Catalog.CLOTHES, Catalog.STATIONERY, Catalog.BOOKS, Catalog.ELECTRONICS,
             Catalog.CLOTHES, Catalog.STATIONERY, Catalog.BOOKS, Catalog.ELECTRONICS, Catalog.CLOTHES], SLOTS),
        new(THIRD_ROOM, BIG_BOX,
            [Catalog.TOYS, Catalog.CLOTHES, Catalog.ELECTRONICS, Catalog.STATIONERY, Catalog.BOOKS, Catalog.TOYS,
             Catalog.CLOTHES, Catalog.BOOKS, Catalog.ELECTRONICS, Catalog.STATIONERY, Catalog.TOYS, Catalog.CLOTHES], SLOTS),
    ];

    public static Level Create(LevelPlan plan, uint seed)
    {
        var boxes = plan.BoxOrder.Select((category, index) => new Box(index, category, plan.Capacity)).ToImmutableArray();
        var kinds = boxes.SelectMany(box => Enumerable.Repeat(box.Category, box.Capacity)).ToImmutableArray();
        var random = new SeededRandom(seed);
        var (order, afterOrder) = random.Take(kinds.Length);
        var (xs, afterX) = afterOrder.Take(kinds.Length);
        var (ys, _) = afterX.Take(kinds.Length);
        var shuffled = kinds.Select((category, index) => (category, index)).OrderBy(pair => order[pair.index]).ToImmutableArray();
        var items = shuffled.Select((pair, layer) => new Item(
            layer,
            pair.category,
            Catalog.GlyphOf(pair.category, pair.index),
            _Place(xs[layer], ys[layer]),
            layer));
        return new Level(plan.Name, [.. items], boxes, plan.SlotCount);
    }

    private static Rect _Place(double x, double y) => new(
        Stage.ROOM.X + x * (Stage.ROOM.Width - Stage.ITEM_SIZE),
        Stage.ROOM.Y + y * (Stage.ROOM.Height - Stage.ITEM_SIZE),
        Stage.ITEM_SIZE,
        Stage.ITEM_SIZE);
}
