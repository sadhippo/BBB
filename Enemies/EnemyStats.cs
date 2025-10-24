using Microsoft.Xna.Framework;

namespace BBB
{
    public static class EnemyStats
    {
        // Flying Enemy Stats
        public static class FlyingEnemy
        {
            public static float Health = 50f;
            public static float Damage = 20f;
            public static float Speed = 80f; // Reduced from 150f to make it slower
            public static int XPValue = 1; // All enemies give 1 XP
            public static int CoinValue = 2; // Coins dropped when killed
            public static int Size = 32;
            
            // Movement behavior
            public static float BobIntensity = 2f;
            public static float MinDistanceToPlayer = 5f; // Minimum distance before stopping
            public static float AnimationSpeed = 3f;
        }
        
        // Template for future enemy types
        public static class GroundEnemy
        {
            public static float Health = 75f;
            public static float Damage = 30f;
            public static float Speed = 60f;
            public static int XPValue = 1; // All enemies give 1 XP
            public static int CoinValue = 2;
            public static int Size = 32;
        }
        
        public static class FastEnemy
        {
            public static float Health = 25f;
            public static float Damage = 15f;
            public static float Speed = 200f;
            public static int XPValue = 1; // All enemies give 1 XP
            public static int CoinValue = 2;
            public static int Size = 16;
        }
        
        public static class TankEnemy
        {
            public static float Health = 150f;
            public static float Damage = 40f;
            public static float Speed = 30f;
            public static int XPValue = 1; // All enemies give 1 XP
            public static int CoinValue = 2;
            public static int Size = 40;
        }
        
        // Global enemy modifiers (for difficulty scaling)
        public static class Global
        {
            public static float HealthMultiplier = 1.0f;
            public static float DamageMultiplier = 1.0f;
            public static float SpeedMultiplier = 1.0f;
            public static float XPMultiplier = 1.0f;
            public static float CoinMultiplier = 1.0f;
            
            // Apply global modifiers to any stat
            public static float ApplyHealthModifier(float baseHealth) => baseHealth * HealthMultiplier;
            public static float ApplyDamageModifier(float baseDamage) => baseDamage * DamageMultiplier;
            public static float ApplySpeedModifier(float baseSpeed) => baseSpeed * SpeedMultiplier;
            public static int ApplyXPModifier(int baseXP) => (int)(baseXP * XPMultiplier);
            public static int ApplyCoinModifier(int baseCoins) => (int)(baseCoins * CoinMultiplier);
            
            // Easy difficulty adjustment methods
            public static void SetEasyMode()
            {
                HealthMultiplier = 0.7f;
                DamageMultiplier = 0.8f;
                SpeedMultiplier = 0.8f;
                XPMultiplier = 1.2f;
                CoinMultiplier = 1.3f; // More coins in easy mode
            }
            
            public static void SetNormalMode()
            {
                HealthMultiplier = 1.0f;
                DamageMultiplier = 1.0f;
                SpeedMultiplier = 1.0f;
                XPMultiplier = 1.0f;
                CoinMultiplier = 1.0f;
            }
            
            public static void SetHardMode()
            {
                HealthMultiplier = 1.5f;
                DamageMultiplier = 1.3f;
                SpeedMultiplier = 1.2f;
                XPMultiplier = 1.5f;
                CoinMultiplier = 0.8f; // Fewer coins in hard mode
            }
        }
        
        // Utility methods for easy stat adjustments
        public static void MakeAllEnemiesSlower(float speedReduction = 0.5f)
        {
            FlyingEnemy.Speed *= speedReduction;
            GroundEnemy.Speed *= speedReduction;
            FastEnemy.Speed *= speedReduction;
            TankEnemy.Speed *= speedReduction;
        }
        
        public static void MakeAllEnemiesWeaker(float healthReduction = 0.7f)
        {
            FlyingEnemy.Health *= healthReduction;
            GroundEnemy.Health *= healthReduction;
            FastEnemy.Health *= healthReduction;
            TankEnemy.Health *= healthReduction;
        }
        
        public static void IncreaseAllXPRewards(float xpMultiplier = 1.5f)
        {
            FlyingEnemy.XPValue = (int)(FlyingEnemy.XPValue * xpMultiplier);
            GroundEnemy.XPValue = (int)(GroundEnemy.XPValue * xpMultiplier);
            FastEnemy.XPValue = (int)(FastEnemy.XPValue * xpMultiplier);
            TankEnemy.XPValue = (int)(TankEnemy.XPValue * xpMultiplier);
        }
        
        // Reset all stats to defaults
        public static void ResetToDefaults()
        {
            // Flying Enemy
            FlyingEnemy.Health = 50f;
            FlyingEnemy.Damage = 20f;
            FlyingEnemy.Speed = 80f; // Already reduced
            FlyingEnemy.XPValue = 2;

            
            // Other enemies (for future use)
            GroundEnemy.Health = 75f;
            GroundEnemy.Damage = 30f;
            GroundEnemy.Speed = 60f;
            GroundEnemy.XPValue = 3;
            
            FastEnemy.Health = 25f;
            FastEnemy.Damage = 15f;
            FastEnemy.Speed = 200f;
            FastEnemy.XPValue = 1;
            
            TankEnemy.Health = 150f;
            TankEnemy.Damage = 40f;
            TankEnemy.Speed = 30f;
            TankEnemy.XPValue = 5;
            
            // Reset global modifiers
            Global.SetNormalMode();
        }
    }
}