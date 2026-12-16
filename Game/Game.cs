using System;
using System.Collections.Generic;
using Raylib_cs;
using System.Numerics;

namespace GalaxyDash.Game
{
    public class Game
    {
        public static Game? Instance { get; private set; }
        
        public List<Planet>? Planets { get; set; } = new List<Planet>();
        public Player? Player { get; set; }
        public float LastTime { get; set; }
        
        // Gravity toggle
        public static bool GravityEnabled { get; set; } = true;

        // Camera tracking
        public Vector2 CameraOffset;
        
        public Vector2 CameraOffsetPublic => CameraOffset;
        
        // Viewport dimensions
        public const float ViewportWidth = 1600f;
        public const float ViewportHeight = 900f;
        
        // Minimum planets visible on screen
        public const int MinVisiblePlanets = 3;
        
        // Minimum TOTAL planets in the game (including off-screen ones)
        public const int MinTotalPlanets = 6;
        
        // Off-screen death timer
        public float TimeOffScreen { get; private set; }
        public const float MaxTimeOffScreen = 3.0f; // Seconds before death
        
        // Prevent spawning too many planets per second - only spawn once every 0.2s if needed
        private float lastSpawnTime = 0f;
        private const float MinSpawnInterval = 0.2f; // Minimum seconds between spawns
        
        // Debug timer for planet position display
        private float debugTimer = 0f;
        
        // Despawn tracking
        public void Initialize()
        {
            Instance = this;
            
            // Generate random planets in the viewport area with collision detection
            int planetCount = MinTotalPlanets; // Start with minimum total planets
            Vector2 center = new Vector2(800, 450); // Center of screen (not 700!)
            
            // First planet is ALWAYS at center (for starting position)
            float radius = 60;
            PlanetType[] types = { PlanetType.GasGiantBlue, PlanetType.RockyRed, PlanetType.VegetatedGreen, PlanetType.IcyRinged };
            PlanetType firstType = types[new Random().Next(types.Length)];
            int direction = Random.Shared.NextDouble() > 0.5 ? 1 : -1;
            Planet firstPlanet = new Planet(center, radius, firstType, direction);
            
            // Give starting planet a random velocity too (it will stop when player lands)
            float startMoveAngle = (float)(Random.Shared.NextDouble() * 2 * Math.PI);
            Vector2 startVelocity = new Vector2(
                (float)Math.Cos(startMoveAngle) * (50 + Random.Shared.NextSingle() * 50), // 50-100 px/s
                (float)Math.Sin(startMoveAngle) * (50 + Random.Shared.NextSingle() * 50)
            );
            firstPlanet.SetVelocity(startVelocity);
            
            Planets.Add(firstPlanet);
            
            // Spawn remaining planets around the center with collision detection
            for (int i = 1; i < planetCount; i++)
            {
                Vector2 pos = new Vector2(center.X, center.Y);
                float radius_i = 60;
                PlanetType type = PlanetType.GasGiantBlue;
                
                // Try to spawn planet with no overlap (up to 50 attempts)
                int attempts = 0;
                bool spawned = false;
                
                while (!spawned && attempts < 50)
                {
                    attempts++;
                    
                    // Random position around center with much more spread - planets further apart
                    float angle = (float)(i * 2.5f * Math.PI / planetCount + new Random().NextDouble() * 0.5f);
                    float distance = 350 + (float)new Random().NextDouble() * 400; // Increased spread for more separation
                    
                    pos = new Vector2(
                        center.X + (float)Math.Cos(angle) * distance,
                        center.Y + (float)Math.Sin(angle) * distance
                    );
                    
                    // Random radius between 40 and 80
                    radius_i = 40 + (float)(new Random().NextDouble() * 40);
                    
                    // Select random planet type
                    PlanetType[] types2 = new PlanetType[] 
                    { 
                        PlanetType.GasGiantBlue, 
                        PlanetType.RockyRed, 
                        PlanetType.VegetatedGreen, 
                        PlanetType.IcyRinged 
                    };
                    type = types2[new Random().Next(types2.Length)];
                    
                    // Check collision with existing planets
                    bool collides = false;
                    foreach (var existingPlanet in Planets)
                    {
                        float dx = pos.X - existingPlanet.Position.X;
                        float dy = pos.Y - existingPlanet.Position.Y;
                        float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                        
                        // Minimum distance = sum of radii + buffer (increased for better gameplay)
                        float minDistance = radius_i + existingPlanet.Radius + 50;
                        if (dist < minDistance)
                        {
                            collides = true;
                            break;
                        }
                    }
                    
                    if (!collides)
                    {
                        spawned = true;
                    }
                }
                
                // Create planet with random rotation direction (50/50 clockwise or counter-clockwise)
                int dir = Random.Shared.NextDouble() > 0.5 ? 1 : -1;
                Planet planet = new Planet(pos, radius_i, type, dir);
                
                // Give this planet a random movement direction (not toward center like spawner)
                float moveAngle = (float)(Random.Shared.NextDouble() * 2 * Math.PI);
                Vector2 velocity = new Vector2(
                    (float)Math.Cos(moveAngle) * (50 + Random.Shared.NextSingle() * 50), // 50-100 px/s
                    (float)Math.Sin(moveAngle) * (50 + Random.Shared.NextSingle() * 50)
                );
                planet.SetVelocity(velocity);
                
                Planets.Add(planet);
            }
            
            // Player starts on the first planet (center of screen)
            Player = new Player(new Vector2(800, 450), Planets[0]);
            
            // Initialize camera to center on the starting planet immediately
            float centerX = 800f; // Half of viewport width
            float centerY = 450f; // Half of viewport height
            CameraOffset = Player.CurrentPlanet.Position - new Vector2(centerX, centerY);
            
            // Procedural drawing - no textures to load
        }

