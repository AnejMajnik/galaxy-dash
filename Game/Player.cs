using System;
using Raylib_cs;
using System.Numerics;

namespace GalaxyDash.Game
{
    public class Player
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public Planet CurrentPlanet;
        public float DistanceFromCenter;
        public float AngleAroundPlanet;
        public bool IsJumping;

        public Player(Vector2 startPosition, Planet startingPlanet)
        {
            CurrentPlanet = startingPlanet;
            DistanceFromCenter = startingPlanet.Radius + 30; // Stand on surface
            AngleAroundPlanet = (float)(-Math.PI / 2); // Start at TOP of planet
            
            // Set initial position to the provided world position (not relative to planet)
            Position = startPosition;
            
            IsJumping = false;
        }

        public void Update(float deltaTime)
        {
            if (IsJumping)
            {
                // Apply velocity during jump
                Position.X += Velocity.X * deltaTime;
                Position.Y += Velocity.Y * deltaTime;
                
                // Simple gravity toward nearest planet
                ApplyGravity(deltaTime);
                
                // Check for landing
                CheckForLanding();
            }
            else
            {
                // Rotate with current planet - player rotates WITH the planet
                AngleAroundPlanet += CurrentPlanet.RotationSpeed * CurrentPlanet.RotationDirection * deltaTime;
                UpdatePosition();
                
                // Check if we've landed on a different planet (for gravity-off case)
                FindNearestPlanet();
            }
        }

        private void CheckForLanding()
        {
            float closestDistance = float.MaxValue;
            Planet closestPlanet = null;
            
            foreach (var planet in Game.Instance.Planets)
            {
                float dx = planet.Position.X - Position.X;
                float dy = planet.Position.Y - Position.Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPlanet = planet;
                }
            }

