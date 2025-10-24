using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB
{
    public class BossProjectile
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public bool IsActive;
        public float Damage;
        
        private Player _targetPlayer;
        private float _speed;
        private float _homingStrength;
        private const int PROJECTILE_SIZE = 16;
        
        // Visual properties
        private float _rotationAngle;
        private Color _projectileColor = Color.Red;
        
        public BossProjectile(Vector2 startPosition, Player targetPlayer, float speed = 200f, float damage = 20f, float homingStrength = 2.5f)
        {
            Position = startPosition;
            _targetPlayer = targetPlayer;
            _speed = speed;
            Damage = damage;
            _homingStrength = homingStrength;
            IsActive = true;
            
            // Initial velocity towards player
            if (_targetPlayer != null)
            {
                Vector2 direction = _targetPlayer.Position - Position;
                if (direction.Length() > 0)
                {
                    direction.Normalize();
                    Velocity = direction * _speed;
                }
            }
        }
        
        public void Update(GameTime gameTime)
        {
            if (!IsActive) return;
            
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // Homing behavior - steer towards player
            if (_homingStrength > 0 && _targetPlayer != null && !_targetPlayer.Stats.IsDead())
            {
                Vector2 directionToPlayer = _targetPlayer.Position - Position;
                float distanceToPlayer = directionToPlayer.Length();
                
                if (distanceToPlayer > 0)
                {
                    directionToPlayer.Normalize();
                    
                    // Get current direction
                    Vector2 currentDirection = Velocity;
                    if (currentDirection.Length() > 0)
                    {
                        currentDirection.Normalize();
                    }
                    
                    // Lerp towards target direction based on homing strength
                    Vector2 newDirection = Vector2.Lerp(currentDirection, directionToPlayer, _homingStrength * deltaTime);
                    newDirection.Normalize();
                    
                    // Update velocity with new direction
                    Velocity = newDirection * _speed;
                }
            }
            
            // Update position
            Position += Velocity * deltaTime;
            
            // Update rotation based on velocity
            if (Velocity.Length() > 0)
            {
                _rotationAngle = (float)Math.Atan2(Velocity.Y, Velocity.X);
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
        
        public bool IsOffScreen(int screenWidth, int screenHeight)
        {
            return Position.X < -50 || Position.X > screenWidth + 50 ||
                   Position.Y < -50 || Position.Y > screenHeight + 50;
        }
        
        public bool CheckCollisionWithBubble(Bubble bubble)
        {
            if (bubble == null || bubble.IsFalling) return false;
            
            Rectangle projectileBounds = GetBounds();
            Rectangle bubbleBounds = bubble.GetBounds();
            
            return projectileBounds.Intersects(bubbleBounds);
        }
        
        public bool CheckCollisionWithPlayer(Player player)
        {
            if (player == null || player.Stats.IsDead()) return false;
            
            Rectangle projectileBounds = GetBounds();
            Rectangle playerBounds = player.GetCollisionBounds();
            
            return projectileBounds.Intersects(playerBounds);
        }
        
        public void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (!IsActive) return;
            
            // Draw a simple circle for the projectile
            Rectangle bounds = GetBounds();
            
            // Outer glow
            Rectangle glowBounds = new Rectangle(
                bounds.X - 2,
                bounds.Y - 2,
                bounds.Width + 4,
                bounds.Height + 4
            );
            spriteBatch.Draw(pixelTexture, glowBounds, Color.Red * 0.5f);
            
            // Main projectile body
            spriteBatch.Draw(pixelTexture, bounds, Color.OrangeRed);
            
            // Inner core
            Rectangle coreBounds = new Rectangle(
                bounds.X + 4,
                bounds.Y + 4,
                bounds.Width - 8,
                bounds.Height - 8
            );
            spriteBatch.Draw(pixelTexture, coreBounds, Color.Yellow);
        }
    }
}
