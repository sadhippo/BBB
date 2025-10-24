using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using BBB.ItemSystem;
using System;

namespace BBB.Pickups
{
    public class ItemPickup : Pickup
    {
        public ItemEffectType ItemType { get; private set; }
        
        protected override int PickupSize => 16; // Larger than other pickups to show importance
        protected override float MaxLifetime => 20f; // Shorter lifetime - items are valuable
        protected override float AttractionSpeed => 180f; // Slower attraction - more deliberate pickup
        protected override float BobSpeed => 2f; // Slow, dramatic bob
        protected override float BobAmount => 6f; // Higher bob for visibility
        protected override float GrowthSpeed => 1f; // Slow growth for dramatic effect
        protected override float FrictionMultiplier => 0.88f; // More friction, settles faster
        
        public ItemPickup(Vector2 startPosition, ItemEffectType itemType) 
            : base(startPosition, GetColorForItemType(itemType), 0.1f) // Start very small
        {
            ItemType = itemType;
        }
        
        private static Color GetColorForItemType(ItemEffectType itemType)
        {
            return itemType switch
            {
                // Movement items - Blue tones
                ItemEffectType.BounceBoots => Color.DeepSkyBlue,
                ItemEffectType.DashCrystal => Color.LightBlue,
                
                // Shooting items - Orange/Red tones
                ItemEffectType.RapidFire => Color.Orange,
                ItemEffectType.MultiShot => Color.OrangeRed,
                ItemEffectType.PiercingRounds => Color.Yellow,
                
                // Elemental items - Themed colors
                ItemEffectType.IceCrystal => Color.Cyan,
                ItemEffectType.ShockOrb => Color.Purple,
                ItemEffectType.ExplosiveCharge => Color.Red,
                ItemEffectType.BurnEffect => Color.DarkOrange,
                
                // Utility items - Green tones
                ItemEffectType.Magnet => Color.LimeGreen,
                
                _ => Color.White
            };
        }
        
        protected override float GetRandomSpeed(Random random)
        {
            return 20f + (float)(random.NextDouble() * 30f); // Slower initial scatter
        }
        
        protected override void DrawGlowEffects(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds)
        {
            // Intense pulsing glow for items
            float pulseIntensity = 0.4f + (float)Math.Sin(_animationTimer * 3f) * 0.3f;
            
            // Multiple glow layers for dramatic effect
            for (int i = 1; i <= 3; i++)
            {
                Rectangle glowBounds = new Rectangle(
                    bounds.X - (i * 2), bounds.Y - (i * 2),
                    bounds.Width + (i * 4), bounds.Height + (i * 4)
                );
                float alpha = pulseIntensity / (i * 1.5f);
                spriteBatch.Draw(pixelTexture, glowBounds, _baseColor * alpha);
            }
        }
        
        protected override void DrawSparkleEffects(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds)
        {
            // Rotating sparkle pattern
            float sparkleTimer = _animationTimer * 4f;
            
            if (sparkleTimer % 1.5f < 0.3f)
            {
                // Draw sparkles at 4 corners rotating around the item
                for (int i = 0; i < 4; i++)
                {
                    float angle = (sparkleTimer + i * MathF.PI / 2f);
                    float sparkleDistance = 12f;
                    
                    Vector2 sparklePos = new Vector2(
                        bounds.Center.X + MathF.Cos(angle) * sparkleDistance,
                        bounds.Center.Y + MathF.Sin(angle) * sparkleDistance
                    );
                    
                    Rectangle sparkleBounds = new Rectangle(
                        (int)sparklePos.X - 2, (int)sparklePos.Y - 2, 4, 4
                    );
                    spriteBatch.Draw(pixelTexture, sparkleBounds, Color.White * 0.9f);
                }
            }
        }
        
        public override void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture)
        {
            if (!IsActive) return;
            
            // Call base draw method
            base.Draw(spriteBatch, pixelTexture);
            
            // Add item-specific inner pattern based on type
            Rectangle bounds = GetBounds();
            DrawItemTypePattern(spriteBatch, pixelTexture, bounds);
        }
        
