using RoomSorter.Core.Game;

namespace RoomSorter.Core.Presentation;

public static class Palette
{
    public static readonly Color BACKGROUND = new(246, 239, 228);
    public static readonly Color INK = new(74, 58, 48);
    public static readonly Color SOFT_INK = new(140, 120, 104);
    public static readonly Color WHITE = new(255, 255, 255);
    public static readonly Color FLOOR = new(222, 196, 160);
    public static readonly Color FLOOR_EDGE = new(198, 168, 128);
    public static readonly Color BASKET = new(255, 250, 242);
    public static readonly Color BASKET_EDGE = new(226, 212, 192);
    public static readonly Color EMPTY_SLOT = new(234, 224, 210);
    public static readonly Color SHADE = new(40, 30, 24, 150);
    public static readonly Color OTHER = new(180, 180, 180);

    private static readonly Dictionary<string, Color> CATEGORY_COLORS = new()
    {
        [Catalog.STATIONERY.Id] = new(244, 162, 97),
        [Catalog.BOOKS.Id] = new(106, 153, 209),
        [Catalog.ELECTRONICS.Id] = new(132, 120, 196),
        [Catalog.TOYS.Id] = new(236, 120, 140),
        [Catalog.CLOTHES.Id] = new(96, 180, 150),
    };

    public static Color Of(Category category) => CATEGORY_COLORS.GetValueOrDefault(category.Id, OTHER);
}
