using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB
{
    public class CombatProjectile
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Damage;
        public bool IsActive;
        public float LifeTime;
        public bool IsPlayerProjectile; // True for player shots, false for enemy shots
        
        private const float MAX_LIFETIME = 5f; // Max time before auto-removal
        private const int PROJECTILE_SIZE = 8;
        
        public CombatProjectile(Vector2 startPosition, Vector2 direction, float speed, float damage, bool isPlayerProjectile = true)
        {
            Position = startPosition;
            Velocity = Vector2.Normalize(direction) * speed;
            Damage = damage;
            IsActive = true;
            LifeTime = 0f;
            IsPlayerProjectile = isPlayerProjectile;
        }
        
        public void Update(GameTime gameTime)
        {
            if (!IsActive) return;
            
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            LifeTime += deltaTime;
            
            // Move projectile
            Position += Velocity * deltaTime;
            
            // Remove if too old
            if (LifeTime > MAX_LIFETIME)
            {
                IsActive = false;
            }
        }
        
        public Rectangle GetBounds()
        {
            return new Rectangle(
                (int)(Position.X - PROJECTILE_SIZE / 2),
                (int)(Position.Y - PROJECTILE_SIZE / 2),
                PROJECTILE_SIZE,
                PROJECTILE_SIZE
            );
        }
        
        public void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (!IsActive) return;
            
            // Different colors for player vs enemy projectiles
            Color color = IsPlayerProjectile ? Color.Yellow : Color.Red;
            
            Rectangle bounds = GetBounds();
            spriteBatch.Draw(pixelTexture, bounds, color);
            
            // Add a small glow effect
            Rectangle glowBounds = new Rectangle(
                bounds.X - 1, bounds.Y - 1, 
                bounds.Width + 2, bounds.Height + 2
            );
            spriteBatch.Draw(pixelTexture, glowBounds, color * 0.3f);
        }
        
        // Check if projectile is off screen
        public bool IsOffScreen(int screenWidth, int screenHeight)
        {
            return Position.X < -PROJECTILE_SIZE || Position.X > screenWidth + PROJECTILE_SIZE ||
                   Position.Y < -PROJECTILE_SIZE || Position.Y > screenHeight + PROJECTILE_SIZE;
        }
    }
}