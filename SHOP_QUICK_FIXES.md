# UIManager.cs Quick Fixes

You've done great work! Just 4 small changes needed to fix compilation errors:

## Fix 1: Remove line 67 (delete this entire line):
```csharp
// DELETE THIS LINE:
_shopManager.OnShopItemPurchased += OnShopItemPurchased;
```

## Fix 2: Change `ShowShopScreen()` to `ShowShop()` (around line 918):
```csharp
// CHANGE FROM:
public void ShowShopScreen()

// TO:
public void ShowShop()
```

## Fix 3: Delete lines 1061-1074 (the HandleShopItemClick block):
```csharp
// DELETE THIS ENTIRE BLOCK (around lines 1061-1074):
// Check for mouse clicks on shop items
if (_currentScreen == UIScreen.Shop)
{
    foreach (var item in _shopManager.ShopItems)
    {
        if (item.Bounds.Contains(virtualMousePos))
        {
            System.Console.WriteLine($"Shop item {item.Name} clicked!");
            HandleShopItemClick(item);
            _mouseClickConsumed = true;
            break;
        }
    }
}
```

## Fix 4: Replace HandleShopButtonClick (around line 1103):
```csharp
// REPLACE THIS:
if (_currentScreen == UIScreen.Shop)
{
    HandleShopButtonClick(action);
    return;
}

// WITH THIS:
if (_currentScreen == UIScreen.Shop)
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
    return;
}
```

That's it! After these 4 fixes, it should compile.
