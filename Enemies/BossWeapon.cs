using Microsoft.Xna.Framework;
using System;

namespace BBB
{
    public abstract class BossWeapon
    {
        protected float _fireTimer;
        protected float _fireRate; // Shots per second
        protected float _damage;
        
        public BossWeapon(float fireRate, float damage)
        {
            _fireRate = fireRate;
            _damage = damage;
            _fireTimer = 0f;
        }
        
        public virtual void Update(float deltaTime, Player player, Vector2 bossPosition)
        {
            _fireTimer += deltaTime;
        }
        
        public virtual bool ShouldFire()
        {
            float fireInterval = 1f / _fireRate;
            return _fireTimer >= fireInterval;
        }
        
        public virtual BossProjectile Fire(Vector2 bossPosition, Player player)
        {
            _fireTimer = 0f;
            return CreateProjectile(bossPosition, player);
        }
        
        protected abstract BossProjectile CreateProjectile(Vector2 bossPosition, Player player);
    }
    
    // Homing missile weapon
    public class HomingMissileWeapon : BossWeapon
    {
        private float _projectileSpeed;
        private float _homingStrength;
        
        public HomingMissileWeapon(float fireRate = 0.5f, float damage = 20f, float speed = 200f, float homingStrength = 2.5f)
            : base(fireRate, damage)
        {
            _projectileSpeed = speed;
            _homingStrength = homingStrength;
        }
        
        protected override BossProjectile CreateProjectile(Vector2 bossPosition, Player player)
        {
            return new BossProjectile(bossPosition, player, _projectileSpeed, _damage, _homingStrength);
        }
    }
    
    // Spread shot weapon (fires multiple projectiles in a spread pattern)
    public class SpreadShotWeapon : BossWeapon
    {
        private float _projectileSpeed;
        private int _projectileCount;
        private float _spreadAngle;
        
        public SpreadShotWeapon(float fireRate = 0.3f, float damage = 15f, float speed = 250f, int count = 3, float spreadAngle = 0.5f)
            : base(fireRate, damage)
        {
            _projectileSpeed = speed;
            _projectileCount = count;
            _spreadAngle = spreadAngle;
        }
        
        protected override BossProjectile CreateProjectile(Vector2 bossPosition, Player player)
        {
            // This weapon fires multiple projectiles, but we'll return the first one
            // and handle the rest through a different mechanism
            // For now, just return a single projectile aimed at player
            return new BossProjectile(bossPosition, player, _projectileSpeed, _damage, 0f); // No homing
        }
    }
    
    // Rapid fire weapon
    public class RapidFireWeapon : BossWeapon
    {
        private float _projectileSpeed;
        
        public RapidFireWeapon(float fireRate = 2f, float damage = 10f, float speed = 300f)
            : base(fireRate, damage)
        {
            _projectileSpeed = speed;
        }
        
        protected override BossProjectile CreateProjectile(Vector2 bossPosition, Player player)
        {
            return new BossProjectile(bossPosition, player, _projectileSpeed, _damage, 1.5f); // Light homing
        }
    }
}
