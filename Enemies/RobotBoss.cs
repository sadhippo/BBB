using Microsoft.Xna.Framework;
using System;

namespace BBB
{
    public class RobotBoss : Boss
    {
        private const int BOSS_SIZE = 128;
        private const float TOP_SCREEN_Y = 100f;
        
        public RobotBoss(Vector2 startPosition) 
            : base(startPosition, 
                   500f, // High health
                   30f,  // High damage (for contact)
                   BOSS_SIZE, 
                   10,   // High XP value
                   25)   // High coin value
        {
            _targetPosition = new Vector2(512, TOP_SCREEN_Y);
            _hoverTimer = 0f;
            _hoverMoveInterval = 3f;
            
            // Equip the robot boss with a homing missile weapon
            _weapons.Add(new HomingMissileWeapon(
                fireRate: 0.5f,      // Fires every 2 seconds
                damage: 20f,
                speed: 200f,
                homingStrength: 2.5f
            ));
        }
        
        // Constructor with scaled stats
        public RobotBoss(Vector2 startPosition, BossScaledStats scaledStats) 
            : base(startPosition, 
                   scaledStats.Health,
                   scaledStats.Damage,
                   scaledStats.Size, 
                   scaledStats.XPValue,
                   scaledStats.CoinValue)
        {
            _targetPosition = new Vector2(512, TOP_SCREEN_Y);
            _hoverTimer = 0f;
            _hoverMoveInterval = 3f;
            
            // Equip the robot boss with a homing missile weapon with scaled damage
            _weapons.Add(new HomingMissileWeapon(
                fireRate: 0.5f,      // Fires every 2 seconds
                damage: scaledStats.Damage * 0.67f, // Weapon damage scales with boss damage
                speed: 200f,
                homingStrength: 2.5f
            ));
        }
        
        protected override void PickNewHoverPosition()
        {
            Random random = new Random();
            float minX = 200f;
            float maxX = 824f;
            float newX = minX + (float)random.NextDouble() * (maxX - minX);
            
            _targetPosition = new Vector2(newX, TOP_SCREEN_Y);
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
            return Color.DarkRed;
        }
    }
}
