namespace RoomSorter.Core.Presentation;

public static class Tween
{
    private const double CUBIC = 3, NONE = 0, FULL = 1;

    public static double Lerp(double from, double to, double amount) => from + (to - from) * amount;

    public static double Progress(double now, double start, double duration) =>
        duration <= NONE ? FULL : Math.Clamp((now - start) / duration, NONE, FULL);

    public static double EaseOut(double amount) => FULL - Math.Pow(FULL - amount, CUBIC);

    public static double Arc(double amount) => Math.Sin(Math.PI * amount);
}
