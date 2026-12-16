using System;
using Raylib_cs;
using System.Numerics;
using System.Collections.Generic;

namespace GalaxyDash.Game
{
    public enum PlanetType
    {
        GasGiantBlue,
        RockyRed,
        VegetatedGreen,
        IcyRinged
    }

    public class Planet
    {
        public Vector2 Position;
        public float Radius;
        public PlanetType Type;
        public float RotationSpeed; // radians per second (absolute value)
        public float CurrentRotation;
        
        // Procedural drawing parameters
        private Color[] BandColors;
        private float[] BandOpacity;
        private int NumBands;
        
        // Surface details (stored so they don't move)
        private List<(Vector2 position, float size)> surfaceDetails;
        
        // Rotation direction: -1 = counter-clockwise, 1 = clockwise
        public int RotationDirection { get; set; } = 1;
        
        // Movement properties for planets that move across screen
        public Vector2 Velocity; // pixels per second (current actual velocity)
        public bool IsMoving { get; private set; } = true;
        
        // Smooth movement tracking
        private Vector2 _targetVelocity; // Where we want to go
        private const float AccelerationRate = 3.0f; // How fast we accelerate/decelerate
        
        // Store original velocity so planet can resume movement when player leaves
        private Vector2 _originalVelocity;
        public bool WasOriginallyMoving { get; private set; } = true;
        
        // Track if player has left this planet (so it resumes moving)
        public bool PlayerHasLeft { get; private set; } = false;

        public Planet(Vector2 position, float radius, PlanetType type, int rotationDirection = 1)
        {
            Position = position;
            Radius = radius;
            Type = type;
            
            // Random speed between 0.5 and 1.0 rad/s (increased for more dynamic rotation)
            RotationSpeed = 0.5f + (float)Random.Shared.NextDouble() * 0.5f;
            
            CurrentRotation = 0;
            surfaceDetails = new List<(Vector2, float)>();
            
            SetupPlanetAppearance();
        }

        public void Update(float deltaTime)
        {
            // Apply rotation with direction (positive = clockwise, negative = counter-clockwise)
            CurrentRotation += RotationSpeed * deltaTime * RotationDirection;
            
            // Smoothly interpolate current velocity toward target velocity
            if (IsMoving)
            {
                // Accelerate toward target velocity
                Velocity = Vector2.Lerp(Velocity, _targetVelocity, deltaTime * AccelerationRate);
                
                // Apply movement
                Position.X += Velocity.X * deltaTime;
                Position.Y += Velocity.Y * deltaTime;
            }
        }

        public void SetVelocity(Vector2 velocity)
        {
            _originalVelocity = velocity;
            _targetVelocity = velocity;
            Velocity = Vector2.Zero; // Start from zero for smooth acceleration
            IsMoving = true;
            WasOriginallyMoving = true;
            PlayerHasLeft = false;
        }

        public void StopMoving()
        {
            // Save current velocity as original if planet was moving
            if (IsMoving)
            {
                _originalVelocity = Velocity;
                WasOriginallyMoving = true;
            }
            IsMoving = false;
            _targetVelocity = Vector2.Zero; // Decelerate to stop
        }

        public void ResumeMoving()
        {
            if (WasOriginallyMoving && !PlayerHasLeft)
            {
                PlayerHasLeft = true;
                _targetVelocity = _originalVelocity; // Set target back to original
                IsMoving = true;
            }
        }

        // Call this for planets that should never move (like the starting planet)
        public void SetAsStationary()
        {
            WasOriginallyMoving = false;
            IsMoving = false;
            _targetVelocity = Vector2.Zero;
            Velocity = Vector2.Zero;
        }