        // Count how many planets are currently visible on screen
        private int CountVisiblePlanets()
        {
            int count = 0;
            foreach (var planet in Planets)
            {
                if (planet.IsOnScreen(ViewportWidth, ViewportHeight, CameraOffset))
                {
                    count++;
                }
            }
            return count;
        }

        // Spawn a new planet outside the viewport at a random angle and position
        private void SpawnPlanetOutsideViewport(Vector2 spawnCenter)
        {
            // Random angle (0 to 2π)
            float angle = (float)(Random.Shared.NextDouble() * 2 * Math.PI);
            
            // Spawn further outside viewport so planets don't appear at edge
            float spawnDistance = 1000 + (float)(Random.Shared.NextDouble() * 600); // 1000-1600 from center
            Vector2 spawnPos = new Vector2(
                spawnCenter.X + (float)Math.Cos(angle) * spawnDistance,
                spawnCenter.Y + (float)Math.Sin(angle) * spawnDistance
            );
            
            // Random radius between 40 and 80
            float radius = 40 + (float)(Random.Shared.NextDouble() * 40);
            
            // Random planet type
            PlanetType[] types = { PlanetType.GasGiantBlue, PlanetType.RockyRed, PlanetType.VegetatedGreen, PlanetType.IcyRinged };
            PlanetType type = types[Random.Shared.Next(types.Length)];
            
            // Random rotation direction (50/50)
            int rotationDir = Random.Shared.NextDouble() > 0.5 ? 1 : -1;
            
            // Create planet with random velocity pointing toward spawn center
            // Velocity points from spawn position toward the center we want it to approach
            Vector2 toCenter = new Vector2(spawnCenter.X - spawnPos.X, spawnCenter.Y - spawnPos.Y);
            float distanceToCenter = (float)Math.Sqrt(toCenter.X * toCenter.X + toCenter.Y * toCenter.Y);
            Vector2 velocity = new Vector2(
                toCenter.X / distanceToCenter * (50 + Random.Shared.NextSingle() * 50), // 50-100 px/s
                toCenter.Y / distanceToCenter * (50 + Random.Shared.NextSingle() * 50)
            );
            
            Planet planet = new Planet(spawnPos, radius, type, rotationDir);
            planet.SetVelocity(velocity);
            
            Planets.Add(planet);
        }

