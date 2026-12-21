namespace RoomSorter.Core.Game;

public readonly record struct Point(double X, double Y);

public readonly record struct Rect(double X, double Y, double Width, double Height)
{
    private const double HALF = 0.5;

    public Point Center => new(X + Width * HALF, Y + Height * HALF);

    public bool Contains(Point point) =>
        point.X >= X && point.X < X + Width && point.Y >= Y && point.Y < Y + Height;
}
