using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BBB
{
    public class UpgradeOption
    {
        public UpgradeType Type { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Color Color { get; set; }
        
        public UpgradeOption(UpgradeType type, string name, string description, Color color)
        {
            Type = type;
            Name = name;
            Description = description;
            Color = color;
        }
    }

    public class LevelUpManager
    {
        private List<UpgradeOption> _currentOptions;
        private Random _random;
        private bool _isActive;
        private int _selectedIndex;
        private KeyboardState _previousKeyboardState;
        private MouseState _previousMouseState;
        
        // Interaction delay to prevent accidental clicks
        private float _interactionDelay;
        private const float INTERACTION_DELAY_DURATION = 1.0f; // 1 second delay
        
        // Virtual resolution scaling for mouse coordinates
        private Rectangle _destinationRectangle;
        
        // UI positioning uses GameConfig
        private const int OPTION_WIDTH = 280;
        private const int OPTION_HEIGHT = 120;
        private const int OPTION_SPACING = 20;
        
        public bool IsActive => _isActive;
        public bool CanInteract => _isActive && _interactionDelay <= 0f;
        public float InteractionDelayRemaining => _interactionDelay;
        
        public LevelUpManager()
        {
            _random = new Random();
            _currentOptions = new List<UpgradeOption>();
            _isActive = false;
            _selectedIndex = 0;
            _previousKeyboardState = Keyboard.GetState();
            _previousMouseState = Mouse.GetState();
            
            // Calculate destination rectangle for virtual resolution
            CalculateDestinationRectangle();
        }
        
        public void ShowLevelUpOptions()
        {
            _isActive = true;
            _selectedIndex = 0;
            _interactionDelay = INTERACTION_DELAY_DURATION; // Start with delay
            GenerateRandomOptions();
        }
        
        private void GenerateRandomOptions()
        {
            _currentOptions.Clear();
            
            // Define all possible upgrades
            var allUpgrades = new List<UpgradeOption>
            {
                new UpgradeOption(UpgradeType.Health, "VITALITY", "+25 Max Health\nFull heal", Color.Red),
                new UpgradeOption(UpgradeType.Speed, "SWIFTNESS", "+50 Movement Speed\nMove faster", Color.Cyan),
                new UpgradeOption(UpgradeType.ProjectileCount, "MULTISHOT", "+1 Projectile\nMore shots per burst", Color.Orange),
                new UpgradeOption(UpgradeType.JumpHeight, "LEAP", "+0.2x Jump Power\nJump higher", Color.LimeGreen),
                new UpgradeOption(UpgradeType.MaxJumps, "AIR WALK", "+1 Max Jumps\n(Max 3 jumps)", Color.LightBlue),
                new UpgradeOption(UpgradeType.FireRate, "RAPID FIRE", "+0.5 Fire Rate\nShoot faster", Color.Yellow),
                new UpgradeOption(UpgradeType.Damage, "POWER", "+25% Damage\nHit harder", Color.OrangeRed),
                new UpgradeOption(UpgradeType.ProjectileSpeed, "VELOCITY", "+20% Projectile Speed\nFaster shots", Color.Magenta)
            };
            
            // Randomly select 3 different upgrades
            var shuffled = allUpgrades.OrderBy(x => _random.Next()).ToList();
            _currentOptions = shuffled.Take(3).ToList();
        }
        
        public void Update(GameTime gameTime)
        {
            if (!_isActive) return;
            
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // Update interaction delay
            if (_interactionDelay > 0f)
            {
                _interactionDelay -= deltaTime;
                if (_interactionDelay < 0f)
                    _interactionDelay = 0f;
            }
            
            var keyboardState = Keyboard.GetState();
            var mouseState = Mouse.GetState();
            
            // Don't process input during delay period
            if (_interactionDelay > 0f)
            {
                _previousKeyboardState = keyboardState;
                _previousMouseState = mouseState;
                return;
            }
            
            // Handle keyboard navigation (use arrow keys only, not WASD to avoid movement conflicts)
            if (keyboardState.IsKeyDown(Keys.Left) && !_previousKeyboardState.IsKeyDown(Keys.Left))
            {
                _selectedIndex = Math.Max(0, _selectedIndex - 1);
            }
            else if (keyboardState.IsKeyDown(Keys.Right) && !_previousKeyboardState.IsKeyDown(Keys.Right))
            {
                _selectedIndex = Math.Min(_currentOptions.Count - 1, _selectedIndex + 1);
            }
            
            // Handle number key selection (primary method)
            if (keyboardState.IsKeyDown(Keys.D1) && !_previousKeyboardState.IsKeyDown(Keys.D1))
            {
                SelectUpgrade(0);
            }
            else if (keyboardState.IsKeyDown(Keys.D2) && !_previousKeyboardState.IsKeyDown(Keys.D2))
            {
                SelectUpgrade(1);
            }
            else if (keyboardState.IsKeyDown(Keys.D3) && !_previousKeyboardState.IsKeyDown(Keys.D3))
            {
                SelectUpgrade(2);
            }
            
            // Handle Enter/Space to confirm selection
            if ((keyboardState.IsKeyDown(Keys.Enter) || keyboardState.IsKeyDown(Keys.Space)) &&
                (!_previousKeyboardState.IsKeyDown(Keys.Enter) && !_previousKeyboardState.IsKeyDown(Keys.Space)))
            {
                SelectUpgrade(_selectedIndex);
            }
            
            // Handle mouse clicks
            if (mouseState.LeftButton == ButtonState.Pressed && 
                _previousMouseState.LeftButton == ButtonState.Released)
            {
                Vector2 virtualMousePos = ScreenToVirtualCoordinates(new Vector2(mouseState.X, mouseState.Y));
                int clickedOption = GetClickedOption((int)virtualMousePos.X, (int)virtualMousePos.Y);
                if (clickedOption >= 0)
                {
                    SelectUpgrade(clickedOption);
                }
            }
            
            _previousKeyboardState = keyboardState;
            _previousMouseState = mouseState;
        }
        
        private int GetClickedOption(int mouseX, int mouseY)
        {
            int totalWidth = (_currentOptions.Count * OPTION_WIDTH) + ((_currentOptions.Count - 1) * OPTION_SPACING);
            int startX = (GameConfig.VIRTUAL_WIDTH - totalWidth) / 2;
            int startY = (GameConfig.VIRTUAL_HEIGHT - OPTION_HEIGHT) / 2;
            
            for (int i = 0; i < _currentOptions.Count; i++)
            {
                int optionX = startX + (i * (OPTION_WIDTH + OPTION_SPACING));
                Rectangle optionRect = new Rectangle(optionX, startY, OPTION_WIDTH, OPTION_HEIGHT);
                
                if (optionRect.Contains(mouseX, mouseY))
                {
                    return i;
                }
            }
            
            return -1;
        }
        
        private void SelectUpgrade(int index)
        {
            if (index < 0 || index >= _currentOptions.Count) return;
            
            var selectedUpgrade = _currentOptions[index];
            
            // This will be called by the game to apply the upgrade
            OnUpgradeSelected?.Invoke(selectedUpgrade.Type);
            
            _isActive = false;
        }
        
        public void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont)
        {
            if (!_isActive) return;
            
            // Semi-transparent overlay
            Rectangle overlay = GameConfig.VirtualBounds;
            spriteBatch.Draw(pixelTexture, overlay, Color.Black * 0.8f);
            
            // Title
            DrawTextCentered(spriteBatch, largeFont, "LEVEL UP!", GameConfig.VIRTUAL_WIDTH / 2, 150, Color.Gold, 1.2f);
            DrawTextCentered(spriteBatch, font, "Choose your upgrade:", GameConfig.VIRTUAL_WIDTH / 2, 190, Color.White, 1.0f);
            
            // Calculate positioning for options
            int totalWidth = (_currentOptions.Count * OPTION_WIDTH) + ((_currentOptions.Count - 1) * OPTION_SPACING);
            int startX = (GameConfig.VIRTUAL_WIDTH - totalWidth) / 2;
            int startY = (GameConfig.VIRTUAL_HEIGHT - OPTION_HEIGHT) / 2;
            
            // Draw upgrade options
            for (int i = 0; i < _currentOptions.Count; i++)
            {
                var option = _currentOptions[i];
                int optionX = startX + (i * (OPTION_WIDTH + OPTION_SPACING));
                
                // Option background
                Rectangle optionRect = new Rectangle(optionX, startY, OPTION_WIDTH, OPTION_HEIGHT);
                Color bgColor = i == _selectedIndex ? option.Color * 0.3f : Color.DarkGray * 0.8f;
                spriteBatch.Draw(pixelTexture, optionRect, bgColor);
                
                // Option border
                Color borderColor = i == _selectedIndex ? option.Color : Color.Gray;
                int borderThickness = i == _selectedIndex ? 3 : 2;
                DrawBorder(spriteBatch, pixelTexture, optionRect, borderColor, borderThickness);
                
                // Option number
                DrawText(spriteBatch, font, (i + 1).ToString(), optionX + 10, startY + 10, Color.White, 1.2f);
                
                // Option title
                DrawTextCentered(spriteBatch, font, option.Name, optionX + OPTION_WIDTH / 2, startY + 25, option.Color, 1.1f);
                
                // Option description
                string[] lines = option.Description.Split('\n');
                for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
                {
                    DrawTextCentered(spriteBatch, font, lines[lineIndex], 
                        optionX + OPTION_WIDTH / 2, 
                        startY + 50 + (lineIndex * 18), 
                        Color.White, 0.9f);
                }
            }
            
            // Instructions or delay message
            if (_interactionDelay > 0f)
            {
                DrawTextCentered(spriteBatch, font, "Please wait...", 
                    GameConfig.VIRTUAL_WIDTH / 2, startY + OPTION_HEIGHT + 40, Color.Orange, 1.0f);
            }
            else
            {
                DrawTextCentered(spriteBatch, font, "1-3: Select  |  Arrow Keys + Enter: Navigate  |  Click: Select", 
                    GameConfig.VIRTUAL_WIDTH / 2, startY + OPTION_HEIGHT + 40, Color.Gray, 0.8f);
            }
        }
        
        private void DrawBorder(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle rect, Color color, int thickness)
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
        
        private void DrawText(SpriteBatch spriteBatch, SpriteFont font, string text, int x, int y, Color color, float scale = 1.0f)
        {
            Vector2 position = new Vector2(x, y);
            Vector2 scaleVector = new Vector2(scale, scale);
            
            // Draw text with shadow
            spriteBatch.DrawString(font, text, position + Vector2.One, Color.Black * 0.5f, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
        }
        
        private void DrawTextCentered(SpriteBatch spriteBatch, SpriteFont font, string text, int centerX, int y, Color color, float scale = 1.0f)
        {
            Vector2 textSize = font.MeasureString(text) * scale;
            Vector2 position = new Vector2(centerX - textSize.X / 2, y);
            Vector2 scaleVector = new Vector2(scale, scale);
            
            // Draw text with shadow
            spriteBatch.DrawString(font, text, position + Vector2.One, Color.Black * 0.5f, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, scaleVector, SpriteEffects.None, 0f);
        }
        
        public void Reset()
        {
            _isActive = false;
            _currentOptions.Clear();
            _selectedIndex = 0;
        }
        
        // Event for when an upgrade is selected
        public event Action<UpgradeType> OnUpgradeSelected;
        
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
    }
}