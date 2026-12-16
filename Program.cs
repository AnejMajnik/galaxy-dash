using System;
using GalaxyDash.Game;
using Raylib_cs;

class Program
{
    [System.STAThread]
    static void Main()
    {
        const int screenWidth = 1600;
        const int screenHeight = 900;

        Raylib.InitWindow(screenWidth, screenHeight, "Galaxy Dash - Jump Between Planets!");

        Game game = new Game();
        game.Initialize();

        Raylib.SetTargetFPS(60);

        float lastTime = (float)Raylib.GetTime();

        while (!Raylib.WindowShouldClose())
        {
            float currentTime = (float)Raylib.GetTime();
            float deltaTime = currentTime - lastTime;
            lastTime = currentTime;
            
            game.LastTime = currentTime;
            
            game.Update(deltaTime);
            
            Raylib.BeginDrawing();
            {
                game.Draw();
                
                Raylib.DrawText("Press SPACE to jump!  Press G to toggle gravity", 10, screenHeight - 30, 20, new Color(255, 255, 255, 255));
            }
            Raylib.EndDrawing();
        }

        game.Dispose();
        Raylib.CloseWindow();
    }
}
