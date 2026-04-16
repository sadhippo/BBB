using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace BBB.UI.Screens
{
    public class PauseScreen : IUIScreen
    {
        private readonly Texture2D _pixelTexture;
        private readonly SpriteFont _font;
        private readonly SpriteFont _largeFont;
        private readonly GameStateManager _gameStateManager;
        private readonly Rectangle _destinationRectangle;
        
        private List<MenuButton> _menuButtons = new List<MenuButton>();
        private bool _mouseClickConsumed = false;
        
        public PauseScreen(Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont, 
            GameStateManager gameStateManager, Rectangle destinationRectangle)
        {
            _pixelTexture = pixelTexture;
            _font = font;
            _largeFont = largeFont;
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
            // Semi-transparent overlay
            spriteBatch.Draw(_pixelTexture, GameConfig.VirtualBounds, Color.Black * 0.6f);
            
            // Pause panel
            int panelWidth = 400;
            int panelHeight = 300;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = (GameConfig.VIRTUAL_HEIGHT - panelHeight) / 2;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.DarkSlateGray * 0.9f);
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, panel, Color.White, 3);
            
            // Title
            UIHelpers.DrawTextCentered(spriteBatch, _largeFont, "PAUSED", panelX + panelWidth / 2, panelY + 40, Color.White, 1.5f);
            
            // Buttons
            _menuButtons.Clear();
            int buttonWidth = 250;
            int buttonHeight = 45;
            int buttonX = (GameConfig.VIRTUAL_WIDTH - buttonWidth) / 2;
            int startY = panelY + 120;
            int spacing = 60;
            
            Vector2 virtualMousePos = UIHelpers.ScreenToVirtualCoordinates(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), _destinationRectangle);
            
            // Resume button
            Rectangle resumeButton = new Rectangle(buttonX, startY, buttonWidth, buttonHeight);
            bool resumeHovered = resumeButton.Contains(virtualMousePos);
            UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _largeFont, resumeButton, "RESUME", Color.DarkGreen, Color.White, resumeHovered);
            _menuButtons.Add(new MenuButton(resumeButton, "resume"));
            
            // Main Menu button
            Rectangle menuButton = new Rectangle(buttonX, startY + spacing, buttonWidth, buttonHeight);
            bool menuHovered = menuButton.Contains(virtualMousePos);
            UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _largeFont, menuButton, "MAIN MENU", Color.DarkRed, Color.White, menuHovered);
            _menuButtons.Add(new MenuButton(menuButton, "menu"));
            
            // Hint
            UIHelpers.DrawTextCentered(spriteBatch, _font, "Press P or ESC to resume", panelX + panelWidth / 2, panelY + panelHeight - 30, Color.Gray, 0.8f);
        }
        
        public void OnShow() { }
        public void OnHide() { _menuButtons.Clear(); }
        public bool WasMouseClickConsumed() => _mouseClickConsumed;
        
        private void HandleButtonClick(string action)
        {
            switch (action)
            {
                case "resume":
                    // Will be handled by UIManager closing the pause screen
                    break;
                case "menu":
                    _gameStateManager.OnReturnToMenuRequested?.Invoke();
                    break;
            }
        }
    }
}
