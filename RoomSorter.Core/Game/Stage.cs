namespace RoomSorter.Core.Game;

public static class Stage
{
    public const double WIDTH = 720;
    public const double HEIGHT = 1280;
    public const double ITEM_SIZE = 104;
    private const double ROOM_LEFT = 24, ROOM_TOP = 430, ROOM_BOTTOM_MARGIN = 24;

    public static readonly Rect ROOM = new(ROOM_LEFT, ROOM_TOP, WIDTH - ROOM_LEFT * 2, HEIGHT - ROOM_TOP - ROOM_BOTTOM_MARGIN);
}
