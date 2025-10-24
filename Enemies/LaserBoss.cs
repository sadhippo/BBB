using Microsoft.Xna.Framework;
using System;

namespace BBB
{
    // Example of a second boss with different weapons and behavior
    public class LaserBoss : Boss
    {
        private const int BOSS_SIZE = 128;
        private const float MID_SCREEN_Y = 200f;
        
        public LaserBoss(Vector2 startPosition) 
            : base(startPosition, 
                   600f, // Even more health than robot boss
                   25f,  // Contact damage
                   BOSS_SIZE, 
                   75,   // More XP
                   40)   // More coins
        {
            _targetPosition = new Vector2(512, MID_SCREEN_Y);
            _hoverTimer = 0f;
            _hoverMoveInterval = 2f; // Moves more frequently
            
            // Equip with rapid fire weapon instead of homing missiles
            _weapons.Add(new RapidFireWeapon(
                fireRate: 2f,        // Fires 2 shots per second
                damage: 10f,         // Lower damage per shot
                speed: 300f
            ));
        }
        
        protected override void PickNewHoverPosition()
        {
            Random random = new Random();
            float minX = 150f;
            float maxX = 874f;
            float newX = minX + (float)random.NextDouble() * (maxX - minX);
            
            // This boss moves more vertically
            float minY = 150f;
            float maxY = 300f;
            float newY = minY + (float)random.NextDouble() * (maxY - minY);
            
            _targetPosition = new Vector2(newX, newY);
        }
        
        public override Rectangle GetBounds()
        {
            return new Rectangle(
                (int)(Position.X - BOSS_SIZE / 2),
                (int)(Position.Y - BOSS_SIZE / 2),
                BOSS_SIZE,
                BOSS_SIZE
            );
        }
        
        protected override Color GetFallbackColor()
        {
            return Color.DarkBlue; // Different color from robot boss
        }
    }
}
