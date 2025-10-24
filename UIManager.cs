using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Linq;
using System.Collections.Generic;

namespace BBB
{
    public enum UIScreen
    {
        None,
        MainMenu,
        Stats,
        LevelUp,
        Pause,
        GameOver,
        Victory
    }
    
    public class UIManager
    {
        private UIScreen _currentScreen = UIScreen.None;
        private Player _player;
        private CombatManager _combatManager;
        private Texture2D _pixelTexture;
        private SpriteFont _font;
        private SpriteFont _largeFont;
        private KeyboardState _previousKeyboardState;
        private MouseState _previousMouseState;
        private GameStateManager _gameStateManager;
        private LevelUpManager _levelUpManager;
        
        // Input consumption system
        private bool _mouseClickConsumed = false;
        
        // Menu button system
        private List<MenuButton> _currentMenuButtons = new List<MenuButton>();
        
        // Virtual resolution scaling (these need to be set from Game1)
        private Rectangle _destinationRectangle;
        
        public UIManager(Player player, CombatManager combatManager, Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont, GameStateManager gameStateManager)
        {
            _player = player;
            _combatManager = combatManager;
            _pixelTexture = pixelTexture;
            _font = font;
            _largeFont = largeFont;
            _gameStateManager = gameStateManager;
            _previousKeyboardState = Keyboard.GetState();
            _previousMouseState = Mouse.GetState();
            
            // Calculate destination rectangle for virtual resolution
            CalculateDestinationRectangle();
            
            // Initialize level up manager
            _levelUpManager = new LevelUpManager();
            _levelUpManager.OnUpgradeSelected += OnUpgradeSelected;
            
            // Subscribe to player level up events
            _player.Stats.OnLevelUp += OnPlayerLevelUp;
        }
        
        public void Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();
            var mouseState = Mouse.GetState();
            
            // Reset mouse click consumption at the start of each frame
            _mouseClickConsumed = false;
            
            // Update level up manager and check if it consumed input
            bool levelUpWasActive = _levelUpManager.IsActive;
            _levelUpManager.Update(gameTime);
            
            // If level-up was active and a click occurred, mark it as consumed
            if (levelUpWasActive && mouseState.LeftButton == ButtonState.Pressed && 
                _previousMouseState.LeftButton == ButtonState.Released)
            {
                _mouseClickConsumed = true;
            }
            
            // Handle mouse interactions with menu buttons
            HandleMouseInput(mouseState);
            
            // Show main menu when in main menu state
            if (_gameStateManager.IsMainMenu && _currentScreen != UIScreen.MainMenu)
            {
                _currentScreen = UIScreen.MainMenu;
            }
            
            // Show game over screen when player dies
            if (_gameStateManager.IsGameOver && _currentScreen != UIScreen.GameOver)
            {
                _currentScreen = UIScreen.GameOver;
            }
            
            // Show victory screen when player wins
            if (_gameStateManager.IsVictory && _currentScreen != UIScreen.Victory)
            {
                _currentScreen = UIScreen.Victory;
            }
            
            // Only allow normal UI switching when not in game over, victory, main menu, or level up state
            if (!_gameStateManager.IsGameOver && !_gameStateManager.IsVictory && !_gameStateManager.IsMainMenu && !_levelUpManager.IsActive)
            {
                // Handle screen switching
                if (keyboardState.IsKeyDown(Keys.S) && !_previousKeyboardState.IsKeyDown(Keys.S))
                {
                    _currentScreen = _currentScreen == UIScreen.Stats ? UIScreen.None : UIScreen.Stats;
                }
                
                if (keyboardState.IsKeyDown(Keys.P) && !_previousKeyboardState.IsKeyDown(Keys.P))
                {
                    _currentScreen = _currentScreen == UIScreen.Pause ? UIScreen.None : UIScreen.Pause;
                }
                
                if (keyboardState.IsKeyDown(Keys.Escape) && !_previousKeyboardState.IsKeyDown(Keys.Escape))
                {
                    _currentScreen = UIScreen.None;
                }
            }
            
            _previousKeyboardState = keyboardState;
            _previousMouseState = mouseState;
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            // Draw level up screen if active (takes priority)
            if (_levelUpManager.IsActive)
            {
                DrawHUD(spriteBatch); // Draw HUD behind level up screen
                _levelUpManager.Draw(spriteBatch, _pixelTexture, _font, _largeFont);
                return;
            }
            
            switch (_currentScreen)
            {
                case UIScreen.MainMenu:
                    DrawMainMenuScreen(spriteBatch);
                    break;
                case UIScreen.Stats:
                    DrawStatsScreen(spriteBatch);
                    break;
                case UIScreen.Pause:
                    DrawPauseScreen(spriteBatch);
                    break;
                case UIScreen.LevelUp:
                    DrawLevelUpScreen(spriteBatch);
                    break;
                case UIScreen.GameOver:
                    DrawGameOverScreen(spriteBatch);
                    break;
                case UIScreen.Victory:
                    DrawVictoryScreen(spriteBatch);
                    break;
                case UIScreen.None:
                    _currentMenuButtons.Clear(); // Clear any menu buttons when showing HUD
                    DrawHUD(spriteBatch);
                    break;
            }
        }
        
        private void DrawHUD(SpriteBatch spriteBatch)
        {
            // Draw minimal HUD - just essential info
            DrawTopXPBar(spriteBatch);
            DrawPlayerHUDContainer(spriteBatch);
            DrawQuickStats(spriteBatch);
        }
        
        private void DrawStatsScreen(SpriteBatch spriteBatch)
        {
            _currentMenuButtons.Clear(); // Stats screen doesn't use menu buttons
            
            // Semi-transparent overlay
            Rectangle overlay = GameConfig.VirtualBounds;
            spriteBatch.Draw(_pixelTexture, overlay, Color.Black * 0.8f);
            
            // Main stats panel
            int panelWidth = 600;
            int panelHeight = 500;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = (GameConfig.VIRTUAL_HEIGHT - panelHeight) / 2;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.DarkBlue * 0.9f);
            