        private void SetupPlanetAppearance()
        {
            GenerateSurfaceDetails();
            
            switch (Type)
            {
                case PlanetType.GasGiantBlue:
                    NumBands = 5;
                    BandColors = new Color[] 
                    { 
                        new Color(74, 144, 226, 255),    // Main blue
                        new Color(122, 184, 232, 200),   // Light blue band
                        new Color(91, 163, 212, 180),    // Medium blue band
                        new Color(74, 144, 226, 150),    // Dark blue band
                        new Color(50, 100, 180, 120)     // Deep blue band
                    };
                    BandOpacity = new float[] { 1.0f, 0.7f, 0.6f, 0.5f, 0.4f };
                    break;

                case PlanetType.RockyRed:
                    NumBands = 4;
                    BandColors = new Color[] 
                    { 
                        new Color(231, 76, 60, 255),     // Main red
                        new Color(192, 57, 43, 200),    // Dark red band
                        new Color(243, 156, 18, 180),   // Orange/red band
                        new Color(167, 45, 32, 150)     // Deep red band
                    };
                    BandOpacity = new float[] { 1.0f, 0.8f, 0.7f, 0.6f };
                    break;

                case PlanetType.VegetatedGreen:
                    NumBands = 5;
                    BandColors = new Color[] 
                    { 
                        new Color(39, 174, 96, 255),    // Main green
                        new Color(47, 204, 113, 220),   // Light green band
                        new Color(31, 155, 85, 200),   // Dark green band
                        new Color(52, 152, 219, 180),  // Blue-green band (ocean)
                        new Color(66, 139, 56, 150)    // Forest green band
                    };
                    BandOpacity = new float[] { 1.0f, 0.7f, 0.6f, 0.5f, 0.4f };
                    break;

                case PlanetType.IcyRinged:
                    NumBands = 3;
                    BandColors = new Color[] 
                    { 
                        new Color(232, 246, 243, 255),  // Main icy white-blue
                        new Color(189, 195, 199, 230), // Gray-white band
                        new Color(119, 136, 153, 200)  // Cool blue-gray band
                    };
                    BandOpacity = new float[] { 1.0f, 0.8f, 0.7f };
                    break;
            }
        }

        private void GenerateSurfaceDetails()
        {
            Random rand = new Random((int)((long)Type * 1000 + (long)(Position.X * 10)));
            
            switch (Type)
            {
                case PlanetType.RockyRed:
                    // Craters
                    for (int i = 0; i < 2; i++)
                    {
                        float angle = rand.Next() / (float)Random.Shared.NextDouble();
                        float dist = Radius * (0.3f + (float)Random.Shared.NextDouble() * 0.4f);
                        surfaceDetails.Add((new Vector2(
                            (float)(Math.Cos(angle) * dist), 
                            (float)(Math.Sin(angle) * dist)), 
                            10.0f));
                    }
                    break;

                case PlanetType.VegetatedGreen:
                    // Continents
                    for (int i = 0; i < 2; i++)
                    {
                        float angle = rand.Next() / (float)Random.Shared.NextDouble();
                        float dist = Radius * (0.25f + (float)Random.Shared.NextDouble() * 0.4f);
                        surfaceDetails.Add((new Vector2(
                            (float)(Math.Cos(angle) * dist), 
                            (float)(Math.Sin(angle) * dist)), 
                            15.0f));
                    }
                    break;

                case PlanetType.GasGiantBlue:
                    // Storm spots
                    for (int i = 0; i < 2; i++)
                    {
                        float angle = rand.Next() / (float)Random.Shared.NextDouble();
                        float dist = Radius * (0.25f + (float)Random.Shared.NextDouble() * 0.35f);
                        surfaceDetails.Add((new Vector2(
                            (float)(Math.Cos(angle) * dist), 
                            (float)(Math.Sin(angle) * dist)), 
                            12.0f));
                    }
                    break;
            }
        }

