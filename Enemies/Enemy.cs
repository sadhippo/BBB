using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB
{
    public abstract class Enemy
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Health;
        public float MaxHealth;
        public bool IsActive;
        public bool IsAlive;
        public float Damage;
        public int XPValue; // XP dropped when killed
        public int CoinValue; // Coins dropped when killed
        
        // Visual properties
        protected float _animationTimer;
        
        // Damage flash effect
        protected float _damageFlashTimer;
        protected const float DAMAGE_FLASH_DURATION = 0.2f;
        
        // Death cleanup
        protected float _deathTimer;
        protected const float DEATH_CLEANUP_TIME = 2.0f;
        
        // Size for collision
        protected int _size;
        
        public Enemy(Vector2 startPosition, float health, float damage, int size, int xpValue = 1, int coinValue = 1)
        {
            Position = startPosition;
            Health = health;
            MaxHealth = health;
            Damage = damage;
            XPValue = xpValue;
            CoinValue = coinValue;
            _size = size;
            IsActive = true;
            IsAlive = true;
            Velocity = Vector2.Zero;
        }
        
        // Constructor with scaled stats
        public Enemy(Vector2 startPosition, EnemyScaledStats scaledStats)
        {
            Position = startPosition;
            Health = scaledStats.Health;
            MaxHealth = scaledStats.Health;
            Damage = scaledStats.Damage;
            XPValue = scaledStats.XPValue;
            CoinValue = scaledStats.CoinValue;
            _size = scaledStats.Size;
            IsActive = true;
            IsAlive = true;
            Velocity = Vector2.Zero;
        }
        
        public virtual void Update(GameTime gameTime, Player player)
        {
            if (!IsActive) return;
            
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // Update animation timer (use flying enemy animation speed as default)
            _animationTimer += deltaTime * EnemyStats.FlyingEnemy.AnimationSpeed;
            
            // Update damage flash timer
            if (_damageFlashTimer > 0)
            {
                _damageFlashTimer -= deltaTime;
            }
            
            if (IsAlive)
            {
                // Let derived classes handle movement
                UpdateMovement(deltaTime, player);
            }
            else
            {
                // Handle death timer
                _deathTimer += deltaTime;
                if (_deathTimer >= DEATH_CLEANUP_TIME)
                {
                    IsActive = false; // Mark for removal
                }
            }
        }
        
        // Abstract method for movement - each enemy type implements its own
        protected abstract void UpdateMovement(float deltaTime, Player player);
        
        public virtual bool CheckCollisionWithPlayer(Player player)
        {
            if (!IsActive || !IsAlive) return false;
            
            Rectangle enemyBounds = GetBounds();
            Rectangle playerBounds = player.GetCollisionBounds();
            
            return enemyBounds.Intersects(playerBounds);
        }
        
        public virtual bool CheckCollisionWithProjectile(CombatProjectile projectile)
        {
            if (!IsActive || !IsAlive || !projectile.IsPlayerProjectile) return false;
            
            Rectangle enemyBounds = GetBounds();
            Rectangle projectileBounds = projectile.GetBounds();
            
            return enemyBounds.Intersects(projectileBounds);
        }
        
        public virtual void TakeDamage(float damage)
        {
            if (!IsAlive) return;
            
            Health -= damage;
            _damageFlashTimer = DAMAGE_FLASH_DURATION;
            
            if (Health <= 0)
            {
                Health = 0;
                IsAlive = false;
                _deathTimer = 0f; // Start death timer
            }
        }
        
        public virtual Rectangle GetBounds()
        {
            return new Rectangle(
                (int)(Position.X - _size / 2),
                (int)(Position.Y - _size / 2),
                _size,
                _size
            );
        }
        
        public virtual void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (!IsActive) return;
            
            if (IsAlive)
            {
                DrawAlive(spriteBatch, pixelTexture);
                DrawHealthBar(spriteBatch, pixelTexture);
            }
            else
            {
                DrawDead(spriteBatch, pixelTexture);
            }
        }
        
        // Abstract methods for drawing - each enemy type implements its own
        protected abstract void DrawAlive(SpriteBatch spriteBatch, Texture2D pixelTexture);
        
        protected virtual void DrawDead(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            // Don't draw anything when dead - just let the enemy fade away
        }
        
        protected virtual void DrawHealthBar(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (Health >= MaxHealth) return; // Don't show health bar at full health
            
            int barWidth = _size;
            int barHeight = 4;
            int barX = (int)(Position.X - barWidth / 2);
            int barY = (int)(Position.Y - _size / 2 - 8);
            
            // Background (red)
            Rectangle bgRect = new Rectangle(barX, barY, barWidth, barHeight);
            spriteBatch.Draw(pixelTexture, bgRect, Color.Red);
            
            // Foreground (green)
            float healthPercent = Health / MaxHealth;
            int healthWidth = (int)(barWidth * healthPercent);
            if (healthWidth > 0)
            {
                Rectangle healthRect = new Rectangle(barX, barY, healthWidth, barHeight);
                spriteBatch.Draw(pixelTexture, healthRect, Color.Green);
            }
        }
        
        // Get distance to player for AI decisions
        public float GetDistanceToPlayer(Player player)
        {
            if (player == null) return float.MaxValue;
            return Vector2.Distance(Position, player.Position);
        }
    }
}