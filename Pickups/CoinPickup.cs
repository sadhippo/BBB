using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB.Pickups
{
    public class CoinPickup : Pickup
    {
        public int CoinValue;
        
        protected override int PickupSize => 10;
        protected override float MaxLifetime => 45f;

        protected override float AttractionSpeed => 250f;
        protected override float BobSpeed => 5f;
        protected override float BobAmount => 3f;
        protected override float GrowthSpeed => 2.5f;
        protected override float FrictionMultiplier => 0.93f;
        
        public CoinPickup(Vector2 startPosition, int coinValue = 1) 
            : base(startPosition, Color.Gold, 0.3f)
        {
            CoinValue = coinValue;
        }
        
        protected override float GetRandomSpeed(Random random)
        {
            return 40f + (float)(random.NextDouble() * 60f);
        }
        
        protected override void DrawGlowEffects(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds)
        {
            // More prominent glow for coins
            Rectangle glowBounds = new Rectangle(
                bounds.X - 3, bounds.Y - 3,
                bounds.Width + 6, bounds.Height + 6
            );
            spriteBatch.Draw(pixelTexture, glowBounds, _baseColor * 0.4f);
            
            // Outer glow
            Rectangle outerGlowBounds = new Rectangle(
                bounds.X - 5, bounds.Y - 5,
                bounds.Width + 10, bounds.Height + 10
            );
            spriteBatch.Draw(pixelTexture, outerGlowBounds, _baseColor * 0.15f);
        }
        
        protected override void DrawSparkleEffects(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds)
        {
            // More frequent sparkles for coins
            if (_animationTimer % 0.8f < 0.15f)
            {
                Rectangle sparkleBounds = new Rectangle(
                    bounds.X - 2, bounds.Y - 2,
                    bounds.Width + 4, bounds.Height + 4
                );
                spriteBatch.Draw(pixelTexture, sparkleBounds, Color.White * 0.9f);
            }
        }
        
        public override void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (!IsActive) return;
            
            // Call base draw method
            base.Draw(spriteBatch, pixelTexture);
            
            // Add coin-specific inner highlight
            Rectangle bounds = GetBounds();
            Rectangle highlightBounds = new Rectangle(
                bounds.X + 1, bounds.Y + 1,
                Math.Max(1, bounds.Width - 2), Math.Max(1, bounds.Height - 2)
            );
            spriteBatch.Draw(pixelTexture, highlightBounds, Color.Yellow * 0.6f);
        }
    }
}