        private void DrawItemTypePattern(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds)
        {
            if (bounds.Width < 8 || bounds.Height < 8) return; // Too small to draw pattern
            
            Color patternColor = Color.White * 0.8f;
            
            switch (ItemType)
            {
                case ItemEffectType.BounceBoots:
                    // Draw up arrow pattern
                    DrawArrowUp(spriteBatch, pixelTexture, bounds, patternColor);
                    break;
                    
                case ItemEffectType.RapidFire:
                    // Draw multiple dots
                    DrawMultipleDots(spriteBatch, pixelTexture, bounds, patternColor);
                    break;
                    
                case ItemEffectType.MultiShot:
                    // Draw spread pattern
                    DrawSpreadPattern(spriteBatch, pixelTexture, bounds, patternColor);
                    break;
                    

                    
                case ItemEffectType.Magnet:
                    // Draw plus sign
                    DrawPlusSign(spriteBatch, pixelTexture, bounds, patternColor);
                    break;
                    
                default:
                    // Draw simple center dot for other items
                    Rectangle centerDot = new Rectangle(
                        bounds.X + bounds.Width / 2 - 1,
                        bounds.Y + bounds.Height / 2 - 1,
                        2, 2
                    );
                    spriteBatch.Draw(pixelTexture, centerDot, patternColor);
                    break;
            }
        }
        
        private void DrawArrowUp(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds, Color color)
        {
            // Simple up arrow
            Rectangle vLine = new Rectangle(bounds.X + bounds.Width / 2 - 1, bounds.Y + 2, 2, bounds.Height - 6);
            Rectangle hLine = new Rectangle(bounds.X + 2, bounds.Y + bounds.Height / 2 - 1, bounds.Width - 4, 2);
            spriteBatch.Draw(pixelTexture, vLine, color);
            spriteBatch.Draw(pixelTexture, hLine, color);
        }
        
        private void DrawMultipleDots(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds, Color color)
        {
            // Three small dots
            for (int i = 0; i < 3; i++)
            {
                Rectangle dot = new Rectangle(
                    bounds.X + 3 + i * 3,
                    bounds.Y + bounds.Height / 2 - 1,
                    2, 2
                );
                spriteBatch.Draw(pixelTexture, dot, color);
            }
        }
        
        private void DrawSpreadPattern(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds, Color color)
        {
            // Three lines spreading out
            Rectangle centerLine = new Rectangle(bounds.X + bounds.Width / 2 - 1, bounds.Y + 2, 2, bounds.Height - 4);
            Rectangle leftLine = new Rectangle(bounds.X + 2, bounds.Y + 3, 2, bounds.Height - 6);
            Rectangle rightLine = new Rectangle(bounds.X + bounds.Width - 4, bounds.Y + 3, 2, bounds.Height - 6);
            
            spriteBatch.Draw(pixelTexture, centerLine, color);
            spriteBatch.Draw(pixelTexture, leftLine, color);
            spriteBatch.Draw(pixelTexture, rightLine, color);
        }
        
        private void DrawHollowCenter(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds, Color color)
        {
            // Draw border only
            Rectangle topBorder = new Rectangle(bounds.X + 2, bounds.Y + 2, bounds.Width - 4, 1);
            Rectangle bottomBorder = new Rectangle(bounds.X + 2, bounds.Y + bounds.Height - 3, bounds.Width - 4, 1);
            Rectangle leftBorder = new Rectangle(bounds.X + 2, bounds.Y + 2, 1, bounds.Height - 4);
            Rectangle rightBorder = new Rectangle(bounds.X + bounds.Width - 3, bounds.Y + 2, 1, bounds.Height - 4);
            
            spriteBatch.Draw(pixelTexture, topBorder, color);
            spriteBatch.Draw(pixelTexture, bottomBorder, color);
            spriteBatch.Draw(pixelTexture, leftBorder, color);
            spriteBatch.Draw(pixelTexture, rightBorder, color);
        }
        
        private void DrawPlusSign(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds, Color color)
        {
            Rectangle hLine = new Rectangle(bounds.X + 2, bounds.Y + bounds.Height / 2 - 1, bounds.Width - 4, 2);
            Rectangle vLine = new Rectangle(bounds.X + bounds.Width / 2 - 1, bounds.Y + 2, 2, bounds.Height - 4);
            spriteBatch.Draw(pixelTexture, hLine, color);
            spriteBatch.Draw(pixelTexture, vLine, color);
        }
    }
}