            // Panel border
            DrawBorder(spriteBatch, panel, Color.Cyan, 3);
            
            // Title
            DrawTextCentered(spriteBatch, "PLAYER STATS", panelX + panelWidth / 2, panelY + 30, Color.Gold, 1.0f, true);
            
            // Stats content
            int startX = panelX + 40;
            int startY = panelY + 80;
            int columnWidth = 250;
            
            // Left column - Combat Stats
            DrawText(spriteBatch, "COMBAT", startX, startY, Color.Red, 1.0f, true);
            DrawBorder(spriteBatch, new Rectangle(startX, startY + 10, 60, 1), Color.Red, 1);
            
            DrawText(spriteBatch, "HEALTH:", startX, startY + 25, Color.White);
            DrawText(spriteBatch, $"{_player.Stats.Health}/{_player.Stats.MaxHealth}", startX + 80, startY + 25, Color.LightGreen);
            
            DrawText(spriteBatch, "ARMOR:", startX, startY + 40, Color.White);
            DrawText(spriteBatch, _player.Stats.Armor.ToString(), startX + 80, startY + 40, Color.Silver);
            
            DrawText(spriteBatch, "DAMAGE:", startX, startY + 55, Color.White);
            DrawText(spriteBatch, _player.Stats.ProjectileDamage.ToString("F0"), startX + 80, startY + 55, Color.Orange);
            
            DrawText(spriteBatch, "FIRE RATE:", startX, startY + 70, Color.White);
            DrawText(spriteBatch, _player.Stats.FireRate.ToString("F1") + "/S", startX + 100, startY + 70, Color.Yellow);
            
            DrawText(spriteBatch, "PROJECTILES:", startX, startY + 85, Color.White);
            DrawText(spriteBatch, _player.Stats.ProjectileCount.ToString(), startX + 120, startY + 85, Color.Magenta);
            
            DrawText(spriteBatch, "PROJ SPEED:", startX, startY + 100, Color.White);
            DrawText(spriteBatch, _player.Stats.ProjectileSpeed.ToString("F0"), startX + 110, startY + 100, Color.Cyan);
            
            // Right column - Movement & Progression
            int rightX = startX + columnWidth;
            DrawText(spriteBatch, "MOVEMENT", rightX, startY, Color.Green, 1.0f, true);
            DrawBorder(spriteBatch, new Rectangle(rightX, startY + 10, 80, 1), Color.Green, 1);
            
            DrawText(spriteBatch, "SPEED:", rightX, startY + 25, Color.White);
            DrawText(spriteBatch, _player.Stats.MoveSpeed.ToString("F0"), rightX + 70, startY + 25, Color.Cyan);
            
            DrawText(spriteBatch, "JUMP POWER:", rightX, startY + 40, Color.White);
            DrawText(spriteBatch, _player.Stats.JumpHeight.ToString("F1") + "X", rightX + 110, startY + 40, Color.LightGreen);
            
            DrawText(spriteBatch, "MAX JUMPS:", rightX, startY + 55, Color.White);
            DrawText(spriteBatch, _player.Stats.MaxJumps.ToString(), rightX + 100, startY + 55, Color.LimeGreen);
            
            // Progression section
            DrawText(spriteBatch, "PROGRESSION", rightX, startY + 85, Color.Gold, 1.0f, true);
            DrawBorder(spriteBatch, new Rectangle(rightX, startY + 95, 100, 1), Color.Gold, 1);
            
            DrawText(spriteBatch, "LEVEL:", rightX, startY + 110, Color.White);
            DrawText(spriteBatch, _player.Stats.Level.ToString(), rightX + 60, startY + 110, Color.Gold);
            
            DrawText(spriteBatch, "XP:", rightX, startY + 125, Color.White);
            DrawText(spriteBatch, $"{_player.Stats.XP}/{_player.Stats.XPToNextLevel}", rightX + 30, startY + 125, Color.CornflowerBlue);
            
            DrawText(spriteBatch, "TOTAL XP:", rightX, startY + 140, Color.White);
            DrawText(spriteBatch, _player.Stats.GetTotalXP().ToString(), rightX + 80, startY + 140, Color.LightBlue);
            
            DrawText(spriteBatch, "COINS:", rightX, startY + 155, Color.White);
            DrawText(spriteBatch, _player.Stats.Coins.ToString(), rightX + 60, startY + 155, Color.Gold);
            
            // Active item effects
            var activeEffects = _player.ItemEffects.GetActiveEffects();
            if (activeEffects.Count > 0)
            {
                DrawText(spriteBatch, "ACTIVE ITEMS", startX, startY + 180, Color.Purple, 1.0f, true);
                DrawBorder(spriteBatch, new Rectangle(startX, startY + 190, 100, 1), Color.Purple, 1);
                
                for (int i = 0; i < Math.Min(activeEffects.Count, 3); i++) // Show max 3 effects
                {
                    var effect = activeEffects[i];
                    string itemName = BBB.ItemSystem.ItemEffectFactory.GetItemName(effect.Type);
                    string timeLeft = $"{effect.RemainingTime:F1}s";
                    
                    DrawText(spriteBatch, itemName + ":", startX, startY + 205 + i * 15, Color.White);
                    DrawText(spriteBatch, timeLeft, startX + 120, startY + 205 + i * 15, Color.Purple);
                }
                
                // Combat info at bottom (moved down)
                DrawText(spriteBatch, "CURRENT BATTLE", startX, startY + 260, Color.Orange, 1.0f, true);
                DrawBorder(spriteBatch, new Rectangle(startX, startY + 270, 120, 1), Color.Orange, 1);
            }
            else
            {
                // Combat info at bottom (original position)
                DrawText(spriteBatch, "CURRENT BATTLE", startX, startY + 180, Color.Orange, 1.0f, true);
                DrawBorder(spriteBatch, new Rectangle(startX, startY + 190, 120, 1), Color.Orange, 1);
            }
            
