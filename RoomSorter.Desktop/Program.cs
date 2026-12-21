using RoomSorter.Core.Game;
using RoomSorter.Core.Presentation;
using RoomSorter.Desktop;
using SDL;
using static SDL.SDL3;

const string WINDOW_TITLE = "整理房間 RoomSorter";
const double WINDOW_SCALE = 0.6;
const double NANOSECONDS_PER_SECOND = 1_000_000_000;
const ulong IDLE_NANOSECONDS = 1_000_000;
const int VSYNC_EVERY_FRAME = 1;

_Run();
return;

static unsafe void _Run()
{
    SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO);
    SDL_Window* window = null;
    SDL_Renderer* renderer = null;
    try
    {
        SDL_CreateWindowAndRenderer(WINDOW_TITLE, (int)(Stage.WIDTH * WINDOW_SCALE), (int)(Stage.HEIGHT * WINDOW_SCALE),
            SDL_WindowFlags.SDL_WINDOW_RESIZABLE, &window, &renderer);
        SDL_SetRenderLogicalPresentation(renderer, (int)Stage.WIDTH, (int)Stage.HEIGHT,
            SDL_RendererLogicalPresentation.SDL_LOGICAL_PRESENTATION_LETTERBOX);
        SDL_SetRenderDrawBlendMode(renderer, SDL_BlendMode.SDL_BLENDMODE_BLEND);
        SDL_SetRenderVSync(renderer, VSYNC_EVERY_FRAME);
        using var view = GameView.CreateDefault();
        var canvas = new SdlCanvas(renderer);
        var handle = (nint)renderer;
        _ = Enumerable.Repeat(true, int.MaxValue).TakeWhile(_ => _Frame((SDL_Renderer*)handle, view, canvas)).Count();
    }
    finally
    {
        SDL_DestroyRenderer(renderer);
        SDL_DestroyWindow(window);
        SDL_Quit();
    }
}

static unsafe bool _Frame(SDL_Renderer* renderer, GameView view, SdlCanvas canvas)
{
    var now = SDL_GetTicksNS() / NANOSECONDS_PER_SECOND;
    var isRunning = Enumerable.Repeat(true, int.MaxValue)
        .Select(_ => _Poll(renderer, view, now))
        .TakeWhile(poll => poll is not null)
        .All(poll => poll == true);
    view.Draw(canvas, now);
    SDL_RenderPresent(renderer);
    SDL_DelayNS(IDLE_NANOSECONDS);
    return isRunning;
}

static unsafe bool? _Poll(SDL_Renderer* renderer, GameView view, double now)
{
    var sdlEvent = new SDL_Event();
    if (!SDL_PollEvent(&sdlEvent))
        return null;

    SDL_ConvertEventToRenderCoordinates(renderer, &sdlEvent);
    return (SDL_EventType)sdlEvent.type switch
    {
        SDL_EventType.SDL_EVENT_QUIT => false,
        SDL_EventType.SDL_EVENT_KEY_DOWN when sdlEvent.key.key == SDL_Keycode.SDLK_ESCAPE => false,
        SDL_EventType.SDL_EVENT_MOUSE_BUTTON_DOWN => _Tap(view, new Point(sdlEvent.button.x, sdlEvent.button.y), now),
        _ => true,
    };
}

static bool _Tap(GameView view, Point point, double now)
{
    view.Tap(point, now);
    return true;
}
