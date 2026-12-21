using RoomSorter.Core.Game;

namespace RoomSorter.Core.Presentation;

public static class Layout
{
    public const double MARGIN = 24, GAP = 16;
    public const double SLOT_TOP = 104, SLOT_HEIGHT = 176;
    public const double TARGET_SIZE = 64;
    public const double BASKET_CELL = 54;
    public const int BASKET_ROWS = 2;
    private const double HALF = 0.5;
    private const int SIDES = 2, MIN_COLUMNS = 1;
    private const double TITLE_Y = 40, REMAINING_Y = 80, BASKET_LABEL_Y = 298;
    private const double BASKET_TOP = 316, BASKET_HEIGHT = 108;

    public static readonly Rect BASKET = new(MARGIN, BASKET_TOP, Stage.WIDTH - MARGIN * SIDES, BASKET_HEIGHT);
    public static readonly Point TITLE = new(Stage.WIDTH * HALF, TITLE_Y);
    public static readonly Point REMAINING = new(Stage.WIDTH * HALF, REMAINING_Y);
    public static readonly Point BASKET_LABEL = new(Stage.WIDTH * HALF, BASKET_LABEL_Y);

    public static Rect Slot(int index, int count)
    {
        var width = (Stage.WIDTH - MARGIN * SIDES - GAP * (count - 1)) / count;
        return new Rect(MARGIN + index * (width + GAP), SLOT_TOP, width, SLOT_HEIGHT);
    }

    public static Rect SlotTarget(int index, int count) => _Around(Slot(index, count).Center, TARGET_SIZE);

    public static double BasketCellSize(int count) =>
        count <= _BasketFits(BASKET_CELL) ? BASKET_CELL : BASKET_CELL * Math.Sqrt(_BasketFits(BASKET_CELL) / (double)count);

    public static Rect BasketCell(int index, int count)
    {
        var size = BasketCellSize(count);
        var columns = Math.Max(MIN_COLUMNS, (int)Math.Floor(BASKET.Width / size));
        var row = index / columns;
        var column = index % columns;
        return new Rect(BASKET.X + column * size, BASKET.Y + row * size, size, size);
    }

    private static int _BasketFits(double size) => (int)Math.Floor(BASKET.Width / size) * BASKET_ROWS;

    private static Rect _Around(Point center, double size) =>
        new(center.X - size * HALF, center.Y - size * HALF, size, size);
}
