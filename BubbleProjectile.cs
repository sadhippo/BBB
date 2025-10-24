using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB
{
    public class BubbleProjectile
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public BubbleColor ColorType;
        public bool IsActive;
        public float Scale;
        public float LifeTime;
        
        private const float PROJECTILE_SPEED = 400f;
        private const float MAX_SCALE = 1.0f;
        private const float SCALE_SPEED = 3.0f; // How fast it grows to full size
        private const float MAX_LIFETIME = 10f; // Max time before auto-removal
        
        public BubbleProjectile(Vector2 startPosition, Vector2 direction, BubbleColor color)
        {
            Position = startPosition;
            Velocity = Vector2.Normalize(direction) * PROJECTILE_SPEED;
            ColorType = color;
            IsActive = true;
            Scale = 0.1f; // Start small
            LifeTime = 0f;
        }
        
        public void Update(GameTime gameTime)
        {
            if (!IsActive) return;
            
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            LifeTime += deltaTime;
            
            // Grow to full size
            if (Scale < MAX_SCALE)
            {
                Scale += SCALE_SPEED * deltaTime;
                if (Scale > MAX_SCALE)
                    Scale = MAX_SCALE;
            }
            
            // Move projectile
            Position += Velocity * deltaTime;
            
            // Remove if too old
            if (LifeTime > MAX_LIFETIME)
            {
                IsActive = false;
            }
        }
        
        public void BounceHorizontal()
        {
            Velocity.X = -Velocity.X;
        }
        
        public void BounceVertical()
        {
            Velocity.Y = -Velocity.Y;
        }
        
        public Rectangle GetBounds()
        {
            int size = (int)(Bubble.BUBBLE_SIZE * Scale);
            return new Rectangle(
                (int)(Position.X - size / 2),
                (int)(Position.Y - size / 2),
                size,
                size
            );
        }
        
        public void Draw(SpriteBatch spriteBatch, Texture2D bubbleTexture, Texture2D bubbleTilesheet = null)
        {
            if (!IsActive) return;
            
            Texture2D textureToUse = bubbleTilesheet ?? bubbleTexture;
            Rectangle? sourceRect = null;
            Color color = Color.White;
            
            if (bubbleTilesheet != null)
            {
                // Use tilesheet with source rectangle
                sourceRect = Bubble.GetTilesheetSourceRect(ColorType);
            }
            else
            {
                // Fallback to colored circles
                color = Bubble.GetDisplayColor(ColorType);
            }
            
            Vector2 origin = new Vector2(Bubble.BUBBLE_SIZE / 2, Bubble.BUBBLE_SIZE / 2);
            
            spriteBatch.Draw(
                textureToUse,
                Position,
                sourceRect,
                color,
                0f,
                origin,
                Scale,
                SpriteEffects.None,
                0f
            );
        }
    }
}