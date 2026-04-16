using Microsoft.Xna.Framework;
using System;

namespace BBB
{
    // Forward reference to UpgradeType from LevelUpManager
    public enum UpgradeType
    {
        Health,
        Speed,
        ProjectileCount,
        JumpHeight,
        MaxJumps,
        FireRate,
        Damage,
        ProjectileSpeed
    }

    public class PlayerStats
    {
        // Movement stats
        public float MoveSpeed { get; set; } = 200f;
        public float JumpSpeed { get; set; } = 400f;
        public int MaxJumps { get; set; } = 1;
        public float JumpHeight { get; set; } = 1.0f; // Multiplier for jump power
        
        // Combat stats
        public int Health { get; set; } = 100;
        public int MaxHealth { get; set; } = 100;
        public int Armor { get; set; } = 0;
        public int ProjectileCount { get; set; } = 1; // Number of projectiles per shot (includes upgrades)
        public float FireRate { get; set; } = 1.5f; // Shots per second (start slower)
        public float ProjectileSpeed { get; set; } = 400f;
        public float ProjectileDamage { get; set; } = 25f;
        
        // Weapon stat modifiers
        public float DamageMultiplier { get; set; } = 1.0f; // Damage multiplier
        public float ProjectileSpeedMultiplier { get; set; } = 1.0f; // Speed multiplier
        
        // Auto-shooting
        public bool AutoShootEnabled { get; set; } = true;
        public float AutoShootRange { get; set; } = 300f;
        
        // XP and Leveling system
        public int XP { get; set; } = 0;
        public int Level { get; set; } = 1;
        public int XPToNextLevel { get; set; } = 1; // XP needed for next level
        
        // Currency system
        public int Coins { get; set; } = 0;
        
        // Shop item effects (permanent until game over)
        public float GoldMultiplier { get; set; } = 1.0f; // Gold Gloves: +15% = 1.15
        public float XPMultiplier { get; set; } = 1.0f; // Blue Crystal: +15% = 1.15
        public float HealthRegen { get; set; } = 0f; // Health Pack: +5 HP/sec
        public int ShieldCharges { get; set; } = 0; // Shield: absorb one hit
        public bool HasFreezeRay { get; set; } = false; // Freeze Ray: slow enemies
        public bool HasBoomerang { get; set; } = false; // Boomerang: projectiles return
        public float FallSpeedMultiplier { get; set; } = 1.0f; // Feather: 0.5 = 50% slower
        
        // Upgrade costs (for future upgrade system)
        public int SpeedUpgradeCost { get; set; } = 10;
        public int JumpUpgradeCost { get; set; } = 15;
        public int HealthUpgradeCost { get; set; } = 20;
        public int ArmorUpgradeCost { get; set; } = 25;
        public int ProjectileUpgradeCost { get; set; } = 30;
        
        public PlayerStats()
        {
            // Default stats - balanced for early game
        }
        
        // Upgrade methods
        public void UpgradeSpeed()
        {
            MoveSpeed += 50f;
            SpeedUpgradeCost += 5;
        }
        
        public void UpgradeJump()
        {
            if (MaxJumps < 3) // Cap at triple jump
            {
                MaxJumps++;
            }
            else
            {
                JumpHeight += 0.2f; // Increase jump power instead
            }
            JumpUpgradeCost += 5;
        }
        
        public void UpgradeHealth()
        {
            MaxHealth += 25;
            Health = MaxHealth; // Full heal on upgrade
            HealthUpgradeCost += 10;
        }
        
        public void UpgradeArmor()
        {
            Armor += 5;
            ArmorUpgradeCost += 10;
        }
        
        public void UpgradeProjectiles()
        {
            
                ProjectileCount++;
                ProjectileUpgradeCost += 15;
        }
        
        public void UpgradeFireRate()
        {
            
                FireRate += 0.3f;
 
        }
        
        // Damage calculation with armor
        public int CalculateDamageReceived(int incomingDamage)
        {
            int actualDamage = incomingDamage - Armor;
            return actualDamage > 0 ? actualDamage : 1; // Always take at least 1 damage
        }
        
        // Take damage and return true if still alive
        public bool TakeDamage(int damage)
        {
            int actualDamage = CalculateDamageReceived(damage);
            Health -= actualDamage;
            
            if (Health <= 0)
            {
                Health = 0;
                return false; // Player died
            }
            
            return true; // Player survived
        }
        
        // Check if player is dead
        public bool IsDead()
        {
            return Health <= 0;
        }
        
        // Reset stats for complete game restart (lose all progress)
        public void ResetForRestart()
        {
            // Reset to starting values
            Health = 100;
            MaxHealth = 100;
            XP = 0;
            Level = 1;
            XPToNextLevel = 1;
            Coins = 0;
            
            // Reset movement stats
            MoveSpeed = 200f;
            JumpSpeed = 400f;
            MaxJumps = 1;
            JumpHeight = 1.0f;
            
            // Reset combat stats
            Armor = 0;
            ProjectileCount = 1;
            FireRate = 1.5f;
            ProjectileSpeed = 400f;
            ProjectileDamage = 25f;
            
            // Reset weapon modifiers
            DamageMultiplier = 1.0f;
            ProjectileSpeedMultiplier = 1.0f;
            
            // Reset upgrade costs
            SpeedUpgradeCost = 10;
            JumpUpgradeCost = 15;
            HealthUpgradeCost = 20;
            ArmorUpgradeCost = 25;
            ProjectileUpgradeCost = 30;
            
            // Reset shop items
            ResetShopItems();
        }
        
