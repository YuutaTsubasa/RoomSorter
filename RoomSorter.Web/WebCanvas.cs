using System.Runtime.InteropServices.JavaScript;
using RoomSorter.Core.Game;
using RoomSorter.Core.Presentation;

namespace RoomSorter.Web;

internal sealed class WebCanvas : ICanvas
{
    public void Clear(Color color) => _Clear(color.R, color.G, color.B, color.A);

    public void FillRect(Rect rect, Color color, double radius) =>
        _FillRect(rect.X, rect.Y, rect.Width, rect.Height, color.R, color.G, color.B, color.A, radius);

    public void Text(string text, Point center, double size, Color color) =>
        _Text(text, center.X, center.Y, size, color.R, color.G, color.B, color.A);

    [JSImport("clear", "app.host")]
    private static extern void _Clear(int r, int g, int b, int a);

    [JSImport("fillRect", "app.host")]
    private static extern void _FillRect(double x, double y, double width, double height, int r, int g, int b, int a, double radius);

    [JSImport("text", "app.host")]
    private static extern void _Text(string text, double x, double y, double size, int r, int g, int b, int a);
}
