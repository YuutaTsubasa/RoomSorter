using System.Collections.Immutable;

namespace RoomSorter.Core.Game;

public static class Catalog
{
    private const string STATIONERY_ID = "stationery", BOOKS_ID = "books", ELECTRONICS_ID = "electronics";
    private const string TOYS_ID = "toys", CLOTHES_ID = "clothes";
    private const string STATIONERY_NAME = "文具", BOOKS_NAME = "書本", ELECTRONICS_NAME = "電子用品";
    private const string TOYS_NAME = "玩具", CLOTHES_NAME = "衣物";
    private const string STATIONERY_ICON = "✏️", BOOKS_ICON = "📚", ELECTRONICS_ICON = "🔌", TOYS_ICON = "🧸", CLOTHES_ICON = "👕";

    public static readonly Category STATIONERY = new(STATIONERY_ID, STATIONERY_NAME, STATIONERY_ICON);
    public static readonly Category BOOKS = new(BOOKS_ID, BOOKS_NAME, BOOKS_ICON);
    public static readonly Category ELECTRONICS = new(ELECTRONICS_ID, ELECTRONICS_NAME, ELECTRONICS_ICON);
    public static readonly Category TOYS = new(TOYS_ID, TOYS_NAME, TOYS_ICON);
    public static readonly Category CLOTHES = new(CLOTHES_ID, CLOTHES_NAME, CLOTHES_ICON);

    private static readonly ImmutableDictionary<Category, ImmutableArray<string>> GLYPHS = new Dictionary<Category, ImmutableArray<string>>
    {
        [STATIONERY] = ["✏️", "📏", "🖊️", "📎", "✂️", "🖍️"],
        [BOOKS] = ["📕", "📗", "📘", "📙", "📓", "📒"],
        [ELECTRONICS] = ["📱", "🎧", "💻", "🔋", "🖱️", "⌨️"],
        [TOYS] = ["🧸", "🎲", "🪀", "🧩", "⚽", "🪁"],
        [CLOTHES] = ["👕", "👖", "🧦", "🧢", "🧣", "👗"],
    }.ToImmutableDictionary();

    public static string GlyphOf(Category category, int index) =>
        GLYPHS.TryGetValue(category, out var glyphs) ? glyphs[index % glyphs.Length] : category.Icon;
}
