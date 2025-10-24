using Microsoft.Xna.Framework;
using System;

namespace BBB
{
    public class PebbleBlaster : Weapon
    {
        public PebbleBlaster() 
            : base("Pebble Blaster", 3f, 400f, 50f, 1) // 3 shots/sec, 400 speed, 10 base damage, 1 projectile
        {
        }
        
        public override void Fire(Vector2 shootPosition, Vector2 targetPosition, PlayerStats stats, CombatManager combatManager)
        {
            if (!CanFire()) return;
            
            // Calculate direction from shoot position to target (cursor)
            Vector2 direction = targetPosition - shootPosition;
            if (direction.LengthSquared() > 0)
            {
                direction.Normalize();
            }
            else
            {
                // Fallback to right direction if no valid target
                direction = Vector2.UnitX;
            }
            
            // Apply player stats to weapon properties
            float finalDamage = BaseDamage * stats.DamageMultiplier;
            float finalSpeed = ProjectileSpeed * stats.ProjectileSpeedMultiplier;
            int finalProjectileCount = stats.ProjectileCount; // Use player's total projectile count
            
            // Fire projectiles with spread if multiple
            for (int i = 0; i < finalProjectileCount; i++)
            {
                Vector2 shootDirection = direction;
                
                // Add spread for multiple projectiles
                if (finalProjectileCount > 1)
                {
                    float spreadAngle = (i - (finalProjectileCount - 1) / 2f) * 0.2f;
                    float cos = (float)Math.Cos(spreadAngle);
                    float sin = (float)Math.Sin(spreadAngle);
                    
                    shootDirection = new Vector2(
                        direction.X * cos - direction.Y * sin,
                        direction.X * sin + direction.Y * cos
                    );
                }
                
                // Create projectile through combat manager
                combatManager.CreatePlayerProjectile(shootPosition, shootDirection, finalSpeed, finalDamage);
            }
            
            ResetFireTimer(stats);
        }
    }
}
