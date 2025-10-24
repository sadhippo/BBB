using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB
{
    public class FlyingEnemy : Enemy
    {
        // Movement properties
        private float _speed;
        private float _bobOffset;
        
        // Sprite properties
        private Texture2D _spriteTexture;
        private bool _facingRight = true;
        
        public FlyingEnemy(Vector2 startPosition) 
            : base(startPosition, 
                   EnemyStats.Global.ApplyHealthModifier(EnemyStats.FlyingEnemy.Health), 
                   EnemyStats.Global.ApplyDamageModifier(EnemyStats.FlyingEnemy.Damage), 
                   EnemyStats.FlyingEnemy.Size, 
                   EnemyStats.Global.ApplyXPModifier(EnemyStats.FlyingEnemy.XPValue),
                   EnemyStats.Global.ApplyCoinModifier(EnemyStats.FlyingEnemy.CoinValue))
        {
            _speed = EnemyStats.Global.ApplySpeedModifier(EnemyStats.FlyingEnemy.Speed);
        }
        
        // Constructor with scaled stats
        public FlyingEnemy(Vector2 startPosition, EnemyScaledStats scaledStats) 
            : base(startPosition, scaledStats)
        {
            _speed = scaledStats.Speed;
        }
        
        public void LoadContent(Texture2D spriteTexture)
        {
            _spriteTexture = spriteTexture;
            System.Console.WriteLine($"FlyingEnemy LoadContent called: texture is {(_spriteTexture != null ? "loaded" : "null")}");
        }
        
        protected override void UpdateMovement(float deltaTime, Player player)
        {
            // Update bobbing effect
            _bobOffset = (float)Math.Sin(_animationTimer) * EnemyStats.FlyingEnemy.BobIntensity;
            
            // Move towards player
            MoveTowardsPlayer(deltaTime, player);
        }
        
        private void MoveTowardsPlayer(float deltaTime, Player player)
        {
            if (player == null) return;
            
            Vector2 playerPosition = player.Position;
            Vector2 direction = playerPosition - Position;
            
            // Update facing direction
            if (direction.X > 0)
                _facingRight = true;
            else if (direction.X < 0)
                _facingRight = false;
            
            // Only move if not too close (to avoid jittering)
            if (direction.Length() > EnemyStats.FlyingEnemy.MinDistanceToPlayer)
            {
                direction.Normalize();
                Velocity = direction * _speed;
                Position += Velocity * deltaTime;
            }
            else
            {
                Velocity = Vector2.Zero;
            }
        }
        

        
        public override Rectangle GetBounds()
        {
            return new Rectangle(
                (int)(Position.X - EnemyStats.FlyingEnemy.Size / 2),
                (int)(Position.Y - EnemyStats.FlyingEnemy.Size / 2 + _bobOffset),
                EnemyStats.FlyingEnemy.Size,
                EnemyStats.FlyingEnemy.Size
            );
        }
        
        protected override void DrawAlive(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (_spriteTexture != null)
            {
                // Draw sprite without color tinting (use White for normal appearance)
                Rectangle bounds = GetBounds();
                SpriteEffects spriteEffect = _facingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                
                // Use White for normal sprite rendering, but apply damage flash if needed
                Color spriteColor = Color.White;
                if (_damageFlashTimer > 0)
                {
                    // Apply red tint when taking damage
                    spriteColor = Color.Lerp(Color.White, Color.Red, _damageFlashTimer / DAMAGE_FLASH_DURATION);
                }
                
                // Draw sprite at position with proper scaling (like the player)
                Vector2 position = new Vector2(bounds.X, bounds.Y);
                float scale = (float)bounds.Width / _spriteTexture.Width;
                
                spriteBatch.Draw(
                    _spriteTexture,
                    position,
                    null,
                    spriteColor,
                    0f,
                    Vector2.Zero,
                    scale,
                    spriteEffect,
                    0f
                );
            }
            else
            {
                // No sprite loaded - draw a simple placeholder
                Rectangle bounds = GetBounds();
                spriteBatch.Draw(pixelTexture, bounds, Color.Magenta); // Bright magenta to indicate missing sprite
            }
        }
        

    }
}