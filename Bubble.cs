using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BBB
{
    public enum BubbleColor
    {
        Red,
        Green,
        Yellow,
        Orange,
        Purple,
        Anchor  // Grey, indestructible anchor blocks
    }

    public class Bubble
    {
        public Vector2 Position;
        public BubbleColor ColorType;
        public bool IsAttached;
        public bool IsMarkedForRemoval;
        public bool IsFalling;
        public Point GridPosition;
        public Vector2 Velocity;
        public bool IsAnchor;  // Indestructible anchor blocks
        
        // Animation properties
        public bool IsMarkedForPopping;
        public float PopDelay;
        public float PopTimer;
        public float PopScale = 1.0f;
        
        public const int BUBBLE_SIZE = 32;
        
        public Bubble(Vector2 position, BubbleColor color, Point gridPosition, bool isAnchor = false)
        {
            Position = position;
            ColorType = color;
            GridPosition = gridPosition;
            IsAttached = true;
            IsMarkedForRemoval = false;
            IsFalling = false;
            Velocity = Vector2.Zero;
            IsAnchor = isAnchor || color == BubbleColor.Anchor;
            IsMarkedForPopping = false;
            PopDelay = 0;
            PopTimer = 0;
        }
        
        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            if (IsFalling)
            {
                Velocity.Y += 400f * deltaTime; // Gravity
                Position += Velocity * deltaTime;
            }
            
            // Handle popping animation
            if (IsMarkedForPopping)
            {
                PopTimer += deltaTime;
                
                if (PopTimer >= PopDelay)
                {
                    // Start pop animation - scale up then mark for removal
                    float popProgress = (PopTimer - PopDelay) / 0.2f; // 0.2s pop animation
                    
                    if (popProgress < 0.5f)
                    {
                        // Scale up phase
                        PopScale = 1.0f + (popProgress * 0.4f); // Scale to 1.2x
                    }
                    else if (popProgress < 1.0f)
                    {
                        // Scale down phase
                        PopScale = 1.2f - ((popProgress - 0.5f) * 2.4f); // Scale back to 0
                    }
                    else
                    {
                        // Animation complete
                        IsMarkedForRemoval = true;
                    }
                }
            }
        }
        
        public void StartFalling()
        {
            IsFalling = true;
            IsAttached = false;
        }
        
        public Rectangle GetBounds()
        {
            return new Rectangle(
                (int)(Position.X - BUBBLE_SIZE / 2),
                (int)(Position.Y - BUBBLE_SIZE / 2),
                BUBBLE_SIZE,
                BUBBLE_SIZE
            );
        }
        
        public static Color GetDisplayColor(BubbleColor bubbleColor)
        {
            switch (bubbleColor)
            {
                case BubbleColor.Red: 
                    return Color.Red;
                case BubbleColor.Green: 
                    return Color.Green;
                case BubbleColor.Yellow: 
                    return Color.Yellow;
                case BubbleColor.Orange: 
                    return Color.Orange;
                case BubbleColor.Purple: 
                    return Color.Purple;
                case BubbleColor.Anchor:
                    return new Color(128, 128, 128); // Grey
                default: 
                    return Color.White;
            }
        }
        
        public static Rectangle GetTilesheetSourceRect(BubbleColor bubbleColor)
        {
            // Tilesheet layout: vertical, 6 tiles
            // (0,0) grey anchor, (1,0) red, (2,0) green, (3,0) yellow, (4,0) orange, (5,0) purple
            int tileIndex = bubbleColor switch
            {
                BubbleColor.Anchor => 0,
                BubbleColor.Red => 1,
                BubbleColor.Green => 2,
                BubbleColor.Yellow => 3,
                BubbleColor.Orange => 4,
                BubbleColor.Purple => 5,
                _ => 0
            };
            
            return new Rectangle(0, tileIndex * BUBBLE_SIZE, BUBBLE_SIZE, BUBBLE_SIZE);
        }
    }
}