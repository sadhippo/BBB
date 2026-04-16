using Microsoft.Xna.Framework;

namespace BBB
{
    /// <summary>
    /// Centralized game configuration including resolution settings.
    /// Change resolution values here and they will apply throughout the entire game.
    /// </summary>
    public static class GameConfig
    {
        // Virtual Resolution - The internal resolution the game renders at
        public const int VIRTUAL_WIDTH = 1024;
        public const int VIRTUAL_HEIGHT = 768;
        
        // Window Resolution - The actual window size
        public const int WINDOW_WIDTH = 1920;
        public const int WINDOW_HEIGHT = 1080;
        
        // Calculated properties for convenience
        public static Vector2 VirtualResolution => new Vector2(VIRTUAL_WIDTH, VIRTUAL_HEIGHT);
        public static Vector2 WindowResolution => new Vector2(WINDOW_WIDTH, WINDOW_HEIGHT);
        public static Rectangle VirtualBounds => new Rectangle(0, 0, VIRTUAL_WIDTH, VIRTUAL_HEIGHT);
        public static Rectangle WindowBounds => new Rectangle(0, 0, WINDOW_WIDTH, WINDOW_HEIGHT);
        
        // Aspect ratio
        public static float AspectRatio => (float)VIRTUAL_WIDTH / VIRTUAL_HEIGHT;
        
        // Scaling factors
        public static float ScaleX => (float)WINDOW_WIDTH / VIRTUAL_WIDTH;
        public static float ScaleY => (float)WINDOW_HEIGHT / VIRTUAL_HEIGHT;
        public static float UniformScale => System.Math.Min(ScaleX, ScaleY);
        
        // Death zone offset (how far below screen before player dies)
        public const float DEATH_ZONE_OFFSET = 50f;
        
        // Spawn boundaries (slightly outside screen for smooth enemy entry)
        public static class SpawnBounds
        {
            public const int MARGIN = 50;
            
            // Top spawn
            public static Vector2 TopLeft => new Vector2(0, -MARGIN);
            public static Vector2 TopRight => new Vector2(VIRTUAL_WIDTH, -MARGIN);
            
            // Right spawn  
            public static Vector2 RightTop => new Vector2(VIRTUAL_WIDTH + MARGIN, 0);
            public static Vector2 RightBottom => new Vector2(VIRTUAL_WIDTH + MARGIN, VIRTUAL_HEIGHT);
            
            // Bottom spawn
            public static Vector2 BottomLeft => new Vector2(0, VIRTUAL_HEIGHT + MARGIN);
            public static Vector2 BottomRight => new Vector2(VIRTUAL_WIDTH, VIRTUAL_HEIGHT + MARGIN);
            
            // Left spawn
            public static Vector2 LeftTop => new Vector2(-MARGIN, 0);
            public static Vector2 LeftBottom => new Vector2(-MARGIN, VIRTUAL_HEIGHT);
        }
        
        // Helper methods for common operations
        public static bool IsOffScreen(Vector2 position, float margin = 100f)
        {
            return position.X < -margin || 
                   position.X > VIRTUAL_WIDTH + margin || 
                   position.Y < -margin || 
                   position.Y > VIRTUAL_HEIGHT + margin;
        }
        
        public static bool IsOffScreen(float x, float y, float margin = 100f)
        {
            return IsOffScreen(new Vector2(x, y), margin);
        }
        
        public static Vector2 ClampToScreen(Vector2 position, float margin = 0f)
        {
            return new Vector2(
                MathHelper.Clamp(position.X, margin, VIRTUAL_WIDTH - margin),
                MathHelper.Clamp(position.Y, margin, VIRTUAL_HEIGHT - margin)
            );
        }
        
        public static bool IsBelowDeathZone(float y)
        {
            return y > VIRTUAL_HEIGHT + DEATH_ZONE_OFFSET;
        }
        
        public static Vector2 GetRandomSpawnPosition(System.Random random, int side)
        {
            return side switch
            {
                0 => new Vector2(random.Next(0, VIRTUAL_WIDTH), -SpawnBounds.MARGIN), // Top
                1 => new Vector2(VIRTUAL_WIDTH + SpawnBounds.MARGIN, random.Next(0, VIRTUAL_HEIGHT)), // Right
                2 => new Vector2(random.Next(0, VIRTUAL_WIDTH), VIRTUAL_HEIGHT + SpawnBounds.MARGIN), // Bottom
                _ => new Vector2(-SpawnBounds.MARGIN, random.Next(0, VIRTUAL_HEIGHT)) // Left
            };
        }

        public static class PlayerConfig
        {
            // Movement constants
            public const float GRAVITY = 1000f;
            public const float MAX_FALL_SPEED = 600f;
            public const float COYOTE_TIME_DURATION = 0.2f;

            // Collision box (slightly smaller than sprite for better feel)
            public const int COLLISION_WIDTH = 28;
            public const int COLLISION_HEIGHT = 30;
            public const int COLLISION_OFFSET_X = 2;
            public const int COLLISION_OFFSET_Y = 2;

            // Crouching collision box (shorter height)
            public const int CROUCH_COLLISION_HEIGHT = 18;
            public const int CROUCH_COLLISION_OFFSET_Y = 14;

            // Visual feedback
            public const float DESTRUCTION_FLASH_DURATION = 0.2f;
            public const float MELEE_FLASH_DURATION = 0.15f;

            // Invulnerability
            public const float INVULNERABILITY_DURATION = 1.0f;

            // Melee Attack
            public const float MELEE_ATTACK_RANGE = 40f; // Range to reach adjacent bubbles
            public const float MELEE_ATTACK_CONE_DOT = 0.5f; // 0.5 corresponds to 60 degrees either side
        }
    }
}