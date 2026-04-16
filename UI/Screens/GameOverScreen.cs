using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace BBB.UI.Screens
{
    public class GameOverScreen : IUIScreen
    {
        private readonly Texture2D _pixelTexture;
        private readonly SpriteFont _font;
        private readonly SpriteFont _largeFont;
        private readonly Player _player;
        private readonly GameStateManager _gameStateManager;
        private readonly Rectangle _destinationRectangle;
        
        private List<MenuButton> _menuButtons = new List<MenuButton>();
        private bool _mouseClickConsumed = false;
        
        public GameOverScreen(Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont, 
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
            // Dark overlay
            spriteBatch.Draw(_pixelTexture, GameConfig.VirtualBounds, Color.Black * 0.8f);
            
            // Game Over panel
            int panelWidth = 500;
            int panelHeight = 400;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = (GameConfig.VIRTUAL_HEIGHT - panelHeight) / 2;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.DarkRed * 0.9f);
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, panel, Color.Red, 4);
            
            // Title
            UIHelpers.DrawTextCentered(spriteBatch, _largeFont, "GAME OVER", panelX + panelWidth / 2, panelY + 40, Color.Red, 1.8f);
            
            // Stats
            int statY = panelY + 120;
            UIHelpers.DrawTextCentered(spriteBatch, _font, $"Final Round: {_gameStateManager.CurrentRound}", panelX + panelWidth / 2, statY, Color.White, 1.1f);
            UIHelpers.DrawTextCentered(spriteBatch, _font, $"Level: {_player.Stats.Level}", panelX + panelWidth / 2, statY + 30, Color.Gold, 1.1f);
            UIHelpers.DrawTextCentered(spriteBatch, _font, $"Total XP: {_player.Stats.GetTotalXP()}", panelX + panelWidth / 2, statY + 60, Color.Cyan, 1.0f);
            
            // Buttons
            _menuButtons.Clear();
            int buttonWidth = 200;
            int buttonHeight = 50;
            int buttonX = (GameConfig.VIRTUAL_WIDTH - buttonWidth) / 2;
            
            Vector2 virtualMousePos = UIHelpers.ScreenToVirtualCoordinates(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), _destinationRectangle);
            
            // Restart button
            Rectangle restartButton = new Rectangle(buttonX, panelY + 260, buttonWidth, buttonHeight);
            bool restartHovered = restartButton.Contains(virtualMousePos);
            UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _largeFont, restartButton, "RESTART", Color.DarkGreen, Color.White, restartHovered);
            _menuButtons.Add(new MenuButton(restartButton, "restart"));
            
            // Menu button
            Rectangle menuButton = new Rectangle(buttonX, panelY + 320, buttonWidth, buttonHeight);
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
                case "restart":
                    _gameStateManager.OnRestartRequested?.Invoke();
                    break;
                case "menu":
                    _gameStateManager.OnReturnToMenuRequested?.Invoke();
                    break;
            }
        }
    }
}
