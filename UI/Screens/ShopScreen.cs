using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace BBB.UI.Screens
{
    public class ShopScreen : IUIScreen
    {
        private readonly Texture2D _pixelTexture;
        private readonly SpriteFont _font;
        private readonly SpriteFont _largeFont;
        private readonly Player _player;
        private readonly ShopManager _shopManager;
        private readonly GameStateManager _gameStateManager;
        private readonly Rectangle _destinationRectangle;
        
        private List<MenuButton> _menuButtons = new List<MenuButton>();
        private bool _mouseClickConsumed = false;
        
        public ShopScreen(Texture2D pixelTexture, SpriteFont font, SpriteFont largeFont, 
            Player player, ShopManager shopManager, GameStateManager gameStateManager, Rectangle destinationRectangle)
        {
            _pixelTexture = pixelTexture;
            _font = font;
            _largeFont = largeFont;
            _player = player;
            _shopManager = shopManager;
            _gameStateManager = gameStateManager;
            _destinationRectangle = destinationRectangle;
        }
        
        public void Update(GameTime gameTime, MouseState mouseState, MouseState previousMouseState)
        {
            _mouseClickConsumed = false;
            
            // Handle mouse clicks on buttons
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
            // Full screen overlay
            Rectangle overlay = GameConfig.VirtualBounds;
            spriteBatch.Draw(_pixelTexture, overlay, Color.Black * 0.85f);
            
            // Shop panel
            int panelWidth = 700;
            int panelHeight = 500;
            int panelX = (GameConfig.VIRTUAL_WIDTH - panelWidth) / 2;
            int panelY = (GameConfig.VIRTUAL_HEIGHT - panelHeight) / 2;
            
            Rectangle panel = new Rectangle(panelX, panelY, panelWidth, panelHeight);
            spriteBatch.Draw(_pixelTexture, panel, Color.DarkSlateGray * 0.95f);
            UIHelpers.DrawBorder(spriteBatch, _pixelTexture, panel, Color.Gold, 4);
            
            // Title
            UIHelpers.DrawTextCentered(spriteBatch, _largeFont, "SHOP", panelX + panelWidth / 2, panelY + 25, Color.Gold, 1.5f);
            
            // Gold display
            UIHelpers.DrawText(spriteBatch, _font, $"Gold: {_player.Stats.Coins}", panelX + 30, panelY + 25, Color.Gold, 1.2f);
            
            // Get shop items
            var shopItems = _shopManager.GetCurrentShopItems();
            if (shopItems.Count == 0)
                shopItems = _shopManager.GetRandomShopItems(3);
            
            // Draw 3 item cards
            _menuButtons.Clear();
            int cardWidth = 200;
            int cardHeight = 300;
            int cardSpacing = 20;
            int startX = panelX + (panelWidth - (3 * cardWidth + 2 * cardSpacing)) / 2;
            int startY = panelY + 80;
            
            for (int i = 0; i < shopItems.Count; i++)
            {
                var item = shopItems[i];
                int cardX = startX + i * (cardWidth + cardSpacing);
                bool canAfford = _player.Stats.Coins >= item.Cost;
                
                // Card background
                Rectangle cardRect = new Rectangle(cardX, startY, cardWidth, cardHeight);
                Color cardColor = canAfford ? Color.DarkSlateBlue : Color.DarkGray;
                spriteBatch.Draw(_pixelTexture, cardRect, cardColor * 0.9f);
                UIHelpers.DrawBorder(spriteBatch, _pixelTexture, cardRect, canAfford ? item.IconColor : Color.Gray, 3);
                
                // Item icon (emoji placeholder)
                UIHelpers.DrawTextCentered(spriteBatch, _largeFont, item.Icon, cardX + cardWidth / 2, startY + 40, item.IconColor, 3.0f);
                
                // Item name
                UIHelpers.DrawTextCentered(spriteBatch, _largeFont, item.Name, cardX + cardWidth / 2, startY + 100, Color.White, 1.0f);
                
                // Description
                UIHelpers.DrawTextCentered(spriteBatch, _font, item.Description, cardX + cardWidth / 2, startY + 130, Color.LightGray, 0.7f);
                
                // Cost
                UIHelpers.DrawTextCentered(spriteBatch, _largeFont, $"{item.Cost}g", cardX + cardWidth / 2, startY + 200, Color.Gold, 1.2f);
                
                // Buy button
                int buttonY = startY + cardHeight - 50;
                Rectangle buyButton = new Rectangle(cardX + 40, buttonY, 120, 35);
                
                if (canAfford)
                {
                    Vector2 virtualMousePos = UIHelpers.ScreenToVirtualCoordinates(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), _destinationRectangle);
                    bool isHovered = buyButton.Contains(virtualMousePos);
                    UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _font, buyButton, "BUY", Color.Green, Color.White, isHovered);
                    _menuButtons.Add(new MenuButton(buyButton, $"buy_{i}"));
                }
                else
                {
                    UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _font, buyButton, "CAN'T AFFORD", Color.DarkGray, Color.DarkRed, false);
                }
            }
            
            // Skip button at bottom
            Rectangle skipButton = new Rectangle(panelX + (panelWidth - 180) / 2, panelY + panelHeight - 60, 180, 40);
            Vector2 skipMousePos = UIHelpers.ScreenToVirtualCoordinates(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), _destinationRectangle);
            bool skipHovered = skipButton.Contains(skipMousePos);
            UIHelpers.DrawMenuButton(spriteBatch, _pixelTexture, _font, skipButton, "Skip Shop", Color.Gray, Color.White, skipHovered);
            _menuButtons.Add(new MenuButton(skipButton, "skip"));
        }
        
        public void OnShow()
        {
            // Refresh shop items when shown
            _shopManager.ResetShop();
        }
        
        public void OnHide()
        {
            _menuButtons.Clear();
        }
        
        public bool WasMouseClickConsumed()
        {
            return _mouseClickConsumed;
        }
        
        private void HandleButtonClick(string action)
        {
            if (action.StartsWith("buy_"))
            {
                int itemIndex = int.Parse(action.Split('_')[1]);
                var shopItems = _shopManager.GetCurrentShopItems();
                if (itemIndex < shopItems.Count)
                {
                    _shopManager.PurchaseItem(shopItems[itemIndex], _player);
                }
            }
            else if (action == "skip")
            {
                _gameStateManager.OnNextLevelRequested?.Invoke();
            }
        }
    }
}
