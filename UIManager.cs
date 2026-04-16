using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using BBB.UI;
using BBB.UI.Screens;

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
        Victory,
        Shop
    }
    
    public class UIManager
    {
        // Core dependencies
        private readonly Texture2D _pixelTexture;
        private readonly SpriteFont _font;
        private readonly SpriteFont _largeFont;
        private readonly Player _player;
        private readonly GameStateManager _gameStateManager;
        private readonly CombatManager _combatManager;
        private readonly Rectangle _destinationRectangle;
        
        // Screen instances
        private readonly ShopScreen _shopScreen;
        private readonly MainMenuScreen _mainMenuScreen;
        private readonly GameOverScreen _gameOverScreen;
        private readonly VictoryScreen _victoryScreen;
        private readonly StatsScreen _statsScreen;
        private readonly PauseScreen _pauseScreen;
        private readonly LevelUpScreen _levelUpScreen;
        
        // State
        private UIScreen _currentScreen = UIScreen.None;
        private bool _mouseClickConsumed = false;
        
        public UIManager(Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont, 
            Player player, GameStateManager gameStateManager, CombatManager combatManager, Rectangle destinationRectangle)
        {
            _pixelTexture = pixelTexture;
            _font = font;
            _largeFont = largeFont;
            _player = player;
            _gameStateManager = gameStateManager;
            _combatManager = combatManager;
            _destinationRectangle = destinationRectangle;
            
            // Initialize screen instances
            var shopManager = new ShopManager();
            _shopScreen = new ShopScreen(_pixelTexture, _font, _largeFont, _player, shopManager, _gameStateManager, _destinationRectangle);
            _mainMenuScreen = new MainMenuScreen(_pixelTexture, _font, _largeFont, _gameStateManager, _destinationRectangle);
            _gameOverScreen = new GameOverScreen(_pixelTexture, _font, _largeFont, _player, _gameStateManager, _destinationRectangle);
            _victoryScreen = new VictoryScreen(_pixelTexture, _font, _largeFont, _player, _gameStateManager, _destinationRectangle);
            _victoryScreen.OnShopRequested += ShowShop; // Wire up shop callback
            _statsScreen = new StatsScreen(_pixelTexture, _font, _largeFont, _player);
            _pauseScreen = new PauseScreen(_pixelTexture, _font, _largeFont, _gameStateManager, _destinationRectangle);
            
            // Initialize LevelUp system
            var levelUpManager = new LevelUpManager();
            levelUpManager.OnUpgradeSelected += OnUpgradeSelected;
            _levelUpScreen = new LevelUpScreen(_pixelTexture, _font, _largeFont, levelUpManager);
            
            // Subscribe to level up events
            _player.Stats.OnLevelUp += OnPlayerLevelUp;
        }
        
        public void Update(GameTime gameTime, MouseState mouseState, MouseState previousMouseState)
        {
            _mouseClickConsumed = false;
            
            // Delegate update to current screen
            switch (_currentScreen)
            {
                case UIScreen.Shop:
                    _shopScreen.Update(gameTime, mouseState, previousMouseState);
                    _mouseClickConsumed = _shopScreen.WasMouseClickConsumed();
                    break;
                case UIScreen.MainMenu:
                    _mainMenuScreen.Update(gameTime, mouseState, previousMouseState);
                    _mouseClickConsumed = _mainMenuScreen.WasMouseClickConsumed();
                    break;
                case UIScreen.GameOver:
                    _gameOverScreen.Update(gameTime, mouseState, previousMouseState);
                    _mouseClickConsumed = _gameOverScreen.WasMouseClickConsumed();
                    break;
                case UIScreen.Victory:
                    _victoryScreen.Update(gameTime, mouseState, previousMouseState);
                    _mouseClickConsumed = _victoryScreen.WasMouseClickConsumed();
                    break;
                case UIScreen.Stats:
                    _statsScreen.Update(gameTime, mouseState, previousMouseState);
                    _mouseClickConsumed = _statsScreen.WasMouseClickConsumed();
                    break;
                case UIScreen.Pause:
                    _pauseScreen.Update(gameTime, mouseState, previousMouseState);
                    _mouseClickConsumed = _pauseScreen.WasMouseClickConsumed();
                    break;
                case UIScreen.LevelUp:
                    _levelUpScreen.Update(gameTime, mouseState, previousMouseState);
                    _mouseClickConsumed = _levelUpScreen.WasMouseClickConsumed();
                    break;
            }
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            // Draw in-game HUD if not in menu or game over
            if (_currentScreen == UIScreen.None || _currentScreen == UIScreen.Stats || 
                _currentScreen == UIScreen.Pause || _currentScreen == UIScreen.LevelUp)
            {
                DrawHUD(spriteBatch);
            }
            
            // Draw current screen overlay
            switch (_currentScreen)
            {
                case UIScreen.Shop:
                    _shopScreen.Draw(spriteBatch);
                    break;
                case UIScreen.MainMenu:
                    _mainMenuScreen.Draw(spriteBatch);
                    break;
                case UIScreen.GameOver:
                    _gameOverScreen.Draw(spriteBatch);
                    break;
                case UIScreen.Victory:
                    _victoryScreen.Draw(spriteBatch);
                    break;
                case UIScreen.Stats:
                    _statsScreen.Draw(spriteBatch);
                    break;
                case UIScreen.Pause:
                    _pauseScreen.Draw(spriteBatch);
                    break;
                case UIScreen.LevelUp:
                    _levelUpScreen.Draw(spriteBatch);
                    break;
            }
        }
        
        private void DrawHUD(SpriteBatch spriteBatch)
        {
            // XP bar - full width across the top
            int xpBarWidth = GameConfig.VIRTUAL_WIDTH - 40; // Leave 20px margin on each side
            int xpBarHeight = 25; // Thicker bar
            int xpBarX = 20;
            int xpBarY = 10;
            
            Rectangle xpBarBg = new Rectangle(xpBarX, xpBarY, xpBarWidth, xpBarHeight);
            float xpProgress = _player.Stats.XP / (float)_player.Stats.XPToNextLevel;
            int xpWidth = (int)(xpBarWidth * xpProgress);
            Rectangle xpBarFill = new Rectangle(xpBarX, xpBarY, xpWidth, xpBarHeight);
            
            spriteBatch.Draw(_pixelTexture, xpBarBg, Color.DarkBlue * 0.8f);
            spriteBatch.Draw(_pixelTexture, xpBarFill, Color.Cyan);
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, xpBarBg, Color.White, 2);
            UIHelpers.DrawText(spriteBatch, _font, $"LEVEL {_player.Stats.Level}  |  XP: {_player.Stats.XP}/{_player.Stats.XPToNextLevel}", xpBarX + 10, xpBarY + 5, Color.White, 0.9f);
            
            // Top left - Round info and Gold
            int topLeftX = 20;
            int topLeftY = 45;
            UIHelpers.DrawText(spriteBatch, _font, $"Round {_gameStateManager.CurrentRound}", topLeftX, topLeftY, Color.White, 1.0f);
            UIHelpers.DrawText(spriteBatch, _font, $"Gold: {_player.Stats.Coins}", topLeftX, topLeftY + 25, Color.Gold, 0.9f);
            
            // Bottom right - Health bar and Bubble clip
            int rightX = GameConfig.VIRTUAL_WIDTH - 230;
            int bottomY = GameConfig.VIRTUAL_HEIGHT - 120;
            
            // Health bar
            int healthBarWidth = 200;
            int healthBarHeight = 25;
            Rectangle healthBarBg = new Rectangle(rightX, bottomY, healthBarWidth, healthBarHeight);
            int healthWidth = (int)(healthBarWidth * (_player.Stats.Health / (float)_player.Stats.MaxHealth));
            Rectangle healthBarFill = new Rectangle(rightX, bottomY, healthWidth, healthBarHeight);
            
            spriteBatch.Draw(_pixelTexture, healthBarBg, Color.DarkRed * 0.8f);
            spriteBatch.Draw(_pixelTexture, healthBarFill, Color.Red);
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, healthBarBg, Color.White, 2);
            UIHelpers.DrawText(spriteBatch, _font, $"HP: {_player.Stats.Health}/{_player.Stats.MaxHealth}", rightX + 5, bottomY + 5, Color.White, 0.9f);
            
            bottomY += 35;
            
            // Bubble clip display
            UIHelpers.DrawText(spriteBatch, _font, "Bubbles:", rightX, bottomY, Color.White, 0.8f);
            
            // Draw bubble queue as colored circles
            int bubbleDisplayX = rightX;
            int bubbleDisplayY = bottomY + 20;
            int bubbleRadius = 9; // Radius for circles
            int bubbleSpacing = 22; // Spacing between circle centers
            
            int bubbleIndex = 0;
            foreach (var bubbleColor in _player.BubbleQueue)
            {
                Vector2 bubbleCenter = new Vector2(
                    bubbleDisplayX + (bubbleIndex * bubbleSpacing) + bubbleRadius,
                    bubbleDisplayY + bubbleRadius
                );
                
                // Get color based on bubble type
                Color displayColor = GetBubbleDisplayColor(bubbleColor);
                
                // Draw filled circle
                UIHelpers.DrawCircle(spriteBatch, _pixelTexture, bubbleCenter, bubbleRadius, displayColor);
                
                // Draw outline
                UIHelpers.DrawCircleOutline(spriteBatch, _pixelTexture, bubbleCenter, bubbleRadius, Color.White * 0.7f, 1);
                
                // Highlight current bubble (first in queue) with yellow outline
                if (bubbleIndex == 0)
                {
                    UIHelpers.DrawCircleOutline(spriteBatch, _pixelTexture, bubbleCenter, bubbleRadius + 1, Color.Yellow, 2);
                }
                
                bubbleIndex++;
            }
        }
        
        // Public methods to show screens
        public void ShowMainMenu()
        {
            _currentScreen = UIScreen.MainMenu;
            _mainMenuScreen.OnShow();
        }
        
        public void ShowShop()
        {
            _currentScreen = UIScreen.Shop;
            _shopScreen.OnShow();
        }
        
        public void ShowGameOver()
        {
            _currentScreen = UIScreen.GameOver;
            _gameOverScreen.OnShow();
        }
        
        public void ShowVictory()
        {
            _currentScreen = UIScreen.Victory;
            _victoryScreen.OnShow();
        }
        
        public void ShowStats()
        {
            _currentScreen = UIScreen.Stats;
            _statsScreen.OnShow();
        }
        
        public void ShowPause()
        {
            _currentScreen = UIScreen.Pause;
            _pauseScreen.OnShow();
        }
        
        public void ShowLevelUp()
        {
            _currentScreen = UIScreen.LevelUp;
            _levelUpScreen.OnShow();
        }
        
        public void CloseAllScreens()
        {
            if (_currentScreen != UIScreen.None)
            {
                // Call OnHide for current screen
                switch (_currentScreen)
                {
                    case UIScreen.Shop: _shopScreen.OnHide(); break;
                    case UIScreen.MainMenu: _mainMenuScreen.OnHide(); break;
                    case UIScreen.GameOver: _gameOverScreen.OnHide(); break;
                    case UIScreen.Victory: _victoryScreen.OnHide(); break;
                    case UIScreen.Stats: _statsScreen.OnHide(); break;
                    case UIScreen.Pause: _pauseScreen.OnHide(); break;
                    case UIScreen.LevelUp: _levelUpScreen.OnHide(); break;
                }
                
                _currentScreen = UIScreen.None;
            }
        }
        
        public bool WasMouseClickConsumed() => _mouseClickConsumed;
        
        public bool IsScreenOpen() => _currentScreen != UIScreen.None;
        
        public UIScreen GetCurrentScreen() => _currentScreen;
        
        private void OnPlayerLevelUp()
        {
            ShowLevelUp();
        }
        
        private void OnUpgradeSelected(UpgradeType upgradeType)
        {
            System.Console.WriteLine($"Upgrade selected: {upgradeType}");
            _player.Stats.ApplyUpgrade(upgradeType);
            CloseAllScreens();
        }
        
        private Color GetBubbleDisplayColor(BubbleColor bubbleColor)
        {
            return bubbleColor switch
            {
                BubbleColor.Red => Color.Red,
                BubbleColor.Green => Color.Green,
                BubbleColor.Yellow => Color.Yellow,
                BubbleColor.Orange => Color.Orange,
                BubbleColor.Purple => Color.Purple,
                BubbleColor.Anchor => Color.Gray,
                _ => Color.White
            };
        }
    }
}
