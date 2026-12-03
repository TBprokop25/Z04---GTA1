using Raylib_cs;
using Z04;

const int Width = 1280, Height = 720;

// Okno jde zvetsit i prepnout na celou obrazovku (F11). Hra se vzdy kresli do
// interni textury 1280x720 a ta se pak vyskaluje (s cernymi pruhy) na aktualni
// velikost okna - diky tomu zustane rozlozeni HUD i mireni mysi spravne.
Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.Msaa4xHint | ConfigFlags.VSyncHint);
Raylib.InitWindow(Width, Height, "Z04 - Chaos City");
Raylib.SetWindowMinSize(960, 540);
Raylib.SetTargetFPS(60);
Sfx.Init();
Assets.Init();

var game = new Game(Width, Height);

var target = Raylib.LoadRenderTexture(Width, Height);
Raylib.SetTextureFilter(target.Texture, TextureFilter.Bilinear);

while (!Raylib.WindowShouldClose())
{
    float dt = MathF.Min(Raylib.GetFrameTime(), 0.05f);
    game.UpdateViewport();      // prepocet skalovani podle velikosti okna (pred ctenim mysi)
    game.Update(dt);

    Raylib.BeginTextureMode(target);
    game.Draw();
    Raylib.EndTextureMode();

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    game.Present(target);
    Raylib.EndDrawing();
}

Raylib.UnloadRenderTexture(target);
Assets.Unload();
Sfx.Shutdown();
Raylib.CloseWindow();
