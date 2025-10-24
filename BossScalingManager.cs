using System;

namespace BBB
{
    public class BossScalingManager
    {
        // Boss scaling is more aggressive than regular enemies
        private const float ROUND_HEALTH_MULTIPLIER = 0.25f;    // +25% health per round (vs 15% for enemies)
        private const float ROUND_DAMAGE_MULTIPLIER = 0.20f;    // +20% damage per round (vs 10% for enemies)
        
        // Current round and time tracking
        private int _currentRound;
        private float _roundTime;
        
        public BossScalingManager()
        {
            _currentRound = 1;
            _roundTime = 0f;
        }
        
        public void Update(float deltaTime, int currentRound)
        {
            _currentRound = currentRound;
            // No longer tracking round time for scaling
        }
        
        public void ResetRoundTime()
        {
            _roundTime = 0f;
        }
        
        public void SetRound(int round)
        {
            _currentRound = round;
            _roundTime = 0f;
        }
        
        public float GetRoundTime()
        {
            return _roundTime;
        }
        
        // Get scaled boss stats
        public BossScaledStats GetScaledStats(BossType bossType)
        {
            var baseStats = GetBaseStats(bossType);
            
            // Calculate round-based multipliers only (more aggressive than enemies)
            float roundHealthMultiplier = 1.0f + ((_currentRound - 1) * ROUND_HEALTH_MULTIPLIER);
            float roundDamageMultiplier = 1.0f + ((_currentRound - 1) * ROUND_DAMAGE_MULTIPLIER);
            
            return new BossScaledStats
            {
                Health = baseStats.Health * roundHealthMultiplier,
                Damage = baseStats.Damage * roundDamageMultiplier,
                XPValue = Math.Max(1, (int)(baseStats.XPValue * (1.0f + (_currentRound - 1) * 0.15f))), // +15% XP per round
                CoinValue = Math.Max(1, (int)(baseStats.CoinValue * (1.0f + (_currentRound - 1) * 0.15f))), // +15% coins per round
                Size = baseStats.Size
            };
        }
        
        // Get debug info for UI display
        public BossScalingDebugInfo GetDebugInfo()
        {
            var robotBossStats = GetScaledStats(BossType.Robot);
            
            return new BossScalingDebugInfo
            {
                CurrentRound = _currentRound,
                RoundTime = _roundTime,
                BossHealth = robotBossStats.Health,
                BossDamage = robotBossStats.Damage,
                TimeIntervals = 0f // No longer using time intervals
            };
        }
        
        private BaseBossStats GetBaseStats(BossType bossType)
        {
            return bossType switch
            {
                BossType.Robot => new BaseBossStats
                {
                    Health = 500f,
                    Damage = 30f,
                    XPValue = 10,
                    CoinValue = 25,
                    Size = 128
                },
                BossType.Laser => new BaseBossStats
                {
                    Health = 600f,
                    Damage = 25f,
                    XPValue = 75,
                    CoinValue = 40,
                    Size = 128
                },
                _ => throw new ArgumentException($"Unknown boss type: {bossType}")
            };
        }
    }
    
    public enum BossType
    {
        Robot,
        Laser
    }
    
    public struct BaseBossStats
    {
        public float Health;
        public float Damage;
        public int XPValue;
        public int CoinValue;
        public int Size;
    }
    
    public struct BossScaledStats
    {
        public float Health;
        public float Damage;
        public int XPValue;
        public int CoinValue;
        public int Size;
    }
    
    public struct BossScalingDebugInfo
    {
        public int CurrentRound;
        public float RoundTime;
        public float BossHealth;
        public float BossDamage;
        public float TimeIntervals;
    }
}