        public void Draw()
        {
            Vector2 center = Position;

            // Draw atmosphere glow (behind planet)
            Raylib.DrawCircleV(center, Radius + 5, new Color(255, 255, 255, 20));

            // Draw motion trail for moving planets (visual indicator)
            if (IsMoving)
            {
                Vector2 trailDir = new Vector2(-Velocity.X, -Velocity.Y);
                float trailDist = 15;
                
                // Draw faint motion lines behind the planet
                for (int i = 1; i <= 3; i++)
                {
                    float trailX = center.X + (float)(Math.Cos(Math.PI) * trailDist * i);
                    float trailY = center.Y + (float)(Math.Sin(Math.PI) * trailDist * i);
                    
                    Raylib.DrawCircle((int)trailX, (int)trailY, (int)(Radius * 0.3f / i), 
                                     new Color((byte)100, (byte)150, (byte)200, (byte)((int)(50f / i))));
                }
            }

            // Draw main planet body first
            Raylib.DrawCircleV(center, Radius, BandColors[0]);

            // Draw surface details (craters, spots) based on type - STATIC!
            DrawSurfaceDetails(center);

            // Draw rings if icy planet
            if (Type == PlanetType.IcyRinged)
            {
                DrawRings(center, Radius * 1.3f);
            }

            // Draw highlight/shine on the top-left
            Raylib.DrawCircle((int)(center.X - Radius * 0.35f), (int)(center.Y - Radius * 0.35f), 
                             (int)(Radius * 0.2f), new Color(255, 255, 255, 80));
        }

        private void DrawSurfaceDetails(Vector2 center)
        {
            foreach (var detail in surfaceDetails)
            {
                float detailX = center.X + detail.position.X;
                float detailY = center.Y + detail.position.Y;
                
                // Use type-specific colors
                switch (Type)
                {
                    case PlanetType.RockyRed:
                        Raylib.DrawCircle((int)detailX, (int)detailY, 6, new Color(120, 40, 30, 150));
                        Raylib.DrawCircle((int)detailX, (int)detailY, 10, new Color(180, 60, 40, 180));
                        break;

                    case PlanetType.VegetatedGreen:
                        Raylib.DrawCircle((int)(detailX + 3), (int)(detailY + 2), 15, new Color(46, 132, 73, 180));
                        break;

                    case PlanetType.GasGiantBlue:
                        Raylib.DrawCircle((int)detailX, (int)detailY, 12, new Color(40, 80, 140, 120));
                        break;
                }
            }
        }

        private void DrawRings(Vector2 center, float innerRadius)
        {
            // Simple ring - just a few points to avoid excessive drawing
            for (int i = 0; i < 18; i++)
            {
                float angle = (float)((i / 18.0f) * Math.PI * 2);
                float x = center.X + (float)(Math.Cos(angle) * innerRadius * 1.8f);
                float y = center.Y + (float)(Math.Sin(angle) * innerRadius * 0.4f);
                Raylib.DrawCircle((int)x, (int)y, 2, new Color(200, 210, 220, 150));
            }
        }

        private Color ApplyRotationToColor(Color baseColor, float opacity, int bandIndex)
        {
            // Slightly vary color based on rotation for animation effect
            float variation = (float)Math.Sin(CurrentRotation * 0.5f + bandIndex) * 20;
            return new Color(
                (byte)Math.Clamp(baseColor.r + variation, 0, 255),
                (byte)Math.Clamp(baseColor.g + variation, 0, 255),
                (byte)Math.Clamp(baseColor.b + variation, 0, 255),
                (byte)(baseColor.a * opacity)
            );
        }

        public void Dispose()
        {
            // No textures to dispose - procedural drawing
        }
        
        public void DrawWithOffset(Vector2 offset)
        {
            Vector2 originalPos = Position;
            Position = offset;
            Draw();
            Position = originalPos;
        }

        // Check if planet is within the viewport (with some margin)
        public bool IsOnScreen(float screenWidth, float screenHeight, Vector2 cameraOffset)
        {
            float minX = -Radius * 2;
            float maxX = screenWidth + Radius * 2;
            float minY = -Radius * 2;
            float maxY = screenHeight + Radius * 2;
            
            float screenX = Position.X - cameraOffset.X;
            float screenY = Position.Y - cameraOffset.Y;
            
            return screenX >= minX && screenX <= maxX && 
                   screenY >= minY && screenY <= maxY;
        }
    }
}