        // Ensure we have at least MinVisiblePlanets planets on screen
        private void EnsureMinimumVisiblePlanets()
        {
            int totalPlanets = Planets.Count;
            
            // Don't spawn if we haven't waited long enough since last spawn
            if (lastSpawnTime < MinSpawnInterval)
            {
                return;
            }
            
            // Maintain a minimum TOTAL number of planets in the game
            if (totalPlanets < MinTotalPlanets)
            {
                int planetsToSpawn = Math.Min(1, MinTotalPlanets - totalPlanets);
                
                for (int i = 0; i < planetsToSpawn; i++)
                {
                    // Spawn relative to player's current position (where camera is heading)
                    Vector2 spawnCenter = Player.CurrentPlanet?.Position ?? new Vector2(ViewportWidth / 2, ViewportHeight / 2);
                    SpawnPlanetOutsideViewport(spawnCenter);
                }
                
                // Reset spawn timer after spawning
                lastSpawnTime = 0f;
            }
        }

        public void Update(float deltaTime)
        {
            // FIRST: Update camera to player's current planet (if not jumping)
            if (Player.CurrentPlanet != null && Player.IsJumping == false)
            {
                float centerX = 800f; // Half of viewport width
                float centerY = 450f; // Half of viewport height
                
                // Calculate offset to center the planet at screen middle
                Vector2 targetOffset = Player.CurrentPlanet.Position - new Vector2(centerX, centerY);
                
                // Smoothly interpolate camera offset using Lerp (lerp formula: current + (target - current) * t)
                // Slower lerp for smoother transitions between planets
                CameraOffset.X += (targetOffset.X - CameraOffset.X) * deltaTime * 1.6f;
                CameraOffset.Y += (targetOffset.Y - CameraOffset.Y) * deltaTime * 1.6f;
            }
            
            // Check if player is on a planet AND visible on screen
            bool playerOnScreen = false;
            
            if (Player != null && !Player.IsJumping && Player.CurrentPlanet != null)
            {
                // Check if current planet is visible on screen
                if (Player.CurrentPlanet.IsOnScreen(ViewportWidth, ViewportHeight, CameraOffset))
                {
                    playerOnScreen = true;
                }
            }
            
            // Update off-screen timer based on whether player is on screen or not
            if (playerOnScreen)
            {
                // Player is on a visible planet - reset timer
                TimeOffScreen = 0f;
            }
            else
            {
                // Player is in mid-air OR on an invisible planet - count up time
                
                // Check for death
                if (TimeOffScreen >= MaxTimeOffScreen)
                {
                    Reset();
                    return; // Skip rest of update after reset
                }
            }
            
            // Make sure player's current planet doesn't move (only if it was originally moving and player hasn't left yet)
            if (Player != null && Player.CurrentPlanet != null && 
                Player.CurrentPlanet.WasOriginallyMoving && !Player.CurrentPlanet.PlayerHasLeft)
            {
                Player.CurrentPlanet.StopMoving();
            }
            
            Player.Update(deltaTime);
            
            // Update all planets (movement and rotation)
            foreach (var planet in Planets)
            {
                planet.Update(deltaTime);
            }
            
            // Check for death (fell too far from all planets - increased distance for larger spread)
            bool alive = false;
            foreach (var planet in Planets)
            {
                float dx = planet.Position.X - Player.Position.X;
                float dy = planet.Position.Y - Player.Position.Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                
                if (distance < 1500) // Within 1500 units of any planet (increased for larger spread)
                {
                    alive = true;
                    break;
                }
            }
            
            if (!alive)
            {
                // Reset player to starting position
                Player.IsJumping = false;
                Player.CurrentPlanet = Planets[0];
                Player.DistanceFromCenter = Planets[0].Radius + 30;
                Player.AngleAroundPlanet = 0;
                Player.UpdatePosition();
            }
            
            // Ensure minimum visible planets (spawns new ones if needed)
            EnsureMinimumVisiblePlanets();
            
            // Remove planets that have moved too far off screen (cleanup)
            // Check distance from player's current planet position, not fixed center
            Vector2 cleanupCenter = Player.CurrentPlanet?.Position ?? new Vector2(ViewportWidth / 2, ViewportHeight / 2);
            
            // Debug: Show cleanup check
            System.Console.WriteLine($"[DEBUG] Cleanup check at ({cleanupCenter.X:F0},{cleanupCenter.Y:F0})");
            
            int removedCount = Planets.RemoveAll(planet => 
            {
                float distanceFromCenter = (float)Math.Sqrt(
                    (planet.Position.X - cleanupCenter.X) * (planet.Position.X - cleanupCenter.X) +
                    (planet.Position.Y - cleanupCenter.Y) * (planet.Position.Y - cleanupCenter.Y)
                );
                
                if (distanceFromCenter > 3500)
                {
                    System.Console.WriteLine($"[DEBUG] Removing planet at ({planet.Position.X:F0},{planet.Position.Y:F0}), distance={distanceFromCenter:F0}");
                }
                
                return distanceFromCenter > 3500; // Remove planets too far from player
            });
            
            // Debug: Print when planets are despawned
            if (removedCount > 0)
            {
                System.Console.WriteLine($"[DEBUG] Despawning {removedCount} planet(s)");
            }
            
            // Debug: Show all planet positions every 3 seconds
            debugTimer += deltaTime;
            if (debugTimer >= 3.0f)
            {
                System.Console.WriteLine($"[DEBUG] Total planets: {Planets.Count}");
                foreach (var p in Planets)
                {
                    float dist = (float)Math.Sqrt(
                        (p.Position.X - cleanupCenter.X) * (p.Position.X - cleanupCenter.X) +
                        (p.Position.Y - cleanupCenter.Y) * (p.Position.Y - cleanupCenter.Y)
                    );
                    System.Console.WriteLine($"[DEBUG]   Planet at ({p.Position.X:F0},{p.Position.Y:F0}), dist={dist:F0}");
                }
                debugTimer = 0f; // Reset after printing
            }
            
            // Handle input (KEY_SPACE)
            if (Raylib.IsKeyPressed(Raylib_cs.KeyboardKey.KEY_SPACE) && !Player.IsJumping)
            {
                Player.Jump();
            }
            
            // Toggle gravity with G key
            if (Raylib.IsKeyPressed(Raylib_cs.KeyboardKey.KEY_G))
            {
                GravityEnabled = !GravityEnabled;
            }
            
            // Restart game with R key
            if (Raylib.IsKeyPressed(Raylib_cs.KeyboardKey.KEY_R))
            {
                Reset();
            }
        }

