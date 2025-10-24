using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB
{
    public abstract class Weapon
    {
        public string Name { get; protected set; }
        public float FireRate { get; protected set; } // Shots per second
        public float ProjectileSpeed { get; protected set; }
        public float BaseDamage { get; protected set; }
        public int ProjectileCount { get; protected set; } // Number of projectiles per shot
        
        protected float _fireTimer;
        
        protected Weapon(string name, float fireRate, float projectileSpeed, float baseDamage, int projectileCount = 1)
        {
            Name = name;
            FireRate = fireRate;
            ProjectileSpeed = projectileSpeed;
            BaseDamage = baseDamage;
            ProjectileCount = projectileCount;
            _fireTimer = 0f;
        }
        
        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            if (_fireTimer > 0)
            {
                _fireTimer -= deltaTime;
                if (_fireTimer < 0)
                    _fireTimer = 0;
            }
        }
        
        public bool CanFire()
        {
            return _fireTimer <= 0;
        }
        
        protected void ResetFireTimer(PlayerStats stats)
        {
            // Use player's fire rate stat instead of weapon's base fire rate
            float effectiveFireRate = stats.FireRate;
            _fireTimer = 1f / effectiveFireRate;
        }
        
        // Reset weapon state (called when advancing to next level)
        public void ResetState()
        {
            _fireTimer = 0f; // Allow immediate firing on new level
        }
        
        // Abstract method for firing - each weapon implements its own firing logic
        public abstract void Fire(Vector2 shootPosition, Vector2 targetPosition, PlayerStats stats, CombatManager combatManager);
        
        // Optional: Draw weapon-specific effects
        public virtual void Draw(SpriteBatch spriteBatch, Vector2 playerPosition, bool facingRight)
        {
            // Base implementation does nothing - weapons can override for visual effects
        }
    }
}
