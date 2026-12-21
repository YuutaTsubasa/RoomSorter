using RoomSorter.Core.Game;

namespace RoomSorter.Core.Presentation;

public interface ICanvas
{
    void Clear(Color color);

    void FillRect(Rect rect, Color color, double radius);

    void Text(string text, Point center, double size, Color color);
}
