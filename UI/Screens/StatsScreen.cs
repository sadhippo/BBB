using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Linq;

namespace BBB.UI.Screens
{
    public class StatsScreen : IUIScreen
    {
        private readonly Texture2D _pixelTexture;
        private readonly SpriteFont _font;
        private readonly SpriteFont _largeFont;
        private readonly Player _player;
        
        private bool _mouseClickConsumed = false;
        
        public StatsScreen(Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont, Player player)
        {
            _pixelTexture = pixelTexture;
            _font = font;
            _largeFont = largeFont;
            _player = player;
        }
        
        public void Update(GameTime gameTime, MouseState mouseState, MouseState previousMouseState)
        {
            _mouseClickConsumed = false;
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            // Semi-transparent overlay
            Rectangle overlay = GameConfig.VirtualBounds;
            spriteBatch.Draw(_pixelTexture, overlay, Color.Black * 0.8f);
            
            // Main stats panel
            int panelWidth = 600;
            int panelHeight = 500;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = (GameConfig.VIRTUAL_HEIGHT - panelHeight) / 2;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.DarkBlue * 0.9f);
            
            // Panel border
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, panel, Color.Cyan, 3);
            
            // Title
            UIHelpers.DrawTextCentered(spriteBatch, _largeFont, "PLAYER STATS", panelX + panelWidth / 2, panelY + 30, Color.Gold, 1.0f);
            
            // Stats content
            int startX = panelX + 40;
            int startY = panelY + 80;
            int columnWidth = 250;
            
