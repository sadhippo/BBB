using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace BBB
{
    public abstract class Boss : Enemy
    {
        // Boss weapon system
        protected List<BossWeapon> _weapons;
        
        // Movement properties
        protected Vector2 _targetPosition;
        protected float _hoverTimer;
        protected float _hoverMoveInterval = 3f;
        
        // Sprite properties
        protected Texture2D _spriteTexture;
        protected bool _facingRight = true;
        
        // Projectile spawning callback
        public System.Action<BossProjectile> OnProjectileSpawned;
        
        public Boss(Vector2 startPosition, float health, float damage, int size, int xpValue, int coinValue)
            : base(startPosition, health, damage, size, xpValue, coinValue)
        {
            _weapons = new List<BossWeapon>();
        }
        
        public virtual void LoadContent(Texture2D spriteTexture)
        {
            _spriteTexture = spriteTexture;
            System.Console.WriteLine($"{GetType().Name} LoadContent called: texture is {(_spriteTexture != null ? "loaded" : "null")}");
        }
        
        protected override void UpdateMovement(float deltaTime, Player player)
        {
            // Update hover timer
            _hoverTimer += deltaTime;
            if (_hoverTimer >= _hoverMoveInterval)
            {
                _hoverTimer = 0f;
                PickNewHoverPosition();
            }
            
            // Move towards target hover position
            UpdateHoverMovement(deltaTime, player);
            
            // Update all weapons
            UpdateWeapons(deltaTime, player);
        }
        
        protected abstract void PickNewHoverPosition();
        
        protected virtual void UpdateHoverMovement(float deltaTime, Player player)
        {
            if (player == null) return;
            
            // Update facing direction based on player position
            if (player.Position.X > Position.X)
                _facingRight = true;
            else if (player.Position.X < Position.X)
                _facingRight = false;
            
            // Move towards target hover position
            Vector2 direction = _targetPosition - Position;
            
            if (direction.Length() > 10f)
            {
                direction.Normalize();
                float speed = 150f; // Default hover speed
                Velocity = direction * speed;
                Position += Velocity * deltaTime;
            }
            else
            {
                Velocity = Vector2.Zero;
                Position = _targetPosition;
            }
        }
        
        protected virtual void UpdateWeapons(float deltaTime, Player player)
        {
            foreach (var weapon in _weapons)
            {
                weapon.Update(deltaTime, player, Position);
                
                // Check if weapon wants to fire
                if (weapon.ShouldFire())
                {
                    var projectile = weapon.Fire(Position, player);
                    if (projectile != null)
                    {
                        OnProjectileSpawned?.Invoke(projectile);
                    }
                }
            }
        }
        
        protected override void DrawAlive(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (_spriteTexture != null)
            {
                Rectangle bounds = GetBounds();
                SpriteEffects spriteEffect = _facingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                
                Color spriteColor = Color.White;
                if (_damageFlashTimer > 0)
                {
                    spriteColor = Color.Lerp(Color.White, Color.Red, _damageFlashTimer / DAMAGE_FLASH_DURATION);
                }
                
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
                // Fallback - draw colored square
                Rectangle bounds = GetBounds();
                spriteBatch.Draw(pixelTexture, bounds, GetFallbackColor());
            }
        }
        
        protected virtual Color GetFallbackColor()
        {
            return Color.DarkRed;
        }
    }
}
