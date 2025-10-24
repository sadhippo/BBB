using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB.Pickups
{
    public class HealthPickup : Pickup
    {
        public int HealthValue;
        
        protected override int PickupSize => 12; // Larger than XP and coins
        protected override float MaxLifetime => 60f; // Longer lifetime since health is valuable

        protected override float AttractionSpeed => 200f; // Slower attraction to make it feel more deliberate
        protected override float BobSpeed => 3f; // Slower, more gentle bob
        protected override float BobAmount => 4f; // Higher bob for visibility
        protected override float GrowthSpeed => 1.5f; // Slower growth for dramatic effect
        protected override float FrictionMultiplier => 0.90f; // More friction, settles faster
        
        public HealthPickup(Vector2 startPosition, int healthValue = 20) 
            : base(startPosition, Color.Red, 0.2f) // Start very small for dramatic growth
        {
            HealthValue = healthValue;
        }
        
        protected override float GetRandomSpeed(Random random)
        {
            return 30f + (float)(random.NextDouble() * 40f); // Slower initial scatter
        }
        
        protected override void DrawGlowEffects(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds)
        {
            // Pulsing glow effect for health
            float pulseIntensity = 0.3f + (float)Math.Sin(_animationTimer * 2f) * 0.2f;
            
            // Inner glow
            Rectangle glowBounds = new Rectangle(
                bounds.X - 4, bounds.Y - 4,
                bounds.Width + 8, bounds.Height + 8
            );
            spriteBatch.Draw(pixelTexture, glowBounds, _baseColor * pulseIntensity);
            
            // Outer glow
            Rectangle outerGlowBounds = new Rectangle(
                bounds.X - 6, bounds.Y - 6,
                bounds.Width + 12, bounds.Height + 12
            );
            spriteBatch.Draw(pixelTexture, outerGlowBounds, _baseColor * (pulseIntensity * 0.3f));
        }
        
        protected override void DrawSparkleEffects(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds)
        {
            // Cross-shaped sparkle pattern for health
            if (_animationTimer % 1.2f < 0.2f)
            {
                // Horizontal sparkle
                Rectangle hSparkle = new Rectangle(
                    bounds.X - 3, bounds.Y + bounds.Height / 2 - 1,
                    bounds.Width + 6, 2
                );
                spriteBatch.Draw(pixelTexture, hSparkle, Color.White * 0.8f);
                
                // Vertical sparkle
                Rectangle vSparkle = new Rectangle(
                    bounds.X + bounds.Width / 2 - 1, bounds.Y - 3,
                    2, bounds.Height + 6
                );
                spriteBatch.Draw(pixelTexture, vSparkle, Color.White * 0.8f);
            }
        }
        
        public override void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (!IsActive) return;
            
            // Call base draw method
            base.Draw(spriteBatch, pixelTexture);
            
            // Add health-specific cross pattern
            Rectangle bounds = GetBounds();
            
            // Draw a cross pattern inside the health pickup
            if (bounds.Width > 4 && bounds.Height > 4)
            {
                // Horizontal bar of cross
                Rectangle hBar = new Rectangle(
                    bounds.X + 2, bounds.Y + bounds.Height / 2 - 1,
                    bounds.Width - 4, 2
                );
                spriteBatch.Draw(pixelTexture, hBar, Color.White * 0.9f);
                
                // Vertical bar of cross
                Rectangle vBar = new Rectangle(
                    bounds.X + bounds.Width / 2 - 1, bounds.Y + 2,
                    2, bounds.Height - 4
                );
                spriteBatch.Draw(pixelTexture, vBar, Color.White * 0.9f);
            }
        }
    }
}