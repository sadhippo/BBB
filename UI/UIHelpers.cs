using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BBB.UI
{
    /// <summary>
    /// Shared UI drawing utilities used across all screens
    /// </summary>
    public static class UIHelpers
    {
        public static void DrawBorder(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle rect, Color color, int thickness)
        {
            // Top
            spriteBatch.Draw(pixelTexture, new Rectangle(rect.X, rect.Y, rect.Width, thickness), color);
            // Bottom
            spriteBatch.Draw(pixelTexture, new Rectangle(rect.X, rect.Bottom - thickness, rect.Width, thickness), color);
            // Left
            spriteBatch.Draw(pixelTexture, new Rectangle(rect.X, rect.Y, thickness, rect.Height), color);
            // Right
            spriteBatch.Draw(pixelTexture, new Rectangle(rect.Right - thickness, rect.Y, thickness, rect.Height), color);
        }
        
        public static void DrawText(SpriteBatch spriteBatch, SpriteFont font, string text, int x, int y, Color color, float scale = 1.0f)
        {
            Vector2 position = new Vector2(x, y);
            Vector2 scaleVector = new Vector2(scale, scale);
            
            // Draw text with slight shadow for better readability
            spriteBatch.DrawString(font, text, position + Vector2.One, Color.Black * 0.5f, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
        }
        
        public static void DrawTextCentered(SpriteBatch spriteBatch, SpriteFont font, string text, int centerX, int y, Color color, float scale = 1.0f)
        {
            Vector2 textSize = font.MeasureString(text) * scale;
            Vector2 position = new Vector2(centerX - textSize.X / 2, y);
            Vector2 scaleVector = new Vector2(scale, scale);
            
            // Draw text with slight shadow for better readability
            spriteBatch.DrawString(font, text, position + Vector2.One, Color.Black * 0.5f, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
        }
        
        public static void DrawMenuButton(SpriteBatch spriteBatch, Texture2D pixelTexture, SpriteFont font, 
            Rectangle bounds, string text, Color backgroundColor, Color textColor, bool isHovered)
        {
            // Draw button background with hover effect
            Color bgColor = isHovered ? backgroundColor * 1.2f : backgroundColor * 0.8f;
            spriteBatch.Draw(pixelTexture, bounds, bgColor);
            
            // Draw button border
            Color borderColor = isHovered ? Color.White : backgroundColor;
            DrawBorder(spriteBatch, pixelTexture, bounds, borderColor, 2);
            
            // Draw button text centered
            Vector2 textSize = font.MeasureString(text);
            Vector2 textPos = new Vector2(
                bounds.X + (bounds.Width - textSize.X) / 2,
                bounds.Y + (bounds.Height - textSize.Y) / 2
            );
            
            Color finalTextColor = isHovered ? Color.White : textColor;
            spriteBatch.DrawString(font, text, textPos + Vector2.One, Color.Black * 0.5f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, textPos, finalTextColor, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
        
        public static Vector2 ScreenToVirtualCoordinates(Vector2 screenPos, Rectangle destinationRectangle)
        {
            float virtualX = (screenPos.X - destinationRectangle.X) * GameConfig.VIRTUAL_WIDTH / destinationRectangle.Width;
            float virtualY = (screenPos.Y - destinationRectangle.Y) * GameConfig.VIRTUAL_HEIGHT / destinationRectangle.Height;
            
            return new Vector2(virtualX, virtualY);
        }
        
        public static void DrawCircle(SpriteBatch spriteBatch, Texture2D pixelTexture, Vector2 center, float radius, Color color, int segments = 32)
        {
            // Draw filled circle using triangles
            for (int i = 0; i < segments; i++)
            {
                float angle1 = (float)(i * 2 * System.Math.PI / segments);
                float angle2 = (float)((i + 1) * 2 * System.Math.PI / segments);
                
                Vector2 p1 = center + new Vector2((float)System.Math.Cos(angle1) * radius, (float)System.Math.Sin(angle1) * radius);
                Vector2 p2 = center + new Vector2((float)System.Math.Cos(angle2) * radius, (float)System.Math.Sin(angle2) * radius);
                
                // Draw line from center to edge (creates filled circle)
                DrawLine(spriteBatch, pixelTexture, center, p1, color, 2);
            }
        }
        
        public static void DrawCircleOutline(SpriteBatch spriteBatch, Texture2D pixelTexture, Vector2 center, float radius, Color color, int thickness = 2, int segments = 32)
        {
            // Draw circle outline
            for (int i = 0; i < segments; i++)
            {
                float angle1 = (float)(i * 2 * System.Math.PI / segments);
                float angle2 = (float)((i + 1) * 2 * System.Math.PI / segments);
                
                Vector2 p1 = center + new Vector2((float)System.Math.Cos(angle1) * radius, (float)System.Math.Sin(angle1) * radius);
                Vector2 p2 = center + new Vector2((float)System.Math.Cos(angle2) * radius, (float)System.Math.Sin(angle2) * radius);
                
                DrawLine(spriteBatch, pixelTexture, p1, p2, color, thickness);
            }
        }
        
        private static void DrawLine(SpriteBatch spriteBatch, Texture2D pixelTexture, Vector2 start, Vector2 end, Color color, int thickness)
        {
            Vector2 edge = end - start;
            float angle = (float)System.Math.Atan2(edge.Y, edge.X);
            
            spriteBatch.Draw(pixelTexture,
                new Rectangle((int)start.X, (int)start.Y, (int)edge.Length(), thickness),
                null,
                color,
                angle,
                new Vector2(0, 0.5f),
                SpriteEffects.None,
                0);
        }
    }
    
    /// <summary>
    /// Simple button class for menu interactions
    /// </summary>
    public class MenuButton
    {
        public Rectangle Bounds { get; }
        public string Action { get; }
        
        public MenuButton(Rectangle bounds, string action)
        {
            Bounds = bounds;
            Action = action;
        }
    }
}
