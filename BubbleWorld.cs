using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace BBB
{
    public class BubbleWorld
    {
        private Bubble[,] grid;
        private List<Bubble> fallingBubbles;
        private List<BubbleProjectile> projectiles;
        private int gridWidth;
        private int gridHeight;
        private Vector2 worldOffset;
        private Texture2D bubbleTexture;
        private Texture2D bubbleTilesheet;
        private Texture2D backgroundTexture;
        private LevelType currentLevelType;
        private bool _needsStructuralCheck; // Flag to request a structural check next update
        
        public BubbleWorld(int width, int height, Vector2 offset)
        {
            gridWidth = width;
            gridHeight = height;
            worldOffset = offset;
            grid = new Bubble[gridWidth, gridHeight];
            fallingBubbles = new List<Bubble>();
            projectiles = new List<BubbleProjectile>();
        }
        
        public void LoadContent(GraphicsDevice graphicsDevice)
        {
            // Use shared bubble texture from TextureManager (fallback)
            bubbleTexture = TextureManager.CreateCircleTexture(graphicsDevice, Bubble.BUBBLE_SIZE, "bubble");
        }
        
        public void LoadContent(GraphicsDevice graphicsDevice, Texture2D background = null, Texture2D tilesheet = null)
        {
            // Use shared bubble texture from TextureManager (fallback)
            bubbleTexture = TextureManager.CreateCircleTexture(graphicsDevice, Bubble.BUBBLE_SIZE, "bubble");
            bubbleTilesheet = tilesheet;
            backgroundTexture = background;
        }
        
        public void SetBackground(Texture2D background)
        {
            backgroundTexture = background;
        }
        
        public void GenerateLevel(LevelType? levelType = null)
        {
            // Clear existing grid and projectiles
            fallingBubbles.Clear();
            projectiles.Clear();
            
            // Use provided level type or default to Classic
            currentLevelType = levelType ?? LevelType.Classic;
            
            // Use the new level generator
            LevelGenerator.GenerateLevel(grid, gridWidth, gridHeight, currentLevelType, GridToWorldPosition);
        }
        
        public void GenerateRandomLevel(int roundNumber = 1)
        {
            // Generate a random level type based on round progression
            LevelType levelType = LevelGenerator.GetRandomLevelType(roundNumber);
            GenerateLevel(levelType);
        }
        
        public LevelType GetCurrentLevelType()
        {
            return currentLevelType;
        }
        
        public void CreateTestLevel()
        {
            Random random = new Random();
            
            // Fill about 60% of the grid with random bubbles
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (random.NextDouble() < 0.6f)
                    {
                        BubbleColor color = (BubbleColor)random.Next(0, 5); // 0-4 (Red to Purple, excluding Anchor)
                        Vector2 worldPos = GridToWorldPosition(x, y);
                        grid[x, y] = new Bubble(worldPos, color, new Point(x, y));
                    }
                }
            }
            
            // Add some guaranteed groups for testing
            if (gridWidth >= 5 && gridHeight >= 5)
            {
                // Red horizontal group
                for (int i = 0; i < 4; i++)
                {
                    Vector2 worldPos = GridToWorldPosition(i, 2);
                    grid[i, 2] = new Bubble(worldPos, BubbleColor.Red, new Point(i, 2));
                }
                
                // Purple vertical group
                for (int i = 0; i < 3; i++)
                {
                    Vector2 worldPos = GridToWorldPosition(8, i);
                    grid[8, i] = new Bubble(worldPos, BubbleColor.Purple, new Point(8, i));
                }
            }
        }
        
        public Vector2 GridToWorldPosition(int gridX, int gridY)
        {
            return new Vector2(
                worldOffset.X + gridX * Bubble.BUBBLE_SIZE + Bubble.BUBBLE_SIZE / 2,
                worldOffset.Y + gridY * Bubble.BUBBLE_SIZE + Bubble.BUBBLE_SIZE / 2
            );
        }
        
        public Point WorldToGridPosition(Vector2 worldPos)
        {
            return new Point(
                (int)((worldPos.X - worldOffset.X) / Bubble.BUBBLE_SIZE),
                (int)((worldPos.Y - worldOffset.Y) / Bubble.BUBBLE_SIZE)
            );
        }
        
        public bool IsValidGridPosition(int x, int y)
        {
            return x >= 0 && x < gridWidth && y >= 0 && y < gridHeight;
        }
        
        public Bubble GetBubbleAt(int x, int y)
        {
            if (IsValidGridPosition(x, y))
                return grid[x, y];
            return null;
        }
        
        public bool PlaceBubble(Vector2 worldPosition, BubbleColor color)
        {
            Point gridPos = WorldToGridPosition(worldPosition);
            
            if (IsValidGridPosition(gridPos.X, gridPos.Y) && grid[gridPos.X, gridPos.Y] == null)
            {
                // Check if placement is adjacent to an existing bubble
                if (!HasAdjacentBubble(gridPos.X, gridPos.Y))
                {
                    return false; // Can't place in empty space
                }
                
                Vector2 snapPos = GridToWorldPosition(gridPos.X, gridPos.Y);
                grid[gridPos.X, gridPos.Y] = new Bubble(snapPos, color, gridPos);
                
                // Check for matches
                CheckForMatches(gridPos.X, gridPos.Y);
                return true; // Successfully placed
            }
            
            return false; // Failed to place
        }
        
        public void ShootBubble(Vector2 startPosition, Vector2 direction, BubbleColor color)
        {
            BubbleProjectile projectile = new BubbleProjectile(startPosition, direction, color);
            projectiles.Add(projectile);
        }
        
        private bool HasAdjacentBubble(int x, int y)
        {
            // Check all 8 neighbors (including diagonals)
            var neighbors = new Point[]
            {
                new Point(x - 1, y),     // Left
                new Point(x + 1, y),     // Right
                new Point(x, y - 1),     // Up
                new Point(x, y + 1),     // Down
                new Point(x - 1, y - 1), // Top-left diagonal
                new Point(x + 1, y - 1), // Top-right diagonal
                new Point(x - 1, y + 1), // Bottom-left diagonal
                new Point(x + 1, y + 1)  // Bottom-right diagonal
            };
            
            foreach (var neighbor in neighbors)
            {
                if (IsValidGridPosition(neighbor.X, neighbor.Y) && grid[neighbor.X, neighbor.Y] != null)
                {
                    return true;
                }
            }
            
            return false;
        }
        
        public void CheckForMatches(int startX, int startY)
        {
            var bubble = GetBubbleAt(startX, startY);
            if (bubble == null) return;
            
            var connectedBubbles = FindConnectedBubbles(startX, startY, bubble.ColorType);
            
            if (connectedBubbles.Count >= 3)
            {
                // Debug output for matches
                System.Console.WriteLine($"=== MATCH FOUND ===");
                System.Console.WriteLine($"Color: {bubble.ColorType}, Count: {connectedBubbles.Count}");
                System.Console.WriteLine($"Match triggered at grid ({startX}, {startY})");
                foreach (var matchedBubble in connectedBubbles)
                {
                    System.Console.WriteLine($"  - Matched bubble at grid ({matchedBubble.GridPosition.X}, {matchedBubble.GridPosition.Y})");
                }
                System.Console.WriteLine($"==================");
                
                // Start sequential popping animation
                StartSequentialPopping(connectedBubbles);
            }
        }
        
        private void StartSequentialPopping(List<Bubble> bubblesToPop)
        {
            // Sort bubbles by distance from center for a nice popping pattern
            if (bubblesToPop.Count > 0)
            {
                Vector2 center = Vector2.Zero;
                foreach (var bubble in bubblesToPop)
                {
                    center += bubble.Position;
                }
                center /= bubblesToPop.Count;
                
                // Sort by distance from center (closest first)
                bubblesToPop.Sort((a, b) => 
                    Vector2.DistanceSquared(a.Position, center).CompareTo(
                    Vector2.DistanceSquared(b.Position, center)));
            }
            
            // Set up sequential popping delays
            for (int i = 0; i < bubblesToPop.Count; i++)
            {
                bubblesToPop[i].IsMarkedForPopping = true;
                bubblesToPop[i].PopDelay = i * 0.1f; // 0.1s delay between each pop
                bubblesToPop[i].PopTimer = 0;
            }
        }
        
        private List<Bubble> FindConnectedBubbles(int startX, int startY, BubbleColor color)
        {
            var visited = new bool[gridWidth, gridHeight];
            var connected = new List<Bubble>();
            var toCheck = new Queue<Point>();
            
            toCheck.Enqueue(new Point(startX, startY));
            
            while (toCheck.Count > 0)
            {
                var current = toCheck.Dequeue();
                
                if (visited[current.X, current.Y]) continue;
                visited[current.X, current.Y] = true;
                
                var bubble = GetBubbleAt(current.X, current.Y);
                if (bubble == null || bubble.ColorType != color || bubble.IsAnchor) continue;
                
                connected.Add(bubble);
                
                // Check all 8 neighbors (including diagonals)
                var neighbors = new Point[]
                {
                    new Point(current.X - 1, current.Y),     // Left
                    new Point(current.X + 1, current.Y),     // Right
                    new Point(current.X, current.Y - 1),     // Up
                    new Point(current.X, current.Y + 1),     // Down
                    new Point(current.X - 1, current.Y - 1), // Top-left diagonal
                    new Point(current.X + 1, current.Y - 1), // Top-right diagonal
                    new Point(current.X - 1, current.Y + 1), // Bottom-left diagonal
                    new Point(current.X + 1, current.Y + 1)  // Bottom-right diagonal
                };
                
                foreach (var neighbor in neighbors)
                {
                    if (IsValidGridPosition(neighbor.X, neighbor.Y) && !visited[neighbor.X, neighbor.Y])
                    {
                        toCheck.Enqueue(neighbor);
                    }
                }
            }
            
            return connected;
        }
        
        private void CheckForFallingBubbles()
        {
            var anchored = new bool[gridWidth, gridHeight];
            
            // Mark all anchor bubbles as anchored first
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y] != null && grid[x, y].IsAnchor)
                    {
                        MarkAnchored(x, y, anchored);
                    }
                }
            }
            
            // Mark all bubbles connected to edges as anchored
            // Bottom row (floor)
            for (int x = 0; x < gridWidth; x++)
            {
                if (grid[x, gridHeight - 1] != null)
                {
                    MarkAnchored(x, gridHeight - 1, anchored);
                }
            }
            
            // Left wall
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[0, y] != null)
                {
                    MarkAnchored(0, y, anchored);
                }
            }
            
            // Right wall
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[gridWidth - 1, y] != null)
                {
                    MarkAnchored(gridWidth - 1, y, anchored);
                }
            }
            
            // Top row (ceiling)
            for (int x = 0; x < gridWidth; x++)
            {
                if (grid[x, 0] != null)
                {
                    MarkAnchored(x, 0, anchored);
                }
            }
            
            // Count and collect bubbles that would fall for debugging
            var bubblesWouldFall = new List<(int x, int y, BubbleColor color)>();
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y] != null && !anchored[x, y] && !grid[x, y].IsAnchor)
                    {
                        bubblesWouldFall.Add((x, y, grid[x, y].ColorType));
                    }
                }
            }
            
            // Debug output
            if (bubblesWouldFall.Count > 0)
            {
                System.Console.WriteLine($"=== STRUCTURAL CHECK ===");
                System.Console.WriteLine($"Bubbles falling: {bubblesWouldFall.Count}");
                foreach (var bubble in bubblesWouldFall)
                {
                    System.Console.WriteLine($"  - {bubble.color} bubble at grid ({bubble.x}, {bubble.y})");
                }
                System.Console.WriteLine($"========================");
            }
            
            // Any unanchored bubble should fall (except anchors)
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y] != null && !anchored[x, y] && !grid[x, y].IsAnchor)
                    {
                        grid[x, y].StartFalling();
                        fallingBubbles.Add(grid[x, y]);
                        grid[x, y] = null;
                    }
                }
            }
        }
        
        private void MarkAnchored(int x, int y, bool[,] anchored)
        {
            if (!IsValidGridPosition(x, y) || anchored[x, y] || grid[x, y] == null)
                return;
            
            anchored[x, y] = true;
            
            // Check all 8 neighbors (including diagonals)
            MarkAnchored(x - 1, y, anchored);     // Left
            MarkAnchored(x + 1, y, anchored);     // Right
            MarkAnchored(x, y - 1, anchored);     // Up
            MarkAnchored(x, y + 1, anchored);     // Down
            MarkAnchored(x - 1, y - 1, anchored); // Top-left diagonal
            MarkAnchored(x + 1, y - 1, anchored); // Top-right diagonal
            MarkAnchored(x - 1, y + 1, anchored); // Bottom-left diagonal
            MarkAnchored(x + 1, y + 1, anchored); // Bottom-right diagonal
        }
        
        public void Update(GameTime gameTime)
        {
            bool anyBubblesRemoved = false;
            
            // Update grid bubbles and handle popping
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y] != null)
                    {
                        grid[x, y].Update(gameTime);
                        
                        // Remove bubbles that finished popping
                        if (grid[x, y].IsMarkedForRemoval)
                        {
                            grid[x, y] = null;
                            anyBubblesRemoved = true;
                        }
                    }
                }
            }
            
            // Update falling bubbles
            for (int i = fallingBubbles.Count - 1; i >= 0; i--)
            {
                fallingBubbles[i].Update(gameTime);
                
                // Remove bubbles that fell off screen
                if (fallingBubbles[i].Position.Y > 800)
                {
                    fallingBubbles.RemoveAt(i);
                }
            }
            
            // Update projectiles
            UpdateProjectiles(gameTime);
            
            // Check for structural integrity after bubbles are removed
            if (anyBubblesRemoved)
            {
                RequestStructuralCheck();
            }
            
            // Perform structural check if requested
            if (_needsStructuralCheck)
            {
                CheckForFallingBubbles();
                _needsStructuralCheck = false;
            }
        }
        
        public void RequestStructuralCheck()
        {
            _needsStructuralCheck = true;
        }
        
        private void UpdateProjectiles(GameTime gameTime)
        {
            for (int i = projectiles.Count - 1; i >= 0; i--)
            {
                var projectile = projectiles[i];
                projectile.Update(gameTime);
                
                if (!projectile.IsActive)
                {
                    projectiles.RemoveAt(i);
                    continue;
                }
                
                // Check wall collisions
                CheckProjectileWallCollisions(projectile);
                
                // Check bubble collisions
                if (CheckProjectileBubbleCollisions(projectile))
                {
                    // Projectile hit something, place bubble and remove projectile
                    Point gridPos = WorldToGridPosition(projectile.Position);
                    if (IsValidGridPosition(gridPos.X, gridPos.Y) && grid[gridPos.X, gridPos.Y] == null)
                    {
                        Vector2 snapPos = GridToWorldPosition(gridPos.X, gridPos.Y);
                        grid[gridPos.X, gridPos.Y] = new Bubble(snapPos, projectile.ColorType, gridPos);
                        CheckForMatches(gridPos.X, gridPos.Y);
                    }
                    
                    projectiles.RemoveAt(i);
                }
            }
        }
        
        private void CheckProjectileWallCollisions(BubbleProjectile projectile)
        {
            // Check screen boundaries
            if (projectile.Position.X <= worldOffset.X)
            {
                projectile.Position.X = worldOffset.X;
                projectile.BounceHorizontal();
            }
            else if (projectile.Position.X >= worldOffset.X + gridWidth * Bubble.BUBBLE_SIZE)
            {
                projectile.Position.X = worldOffset.X + gridWidth * Bubble.BUBBLE_SIZE;
                projectile.BounceHorizontal();
            }
            
            if (projectile.Position.Y <= worldOffset.Y)
            {
                projectile.Position.Y = worldOffset.Y;
                projectile.BounceVertical();
            }
            else if (projectile.Position.Y >= worldOffset.Y + gridHeight * Bubble.BUBBLE_SIZE)
            {
                projectile.Position.Y = worldOffset.Y + gridHeight * Bubble.BUBBLE_SIZE;
                projectile.BounceVertical();
            }
        }
        
        private bool CheckProjectileBubbleCollisions(BubbleProjectile projectile)
        {
            Rectangle projectileBounds = projectile.GetBounds();
            
            // Check collision with grid bubbles
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y] != null && !grid[x, y].IsFalling)
                    {
                        Rectangle bubbleBounds = grid[x, y].GetBounds();
                        if (projectileBounds.Intersects(bubbleBounds))
                        {
                            return true;
                        }
                    }
                }
            }
            
            return false;
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            // Draw background image if available
            if (backgroundTexture != null)
            {
                // Scale background to fit the virtual resolution
                Rectangle backgroundRect = GameConfig.VirtualBounds;
                spriteBatch.Draw(backgroundTexture, backgroundRect, Color.White);
            }
            
            // Draw grid bubbles
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    var bubble = grid[x, y];
                    if (bubble != null)
                    {
                        DrawBubble(spriteBatch, bubble);
                    }
                }
            }
            
            // Draw falling bubbles
            foreach (var bubble in fallingBubbles)
            {
                DrawBubble(spriteBatch, bubble);
            }
            
            // Draw projectiles
            foreach (var projectile in projectiles)
            {
                projectile.Draw(spriteBatch, bubbleTexture, bubbleTilesheet);
            }
        }
        
        private void DrawBubble(SpriteBatch spriteBatch, Bubble bubble)
        {
            Texture2D textureToUse = bubbleTilesheet ?? bubbleTexture;
            Rectangle? sourceRect = null;
            Color color = Color.White;
            
            if (bubbleTilesheet != null)
            {
                // Use tilesheet with source rectangle
                sourceRect = Bubble.GetTilesheetSourceRect(bubble.ColorType);
            }
            else
            {
                // Fallback to colored circles
                color = Bubble.GetDisplayColor(bubble.ColorType);
            }
            
            Vector2 drawPos = bubble.Position - new Vector2(Bubble.BUBBLE_SIZE / 2, Bubble.BUBBLE_SIZE / 2);
            
            // Apply scaling for pop animation
            if (bubble.PopScale != 1.0f)
            {
                Vector2 origin = new Vector2(Bubble.BUBBLE_SIZE / 2, Bubble.BUBBLE_SIZE / 2);
                Vector2 centerPos = bubble.Position;
                
                spriteBatch.Draw(
                    textureToUse,
                    centerPos,
                    sourceRect,
                    color,
                    0f,
                    origin,
                    bubble.PopScale,
                    SpriteEffects.None,
                    0f
                );
            }
            else
            {
                spriteBatch.Draw(textureToUse, drawPos, sourceRect, color);
            }
        }
        
        public List<Bubble> GetAllBubbles()
        {
            var allBubbles = new List<Bubble>();
            
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    if (grid[x, y] != null)
                        allBubbles.Add(grid[x, y]);
                }
            }
            
            allBubbles.AddRange(fallingBubbles);
            return allBubbles;
        }
        
        public bool DestroyBubbleAt(Point gridPosition)
        {
            if (IsValidGridPosition(gridPosition.X, gridPosition.Y) && grid[gridPosition.X, gridPosition.Y] != null)
            {
                // Don't destroy anchor bubbles
                if (grid[gridPosition.X, gridPosition.Y].IsAnchor)
                {
                    return false;
                }
                
                grid[gridPosition.X, gridPosition.Y] = null;
                RequestStructuralCheck(); // Ensure falling logic runs
                return true;
            }
            return false;
        }
    }
}