            // Left column - Combat Stats
            UIHelpers.DrawText(spriteBatch, _largeFont, "COMBAT", startX, startY, Color.Red, 1.0f);
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, new Rectangle(startX, startY + 10, 60, 1), Color.Red, 1);
            
            UIHelpers.DrawText(spriteBatch, _font, "HEALTH:", startX, startY + 25, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, $"{_player.Stats.Health}/{_player.Stats.MaxHealth}", startX + 80, startY + 25, Color.LightGreen);
            
            UIHelpers.DrawText(spriteBatch, _font, "ARMOR:", startX, startY + 40, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.Armor.ToString(), startX + 80, startY + 40, Color.Silver);
            
            UIHelpers.DrawText(spriteBatch, _font, "DAMAGE:", startX, startY + 55, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.ProjectileDamage.ToString("F0"), startX + 80, startY + 55, Color.Orange);
            
            UIHelpers.DrawText(spriteBatch, _font, "FIRE RATE:", startX, startY + 70, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.FireRate.ToString("F1") + "/S", startX + 100, startY + 70, Color.Yellow);
            
            UIHelpers.DrawText(spriteBatch, _font, "PROJECTILES:", startX, startY + 85, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.ProjectileCount.ToString(), startX + 120, startY + 85, Color.Magenta);
            
            UIHelpers.DrawText(spriteBatch, _font, "PROJ SPEED:", startX, startY + 100, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.ProjectileSpeed.ToString("F0"), startX + 110, startY + 100, Color.Cyan);
            
            // Right column - Movement & Progression
            int rightX = startX + columnWidth;
            UIHelpers.DrawText(spriteBatch, _largeFont, "MOVEMENT", rightX, startY, Color.Green, 1.0f);
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, new Rectangle(rightX, startY + 10, 80, 1), Color.Green, 1);
            
            UIHelpers.DrawText(spriteBatch, _font, "SPEED:", rightX, startY + 25, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.MoveSpeed.ToString("F0"), rightX + 70, startY + 25, Color.Cyan);
            
            UIHelpers.DrawText(spriteBatch, _font, "JUMP POWER:", rightX, startY + 40, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.JumpHeight.ToString("F1") + "X", rightX + 110, startY + 40, Color.LightGreen);
            
            UIHelpers.DrawText(spriteBatch, _font, "MAX JUMPS:", rightX, startY + 55, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.MaxJumps.ToString(), rightX + 100, startY + 55, Color.LimeGreen);
            
            // Progression section
            UIHelpers.DrawText(spriteBatch, _largeFont, "PROGRESSION", rightX, startY + 85, Color.Gold, 1.0f);
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, new Rectangle(rightX, startY + 95, 100, 1), Color.Gold, 1);
            
            UIHelpers.DrawText(spriteBatch, _font, "LEVEL:", rightX, startY + 110, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.Level.ToString(), rightX + 60, startY + 110, Color.Gold);
            
            UIHelpers.DrawText(spriteBatch, _font, "XP:", rightX, startY + 125, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, $"{_player.Stats.XP}/{_player.Stats.XPToNextLevel}", rightX + 30, startY + 125, Color.CornflowerBlue);
            
            UIHelpers.DrawText(spriteBatch, _font, "TOTAL XP:", rightX, startY + 140, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.GetTotalXP().ToString(), rightX + 80, startY + 140, Color.LightBlue);
            
            UIHelpers.DrawText(spriteBatch, _font, "COINS:", rightX, startY + 155, Color.White);
            UIHelpers.DrawText(spriteBatch, _font, _player.Stats.Coins.ToString(), rightX + 60, startY + 155, Color.Gold);
            
            // Active item effects
            var activeEffects = _player.ItemEffects.GetActiveEffects();
            if (activeEffects.Count > 0)
            {
                UIHelpers.DrawText(spriteBatch, _largeFont, "ACTIVE ITEMS", startX, startY + 180, Color.Purple, 1.0f);
                UIHelpers.DrawBorder(spriteBatch, _pixelTexture, new Rectangle(startX, startY + 190, 100, 1), Color.Purple, 1);
                
                for (int i = 0; i < Math.Min(activeEffects.Count, 3); i++)
                {
                    var effect = activeEffects[i];
                    int itemY = startY + 205 + (i * 25);
                    
                    Color itemColor = GetItemColor(effect.Type);
                    string timeLeft = effect.RemainingTime.ToString("F1") + "s";
                    
                    UIHelpers.DrawText(spriteBatch, _font, effect.Type.ToString(), startX, itemY, itemColor, 0.9f);
                    UIHelpers.DrawText(spriteBatch, _font, timeLeft, startX + 150, itemY, Color.Yellow, 0.8f);
                }
                
                if (activeEffects.Count > 3)
                {
                    UIHelpers.DrawText(spriteBatch, _font, $"+{activeEffects.Count - 3} more...", startX, startY + 280, Color.Gray, 0.8f);
                }
            }
            
            // Close hint
            UIHelpers.DrawTextCentered(spriteBatch, _font, "Press S or ESC to close", panelX + panelWidth / 2, panelY + panelHeight - 30, Color.Gray, 0.9f);
        }
        
        public void OnShow() { }
        public void OnHide() { }
        public bool WasMouseClickConsumed() => _mouseClickConsumed;
        
        private Color GetItemColor(BBB.ItemSystem.ItemEffectType effectType)
        {
            return effectType switch
            {
                // Movement items - Blue tones
                BBB.ItemSystem.ItemEffectType.BounceBoots => Color.SkyBlue,
                BBB.ItemSystem.ItemEffectType.DashCrystal => Color.Cyan,
                
                // Shooting items - Red/Orange tones  
                BBB.ItemSystem.ItemEffectType.RapidFire => Color.OrangeRed,
                BBB.ItemSystem.ItemEffectType.MultiShot => Color.Red,
                BBB.ItemSystem.ItemEffectType.PiercingRounds => Color.Crimson,
                
                // Elemental items - Elemental colors
                BBB.ItemSystem.ItemEffectType.IceCrystal => Color.LightBlue,
                BBB.ItemSystem.ItemEffectType.ShockOrb => Color.Yellow,
                BBB.ItemSystem.ItemEffectType.ExplosiveCharge => Color.Orange,
                BBB.ItemSystem.ItemEffectType.BurnEffect => Color.DarkOrange,
                
                // Utility items - Green tones
                BBB.ItemSystem.ItemEffectType.Magnet => Color.LimeGreen,
                
                _ => Color.White
            };
        }
    }
}
