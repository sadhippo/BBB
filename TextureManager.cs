using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace BBB
{
    public static class TextureManager
    {
        private static Dictionary<string, Texture2D> _textures = new Dictionary<string, Texture2D>();
        
        public static void LoadTexture(string name, Texture2D texture)
        {
            if (!_textures.ContainsKey(name))
            {
                _textures[name] = texture;
            }
        }
        
        public static Texture2D GetTexture(string name)
        {
            return _textures.ContainsKey(name) ? _textures[name] : null;
        }
        
        public static Texture2D CreatePixelTexture(GraphicsDevice graphicsDevice)
        {
            if (_textures.ContainsKey("pixel"))
                return _textures["pixel"];
                
            Texture2D pixelTexture = new Texture2D(graphicsDevice, 1, 1);
            pixelTexture.SetData(new[] { Color.White });
            _textures["pixel"] = pixelTexture;
            return pixelTexture;
        }
        
        public static Texture2D CreateCircleTexture(GraphicsDevice graphicsDevice, int size, string name)
        {
            if (_textures.ContainsKey(name))
                return _textures[name];
                
            Texture2D circleTexture = new Texture2D(graphicsDevice, size, size);
            Color[] data = new Color[size * size];
            
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f - 2;
            
            for (int i = 0; i < data.Length; i++)
            {
                int x = i % size;
                int y = i / size;
                Vector2 pos = new Vector2(x, y);
                float distance = Vector2.Distance(pos, center);
                
                if (distance <= radius)
                {
                    data[i] = Color.White;
                }
                else
                {
                    data[i] = Color.Transparent;
                }
            }
            
            circleTexture.SetData(data);
            _textures[name] = circleTexture;
            return circleTexture;
        }
        
        public static void UnloadAll()
        {
            foreach (var texture in _textures.Values)
            {
                texture?.Dispose();
            }
            _textures.Clear();
        }
    }
}