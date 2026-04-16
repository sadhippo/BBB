using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace BBB.UI.Screens
{
    public class VictoryScreen : IUIScreen
    {
        private readonly Texture2D _pixelTexture;
        private readonly SpriteFont _font;
        private readonly SpriteFont _largeFont;
        private readonly Player _player;
        private readonly GameStateManager _gameStateManager;
        private readonly Rectangle _destinationRectangle;
        
        private List<MenuButton> _menuButtons = new List<MenuButton>();
        private bool _mouseClickConsumed = false;
        
        // Callback for shop button
        public System.Action OnShopRequested { get; set; }
        
        public VictoryScreen(Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont, 
            Player player, GameStateManager gameStateManager, Rectangle destinationRectangle)
        {
            _pixelTexture = pixelTexture;
            _font = font;
            _largeFont = largeFont;
            _player = player;
            _gameStateManager = gameStateManager;
            _destinationRectangle = destinationRectangle;
        }
        
        public void Update(GameTime gameTime, MouseState mouseState, MouseState previousMouseState)
        {
            _mouseClickConsumed = false;
            
            if (mouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released)
            {
                Vector2 screenMousePos = new Vector2(mouseState.X, mouseState.Y);
                Vector2 virtualMousePos = UIHelpers.ScreenToVirtualCoordinates(screenMousePos, _destinationRectangle);
                
                foreach (var button in _menuButtons)
                {
                    if (button.Bounds.Contains(virtualMousePos))
                    {
                        HandleButtonClick(button.Action);
                        _mouseClickConsumed = true;
                        break;
                    }
                }
            }
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            // Victory overlay
            spriteBatch.Draw(_pixelTexture, GameConfig.VirtualBounds, Color.Black * 0.7f);
            
            // Victory panel
            int panelWidth = 600;
            int panelHeight = 500;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = (GameConfig.VIRTUAL_HEIGHT - panelHeight) / 2;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.DarkGreen * 0.9f);
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, panel, Color.Gold, 5);
            
            // Title
            UIHelpers.DrawTextCentered(spriteBatch, _largeFont, "LEVEL COMPLETE!", panelX + panelWidth / 2, panelY + 40, Color.Gold, 2.0f);
            UIHelpers.DrawTextCentered(spriteBatch, _font, "All enemies defeated!", panelX + panelWidth / 2, panelY + 100, Color.LightGreen, 1.2f);
            
            // Stats
            int statY = panelY + 160;
            UIHelpers.DrawTextCentered(spriteBatch, _font, $"Round: {_gameStateManager.CurrentRound}", panelX + panelWidth / 2, statY, Color.White, 1.1f);
            UIHelpers.DrawTextCentered(spriteBatch, _font, $"Level: {_player.Stats.Level}", panelX + panelWidth / 2, statY + 35, Color.Gold, 1.1f);
            UIHelpers.DrawTextCentered(spriteBatch, _font, $"Gold: {_player.Stats.Coins}", panelX + panelWidth / 2, statY + 70, Color.Gold, 1.0f);
            
            // Message
            UIHelpers.DrawTextCentered(spriteBatch, _font, "Visit the shop or continue to the next level!", panelX + panelWidth / 2, statY + 120, Color.LightGreen, 0.9f);
            
            // Buttons
            _menuButtons.Clear();
            int buttonWidth = 220;
            int buttonHeight = 50;
            int buttonSpacing = 15;
            int totalButtonHeight = (buttonHeight * 3) + (buttonSpacing * 2);
            int startY = panelY + panelHeight - totalButtonHeight - 40;
            int buttonX = (GameConfig.VIRTUAL_WIDTH - buttonWidth) / 2;
            
            Vector2 virtualMousePos = UIHelpers.ScreenToVirtualCoordinates(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), _destinationRectangle);
            
            // Next Level button (primary action)
            Rectangle nextLevelButton = new Rectangle(buttonX, startY, buttonWidth, buttonHeight);
            bool nextLevelHovered = nextLevelButton.Contains(virtualMousePos);
            UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _largeFont, nextLevelButton, "NEXT LEVEL", Color.DarkGreen, Color.White, nextLevelHovered);
            _menuButtons.Add(new MenuButton(nextLevelButton, "nextlevel"));
            
            // Shop button
            Rectangle shopButton = new Rectangle(buttonX, startY + buttonHeight + buttonSpacing, buttonWidth, buttonHeight);
            bool shopHovered = shopButton.Contains(virtualMousePos);
            UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _largeFont, shopButton, "SHOP", Color.DarkGoldenrod, Color.White, shopHovered);
            _menuButtons.Add(new MenuButton(shopButton, "shop"));
            
            // Menu button
            Rectangle menuButton = new Rectangle(buttonX, startY + (buttonHeight + buttonSpacing) * 2, buttonWidth, buttonHeight);
            bool menuHovered = menuButton.Contains(virtualMousePos);
            UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _largeFont, menuButton, "MAIN MENU", Color.DarkSlateGray, Color.White, menuHovered);
            _menuButtons.Add(new MenuButton(menuButton, "menu"));
        }
        
        public void OnShow() { }
        public void OnHide() { _menuButtons.Clear(); }
        public bool WasMouseClickConsumed() => _mouseClickConsumed;
        
        private void HandleButtonClick(string action)
        {
            switch (action)
            {
                case "nextlevel":
                    _gameStateManager.OnNextLevelRequested?.Invoke();
                    break;
                case "shop":
                    OnShopRequested?.Invoke();
                    break;
                case "menu":
                    _gameStateManager.OnReturnToMenuRequested?.Invoke();
                    break;
            }
        }
    }
}