            // Check if landed on planet surface while jumping
            if (closestPlanet != null && IsJumping)
            {
                float dx = Position.X - closestPlanet.Position.X;
                float dy = Position.Y - closestPlanet.Position.Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                
                if (distance <= closestPlanet.Radius + 5) // Allow some tolerance
                {
                    IsJumping = false;
                    CurrentPlanet = closestPlanet;
                    DistanceFromCenter = closestPlanet.Radius + 30;
                    
                    // Calculate angle on new planet surface
                    AngleAroundPlanet = (float)Math.Atan2(Position.Y - closestPlanet.Position.Y, 
                                                           Position.X - closestPlanet.Position.X);
                    

                }
            }
        }

        private void FindNearestPlanet()
        {
            float closestDistance = float.MaxValue;
            Planet closestPlanet = null;
            
            foreach (var planet in Game.Instance.Planets)
            {
                float dx = planet.Position.X - Position.X;
                float dy = planet.Position.Y - Position.Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPlanet = planet;
                }
            }

            // If we're on a different planet's surface, switch to it
            if (closestPlanet != null && CurrentPlanet != closestPlanet)
            {
                float dx = Position.X - closestPlanet.Position.X;
                float dy = Position.Y - closestPlanet.Position.Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                
                if (distance <= closestPlanet.Radius + 5)
                {
                    CurrentPlanet = closestPlanet;
                    DistanceFromCenter = closestPlanet.Radius + 30;
                    AngleAroundPlanet = (float)Math.Atan2(Position.Y - closestPlanet.Position.Y, 
                                                           Position.X - closestPlanet.Position.X);
                    
                }
            }
        }

        public void UpdatePosition()
        {
            Planet p = CurrentPlanet;
            Position.X = p.Position.X + (float)(Math.Cos(AngleAroundPlanet) * DistanceFromCenter);
            Position.Y = p.Position.Y + (float)(Math.Sin(AngleAroundPlanet) * DistanceFromCenter);
        }

        public void Jump()
        {
            // Resume movement on the planet we're leaving
            if (CurrentPlanet != null && CurrentPlanet.WasOriginallyMoving)
            {
                CurrentPlanet.ResumeMoving();
            }
            
            IsJumping = true;
            
            // Calculate radial jump direction (outward from planet center)
            float dx = Position.X - CurrentPlanet.Position.X;
            float dy = Position.Y - CurrentPlanet.Position.Y;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);
            
            // Normalize and scale to get upward velocity
            Velocity.X = (dx / distance) * 450;
            Velocity.Y = (dy / distance) * 450;
        }

        public Vector2 GetJumpDirection()
        {
            if (CurrentPlanet == null) return new Vector2(0, -1);
            
            // Calculate direction based on angle around planet (works in any coordinate system)
            // This ensures the arrow always points radially outward regardless of camera offset
            float dx = (float)(Math.Cos(AngleAroundPlanet) * DistanceFromCenter);
            float dy = (float)(Math.Sin(AngleAroundPlanet) * DistanceFromCenter);
            float distance = DistanceFromCenter;
            
            return new Vector2(dx / distance, dy / distance);
        }

        public void ApplyGravity(float deltaTime)
        {
            // Find nearest planet
            float closestDistance = float.MaxValue;
            Planet closestPlanet = null;
            
            foreach (var planet in Game.Instance.Planets)
            {
                float dx = planet.Position.X - Position.X;
                float dy = planet.Position.Y - Position.Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);
                
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPlanet = planet;
                }
            }

            if (closestPlanet != null && Game.GravityEnabled)
            {
                // Apply gravity toward planet center - WEAKER!
                float gravityStrength = 300;
                float forceX = (closestPlanet.Position.X - Position.X) / closestDistance * gravityStrength * deltaTime;
                float forceY = (closestPlanet.Position.Y - Position.Y) / closestDistance * gravityStrength * deltaTime;
                
                Velocity.X += forceX;
                Velocity.Y += forceY;
            }
        }

        public void Draw()
        {
            // Draw astronaut character procedurally
            Vector2 pos = Position;
            
            // Backpack/Jetpack
            Raylib.DrawCircle((int)(pos.X - 15), (int)(pos.Y + 5), 8, new Color(139, 69, 19, 255));
            
            // Body (space suit)
            Raylib.DrawCircleV(pos, 12, new Color(74, 144, 226, 255));
            
            // Legs
            Raylib.DrawCircle((int)(pos.X - 4), (int)(pos.Y + 22), 5, new Color(44, 62, 80, 255));
            Raylib.DrawCircle((int)(pos.X + 4), (int)(pos.Y + 22), 5, new Color(44, 62, 80, 255));
            
            // Helmet (sphere)
            Raylib.DrawCircleV(pos, 14, new Color(107, 182, 255, 255));
            
            // Visor (dark area)
            Raylib.DrawCircle((int)(pos.X + 3), (int)(pos.Y - 2), 6, new Color(44, 62, 80, 255));
            
            // Helmet highlight
            Raylib.DrawCircle((int)(pos.X - 3), (int)(pos.Y - 5), 3, new Color(255, 255, 255, 200));
            
            // Draw jump direction arrow if ready to jump
            if (!IsJumping && CurrentPlanet != null)
            {
                // Calculate jump direction relative to current planet center
                Vector2 jumpDir = GetJumpDirection();
                Vector2 arrowStart = pos;
                
                // Arrow points radially outward from planet (in screen coordinates)
                Vector2 arrowEnd = new Vector2(
                    (float)(pos.X + jumpDir.X * 45),
                    (float)(pos.Y + jumpDir.Y * 45)
                );
                
                // Draw thicker arrow line using multiple parallel lines
                Color lineWidth = new Color(255, 255, 100, 255);
                Raylib.DrawLine((int)arrowStart.X, (int)arrowStart.Y, 
                               (int)arrowEnd.X, (int)arrowEnd.Y, 
                               lineWidth);
                // Offset line for thickness
                float perpX = -jumpDir.Y * 1.5f;
                float perpY = jumpDir.X * 1.5f;
                Raylib.DrawLine((int)(arrowStart.X + perpX), (int)(arrowStart.Y + perpY), 
                               (int)(arrowEnd.X + perpX), (int)(arrowEnd.Y + perpY), 
                               lineWidth);
                
                // Draw arrow head - FLIPPED 180° (points back toward player)
                float angle = (float)Math.Atan2(jumpDir.Y, jumpDir.X);
                
                // Arrow head points BACKWARD (toward player)
                Vector2 head1 = new Vector2(
                    (float)(arrowEnd.X - Math.Cos(angle - 0.6f) * 15),
                    (float)(arrowEnd.Y - Math.Sin(angle - 0.6f) * 15)
                );
                Vector2 head2 = new Vector2(
                    (float)(arrowEnd.X - Math.Cos(angle + 0.6f) * 15),
                    (float)(arrowEnd.Y - Math.Sin(angle + 0.6f) * 15)
                );
                
                Raylib.DrawLine((int)arrowEnd.X, (int)arrowEnd.Y, (int)head1.X, (int)head1.Y, lineWidth);
                Raylib.DrawLine((int)arrowEnd.X, (int)arrowEnd.Y, (int)head2.X, (int)head2.Y, lineWidth);
            }
        }

        public void Dispose()
        {
            // No resources to dispose - procedural drawing
        }
        
        public void DrawWithOffset(Vector2 offset)
        {
            Vector2 originalPos = Position;
            Position = offset;
            Draw();
            Position = originalPos;
        }
    }
}
