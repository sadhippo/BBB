using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace BBB
{
    public static class BackgroundManager
    {
        private static Dictionary<string, Texture2D> _backgrounds = new Dictionary<string, Texture2D>();
        private static string _currentBackground = "industrial";
        
        public static void LoadBackgrounds(ContentManager content)
        {
            // Load available backgrounds
            _backgrounds["industrial"] = content.Load<Texture2D>("backgrounds/industrial");
            // Add more backgrounds here as they become available
            // _backgrounds["forest"] = content.Load<Texture2D>("backgrounds/forest");
            // _backgrounds["space"] = content.Load<Texture2D>("backgrounds/space");
        }
        
        public static Texture2D GetCurrentBackground()
        {
            if (_backgrounds.ContainsKey(_currentBackground))
                return _backgrounds[_currentBackground];
            return null;
        }
        
        public static void SetBackground(string backgroundName)
        {
            if (_backgrounds.ContainsKey(backgroundName))
            {
                _currentBackground = backgroundName;
                System.Console.WriteLine($"Background changed to: {backgroundName}");
            }
            else
            {
                System.Console.WriteLine($"Background '{backgroundName}' not found!");
            }
        }
        
        public static string GetCurrentBackgroundName()
        {
            return _currentBackground;
        }
        
        public static List<string> GetAvailableBackgrounds()
        {
            return new List<string>(_backgrounds.Keys);
        }
    }
}