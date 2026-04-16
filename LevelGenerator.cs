using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace BBB
{
    public static class LevelGenerator
    {
        private static Random _random = new Random();
        
        public static void GenerateLevel(Bubble[,] grid, int gridWidth, int gridHeight, LevelType levelType, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Clear existing grid
            for (int x = 0; x < gridWidth; x++)
            {
                for (int y = 0; y < gridHeight; y++)
                {
                    grid[x, y] = null;
                }
            }
            
            System.Console.WriteLine($"=== LEVEL GENERATION: {levelType} ===");
            
            switch (levelType)
            {
                case LevelType.Classic:
                    GenerateClassicLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
                case LevelType.WallBarrier:
                    GenerateWallBarrierLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
                case LevelType.DenseWall:
                    GenerateDenseWallLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
                case LevelType.Maze:
                    GenerateMazeLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
                case LevelType.Islands:
                    GenerateIslandsLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
                case LevelType.Vertical:
                    GenerateVerticalLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
                case LevelType.Spiral:
                    GenerateSpiralLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
                case LevelType.Chambers:
                    GenerateChambersLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
                case LevelType.Bridge:
                    GenerateBridgeLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
                default:
                    GenerateClassicLevel(grid, gridWidth, gridHeight, gridToWorldPosition);
                    break;
            }
        }
        
        private static void GenerateClassicLevel(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // This is the current generation logic from BubbleWorld.GenerateLevel()
            
            // 1. Create bottom floor (with some gaps)
            int floorHeight = gridHeight - 1;
            for (int x = 0; x < gridWidth / 2; x++)
            {
                if (_random.NextDouble() < 0.8f) // 80% filled floor
                {
                    BubbleColor color = (BubbleColor)_random.Next(0, 5); // 0-4 (Red to Purple, excluding Anchor)
                    Vector2 worldPos = gridToWorldPosition(x, floorHeight);
                    grid[x, floorHeight] = new Bubble(worldPos, color, new Point(x, floorHeight));
                }
            }
            
            // 2. Create spawn platform (bottom-left, guaranteed safe)
            CreateSpawnPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // 3. Create platforms going upward (staircase-like) with anchor support
            int platformY = gridHeight - 5;
            int platformX = 5;
            
            while (platformY > 2 && platformX < gridWidth - 5)
            {
                CreatePlatformWithAnchor(grid, gridWidth, gridHeight, platformX, platformY, gridToWorldPosition);
                
                // Move to next platform position
                platformX += _random.Next(4, 7);
                platformY -= _random.Next(2, 4);
            }
            
            // 4. Create exit platform (top-right) with anchor support
            CreateExitPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // 5. Add some floating platforms with anchors for variety
            for (int i = 0; i < 5; i++)
            {
                int px = _random.Next(5, gridWidth - 5);
                int py = _random.Next(3, gridHeight - 5);
                CreateSmallPlatformWithAnchor(grid, gridWidth, gridHeight, px, py, gridToWorldPosition);
            }
        }
        
        private static void GenerateWallBarrierLevel(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Create spawn platform (bottom-left)
            CreateSpawnPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create exit platform (top-right)
            CreateExitPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create a big wall across the middle of the level
            int wallX = gridWidth / 2;
            int wallHeight = gridHeight - 4; // Leave some space at top and bottom
            int wallStart = 2;
            
            // Create the main wall with anchor support
            for (int y = wallStart; y < wallStart + wallHeight; y++)
            {
                // Place anchor every few blocks for stability
                bool isAnchor = (y - wallStart) % 4 == 0;
                BubbleColor color = isAnchor ? BubbleColor.Anchor : (BubbleColor)_random.Next(0, 5);
                Vector2 worldPos = gridToWorldPosition(wallX, y);
                grid[wallX, y] = new Bubble(worldPos, color, new Point(wallX, y), isAnchor);
                
                // Make wall thicker (2-3 blocks wide)
                if (wallX + 1 < gridWidth)
                {
                    BubbleColor color2 = (BubbleColor)_random.Next(0, 5);
                    Vector2 worldPos2 = gridToWorldPosition(wallX + 1, y);
                    grid[wallX + 1, y] = new Bubble(worldPos2, color2, new Point(wallX + 1, y));
                }
            }
            
            // Create gaps in the wall that require puzzle-solving
            // Gap near bottom (requires building up)
            int bottomGapY = gridHeight - 6;
            for (int gapY = bottomGapY; gapY < bottomGapY + 2; gapY++)
            {
                grid[wallX, gapY] = null;
                if (wallX + 1 < gridWidth) grid[wallX + 1, gapY] = null;
            }
            
            // Gap near top (requires careful navigation)
            int topGapY = 4;
            for (int gapY = topGapY; gapY < topGapY + 3; gapY++)
            {
                grid[wallX, gapY] = null;
                if (wallX + 1 < gridWidth) grid[wallX + 1, gapY] = null;
            }
            
            // Add platforms on left side to help reach bottom gap
            for (int i = 0; i < 3; i++)
            {
                int px = _random.Next(3, wallX - 2);
                int py = gridHeight - 8 - i * 3;
                CreateSmallPlatformWithAnchor(grid, gridWidth, gridHeight, px, py, gridToWorldPosition);
            }
            
            // Add platforms on right side to help navigate after wall
            for (int i = 0; i < 4; i++)
            {
                int px = _random.Next(wallX + 3, gridWidth - 3);
                int py = _random.Next(3, gridHeight - 3);
                CreateSmallPlatformWithAnchor(grid, gridWidth, gridHeight, px, py, gridToWorldPosition);
            }
            
            // Add some bubble clusters near gaps for building materials
            CreateBubbleCluster(grid, gridWidth, gridHeight, wallX - 4, bottomGapY - 2, 3, 2, gridToWorldPosition);
            CreateBubbleCluster(grid, gridWidth, gridHeight, wallX + 4, topGapY + 1, 2, 3, gridToWorldPosition);
        }
        
        private static void GenerateDenseWallLevel(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Create spawn platform (bottom-left)
            CreateSpawnPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create exit platform (top-right)
            CreateExitPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create multiple dense walls creating a complex barrier system
            int primaryWallX = gridWidth / 2;
            int secondaryWallX1 = gridWidth / 3;
            int secondaryWallX2 = (gridWidth * 2) / 3;
            
            // Primary central wall (tallest and densest)
            CreateDenseWallSection(grid, gridWidth, gridHeight, primaryWallX, 1, gridHeight - 3, 3, gridToWorldPosition);
            
            // Secondary walls (shorter but still challenging)
            CreateDenseWallSection(grid, gridWidth, gridHeight, secondaryWallX1, 4, gridHeight - 6, 2, gridToWorldPosition);
            CreateDenseWallSection(grid, gridWidth, gridHeight, secondaryWallX2, 3, gridHeight - 5, 2, gridToWorldPosition);
            
            // Create very small strategic gaps in the primary wall
            // Bottom gap (tiny - requires precise building)
            int bottomGapY = gridHeight - 4;
            grid[primaryWallX, bottomGapY] = null;
            
            // Middle gap (single bubble hole)
            int middleGapY = gridHeight / 2;
            grid[primaryWallX + 1, middleGapY] = null;
            
            // Top gap (requires climbing and building)
            int topGapY = 3;
            grid[primaryWallX, topGapY] = null;
            grid[primaryWallX + 1, topGapY] = null;
            
            // Create narrow passages between secondary walls
            CreateNarrowPassage(grid, gridWidth, gridHeight, secondaryWallX1 + 2, secondaryWallX2, gridHeight - 8, gridToWorldPosition);
            CreateNarrowPassage(grid, gridWidth, gridHeight, secondaryWallX1 + 2, secondaryWallX2, 6, gridToWorldPosition);
            
            // Add dense bubble clusters for building materials (but make them limited)
            CreateDenseBubbleCluster(grid, gridWidth, gridHeight, 3, bottomGapY - 3, 2, 2, gridToWorldPosition);
            CreateDenseBubbleCluster(grid, gridWidth, gridHeight, primaryWallX - 6, middleGapY - 2, 3, 2, gridToWorldPosition);
            CreateDenseBubbleCluster(grid, gridWidth, gridHeight, primaryWallX + 5, topGapY + 2, 2, 3, gridToWorldPosition);
            
            // Add some challenging stepping stones that require careful navigation
            for (int i = 0; i < 8; i++)
            {
                int px = _random.Next(2, gridWidth - 2);
                int py = _random.Next(2, gridHeight - 2);
                
                // Skip if too close to walls or existing bubbles
                if (Math.Abs(px - primaryWallX) < 2 || Math.Abs(px - secondaryWallX1) < 2 || Math.Abs(px - secondaryWallX2) < 2)
                    continue;
                    
                if (grid[px, py] == null && _random.NextDouble() < 0.6f)
                {
                    // Create single bubble stepping stones (no anchors - more challenging)
                    BubbleColor color = (BubbleColor)_random.Next(0, 5);
                    Vector2 worldPos = gridToWorldPosition(px, py);
                    grid[px, py] = new Bubble(worldPos, color, new Point(px, py));
                }
            }
            
            // Add some tricky overhangs and obstacles
            CreateOverhang(grid, gridWidth, gridHeight, primaryWallX - 3, middleGapY - 1, 2, gridToWorldPosition);
            CreateOverhang(grid, gridWidth, gridHeight, primaryWallX + 4, topGapY + 4, 3, gridToWorldPosition);
        }
        
        private static void GenerateMazeLevel(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Create spawn and exit platforms
            CreateSpawnPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            CreateExitPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create maze-like structure with dense bubble formations
            // Create vertical walls
            for (int x = 6; x < gridWidth - 6; x += 4)
            {
                int wallHeight = _random.Next(8, 15);
                int wallStart = _random.Next(2, gridHeight - wallHeight - 2);
                
                for (int y = wallStart; y < wallStart + wallHeight; y++)
                {
                    if (_random.NextDouble() < 0.85f) // Some gaps for navigation
                    {
                        bool isAnchor = y == wallStart || y == wallStart + wallHeight - 1;
                        BubbleColor color = isAnchor ? BubbleColor.Anchor : (BubbleColor)_random.Next(0, 5);
                        Vector2 worldPos = gridToWorldPosition(x, y);
                        grid[x, y] = new Bubble(worldPos, color, new Point(x, y), isAnchor);
                    }
                }
            }
            
            // Create horizontal passages
            for (int y = 5; y < gridHeight - 5; y += 6)
            {
                int passageLength = _random.Next(8, 12);
                int passageStart = _random.Next(3, gridWidth - passageLength - 3);
                
                for (int x = passageStart; x < passageStart + passageLength; x++)
                {
                    if (_random.NextDouble() < 0.7f)
                    {
                        BubbleColor color = (BubbleColor)_random.Next(0, 5);
                        Vector2 worldPos = gridToWorldPosition(x, y);
                        grid[x, y] = new Bubble(worldPos, color, new Point(x, y));
                    }
                }
            }
            
            // Add connecting platforms
            for (int i = 0; i < 8; i++)
            {
                int px = _random.Next(2, gridWidth - 2);
                int py = _random.Next(2, gridHeight - 2);
                if (grid[px, py] == null) // Don't overwrite existing bubbles
                {
                    CreateSmallPlatformWithAnchor(grid, gridWidth, gridHeight, px, py, gridToWorldPosition);
                }
            }
        }
        
        private static void GenerateIslandsLevel(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Create spawn and exit platforms
            CreateSpawnPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            CreateExitPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create scattered floating islands
            int numIslands = _random.Next(8, 12);
            
            for (int i = 0; i < numIslands; i++)
            {
                int islandX = _random.Next(3, gridWidth - 5);
                int islandY = _random.Next(3, gridHeight - 5);
                int islandWidth = _random.Next(3, 6);
                int islandHeight = _random.Next(2, 4);
                
                // Skip if too close to spawn or exit
                if ((islandX < 8 && islandY > gridHeight - 8) || (islandX > gridWidth - 8 && islandY < 8))
                    continue;
                
                CreateIsland(grid, gridWidth, gridHeight, islandX, islandY, islandWidth, islandHeight, gridToWorldPosition);
            }
            
            // Add some single-bubble stepping stones
            for (int i = 0; i < 15; i++)
            {
                int px = _random.Next(5, gridWidth - 5);
                int py = _random.Next(5, gridHeight - 5);
                
                if (grid[px, py] == null)
                {
                    BubbleColor color = (BubbleColor)_random.Next(0, 5);
                    Vector2 worldPos = gridToWorldPosition(px, py);
                    grid[px, py] = new Bubble(worldPos, color, new Point(px, py));
                }
            }
        }
        
        private static void GenerateVerticalLevel(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Create spawn platform at bottom
            CreateSpawnPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create exit platform at top-center instead of top-right
            int exitX = gridWidth / 2 - 2;
            for (int x = exitX; x < exitX + 4; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    bool isAnchor = (x == exitX || x == exitX + 3) && y == 1;
                    BubbleColor color = isAnchor ? BubbleColor.Anchor : BubbleColor.Green;
                    Vector2 worldPos = gridToWorldPosition(x, y);
                    grid[x, y] = new Bubble(worldPos, color, new Point(x, y), isAnchor);
                }
            }
            
            // Create vertical climbing structure in center
            int centerX = gridWidth / 2;
            
            // Main vertical shaft with platforms
            for (int y = gridHeight - 8; y > 5; y -= 4)
            {
                // Alternating platforms on left and right of center
                bool leftSide = (y / 4) % 2 == 0;
                int platformX = leftSide ? centerX - 3 : centerX + 1;
                
                CreateSmallPlatformWithAnchor(grid, gridWidth, gridHeight, platformX, y, gridToWorldPosition);
                
                // Add some connecting bubbles
                if (y > 8)
                {
                    for (int connectY = y - 3; connectY < y; connectY++)
                    {
                        if (_random.NextDouble() < 0.4f)
                        {
                            int connectX = centerX + _random.Next(-1, 2);
                            if (connectX >= 0 && connectX < gridWidth && grid[connectX, connectY] == null)
                            {
                                BubbleColor color = (BubbleColor)_random.Next(0, 5);
                                Vector2 worldPos = gridToWorldPosition(connectX, connectY);
                                grid[connectX, connectY] = new Bubble(worldPos, color, new Point(connectX, connectY));
                            }
                        }
                    }
                }
            }
            
            // Add side walls with occasional platforms
            for (int y = 5; y < gridHeight - 3; y += 6)
            {
                // Left wall platform
                if (_random.NextDouble() < 0.7f)
                {
                    CreateSmallPlatformWithAnchor(grid, gridWidth, gridHeight, 1, y, gridToWorldPosition);
                }
                
                // Right wall platform
                if (_random.NextDouble() < 0.7f)
                {
                    CreateSmallPlatformWithAnchor(grid, gridWidth, gridHeight, gridWidth - 4, y, gridToWorldPosition);
                }
            }
        }
        
        private static void GenerateSpiralLevel(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Create spawn and exit platforms
            CreateSpawnPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            CreateExitPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create spiral path from bottom-left to top-right
            float centerX = gridWidth / 2f;
            float centerY = gridHeight / 2f;
            float maxRadius = Math.Min(gridWidth, gridHeight) / 3f;
            
            for (float angle = 0; angle < (float)(Math.PI * 4); angle += 0.3f) // 2 full rotations
            {
                float progress = angle / (float)(Math.PI * 4);
                float radius = maxRadius * (0.3f + 0.7f * progress); // Spiral outward
                
                int x = (int)(centerX + (float)Math.Cos(angle) * radius);
                int y = (int)(centerY + (float)Math.Sin(angle) * radius * 0.7f); // Flatten vertically
                
                if (x >= 1 && x < gridWidth - 1 && y >= 1 && y < gridHeight - 1)
                {
                    // Create small platform at this spiral point
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            if (_random.NextDouble() < 0.6f && grid[x + dx, y + dy] == null)
                            {
                                bool isAnchor = dx == 0 && dy == 0 && progress % 0.25f < 0.1f; // Anchor every quarter turn
                                BubbleColor color = isAnchor ? BubbleColor.Anchor : (BubbleColor)_random.Next(0, 5);
                                Vector2 worldPos = gridToWorldPosition(x + dx, y + dy);
                                grid[x + dx, y + dy] = new Bubble(worldPos, color, new Point(x + dx, y + dy), isAnchor);
                            }
                        }
                    }
                }
            }
        }
        
        private static void GenerateChambersLevel(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Create spawn platform
            CreateSpawnPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create 4 chambers connected by passages
            int chamberWidth = gridWidth / 3;
            int chamberHeight = gridHeight / 2;
            
            // Bottom-left chamber (spawn area)
            CreateChamber(grid, gridWidth, gridHeight, 0, gridHeight - chamberHeight, chamberWidth, chamberHeight, gridToWorldPosition);
            
            // Bottom-right chamber
            CreateChamber(grid, gridWidth, gridHeight, gridWidth - chamberWidth, gridHeight - chamberHeight, chamberWidth, chamberHeight, gridToWorldPosition);
            
            // Top-left chamber
            CreateChamber(grid, gridWidth, gridHeight, 0, 0, chamberWidth, chamberHeight, gridToWorldPosition);
            
            // Top-right chamber (exit area)
            CreateChamber(grid, gridWidth, gridHeight, gridWidth - chamberWidth, 0, chamberWidth, chamberHeight, gridToWorldPosition);
            CreateExitPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create connecting passages
            // Horizontal passage (bottom chambers)
            int passageY = gridHeight - chamberHeight / 2;
            for (int x = chamberWidth; x < gridWidth - chamberWidth; x++)
            {
                if (_random.NextDouble() < 0.8f)
                {
                    BubbleColor color = (BubbleColor)_random.Next(0, 5);
                    Vector2 worldPos = gridToWorldPosition(x, passageY);
                    grid[x, passageY] = new Bubble(worldPos, color, new Point(x, passageY));
                }
            }
            
            // Vertical passages (left and right sides)
            int leftPassageX = chamberWidth / 2;
            int rightPassageX = gridWidth - chamberWidth / 2;
            
            for (int y = chamberHeight; y < gridHeight - chamberHeight; y++)
            {
                if (_random.NextDouble() < 0.7f)
                {
                    // Left passage
                    BubbleColor color1 = (BubbleColor)_random.Next(0, 5);
                    Vector2 worldPos1 = gridToWorldPosition(leftPassageX, y);
                    grid[leftPassageX, y] = new Bubble(worldPos1, color1, new Point(leftPassageX, y));
                    
                    // Right passage
                    BubbleColor color2 = (BubbleColor)_random.Next(0, 5);
                    Vector2 worldPos2 = gridToWorldPosition(rightPassageX, y);
                    grid[rightPassageX, y] = new Bubble(worldPos2, color2, new Point(rightPassageX, y));
                }
            }
        }
        
        private static void GenerateBridgeLevel(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Create spawn platform
            CreateSpawnPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            CreateExitPlatform(grid, gridWidth, gridHeight, gridToWorldPosition);
            
            // Create a long horizontal level with gaps that need bridging
            int bridgeY = gridHeight / 2;
            
            // Create platform segments with gaps
            int segmentLength = 4;
            int gapLength = 3;
            
            for (int x = 5; x < gridWidth - 5; x += segmentLength + gapLength)
            {
                // Create platform segment
                for (int segX = x; segX < x + segmentLength && segX < gridWidth - 5; segX++)
                {
                    bool isAnchor = segX == x || segX == x + segmentLength - 1;
                    BubbleColor color = isAnchor ? BubbleColor.Anchor : (BubbleColor)_random.Next(0, 5);
                    Vector2 worldPos = gridToWorldPosition(segX, bridgeY);
                    grid[segX, bridgeY] = new Bubble(worldPos, color, new Point(segX, bridgeY), isAnchor);
                    
                    // Add some vertical support
                    if (_random.NextDouble() < 0.5f && bridgeY + 1 < gridHeight)
                    {
                        BubbleColor supportColor = (BubbleColor)_random.Next(0, 5);
                        Vector2 supportPos = gridToWorldPosition(segX, bridgeY + 1);
                        grid[segX, bridgeY + 1] = new Bubble(supportPos, supportColor, new Point(segX, bridgeY + 1));
                    }
                }
            }
            
            // Add bubble material clusters near gaps for bridge building
            for (int x = 8; x < gridWidth - 8; x += segmentLength + gapLength)
            {
                int clusterX = x + segmentLength + 1;
                int clusterY = bridgeY - 3;
                
                if (clusterX < gridWidth - 2 && clusterY > 2)
                {
                    CreateBubbleCluster(grid, gridWidth, gridHeight, clusterX, clusterY, 2, 3, gridToWorldPosition);
                }
            }
            
            // Add upper and lower platforms for alternative routes
            for (int i = 0; i < 6; i++)
            {
                int px = _random.Next(8, gridWidth - 8);
                int py = _random.Next(2, bridgeY - 2); // Upper platforms
                CreateSmallPlatformWithAnchor(grid, gridWidth, gridHeight, px, py, gridToWorldPosition);
                
                py = _random.Next(bridgeY + 3, gridHeight - 3); // Lower platforms
                CreateSmallPlatformWithAnchor(grid, gridWidth, gridHeight, px, py, gridToWorldPosition);
            }
        }
        
        // Helper methods
        private static void CreateSpawnPlatform(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Add an anchor block for spawn platform stability
            Vector2 spawnAnchor = gridToWorldPosition(2, gridHeight - 2);
            grid[2, gridHeight - 2] = new Bubble(spawnAnchor, BubbleColor.Anchor, new Point(2, gridHeight - 2), true);
            
            // Create spawn platform
            for (int x = 0; x < 5; x++)
            {
                for (int y = gridHeight - 2; y < gridHeight; y++)
                {
                    if (grid[x, y] == null) // Don't overwrite anchor
                    {
                        BubbleColor color = (BubbleColor)_random.Next(0, 3); // Use fewer colors for easier matching
                        Vector2 worldPos = gridToWorldPosition(x, y);
                        grid[x, y] = new Bubble(worldPos, color, new Point(x, y));
                    }
                }
            }
            
            // Clear safety zone above spawn
            for (int x = 0; x < 5; x++)
            {
                for (int y = 0; y < gridHeight - 2; y++)
                {
                    grid[x, y] = null;
                }
            }
        }
        
        private static void CreateExitPlatform(Bubble[,] grid, int gridWidth, int gridHeight, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Place anchor blocks first
            Vector2 exitAnchor1 = gridToWorldPosition(gridWidth - 5, 0);
            grid[gridWidth - 5, 0] = new Bubble(exitAnchor1, BubbleColor.Anchor, new Point(gridWidth - 5, 0), true);
            Vector2 exitAnchor2 = gridToWorldPosition(gridWidth - 3, 1);
            grid[gridWidth - 3, 1] = new Bubble(exitAnchor2, BubbleColor.Anchor, new Point(gridWidth - 3, 1), true);
            
            // Create exit platform around anchors
            for (int x = gridWidth - 5; x < gridWidth; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    if (grid[x, y] == null) // Don't overwrite anchors
                    {
                        BubbleColor color = BubbleColor.Green; // Green = exit color
                        Vector2 worldPos = gridToWorldPosition(x, y);
                        grid[x, y] = new Bubble(worldPos, color, new Point(x, y));
                    }
                }
            }
        }
        
        private static void CreatePlatformWithAnchor(Bubble[,] grid, int gridWidth, int gridHeight, int platformX, int platformY, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Place an anchor block first
            Vector2 anchorPos = gridToWorldPosition(platformX, platformY);
            grid[platformX, platformY] = new Bubble(anchorPos, BubbleColor.Anchor, new Point(platformX, platformY), true);
            
            // Create a platform around the anchor
            int platformWidth = _random.Next(3, 6);
            int platformHeight = _random.Next(1, 3);
            
            for (int x = 0; x < platformWidth && platformX + x < gridWidth; x++)
            {
                for (int y = 0; y < platformHeight && platformY + y < gridHeight; y++)
                {
                    if (grid[platformX + x, platformY + y] == null && _random.NextDouble() < 0.85f)
                    {
                        BubbleColor color = (BubbleColor)_random.Next(0, 5); // 0-4 (Red to Purple, excluding Anchor)
                        Vector2 worldPos = gridToWorldPosition(platformX + x, platformY + y);
                        grid[platformX + x, platformY + y] = new Bubble(worldPos, color, new Point(platformX + x, platformY + y));
                    }
                }
            }
        }
        
        private static void CreateSmallPlatformWithAnchor(Bubble[,] grid, int gridWidth, int gridHeight, int px, int py, Func<int, int, Vector2> gridToWorldPosition)
        {
            if (px < 0 || px >= gridWidth || py < 0 || py >= gridHeight) return;
            
            // Place anchor first (only if spot is empty)
            if (grid[px, py] == null)
            {
                Vector2 anchorPos = gridToWorldPosition(px, py);
                grid[px, py] = new Bubble(anchorPos, BubbleColor.Anchor, new Point(px, py), true);
            }
            
            // Add bubbles around anchor (only in empty spots)
            int width = _random.Next(2, 5);
            for (int x = 1; x < width && px + x < gridWidth; x++)
            {
                if (grid[px + x, py] == null)
                {
                    BubbleColor color = (BubbleColor)_random.Next(0, 5); // 0-4 (Red to Purple, excluding Anchor)
                    Vector2 worldPos = gridToWorldPosition(px + x, py);
                    grid[px + x, py] = new Bubble(worldPos, color, new Point(px + x, py));
                }
            }
        }
        
        private static void CreateBubbleCluster(Bubble[,] grid, int gridWidth, int gridHeight, int startX, int startY, int width, int height, Func<int, int, Vector2> gridToWorldPosition)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int gridX = startX + x;
                    int gridY = startY + y;
                    
                    if (gridX >= 0 && gridX < gridWidth && gridY >= 0 && gridY < gridHeight && grid[gridX, gridY] == null)
                    {
                        if (_random.NextDouble() < 0.8f)
                        {
                            BubbleColor color = (BubbleColor)_random.Next(0, 5);
                            Vector2 worldPos = gridToWorldPosition(gridX, gridY);
                            grid[gridX, gridY] = new Bubble(worldPos, color, new Point(gridX, gridY));
                        }
                    }
                }
            }
        }
        
        private static void CreateIsland(Bubble[,] grid, int gridWidth, int gridHeight, int startX, int startY, int width, int height, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Place anchor in center of island
            int anchorX = startX + width / 2;
            int anchorY = startY + height / 2;
            
            if (anchorX < gridWidth && anchorY < gridHeight)
            {
                Vector2 anchorPos = gridToWorldPosition(anchorX, anchorY);
                grid[anchorX, anchorY] = new Bubble(anchorPos, BubbleColor.Anchor, new Point(anchorX, anchorY), true);
            }
            
            // Fill island around anchor
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int gridX = startX + x;
                    int gridY = startY + y;
                    
                    if (gridX >= 0 && gridX < gridWidth && gridY >= 0 && gridY < gridHeight && grid[gridX, gridY] == null)
                    {
                        if (_random.NextDouble() < 0.9f)
                        {
                            BubbleColor color = (BubbleColor)_random.Next(0, 5);
                            Vector2 worldPos = gridToWorldPosition(gridX, gridY);
                            grid[gridX, gridY] = new Bubble(worldPos, color, new Point(gridX, gridY));
                        }
                    }
                }
            }
        }
        
        private static void CreateChamber(Bubble[,] grid, int gridWidth, int gridHeight, int startX, int startY, int width, int height, Func<int, int, Vector2> gridToWorldPosition)
        {
            // Create chamber walls (outline)
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int gridX = startX + x;
                    int gridY = startY + y;
                    
                    if (gridX >= 0 && gridX < gridWidth && gridY >= 0 && gridY < gridHeight)
                    {
                        // Only place bubbles on the edges (walls) and some interior platforms
                        bool isWall = x == 0 || x == width - 1 || y == 0 || y == height - 1;
                        bool isInteriorPlatform = !isWall && _random.NextDouble() < 0.3f;
                        
                        if (isWall || isInteriorPlatform)
                        {
                            bool isAnchor = isWall && ((x == 0 && y == height / 2) || (x == width - 1 && y == height / 2));
                            BubbleColor color = isAnchor ? BubbleColor.Anchor : (BubbleColor)_random.Next(0, 5);
                            Vector2 worldPos = gridToWorldPosition(gridX, gridY);
                            grid[gridX, gridY] = new Bubble(worldPos, color, new Point(gridX, gridY), isAnchor);
                        }
                    }
                }
            }
        }
        
        public static LevelType GetRandomLevelType()
        {
            var levelTypes = Enum.GetValues<LevelType>();
            return levelTypes[_random.Next(levelTypes.Length)];
        }
        
        public static LevelType GetRandomLevelType(int roundNumber)
        {
            // Introduce level types gradually based on round number
            var availableTypes = new List<LevelType> { LevelType.Classic };
            
            if (roundNumber >= 2) availableTypes.Add(LevelType.Islands);
            if (roundNumber >= 3) availableTypes.Add(LevelType.WallBarrier);
            if (roundNumber >= 4) availableTypes.Add(LevelType.Vertical);
            if (roundNumber >= 5) availableTypes.Add(LevelType.DenseWall);
            if (roundNumber >= 6) availableTypes.Add(LevelType.Bridge);
            if (roundNumber >= 7) availableTypes.Add(LevelType.Maze);
            if (roundNumber >= 8) availableTypes.Add(LevelType.Spiral);
            if (roundNumber >= 9) availableTypes.Add(LevelType.Chambers);
            
            return availableTypes[_random.Next(availableTypes.Count)];
        }
        
        // Helper methods for DenseWall level
        private static void CreateDenseWallSection(Bubble[,] grid, int gridWidth, int gridHeight, int startX, int startY, int height, int thickness, Func<int, int, Vector2> gridToWorldPosition)
        {
            for (int x = 0; x < thickness && startX + x < gridWidth; x++)
            {
                for (int y = 0; y < height && startY + y < gridHeight; y++)
                {
                    int gridX = startX + x;
                    int gridY = startY + y;
                    
                    if (gridX >= 0 && gridX < gridWidth && gridY >= 0 && gridY < gridHeight)
                    {
                        // Place anchor every 4 blocks vertically for stability
                        bool isAnchor = y % 4 == 0 && x == thickness / 2;
                        BubbleColor color = isAnchor ? BubbleColor.Anchor : (BubbleColor)_random.Next(0, 5);
                        Vector2 worldPos = gridToWorldPosition(gridX, gridY);
                        grid[gridX, gridY] = new Bubble(worldPos, color, new Point(gridX, gridY), isAnchor);
                    }
                }
            }
        }
        
        private static void CreateNarrowPassage(Bubble[,] grid, int gridWidth, int gridHeight, int startX, int endX, int y, Func<int, int, Vector2> gridToWorldPosition)
        {
            for (int x = startX; x < endX && x < gridWidth; x++)
            {
                if (x >= 0 && y >= 0 && y < gridHeight && _random.NextDouble() < 0.7f)
                {
                    BubbleColor color = (BubbleColor)_random.Next(0, 5);
                    Vector2 worldPos = gridToWorldPosition(x, y);
                    grid[x, y] = new Bubble(worldPos, color, new Point(x, y));
                }
            }
        }
        
        private static void CreateDenseBubbleCluster(Bubble[,] grid, int gridWidth, int gridHeight, int startX, int startY, int width, int height, Func<int, int, Vector2> gridToWorldPosition)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int gridX = startX + x;
                    int gridY = startY + y;
                    
                    if (gridX >= 0 && gridX < gridWidth && gridY >= 0 && gridY < gridHeight && grid[gridX, gridY] == null)
                    {
                        // Higher density than regular clusters
                        if (_random.NextDouble() < 0.95f)
                        {
                            BubbleColor color = (BubbleColor)_random.Next(0, 5);
                            Vector2 worldPos = gridToWorldPosition(gridX, gridY);
                            grid[gridX, gridY] = new Bubble(worldPos, color, new Point(gridX, gridY));
                        }
                    }
                }
            }
        }
        
        private static void CreateOverhang(Bubble[,] grid, int gridWidth, int gridHeight, int startX, int startY, int length, Func<int, int, Vector2> gridToWorldPosition)
        {
            for (int x = 0; x < length; x++)
            {
                int gridX = startX + x;
                int gridY = startY;
                
                if (gridX >= 0 && gridX < gridWidth && gridY >= 0 && gridY < gridHeight && grid[gridX, gridY] == null)
                {
                    // Create overhanging bubbles that make navigation trickier
                    BubbleColor color = (BubbleColor)_random.Next(0, 5);
                    Vector2 worldPos = gridToWorldPosition(gridX, gridY);
                    grid[gridX, gridY] = new Bubble(worldPos, color, new Point(gridX, gridY));
                    
                    // Add some supporting bubbles below (but not all - creates challenge)
                    if (_random.NextDouble() < 0.4f && gridY + 1 < gridHeight)
                    {
                        BubbleColor supportColor = (BubbleColor)_random.Next(0, 5);
                        Vector2 supportPos = gridToWorldPosition(gridX, gridY + 1);
                        grid[gridX, gridY + 1] = new Bubble(supportPos, supportColor, new Point(gridX, gridY + 1));
                    }
                }
            }
        }
    }
}