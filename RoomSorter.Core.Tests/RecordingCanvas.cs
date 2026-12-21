using RoomSorter.Core.Game;
using RoomSorter.Core.Presentation;

namespace RoomSorter.Core.Tests;

internal sealed class RecordingCanvas : ICanvas
{
    public List<string> Texts { get; } = [];

    public int Rects { get; private set; }

    public void Clear(Color color)
    {
    }

    public void FillRect(Rect rect, Color color, double radius) => Rects++;

    public void Text(string text, Point center, double size, Color color) => Texts.Add(text);
}