        private void Reset()
        {
            // Clear existing planets
            Planets.Clear();
            
            // Re-initialize everything
            Initialize();
        }

        public void Draw()
        {
            Raylib.ClearBackground(new Color(20, 20, 35, 255));
            
            DrawStars();
            
            // Draw planets with camera offset (centered on current planet)
            foreach (var planet in Planets)
            {
                Vector2 drawPos = planet.Position - CameraOffset;
                planet.DrawWithOffset(drawPos);
            }
            
            // Draw player with camera offset
            Vector2 playerDrawPos = Player.Position - CameraOffset;
            Player.DrawWithOffset(playerDrawPos);
            
            // Draw gravity status indicator
            Raylib.DrawText(GravityEnabled ? "GRAVITY: ON (Press G to toggle)" : "GRAVITY: OFF (Press G to toggle)", 10, 20, 20, new Color(255, 255, 255, 150));
            
            // Draw off-screen countdown timer
            float timeRemaining = MaxTimeOffScreen - TimeOffScreen;
            string timerText = $"TIME REMAINING: {timeRemaining:F1}s";
            
            // Color changes based on how much time is left
            Color timerColor = new Color(255, 255, 255, 200);
            if (timeRemaining < 1.5f)
            {
                timerColor = new Color(255, 100, 100, 200); // Red when low
            }
            if (timeRemaining < 0.5f)
            {
                timerColor = new Color(255, 50, 50, 255); // Bright red when critical
            }
            
            Raylib.DrawText(timerText, 10, 45, 20, timerColor);
        }

        private void DrawStars()
        {
            Random seed = new Random(42); // Fixed seed for consistent stars
            
            for (int i = 0; i < 300; i++)
            {
                float x = (float)(seed.NextDouble() * 1600);
                float y = (float)(seed.NextDouble() * 900);
                
                float brightness = 0.5f + 0.5f * (float)Math.Sin(Game.Instance.LastTime * 2 + i);
                
                Raylib.DrawCircle((int)x, (int)y, 2, new Color(255, 255, 255, (int)(255 * brightness)));
            }
        }

        public void Dispose()
        {
            foreach (var planet in Planets)
            {
                planet.Dispose();
            }
            Player.Dispose();
        }
    }
}
