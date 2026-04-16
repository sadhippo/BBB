using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BBB
{
    /// <summary>
    /// Types of shop items available for purchase
    /// </summary>
    public enum ShopItemType
    {
        // Stats (Passive Bonuses)
        GoldGloves,      // +15% gold drop
        BlueCrystal,     // +15% XP gain
        HealthPack,      // +5 HP/second regen
        
        // Mechanical (Active Effects)
        Shield,          // Absorb one hit
        FreezeRay,       // Enemies slowed when hit
        Boomerang,       // Projectiles return
        Feather          // Fall 50% slower
    }

    /// <summary>
    /// Represents a single shop item
    /// </summary>
    public class ShopItem
    {
        public ShopItemType Type { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Cost { get; set; }
        public Color IconColor { get; set; }
        public string Icon { get; set; } // Emoji/symbol for placeholder

        public ShopItem(ShopItemType type, string name, string description, int cost, Color iconColor, string icon)
        {
            Type = type;
            Name = name;
            Description = description;
            Cost = cost;
            IconColor = iconColor;
            Icon = icon;
        }
    }

    /// <summary>
    /// Manages the shop system, item selection, and purchases
    /// </summary>
    public class ShopManager
    {
        private static Random _random = new Random();
        private List<ShopItem> _allItems;
        private List<ShopItem> _currentShopItems;

        public ShopManager()
        {
            _allItems = new List<ShopItem>();
            _currentShopItems = new List<ShopItem>();
            InitializeShopItems();
        }

        private void InitializeShopItems()
        {
            _allItems = new List<ShopItem>
            {
                // Stats items (20-30 gold)
                new ShopItem(
                    ShopItemType.GoldGloves,
                    "Gold Gloves",
                    "+15% gold from enemies",
                    25,
                    Color.Gold,
                    "[$]"
                ),
                new ShopItem(
                    ShopItemType.BlueCrystal,
                    "Blue Crystal",
                    "+15% XP gain",
                    25,
                    Color.CornflowerBlue,
                    "[*]"
                ),
                new ShopItem(
                    ShopItemType.HealthPack,
                    "Health Pack",
                    "Regenerate +5 HP/sec",
                    30,
                    Color.Red,
                    "[+]"
                ),

                // Mechanical items (35-50 gold)
                new ShopItem(
                    ShopItemType.Shield,
                    "Shield",
                    "Absorb one hit",
                    40,
                    Color.LightBlue,
                    "[#]"
                ),
                new ShopItem(
                    ShopItemType.FreezeRay,
                    "Freeze Ray",
                    "Slow enemies when hit",
                    45,
                    Color.Cyan,
                    "[~]"
                ),
                new ShopItem(
                    ShopItemType.Boomerang,
                    "Boomerang",
                    "Projectiles return",
                    50,
                    Color.Orange,
                    "[@]"
                ),
                new ShopItem(
                    ShopItemType.Feather,
                    "Feather",
                    "Fall 50% slower",
                    35,
                    Color.White,
                    "[^]"
                )
            };
        }

        /// <summary>
        /// Get a random selection of shop items
        /// </summary>
        public List<ShopItem> GetRandomShopItems(int count = 3)
        {
            _currentShopItems = _allItems
                .OrderBy(x => _random.Next())
                .Take(count)
                .ToList();

            return _currentShopItems;
        }

        /// <summary>
        /// Get the current shop items (for display)
        /// </summary>
        public List<ShopItem> GetCurrentShopItems()
        {
            return _currentShopItems;
        }

        /// <summary>
        /// Attempt to purchase an item
        /// </summary>
        public bool PurchaseItem(ShopItem item, Player player)
        {
            // Check if player has enough gold
            if (player.Stats.Coins < item.Cost)
            {
                return false;
            }

            // Spend the gold
            player.Stats.SpendCoins(item.Cost);

            // Apply the item effect
            ApplyItemEffect(item.Type, player);

            System.Console.WriteLine($"Purchased: {item.Name} for {item.Cost} gold");
            return true;
        }

        /// <summary>
        /// Apply the permanent effect of a shop item
        /// </summary>
        private void ApplyItemEffect(ShopItemType itemType, Player player)
        {
            // Track which items the player has purchased (we'll add this to PlayerStats)
            switch (itemType)
            {
                case ShopItemType.GoldGloves:
                    player.Stats.GoldMultiplier += 0.15f;
                    break;

                case ShopItemType.BlueCrystal:
                    player.Stats.XPMultiplier += 0.15f;
                    break;

                case ShopItemType.HealthPack:
                    player.Stats.HealthRegen += 5f;
                    break;

                case ShopItemType.Shield:
                    player.Stats.ShieldCharges += 1;
                    break;

                case ShopItemType.FreezeRay:
                    player.Stats.HasFreezeRay = true;
                    break;

                case ShopItemType.Boomerang:
                    player.Stats.HasBoomerang = true;
                    break;

                case ShopItemType.Feather:
                    player.Stats.FallSpeedMultiplier = 0.5f;
                    break;
            }
        }

        /// <summary>
        /// Reset shop for a new round
        /// </summary>
        public void ResetShop()
        {
            _currentShopItems.Clear();
        }
    }
}
