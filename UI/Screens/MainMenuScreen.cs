using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace BBB.UI.Screens
{
    public class MainMenuScreen : IUIScreen
    {
        private readonly Texture2D _pixelTexture;
        private readonly SpriteFont _font;
        private readonly SpriteFont _largeFont;
        private readonly GameStateManager _gameStateManager;
        private readonly Rectangle _destinationRectangle;
        
        private List<MenuButton> _menuButtons = new List<MenuButton>();
        private bool _mouseClickConsumed = false;
        
        public MainMenuScreen(Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont, 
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
            // Full screen background
            spriteBatch.Draw(_pixelTexture, GameConfig.VirtualBounds, Color.DarkSlateBlue * 0.5f);
            
            // Title
            string title = "BUBBLE BUBBLE BURST";
            UIHelpers.DrawTextCentered(spriteBatch, _largeFont, title, GameConfig.VIRTUAL_WIDTH / 2, 150, Color.Gold, 2.0f);
            
            // Subtitle
            string subtitle = "A Roguelike Bubble Platformer";
            UIHelpers.DrawTextCentered(spriteBatch, _font, subtitle, GameConfig.VIRTUAL_WIDTH / 2, 220, Color.Cyan, 1.2f);
            
            // Menu buttons
            _menuButtons.Clear();
            int buttonWidth = 300;
            int buttonHeight = 50;
            int buttonX = (GameConfig.VIRTUAL_WIDTH - buttonWidth) / 2;
            int startY = 350;
            int spacing = 70;
            
            Vector2 virtualMousePos = UIHelpers.ScreenToVirtualCoordinates(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), _destinationRectangle);
            
            // Start button
            Rectangle startButton = new Rectangle(buttonX, startY, buttonWidth, buttonHeight);
            bool startHovered = startButton.Contains(virtualMousePos);
            UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _largeFont, startButton, "START GAME", Color.Green, Color.White, startHovered);
            _menuButtons.Add(new MenuButton(startButton, "start"));
            
            // Exit button
            Rectangle exitButton = new Rectangle(buttonX, startY + spacing, buttonWidth, buttonHeight);
            bool exitHovered = exitButton.Contains(virtualMousePos);
            UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _largeFont, exitButton, "EXIT", Color.DarkRed, Color.White, exitHovered);
            _menuButtons.Add(new MenuButton(exitButton, "exit"));
            
            // Controls hint
            string controls = "WASD/Arrow Keys - Move | Space - Jump | Mouse - Aim/Shoot";
            UIHelpers.DrawTextCentered(spriteBatch, _font, controls, GameConfig.VIRTUAL_WIDTH / 2, GameConfig.VIRTUAL_HEIGHT - 50, Color.Gray, 0.8f);
        }
        
        public void OnShow() { }
        public void OnHide() { _menuButtons.Clear(); }
        public bool WasMouseClickConsumed() => _mouseClickConsumed;
        
        private void HandleButtonClick(string action)
        {
            switch (action)
            {
                case "start":
                    _gameStateManager.OnStartGameRequested?.Invoke();
                    break;
                case "exit":
                    System.Environment.Exit(0);
                    break;
            }
        }
    }
}