            var yOffset = activeEffects.Count > 0 ? 80 : 0; // Adjust position based on item effects
            
            DrawText(spriteBatch, "ENEMIES:", startX, startY + 205 + yOffset, Color.White);
            DrawText(spriteBatch, _combatManager.GetAliveEnemyCount().ToString(), startX + 80, startY + 205 + yOffset, Color.Red);
            
            DrawText(spriteBatch, "PROJECTILES:", startX + 150, startY + 205 + yOffset, Color.White);
            DrawText(spriteBatch, _combatManager.GetProjectileCount().ToString(), startX + 270, startY + 205 + yOffset, Color.Yellow);
            
            DrawText(spriteBatch, "XP ORBS:", startX, startY + 220 + yOffset, Color.White);
            DrawText(spriteBatch, _combatManager.GetXPPickupCount().ToString(), startX + 80, startY + 220 + yOffset, Color.CornflowerBlue);
            
            DrawText(spriteBatch, "COINS:", startX + 150, startY + 220 + yOffset, Color.White);
            DrawText(spriteBatch, _combatManager.GetCoinPickupCount().ToString(), startX + 210, startY + 220 + yOffset, Color.Gold);
            
            // Scaling info
            var scalingInfo = _combatManager.GetScalingDebugInfo();
            DrawText(spriteBatch, "SCALING INFO", startX, startY + 240 + yOffset, Color.Cyan, 1.0f, true);
            DrawBorder(spriteBatch, new Rectangle(startX, startY + 250 + yOffset, 120, 1), Color.Cyan, 1);
            
            DrawText(spriteBatch, "ROUND TIME:", startX, startY + 265 + yOffset, Color.White);
            DrawText(spriteBatch, $"{scalingInfo.RoundTime:F1}s", startX + 100, startY + 265 + yOffset, Color.Cyan);
            
            DrawText(spriteBatch, "SPAWN RATE:", startX, startY + 280 + yOffset, Color.White);
            DrawText(spriteBatch, $"{scalingInfo.SpawnInterval:F1}s", startX + 100, startY + 280 + yOffset, Color.Cyan);
            
            DrawText(spriteBatch, "ENEMY HP:", startX + 150, startY + 265 + yOffset, Color.White);
            DrawText(spriteBatch, $"{scalingInfo.EnemyHealth:F0}", startX + 230, startY + 265 + yOffset, Color.Cyan);
            
            DrawText(spriteBatch, "ENEMY DMG:", startX + 150, startY + 280 + yOffset, Color.White);
            DrawText(spriteBatch, $"{scalingInfo.EnemyDamage:F0}", startX + 240, startY + 280, Color.Cyan);
            
