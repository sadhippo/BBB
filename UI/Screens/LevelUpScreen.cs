using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BBB.UI.Screens
{
    public class LevelUpScreen : IUIScreen
    {
        private readonly Texture2D _pixelTexture;
        private readonly SpriteFont _font;
        private readonly SpriteFont _largeFont;
        private readonly LevelUpManager _levelUpManager;
        
        private bool _mouseClickConsumed = false;
        
        public LevelUpScreen(Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont, LevelUpManager levelUpManager)
        {
            _pixelTexture = pixelTexture;
            _font = font;
            _largeFont = largeFont;
            _levelUpManager = levelUpManager;
        }
        
        public void Update(GameTime gameTime, MouseState mouseState, MouseState previousMouseState)
        {
            _mouseClickConsumed = false;
            
            // LevelUpManager handles its own input
            _levelUpManager.Update(gameTime);
            
            // Check if mouse was used (approximate - LevelUpManager doesn't expose this)
            if (mouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released)
            {
                _mouseClickConsumed = true;
            }
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            // LevelUpManager draws itself
            _levelUpManager.Draw(spriteBatch, _pixelTexture, _font, _largeFont);
        }
        
        public void OnShow()
        {
            // Trigger level up manager to show options
            _levelUpManager.ShowLevelUpOptions();
        }
        
        public void OnHide()
        {
            // Reset level up manager
            _levelUpManager.Reset();
        }
        
        public bool WasMouseClickConsumed() => _mouseClickConsumed;
    }
}