        // Reset only what should be reset between levels (preserve progression)
        public void ResetForNextLevel()
        {
            // Restore health but keep upgrades
            Health = MaxHealth; // Full heal for next level
            
            // Keep: XP, Level, Coins, all upgrades, all stats
            // This method intentionally keeps most data for progression
            
            // Debug output to verify stats are preserved
            System.Console.WriteLine($"Stats after reset - MaxJumps: {MaxJumps}, JumpHeight: {JumpHeight}, ProjectileCount: {ProjectileCount}, FireRate: {FireRate}, DamageMultiplier: {DamageMultiplier}");
        }
        
        // Heal player
        public void Heal(int amount)
        {
            Health += amount;
            if (Health > MaxHealth)
                Health = MaxHealth;
        }
        
        // Get effective jump speed with height multiplier
        public float GetEffectiveJumpSpeed()
        {
            return JumpSpeed * JumpHeight;
        }
        
        // XP and Leveling methods
        public bool GainXP(int amount)
        {
            // Apply shop item multiplier (Blue Crystal)
            int adjustedAmount = (int)(amount * XPMultiplier);
            XP += adjustedAmount;
            
            // Check for level up
            while (XP >= XPToNextLevel)
            {
                LevelUp();
            }
            
            return true;
        }
        
        private void LevelUp()
        {
            XP -= XPToNextLevel;
            Level++;
            
            // Calculate next level XP requirement with new progression
            if (Level <= 5)
            {
                // Levels 1-5: Increment by 1 (Level 2 = 1 XP, Level 3 = 2 XP, etc.)
                XPToNextLevel = Level;
            }
            else if (Level <= 10)
            {
                // Levels 6-10: Increment by 2 (Level 6 = 6 XP, Level 7 = 8 XP, etc.)
                XPToNextLevel = 4 + ((Level - 5) * 2);
            }
            else
            {
                // Levels 11+: Increment by 5 (Level 11 = 20 XP, Level 12 = 25 XP, etc.)
                XPToNextLevel = 15 + ((Level - 10) * 5);
            }
            
            // Trigger level up event for UI
            OnLevelUp?.Invoke();
        }
        
        // Event for when player levels up
        public event Action OnLevelUp;
        
        // Apply upgrades from level up system
        public void ApplyUpgrade(UpgradeType upgradeType)
        {
            switch (upgradeType)
            {
                case UpgradeType.Health:
                    MaxHealth += 25;
                    Health = MaxHealth; // Full heal
                    break;
                    
                case UpgradeType.Speed:
                    MoveSpeed += 50f;
                    break;
                    
                case UpgradeType.ProjectileCount:
                    // Remove the cap - allow unlimited projectiles
                    ProjectileCount++;
                    System.Console.WriteLine($"ProjectileCount upgraded to: {ProjectileCount}");
                    break;
                    
                case UpgradeType.JumpHeight:
                    JumpHeight += 0.2f;
                    break;
                    
                case UpgradeType.MaxJumps:
                    if (MaxJumps < 3) // Cap at triple jump
                    {
                        MaxJumps++;
                        System.Console.WriteLine($"MaxJumps upgraded to: {MaxJumps}");
                    }
                    else
                    {
                        JumpHeight += 0.3f; // If maxed, increase jump power instead
                        System.Console.WriteLine($"MaxJumps already at 3, increased JumpHeight to: {JumpHeight}");
                    }
                    break;
                    
                case UpgradeType.FireRate:
                    if (FireRate < 8.0f)
                    {
                        FireRate += 0.5f;
                        System.Console.WriteLine($"FireRate upgraded to: {FireRate}");
                    }
                    else
                    {
                        ProjectileDamage += 5f; // If maxed, increase damage instead
                        System.Console.WriteLine($"FireRate maxed, ProjectileDamage upgraded to: {ProjectileDamage}");
                    }
                    break;
                    
                case UpgradeType.Damage:
                    DamageMultiplier += 0.25f; // +25% damage
                    System.Console.WriteLine($"DamageMultiplier upgraded to: {DamageMultiplier}");
                    break;
                    
                case UpgradeType.ProjectileSpeed:
                    ProjectileSpeedMultiplier += 0.2f; // +20% projectile speed
                    System.Console.WriteLine($"ProjectileSpeedMultiplier upgraded to: {ProjectileSpeedMultiplier}");
                    break;
            }
        }
        
        // Get current XP progress as percentage (0.0 to 1.0)
        public float GetXPProgress()
        {
            if (XPToNextLevel <= 0) return 1.0f;
            return (float)XP / XPToNextLevel;
        }
        
        // Get total XP earned (for display)
        public int GetTotalXP()
        {
            int totalXP = XP;
            
            // Add XP from all previous levels
            for (int i = 1; i < Level; i++)
            {
                totalXP += (int)(10 * Math.Pow(i, 1.2));
            }
            
            return totalXP;
        }
        
        // Coin methods
        public void GainCoins(int amount)
        {
            // Apply shop item multiplier (Gold Gloves)
            int adjustedAmount = (int)(amount * GoldMultiplier);
            Coins += adjustedAmount;
        }
        
        public bool SpendCoins(int amount)
        {
            if (Coins >= amount)
            {
                Coins -= amount;
                return true;
            }
            return false;
        }
        
        // Reset shop items (called on game over/victory)
        public void ResetShopItems()
        {
            GoldMultiplier = 1.0f;
            XPMultiplier = 1.0f;
            HealthRegen = 0f;
            ShieldCharges = 0;
            HasFreezeRay = false;
            HasBoomerang = false;
            FallSpeedMultiplier = 1.0f;
        }
    }
}