            // Instructions
            DrawText(spriteBatch, "S-CLOSE STATS  ESC-CLOSE ALL  1-6 UPGRADE STATS", panelX + 20, panelY + panelHeight - 40, Color.Gray);
        }
        
        private void DrawPauseScreen(SpriteBatch spriteBatch)
        {
            _currentMenuButtons.Clear(); // Pause screen doesn't use menu buttons
            
            // Semi-transparent overlay
            Rectangle overlay = GameConfig.VirtualBounds;
            spriteBatch.Draw(_pixelTexture, overlay, Color.Black * 0.7f);
            
            // Pause panel
            int panelWidth = 400;
            int panelHeight = 300;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = (GameConfig.VIRTUAL_HEIGHT - panelHeight) / 2;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.DarkGray * 0.9f);
            DrawBorder(spriteBatch, panel, Color.White, 2);
            
            // Title
            DrawTextCentered(spriteBatch, "PAUSED", panelX + panelWidth / 2, panelY + 50, Color.White, 1.0f, true);
            
            // Controls
            int startY = panelY + 100;
            DrawText(spriteBatch, "P - RESUME", panelX + 50, startY, Color.White);
            DrawText(spriteBatch, "S - STATS SCREEN", panelX + 50, startY + 20, Color.Cyan);
            DrawText(spriteBatch, "F - MELEE ATTACK", panelX + 50, startY + 40, Color.Orange);
            DrawText(spriteBatch, "1-6 - UPGRADES", panelX + 50, startY + 60, Color.Yellow);
            
            // Enemy adjustment controls
            DrawText(spriteBatch, "ENEMY TWEAKS:", panelX + 50, startY + 90, Color.Orange);
            DrawText(spriteBatch, "F1/F2 - Speed Down/Up", panelX + 50, startY + 105, Color.Gray);
            DrawText(spriteBatch, "F3/F4 - Health Down/Up", panelX + 50, startY + 120, Color.Gray);
            DrawText(spriteBatch, "F5/F6 - Easy/Hard Mode", panelX + 50, startY + 135, Color.Gray);
            DrawText(spriteBatch, "F7 - Reset All", panelX + 50, startY + 150, Color.Gray);
            
            DrawText(spriteBatch, "ESC - CLOSE MENUS", panelX + 50, startY + 175, Color.Gray);
        }
        
        private void DrawMainMenuScreen(SpriteBatch spriteBatch)
        {
            // Full screen background
            Rectangle overlay = GameConfig.VirtualBounds;
            spriteBatch.Draw(_pixelTexture, overlay, Color.DarkBlue * 0.95f);
            
            // Title panel
            int titleY = 80;
            DrawTextCentered(spriteBatch, "BUBBLE BATTLE BONANZA", GameConfig.VIRTUAL_WIDTH / 2, titleY, Color.Cyan, 1.5f, true);
            DrawTextCentered(spriteBatch, "A Platformer Adventure", GameConfig.VIRTUAL_WIDTH / 2, titleY + 40, Color.LightBlue, 0.9f);
            
            // Menu panel
            int panelWidth = 450;
            int panelHeight = 320;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = 160;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.Black * 0.7f);
            DrawBorder(spriteBatch, panel, Color.Cyan, 3);
            
            // Start button
            _currentMenuButtons.Clear();
            int buttonWidth = 180;
            int buttonHeight = 40;
            int menuY = panelY + 30;
            
            Rectangle startButton = new Rectangle(panelX + (panelWidth - buttonWidth) / 2, menuY, buttonWidth, buttonHeight);
            DrawMenuButton(spriteBatch, startButton, "START GAME", Color.Gold, Color.White);
            _currentMenuButtons.Add(new MenuButton(startButton, "start"));
            
            // Game info
            menuY += 60;
            DrawTextCentered(spriteBatch, "HOW TO PLAY", GameConfig.VIRTUAL_WIDTH / 2, menuY, Color.Yellow, 0.9f, true);
            
            menuY += 25;
            DrawTextCentered(spriteBatch, "Arrow Keys - Move & Jump", GameConfig.VIRTUAL_WIDTH / 2, menuY, Color.White, 0.8f);
            
            menuY += 20;
            DrawTextCentered(spriteBatch, "SPACE - Shoot Bubbles", GameConfig.VIRTUAL_WIDTH / 2, menuY, Color.White, 0.8f);
            
            menuY += 20;
            DrawTextCentered(spriteBatch, "F - Melee Attack", GameConfig.VIRTUAL_WIDTH / 2, menuY, Color.White, 0.8f);
            
            menuY += 20;
            DrawTextCentered(spriteBatch, "CTRL - Crouch", GameConfig.VIRTUAL_WIDTH / 2, menuY, Color.White, 0.8f);
            
            menuY += 30;
            DrawTextCentered(spriteBatch, "Reach the gold circle to win!", GameConfig.VIRTUAL_WIDTH / 2, menuY, Color.Gold, 0.9f);
            
            // Exit button
            Rectangle exitButton = new Rectangle(panelX + (panelWidth - buttonWidth) / 2, panelY + panelHeight - 50, buttonWidth, 35);
            DrawMenuButton(spriteBatch, exitButton, "EXIT GAME", Color.Gray, Color.White);
            _currentMenuButtons.Add(new MenuButton(exitButton, "exit"));
            
            System.Console.WriteLine($"Created EXIT button at {exitButton}");
        }
        
        private void DrawLevelUpScreen(SpriteBatch spriteBatch)
        {
            // TODO: Implement Hades-style upgrade picker
            // This will be called when player levels up
        }
        
        private void DrawGameOverScreen(SpriteBatch spriteBatch)
        {
            // Full screen overlay
            Rectangle overlay = GameConfig.VirtualBounds;
            spriteBatch.Draw(_pixelTexture, overlay, Color.Black * 0.8f);
            
            // Game over panel
            int panelWidth = 400;
            int panelHeight = 350;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = (GameConfig.VIRTUAL_HEIGHT - panelHeight) / 2;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.DarkRed * 0.9f);
            DrawBorder(spriteBatch, panel, Color.Red, 3);
            
            // Game Over title
            DrawTextCentered(spriteBatch, "GAME OVER", panelX + panelWidth / 2, panelY + 40, Color.Red, 1.2f, true);
            
            // Final stats
            int statsY = panelY + 100;
            DrawTextCentered(spriteBatch, "FINAL STATS", panelX + panelWidth / 2, statsY, Color.White, 1.0f, true);
            
            statsY += 40;
            DrawTextCentered(spriteBatch, $"Level Reached: {_player.Stats.Level}", panelX + panelWidth / 2, statsY, Color.Gold);
            
            statsY += 25;
            DrawTextCentered(spriteBatch, $"Total XP Earned: {_player.Stats.GetTotalXP()}", panelX + panelWidth / 2, statsY, Color.Cyan);
            
            statsY += 25;
            DrawTextCentered(spriteBatch, $"Coins Collected: {_player.Stats.Coins}", panelX + panelWidth / 2, statsY, Color.Gold);
            
            statsY += 25;
            DrawTextCentered(spriteBatch, $"Enemies Defeated: {_combatManager.GetEnemiesKilled()}", panelX + panelWidth / 2, statsY, Color.Orange);
            
            // Menu buttons
            if (_gameStateManager.CanShowRestartPrompt())
            {
                _currentMenuButtons.Clear();
                
                // Restart button
                int buttonWidth = 200;
                int buttonHeight = 40;
                int buttonSpacing = 50;
                
                statsY += 70;
                Rectangle restartButton = new Rectangle(panelX + (panelWidth - buttonWidth) / 2, statsY, buttonWidth, buttonHeight);
                DrawMenuButton(spriteBatch, restartButton, "Restart Game", Color.Orange, Color.White);
                _currentMenuButtons.Add(new MenuButton(restartButton, "restart"));
                
                // Return to menu button
                statsY += buttonSpacing;
                Rectangle menuButton = new Rectangle(panelX + (panelWidth - buttonWidth) / 2, statsY, buttonWidth, buttonHeight);
                DrawMenuButton(spriteBatch, menuButton, "Return to Menu", Color.Cyan, Color.White);
                _currentMenuButtons.Add(new MenuButton(menuButton, "menu"));
                
                // Exit button
                statsY += buttonSpacing;
                Rectangle exitButton = new Rectangle(panelX + (panelWidth - buttonWidth) / 2, statsY, buttonWidth, buttonHeight);
                DrawMenuButton(spriteBatch, exitButton, "Exit Game", Color.Gray, Color.White);
                _currentMenuButtons.Add(new MenuButton(exitButton, "exit"));
            }
            else
            {
                // Show countdown or "processing" message
                statsY += 60;
                DrawTextCentered(spriteBatch, "...", panelX + panelWidth / 2, statsY, Color.Gray, 1.0f, true);
                _currentMenuButtons.Clear();
            }
        }
        
        private void DrawVictoryScreen(SpriteBatch spriteBatch)
        {
            if (spriteBatch == null || _pixelTexture == null) return;
            
            try
            {
                // Full screen overlay with celebration colors
                Rectangle overlay = GameConfig.VirtualBounds;
                spriteBatch.Draw(_pixelTexture, overlay, Color.DarkBlue * 0.8f);
            
            // Victory panel
            int panelWidth = 600;
            int panelHeight = 450;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = (GameConfig.VIRTUAL_HEIGHT - panelHeight) / 2;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.DarkGreen * 0.9f);
            DrawBorder(spriteBatch, panel, Color.Gold, 4);
            
            // Victory title with celebration
            DrawTextCentered(spriteBatch, "ROUND COMPLETE!", panelX + panelWidth / 2, panelY + 30, Color.Gold, 1.5f, true);
            DrawTextCentered(spriteBatch, "You reached the goal! Progress saved!", panelX + panelWidth / 2, panelY + 70, Color.LightGreen, 1.0f);
            
            // Achievement stats
            int statsY = panelY + 120;
            DrawTextCentered(spriteBatch, "ACHIEVEMENT UNLOCKED", panelX + panelWidth / 2, statsY, Color.Yellow, 1.0f, true);
            
            statsY += 40;
            DrawTextCentered(spriteBatch, $"Final Level: {_player.Stats.Level}", panelX + panelWidth / 2, statsY, Color.Cyan);
            
            statsY += 25;
            DrawTextCentered(spriteBatch, $"Total XP Earned: {_player.Stats.GetTotalXP()}", panelX + panelWidth / 2, statsY, Color.LightBlue);
            
            statsY += 25;
            DrawTextCentered(spriteBatch, $"Coins Collected: {_player.Stats.Coins}", panelX + panelWidth / 2, statsY, Color.Gold);
            
            statsY += 25;
            DrawTextCentered(spriteBatch, $"Enemies Defeated: {_combatManager.GetEnemiesKilled()}", panelX + panelWidth / 2, statsY, Color.Orange);
            
            statsY += 25;
            DrawTextCentered(spriteBatch, $"Health Remaining: {_player.Stats.Health}/{_player.Stats.MaxHealth}", panelX + panelWidth / 2, statsY, Color.LightGreen);
            
            // Celebration message
            statsY += 50;
            DrawTextCentered(spriteBatch, "Congratulations, Bubble Master!", panelX + panelWidth / 2, statsY, Color.Gold, 1.1f);
            
            // Menu buttons
            if (_gameStateManager.CanShowRestartPrompt())
            {
                _currentMenuButtons.Clear();
                
                // Next round button (primary action)
                int buttonWidth = 220;
                int buttonHeight = 40;
                int buttonSpacing = 50;
                
                statsY += 60;
                Rectangle nextRoundButton = new Rectangle(panelX + (panelWidth - buttonWidth) / 2, statsY, buttonWidth, buttonHeight);
                DrawMenuButton(spriteBatch, nextRoundButton, "Next Round", Color.LimeGreen, Color.White);
                _currentMenuButtons.Add(new MenuButton(nextRoundButton, "nextround"));
                
                // Restart button
                statsY += buttonSpacing;
                Rectangle restartButton = new Rectangle(panelX + (panelWidth - buttonWidth) / 2, statsY, buttonWidth, buttonHeight);
                DrawMenuButton(spriteBatch, restartButton, "Restart Game", Color.Orange, Color.White);
                _currentMenuButtons.Add(new MenuButton(restartButton, "restart"));
                
                // Exit button
                statsY += buttonSpacing;
                Rectangle exitButton = new Rectangle(panelX + (panelWidth - buttonWidth) / 2, statsY, buttonWidth, buttonHeight);
                DrawMenuButton(spriteBatch, exitButton, "Exit Game", Color.Gray, Color.White);
                _currentMenuButtons.Add(new MenuButton(exitButton, "exit"));
            }
            else
            {
                // Show celebration message
                statsY += 60;
                DrawTextCentered(spriteBatch, "✨ AMAZING! ✨", panelX + panelWidth / 2, statsY, Color.Yellow, 1.0f, true);
                _currentMenuButtons.Clear();
            }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error drawing victory screen: {ex.Message}");
                // Draw a simple fallback message
                DrawTextCentered(spriteBatch, "VICTORY!", GameConfig.VIRTUAL_WIDTH / 2, GameConfig.VIRTUAL_HEIGHT / 2, Color.Gold, 2.0f, true);
            }
        }
        
        private void DrawPlayerHUDContainer(SpriteBatch spriteBatch)
        {
            // HUD container dimensions and position (bottom right) - smaller now without XP bar
            int hudWidth = 250;
            int hudHeight = 120;
            int hudX = GameConfig.VIRTUAL_WIDTH - hudWidth - 12;
            int hudY = GameConfig.VIRTUAL_HEIGHT - hudHeight - 12;
            
            // Draw HUD background container
            Rectangle hudContainer = new Rectangle(hudX, hudY, hudWidth, hudHeight);
            spriteBatch.Draw(_pixelTexture, hudContainer, Color.Black * 0.8f);
            DrawBorder(spriteBatch, hudContainer, Color.White, 3);
            
            // Draw HUD elements inside container with more padding
            int contentX = hudX + 15;
            int contentY = hudY + 15;
            
            // Health bar
            DrawHealthBarInContainer(spriteBatch, contentX, contentY);
            
            // Buff bar (under health bar)
            DrawBuffBar(spriteBatch, contentX, contentY + 25);
            
            // Ammo/Bubble color indicator
            DrawAmmoIndicatorInContainer(spriteBatch, contentX, contentY + 40);
            
            // Coins with larger text
            DrawText(spriteBatch, $"Coins: {_player.Stats.Coins}", contentX, contentY + 85, Color.Gold, 1.0f);
        }
        
        private void DrawHealthBarInContainer(SpriteBatch spriteBatch, int x, int y)
        {
            int barWidth = 180;
            int barHeight = 18;
            
            // Label with larger text
            DrawText(spriteBatch, "Health:", x, y - 3, Color.White, 1.0f);
            
            // Bar position (offset for label)
            int barX = x + 55;
            
            // Background
            Rectangle bgRect = new Rectangle(barX, y, barWidth, barHeight);
            spriteBatch.Draw(_pixelTexture, bgRect, Color.DarkRed);
            
            // Health
            float healthPercent = (float)_player.Stats.Health / _player.Stats.MaxHealth;
            int healthWidth = (int)(barWidth * healthPercent);
            
            if (healthWidth > 0)
            {
                Color healthColor = Color.Lerp(Color.Red, Color.Green, healthPercent);
                Rectangle healthRect = new Rectangle(barX, y, healthWidth, barHeight);
                spriteBatch.Draw(_pixelTexture, healthRect, healthColor);
            }
            
            // Health text overlay with larger font
            string healthText = $"{_player.Stats.Health}/{_player.Stats.MaxHealth}";
            Vector2 textSize = _font.MeasureString(healthText) * 0.9f;
            Vector2 textPos = new Vector2(barX + (barWidth - textSize.X) / 2, y + 2);
            DrawText(spriteBatch, healthText, (int)textPos.X, (int)textPos.Y, Color.White, 0.9f);
            
            DrawBorder(spriteBatch, new Rectangle(barX - 2, y - 2, barWidth + 4, barHeight + 4), Color.White, 2);
        }
        
        private void DrawBuffBar(SpriteBatch spriteBatch, int x, int y)
        {
            var activeEffects = _player.ItemEffects.GetActiveEffects();
            if (activeEffects.Count == 0) return;
            
            // Buff squares configuration
            int squareSize = 12;
            int spacing = 2;
            int startX = x + 55; // Align with health bar
            
            for (int i = 0; i < activeEffects.Count; i++)
            {
                var effect = activeEffects[i];
                int squareX = startX + i * (squareSize + spacing);
                
                // Get color based on item type
                Color buffColor = GetBuffColor(effect.Type);
                
                // Calculate alpha based on remaining time (fade out in last 2 seconds)
                float alpha = 1.0f;
                if (effect.RemainingTime < 2.0f)
                {
                    alpha = 0.3f + 0.7f * (effect.RemainingTime / 2.0f);
                }
                
                // Draw buff square
                Rectangle buffRect = new Rectangle(squareX, y, squareSize, squareSize);
                spriteBatch.Draw(_pixelTexture, buffRect, buffColor * alpha);
                
                // Draw border
                DrawBorder(spriteBatch, new Rectangle(squareX - 1, y - 1, squareSize + 2, squareSize + 2), Color.White * alpha, 1);
                
                // Draw progress bar at bottom of square (shows remaining time)
                float progress = effect.GetProgress();
                int progressWidth = (int)(squareSize * progress);
                if (progressWidth > 0)
                {
                    Rectangle progressRect = new Rectangle(squareX, y + squareSize - 2, progressWidth, 2);
                    spriteBatch.Draw(_pixelTexture, progressRect, Color.White * alpha);
                }
            }
        }
        
        private Color GetBuffColor(BBB.ItemSystem.ItemEffectType effectType)
        {
            return effectType switch
            {
                // Movement items - Blue tones
                BBB.ItemSystem.ItemEffectType.BounceBoots => Color.DeepSkyBlue,
                BBB.ItemSystem.ItemEffectType.DashCrystal => Color.LightBlue,
                
                // Shooting items - Orange/Red tones
                BBB.ItemSystem.ItemEffectType.RapidFire => Color.Orange,
                BBB.ItemSystem.ItemEffectType.MultiShot => Color.OrangeRed,
                BBB.ItemSystem.ItemEffectType.PiercingRounds => Color.Yellow,
                
                // Elemental items - Themed colors
                BBB.ItemSystem.ItemEffectType.IceCrystal => Color.Cyan,
                BBB.ItemSystem.ItemEffectType.ShockOrb => Color.Purple,
                BBB.ItemSystem.ItemEffectType.ExplosiveCharge => Color.Red,
                BBB.ItemSystem.ItemEffectType.BurnEffect => Color.DarkOrange,
                
                // Utility items - Green tones
                BBB.ItemSystem.ItemEffectType.Magnet => Color.LimeGreen,
                
                _ => Color.White
            };
        }
        
        private void DrawTopXPBar(SpriteBatch spriteBatch)
        {
            // Full-width XP bar at the top of the screen
            int barWidth = GameConfig.VIRTUAL_WIDTH;
            int barHeight = 20;
            int barX = 0;
            int barY = 0;
            
            // Background
            Rectangle bgRect = new Rectangle(barX, barY, barWidth, barHeight);
            spriteBatch.Draw(_pixelTexture, bgRect, Color.Black * 0.7f);
            
            // XP progress
            float xpPercent = _player.Stats.GetXPProgress();
            int xpWidth = (int)(barWidth * xpPercent);
            
            if (xpWidth > 0)
            {
                Rectangle xpRect = new Rectangle(barX, barY, xpWidth, barHeight);
                spriteBatch.Draw(_pixelTexture, xpRect, Color.Cyan);
            }
            
            // XP text overlay centered
            string xpText = $"Level {_player.Stats.Level} - XP: {_player.Stats.XP}/{_player.Stats.XPToNextLevel}";
            Vector2 textSize = _font.MeasureString(xpText);
            Vector2 textPos = new Vector2((barWidth - textSize.X) / 2, barY + 2);
            DrawText(spriteBatch, xpText, (int)textPos.X, (int)textPos.Y, Color.White, 1.0f);
            
            // Bottom border
            spriteBatch.Draw(_pixelTexture, new Rectangle(barX, barY + barHeight - 2, barWidth, 2), Color.Cyan);
        }
        
        private void DrawAmmoIndicatorInContainer(SpriteBatch spriteBatch, int x, int y)
        {
            // Get or create circle texture for bubbles
            Texture2D circleTexture = TextureManager.GetTexture("bubble_circle");
            if (circleTexture == null)
            {
                circleTexture = TextureManager.CreateCircleTexture(spriteBatch.GraphicsDevice, 32, "bubble_circle");
            }
            
            // Draw "Ammo:" label
            DrawText(spriteBatch, "Ammo:", x, y + 8, Color.White, 1.0f);
            
            // Draw current bubble as a large circle
            Color currentColor = Bubble.GetDisplayColor(_player.CurrentBubbleColor);
            Rectangle currentBubbleRect = new Rectangle(x + 60, y, 32, 32);
            spriteBatch.Draw(circleTexture, currentBubbleRect, currentColor);
            
            // Draw lineup of next bubbles as small circles
            int lineupX = x + 100;
            int lineupY = y + 4;
            int smallBubbleSize = 12;
            int spacing = 14;
            
            var bubbleQueue = _player.BubbleQueue.ToArray();
            int bubblesShown = 0;
            
            // Skip the first bubble (it's the current one we already drew)
            for (int i = 1; i < bubbleQueue.Length && bubblesShown < 5; i++)
            {
                Color bubbleColor = Bubble.GetDisplayColor(bubbleQueue[i]);
                Rectangle smallBubbleRect = new Rectangle(
                    lineupX + (bubblesShown * spacing),
                    lineupY + 12,
                    smallBubbleSize,
                    smallBubbleSize
                );
                
                // Create or get small circle texture
                Texture2D smallCircle = TextureManager.GetTexture("bubble_circle_small");
                if (smallCircle == null)
                {
                    smallCircle = TextureManager.CreateCircleTexture(spriteBatch.GraphicsDevice, 12, "bubble_circle_small");
                }
                
                spriteBatch.Draw(smallCircle, smallBubbleRect, bubbleColor);
                bubblesShown++;
            }
            
            // Draw ammo count
            DrawText(spriteBatch, _player.AmmoCount.ToString(), x + 180, y + 8, Color.Yellow, 1.2f);
        }
        
        private void DrawQuickStats(SpriteBatch spriteBatch)
        {
            // Goal reminder below XP bar
            string goalText = "GOAL: Reach the gold circle!";
            
            // On boss rounds, show different goal based on boss status
            if (_gameStateManager.IsBossRound())
            {
                if (_combatManager.IsBossDefeated())
                {
                    goalText = "BOSS DEFEATED! Exit is open!";
                    DrawText(spriteBatch, goalText, 15, 30, Color.Gold, 1.2f);
                }
                else
                {
                    goalText = "GOAL: Defeat the boss!";
                    DrawText(spriteBatch, goalText, 15, 30, Color.OrangeRed, 1.2f);
                }
            }
            else
            {
                DrawText(spriteBatch, goalText, 15, 30, Color.Yellow, 1.1f);
            }
            
            // Game round display (top right)
            string roundText = $"ROUND {_gameStateManager.CurrentRound}";
            if (_gameStateManager.IsBossRound())
            {
                roundText += " - BOSS!";
                // Calculate proper positioning based on text width with padding
                Vector2 textSize = _largeFont.MeasureString(roundText) * 1.2f;
                int textX = GameConfig.VIRTUAL_WIDTH - (int)textSize.X - 15; // 15px padding from right edge
                DrawText(spriteBatch, roundText, textX, 30, Color.Red, 1.2f, true);
            }
            else
            {
                // Calculate proper positioning based on text width with padding
                Vector2 textSize = _font.MeasureString(roundText) * 1.1f;
                int textX = GameConfig.VIRTUAL_WIDTH - (int)textSize.X - 15; // 15px padding from right edge
                DrawText(spriteBatch, roundText, textX, 30, Color.White, 1.1f);
            }
            
            // Scaling indicator (top right, below round)
            if (!_gameStateManager.IsBossRound()) // Only show on normal rounds
            {
                var scalingInfo = _combatManager.GetScalingDebugInfo();
                string scalingText = $"Time: {scalingInfo.RoundTime:F0}s | Spawn: {scalingInfo.SpawnInterval:F1}s";
                Vector2 scalingSize = _font.MeasureString(scalingText) * 0.8f;
                int scalingX = GameConfig.VIRTUAL_WIDTH - (int)scalingSize.X - 15;
                DrawText(spriteBatch, scalingText, scalingX, 50, Color.Cyan, 0.8f);
            }
            
            // Quick control reminders (left side, bottom) with larger text
            DrawText(spriteBatch, "S - STATS", 15, GameConfig.VIRTUAL_HEIGHT - 85, Color.Gray, 1.0f);
            DrawText(spriteBatch, "P - PAUSE", 15, GameConfig.VIRTUAL_HEIGHT - 70, Color.Gray, 1.0f);
            DrawText(spriteBatch, "F - MELEE", 15, GameConfig.VIRTUAL_HEIGHT - 55, Color.Gray, 1.0f);
            DrawText(spriteBatch, "1-6 UPGRADES", 15, GameConfig.VIRTUAL_HEIGHT - 40, Color.Gray, 1.0f);
            DrawText(spriteBatch, "CTRL - CROUCH", 15, GameConfig.VIRTUAL_HEIGHT - 25, Color.Gray, 1.0f);
        }
        

        
        private void DrawBorder(SpriteBatch spriteBatch, Rectangle rect, Color color, int thickness)
        {
            // Top
            spriteBatch.Draw(_pixelTexture, new Rectangle(rect.X, rect.Y, rect.Width, thickness), color);
            // Bottom
            spriteBatch.Draw(_pixelTexture, new Rectangle(rect.X, rect.Bottom - thickness, rect.Width, thickness), color);
            // Left
            spriteBatch.Draw(_pixelTexture, new Rectangle(rect.X, rect.Y, thickness, rect.Height), color);
            // Right
            spriteBatch.Draw(_pixelTexture, new Rectangle(rect.Right - thickness, rect.Y, thickness, rect.Height), color);
        }
        
        private void DrawText(SpriteBatch spriteBatch, string text, int x, int y, Color color, float scale = 1.0f, bool useLargeFont = false)
        {
            SpriteFont fontToUse = useLargeFont ? _largeFont : _font;
            Vector2 position = new Vector2(x, y);
            Vector2 scaleVector = new Vector2(scale, scale);
            
            // Draw text with slight shadow for better readability
            spriteBatch.DrawString(fontToUse, text, position + Vector2.One, Color.Black * 0.5f, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
            spriteBatch.DrawString(fontToUse, text, position, color, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
        }
        
        private void DrawTextCentered(SpriteBatch spriteBatch, string text, int centerX, int y, Color color, float scale = 1.0f, bool useLargeFont = false)
        {
            SpriteFont fontToUse = useLargeFont ? _largeFont : _font;
            Vector2 textSize = fontToUse.MeasureString(text) * scale;
            Vector2 position = new Vector2(centerX - textSize.X / 2, y);
            Vector2 scaleVector = new Vector2(scale, scale);
            
            // Draw text with slight shadow for better readability
            spriteBatch.DrawString(fontToUse, text, position + Vector2.One, Color.Black * 0.5f, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
            spriteBatch.DrawString(fontToUse, text, position, color, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
        }
        
        public bool IsScreenOpen()
        {
            return _currentScreen != UIScreen.None || _levelUpManager.IsActive;
        }
        
        public UIScreen GetCurrentScreen()
        {
            return _currentScreen;
        }
        
        public void ShowLevelUpScreen()
        {
            _currentScreen = UIScreen.LevelUp;
        }
        
        public void CloseAllScreens()
        {
            _currentScreen = UIScreen.None;
        }
        
        public void ResetForRestart()
        {
            _currentScreen = UIScreen.None;
            _levelUpManager.Reset();
        }
        
        private void OnPlayerLevelUp()
        {
            _levelUpManager.ShowLevelUpOptions();
        }
        
        private void OnUpgradeSelected(UpgradeType upgradeType)
        {
            _player.Stats.ApplyUpgrade(upgradeType);
        }
        
        public bool IsLevelUpActive()
        {
            return _levelUpManager.IsActive;
        }
        
        public bool WasMouseClickConsumed()
        {
            return _mouseClickConsumed;
        }
        
        private void HandleMouseInput(MouseState mouseState)
        {
            // Only handle mouse input for menu screens
            if (_currentScreen != UIScreen.GameOver && _currentScreen != UIScreen.Victory && _currentScreen != UIScreen.MainMenu)
                return;
                
            // Check for mouse clicks on buttons
            if (mouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released)
            {
                Vector2 screenMousePos = new Vector2(mouseState.X, mouseState.Y);
                Vector2 virtualMousePos = ScreenToVirtualCoordinates(screenMousePos);
                
                System.Console.WriteLine($"Mouse clicked at screen: {screenMousePos}, virtual: {virtualMousePos}");
                System.Console.WriteLine($"Current screen: {_currentScreen}, Button count: {_currentMenuButtons.Count}");
                
                foreach (var button in _currentMenuButtons)
                {
                    System.Console.WriteLine($"Checking button {button.Action} at {button.Bounds}");
                    if (button.Bounds.Contains(virtualMousePos))
                    {
                        System.Console.WriteLine($"Button {button.Action} clicked!");
                        HandleButtonClick(button.Action);
                        _mouseClickConsumed = true; // Mark click as consumed
                        break;
                    }
                }
            }
        }
        
        private Vector2 ScreenToVirtualCoordinates(Vector2 screenPos)
        {
            // Convert screen coordinates to virtual coordinates
            float virtualX = (screenPos.X - _destinationRectangle.X) * GameConfig.VIRTUAL_WIDTH / _destinationRectangle.Width;
            float virtualY = (screenPos.Y - _destinationRectangle.Y) * GameConfig.VIRTUAL_HEIGHT / _destinationRectangle.Height;
            
            return new Vector2(virtualX, virtualY);
        }
        
        private void CalculateDestinationRectangle()
        {
            float scale = GameConfig.UniformScale;
            
            int scaledWidth = (int)(GameConfig.VIRTUAL_WIDTH * scale);
            int scaledHeight = (int)(GameConfig.VIRTUAL_HEIGHT * scale);
            
            int offsetX = (GameConfig.WINDOW_WIDTH - scaledWidth) / 2;
            int offsetY = (GameConfig.WINDOW_HEIGHT - scaledHeight) / 2;
            
            _destinationRectangle = new Rectangle(offsetX, offsetY, scaledWidth, scaledHeight);
        }
        
        private void HandleButtonClick(string action)
        {
            switch (action)
            {
                case "start":
                    _gameStateManager.OnStartGameRequested?.Invoke();
                    break;
                case "restart":
                    _gameStateManager.OnRestartRequested?.Invoke();
                    break;
                case "menu":
                    _gameStateManager.OnReturnToMenuRequested?.Invoke();
                    break;
                case "nextround":
                    _gameStateManager.OnNextLevelRequested?.Invoke();
                    break;
                case "exit":
                    // Exit the game - this will be handled by Game1.cs
                    System.Environment.Exit(0);
                    break;
            }
        }
        
        private void DrawMenuButton(SpriteBatch spriteBatch, Rectangle bounds, string text, Color backgroundColor, Color textColor)
        {
            // Check if mouse is hovering over button (convert to virtual coordinates)
            var mouseState = Mouse.GetState();
            Vector2 virtualMousePos = ScreenToVirtualCoordinates(new Vector2(mouseState.X, mouseState.Y));
            bool isHovered = bounds.Contains(virtualMousePos);
            
            // Draw button background with hover effect
            Color bgColor = isHovered ? backgroundColor * 1.2f : backgroundColor * 0.8f;
            spriteBatch.Draw(_pixelTexture, bounds, bgColor);
            
            // Draw button border
            Color borderColor = isHovered ? Color.White : backgroundColor;
            DrawBorder(spriteBatch, bounds, borderColor, 2);
            
            // Draw button text centered
            Vector2 textSize = _font.MeasureString(text);
            Vector2 textPos = new Vector2(
                bounds.X + (bounds.Width - textSize.X) / 2,
                bounds.Y + (bounds.Height - textSize.Y) / 2
            );
            
            Color finalTextColor = isHovered ? Color.White : textColor;
            spriteBatch.DrawString(_font, text, textPos + Vector2.One, Color.Black * 0.5f, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(_font, text, textPos, finalTextColor, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
    }
    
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