using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace BBB.UI.Screens
{
    /// <summary>
    /// Interface for all UI screens (Shop, Stats, Pause, etc.)
    /// </summary>
    public interface IUIScreen
    {
        /// <summary>
        /// Update the screen (handle input, animations, etc.)
        /// </summary>
        void Update(GameTime gameTime, MouseState mouseState, MouseState previousMouseState);
        
        /// <summary>
        /// Draw the screen
        /// </summary>
        void Draw(SpriteBatch spriteBatch);
        
        /// <summary>
        /// Called when the screen is shown
        /// </summary>
        void OnShow();
        
        /// <summary>
        /// Called when the screen is hidden
        /// </summary>
        void OnHide();
        
        /// <summary>
        /// Check if this screen consumed mouse input this frame
        /// </summary>
        bool WasMouseClickConsumed();
    }
}
