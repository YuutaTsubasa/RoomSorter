using System.Runtime.InteropServices.JavaScript;
using RoomSorter.Core.Game;
using RoomSorter.Core.Presentation;

namespace RoomSorter.Web;

public static partial class WebApp
{
    private const double MILLISECONDS_PER_SECOND = 1000;
    private static readonly WebCanvas CANVAS = new();
    private static GameView? _view;
    private static JSSubscription? _frames;
    private static JSSubscription? _pointer;
    private static double _now;

    [JSExport("start")]
    public static void Start()
    {
        Stop();
        _view = GameView.CreateDefault();
        _frames = _OnFrame(_Frame);
        _pointer = _OnPointer(_Tap);
    }

    [JSExport("stop")]
    public static void Stop()
    {
        _frames?.Dispose();
        _pointer?.Dispose();
        _view?.Dispose();
        _frames = null;
        _pointer = null;
        _view = null;
    }

    [JSImport("onFrame", "app.host")]
    private static extern JSSubscription _OnFrame(Action<double> frame);

    [JSImport("onPointer", "app.host")]
    private static extern JSSubscription _OnPointer(Action<double, double> tap);

    private static void _Frame(double milliseconds)
    {
        _now = milliseconds / MILLISECONDS_PER_SECOND;
        _view?.Draw(CANVAS, _now);
    }

    private static void _Tap(double x, double y) => _view?.Tap(new Point(x, y), _now);
}
