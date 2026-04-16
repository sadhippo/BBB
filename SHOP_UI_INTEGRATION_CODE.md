# Shop UI Integration - Code to Add to UIManager.cs

## 1. Add "Shop" to UIScreen enum (line 18, after "Victory")
```csharp
Victory,
Shop  // ADD THIS LINE
```

## 2. Add ShopManager field (line 33, after "private LevelUpManager _levelUpManager;")
```csharp
private LevelUpManager _levelUpManager;
private ShopManager _shopManager;  // ADD THIS LINE
```

## 3. Initialize ShopManager in constructor (line 63, after "OnLevelUp" subscription):
```csharp
// Subscribe to player level up events
_player.Stats.OnLevelUp += OnPlayerLevelUp;

// Initialize shop manager
_shopManager = new ShopManager();  // ADD THESE TWO LINES
```

## 4. Add Shop case to Draw() switch (line 163, after "Victory break;"):
```csharp
case UIScreen.Victory:
    DrawVictoryScreen(spriteBatch);
    break;
case UIScreen.Shop:         // ADD THESE 3 LINES
    DrawShopScreen(spriteBatch);
    break;
case UIScreen.None:
```

## 5. Add shop to HandleMouseInput() check (line 945):
Change:
```csharp
if (_currentScreen != UIScreen.GameOver && _currentScreen != UIScreen.Victory && _currentScreen != UIScreen.MainMenu)
```

To:
```csharp
if (_currentScreen != UIScreen.GameOver && _currentScreen != UIScreen.Victory && _currentScreen != UIScreen.MainMenu && _currentScreen != UIScreen.Shop)
```

## 6. Add shop purchases to HandleButtonClick() (around line 1005, in the switch statement):
```csharp
private void HandleButtonClick(string action)
{
    // ADD THIS AT THE START:
    if (action.StartsWith("buy_"))
    {
        int itemIndex = int.Parse(action.Split('_')[1]);
        var shopItems = _shopManager.GetCurrentShopItems();
        if (itemIndex < shopItems.Count)
        {
            if (_shopManager.PurchaseItem(shopItems[itemIndex], _player))
            {
                System.Console.WriteLine($"Purchased {shopItems[itemIndex].Name}!");
            }
        }
        return;
    }
    
    switch (action)
    {
        case "start":
            _gameStateManager.OnStartGameRequested?.Invoke();
            break;
        case "restart":
            _gameStateManager.OnRestartRequested?.Invoke();
            break;
        case "menu":
            _gameStateManager.OnReturnToMenuRequested?.Invoke();
            break;
        case "nextround":
            _gameStateManager.OnNextLevelRequested?.Invoke();
            break;
        case "skip":          // ADD THIS CASE
            _gameStateManager.OnNextLevelRequested?.Invoke();
            break;
        case "exit":
            System.Environment.Exit(0);
            break;
    }
}
```

## 7. Add ShowShop() method (before CloseAllScreens, around line 918):
```csharp
public void ShowShop()
{
    _currentScreen = UIScreen.Shop;
    _shopManager.GetRandomShopItems(3);
}
```

## 8. Add DrawShopScreen() method (before CloseAllScreens, around line 918):
```csharp
private void DrawShopScreen(SpriteBatch spriteBatch)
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
    DrawBorder(spriteBatch, panel, Color.Gold, 4);
    
    // Title
    DrawTextCentered(spriteBatch, "SHOP", panelX + panelWidth / 2, panelY + 25, Color.Gold, 1.5f, true);
    
    // Gold display
    DrawText(spriteBatch, $"Gold: {_player.Stats.Coins}", panelX + 30, panelY + 25, Color.Gold, 1.2f);
    
    // Get shop items
    var shopItems = _shopManager.GetCurrentShopItems();
    if (shopItems.Count == 0)
        shopItems = _shopManager.GetRandomShopItems(3);
    
    // Draw 3 item cards
    _currentMenuButtons.Clear();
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
        DrawBorder(spriteBatch, cardRect, canAfford ? item.IconColor : Color.Gray, 3);
        
        // Item icon (emoji placeholder)
        DrawTextCentered(spriteBatch, item.Icon, cardX + cardWidth / 2, startY + 40, item.IconColor, 3.0f, true);
        
        // Item name
        DrawTextCentered(spriteBatch, item.Name, cardX + cardWidth / 2, startY + 100, Color.White, 1.0f, true);
        
        // Description (simple, not wrapped for now)
        DrawTextCentered(spriteBatch, item.Description, cardX + cardWidth / 2, startY + 130, Color.LightGray, 0.7f);
        
        // Cost
        DrawTextCentered(spriteBatch, $"{item.Cost}g", cardX + cardWidth / 2, startY + 200, Color.Gold, 1.2f, true);
        
        // Buy button
        int buttonY = startY + cardHeight - 50;
        Rectangle buyButton = new Rectangle(cardX + 40, buttonY, 120, 35);
        
        if (canAfford)
        {
            DrawMenuButton(spriteBatch, buyButton, "BUY", Color.Green, Color.White);
            _currentMenuButtons.Add(new MenuButton(buyButton, $"buy_{i}"));
        }
        else
        {
            DrawMenuButton(spriteBatch, buyButton, "SOLD OUT", Color.DarkGray, Color.DarkRed);
        }
    }
    
    // Skip button at bottom
    Rectangle skipButton = new Rectangle(panelX + (panelWidth - 180) / 2, panelY + panelHeight - 60, 180, 40);
    DrawMenuButton(spriteBatch, skipButton, "Skip Shop", Color.Gray, Color.White);
    _currentMenuButtons.Add(new MenuButton(skipButton, "skip"));
}
```

## 9. Call shop after victory (in Game1.cs, modify AdvanceToNextLevel):
Find the victory button handler (in UIManager or Game1) and change it to show the shop:
```csharp
// In Game1.cs AdvanceToNextLevel() or wherever "nextround" is handled
_uiManager.ShowShop();  // Instead of immediately advancing
```

That's it! Once these additions are made, build the project and test.
