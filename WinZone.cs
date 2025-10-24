using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB
{
    public class WinZone
    {
        private Vector2 _position;
        private float _radius;
        private float _shineTimer;
        private float _pulseTimer;
        private Texture2D _circleTexture;
        
        // Visual effects
        private const float SHINE_SPEED = 3.0f;
        private const float PULSE_SPEED = 2.0f;
        private const float MIN_SCALE = 0.8f;
        private const float MAX_SCALE = 1.2f;
        
        public Vector2 Position => _position;
        public float Radius => _radius;
        
        public WinZone(Vector2 position, float radius)
        {
            _position = position;
            _radius = radius;
            _shineTimer = 0f;
            _pulseTimer = 0f;
        }
        
        public void LoadContent(GraphicsDevice graphicsDevice)
        {
            try
            {
                // Create a circle texture for the win zone
                _circleTexture = TextureManager.CreateCircleTexture(graphicsDevice, (int)(_radius * 2), "winzone");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error loading WinZone texture: {ex.Message}");
                // Fallback to pixel texture if circle creation fails
                _circleTexture = TextureManager.CreatePixelTexture(graphicsDevice);
            }
        }
        
        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // Update shine animation
            _shineTimer += deltaTime * SHINE_SPEED;
            if (_shineTimer > MathHelper.TwoPi)
                _shineTimer -= MathHelper.TwoPi;
            
            // Update pulse animation
            _pulseTimer += deltaTime * PULSE_SPEED;
            if (_pulseTimer > MathHelper.TwoPi)
                _pulseTimer -= MathHelper.TwoPi;
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            if (_circleTexture == null || spriteBatch == null) return;
            
            // Calculate pulsing scale
            float pulseScale = MathHelper.Lerp(MIN_SCALE, MAX_SCALE, (float)Math.Sin(_pulseTimer) * 0.5f + 0.5f);
            
            // Calculate shine intensity
            float shineIntensity = (float)Math.Sin(_shineTimer) * 0.3f + 0.7f; // 0.4 to 1.0
            
            // Draw main gold circle with pulsing
            Color goldColor = Color.Gold * shineIntensity;
            Vector2 origin = new Vector2(_circleTexture.Width / 2, _circleTexture.Height / 2);
            
            spriteBatch.Draw(
                _circleTexture,
                _position,
                null,
                goldColor,
                0f,
                origin,
                pulseScale,
                SpriteEffects.None,
                0f
            );
            
            // Draw outer glow ring
            float glowScale = pulseScale * 1.3f;
            Color glowColor = Color.Yellow * (shineIntensity * 0.3f);
            
            spriteBatch.Draw(
                _circleTexture,
                _position,
                null,
                glowColor,
                0f,
                origin,
                glowScale,
                SpriteEffects.None,
                0f
            );
            
            // Draw sparkle effect
            DrawSparkles(spriteBatch, origin);
        }
        
        private void DrawSparkles(SpriteBatch spriteBatch, Vector2 origin)
        {
            // Create sparkle effect around the circle
            int sparkleCount = 8;
            float sparkleDistance = _radius * 1.5f;
            
            for (int i = 0; i < sparkleCount; i++)
            {
                float angle = (float)i / sparkleCount * MathHelper.TwoPi + _shineTimer * 0.5f;
                Vector2 sparklePos = _position + new Vector2(
                    (float)Math.Cos(angle) * sparkleDistance,
                    (float)Math.Sin(angle) * sparkleDistance
                );
                
                // Sparkle intensity varies with time
                float sparkleIntensity = (float)Math.Sin(_shineTimer * 2 + i) * 0.5f + 0.5f;
                Color sparkleColor = Color.White * sparkleIntensity * 0.8f;
                
                // Draw small sparkle (using a smaller scale of the circle texture)
                spriteBatch.Draw(
                    _circleTexture,
                    sparklePos,
                    null,
                    sparkleColor,
                    0f,
                    origin,
                    0.1f, // Small sparkles
                    SpriteEffects.None,
                    0f
                );
            }
        }
        
        public bool CheckPlayerCollision(Player player)
        {
            if (player == null) return false;
            
            try
            {
                Vector2 playerCenter = player.Position + new Vector2(16, 16); // Adjust for player center
                float distance = Vector2.Distance(_position, playerCenter);
                bool collision = distance <= _radius + 10f; // Add 10 pixel buffer for easier collision
                
                if (collision)
                {
                    System.Console.WriteLine($"Win zone collision detected! Distance: {distance}, Radius: {_radius + 10f}");
                }
                
                return collision;
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error in WinZone collision check: {ex.Message}");
                return false;
            }
        }
    }
}