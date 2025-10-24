using System;

namespace BBB
{
    public class EnemyScalingManager
    {
        // Base scaling values
        private const float BASE_SPAWN_INTERVAL = 2.0f; // Base spawn interval in seconds (much faster!)
        private const float MIN_SPAWN_INTERVAL = 0.5f;  // Minimum spawn interval (very fast at high levels)
        
        // Round-based scaling factors
        private const float ROUND_HEALTH_MULTIPLIER = 0.15f;    // +15% health per round
        private const float ROUND_DAMAGE_MULTIPLIER = 0.10f;    // +10% damage per round
        private const float ROUND_SPAWN_RATE_MULTIPLIER = 0.15f; // +15% spawn rate per round (faster scaling)

        
        // Time-based scaling factors (within a round)
        private const float TIME_HEALTH_MULTIPLIER = 0.05f;     // +5% health per 30 seconds
        private const float TIME_DAMAGE_MULTIPLIER = 0.03f;     // +3% damage per 30 seconds
        private const float TIME_SPAWN_RATE_MULTIPLIER = 0.20f; // +20% spawn rate per 30 seconds (faster scaling)
        private const float TIME_SCALING_INTERVAL = 30.0f;     // Scale every 30 seconds
        
        // Current round and time tracking
        private int _currentRound;
        private float _roundTime;
        
        public EnemyScalingManager()
        {
            _currentRound = 1;
            _roundTime = 0f;
        }
        
        public void Update(float deltaTime, int currentRound)
        {
            _currentRound = currentRound;
            _roundTime += deltaTime;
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
        
        // Get scaled enemy stats
        public EnemyScaledStats GetScaledStats(EnemyType enemyType)
        {
            var baseStats = GetBaseStats(enemyType);
            
            // Calculate round-based multipliers
            float roundHealthMultiplier = 1.0f + ((_currentRound - 1) * ROUND_HEALTH_MULTIPLIER);
            float roundDamageMultiplier = 1.0f + ((_currentRound - 1) * ROUND_DAMAGE_MULTIPLIER);
            
            // Calculate time-based multipliers
            float timeIntervals = _roundTime / TIME_SCALING_INTERVAL;
            float timeHealthMultiplier = 1.0f + (timeIntervals * TIME_HEALTH_MULTIPLIER);
            float timeDamageMultiplier = 1.0f + (timeIntervals * TIME_DAMAGE_MULTIPLIER);
            
            // Combine multipliers
            float totalHealthMultiplier = roundHealthMultiplier * timeHealthMultiplier;
            float totalDamageMultiplier = roundDamageMultiplier * timeDamageMultiplier;
            
            return new EnemyScaledStats
            {
                Health = baseStats.Health * totalHealthMultiplier,
                Damage = baseStats.Damage * totalDamageMultiplier,
                Speed = baseStats.Speed, // Speed doesn't scale for now
                XPValue = Math.Max(1, (int)(baseStats.XPValue * (1.0f + (_currentRound - 1) * 0.1f))),
                CoinValue = Math.Max(1, (int)(baseStats.CoinValue * (1.0f + (_currentRound - 1) * 0.1f))),
                Size = baseStats.Size
            };
        }
        
        // Get scaled spawn parameters
        public SpawnScalingData GetSpawnScaling()
        {
            // Calculate round-based spawn scaling
            float roundSpawnMultiplier = 1.0f + ((_currentRound - 1) * ROUND_SPAWN_RATE_MULTIPLIER);
            
            // Calculate time-based spawn scaling
            float timeIntervals = _roundTime / TIME_SCALING_INTERVAL;
            float timeSpawnMultiplier = 1.0f + (timeIntervals * TIME_SPAWN_RATE_MULTIPLIER);
            
            // Combine spawn rate multipliers (higher multiplier = faster spawning = lower interval)
            float totalSpawnMultiplier = roundSpawnMultiplier * timeSpawnMultiplier;
            float scaledSpawnInterval = Math.Max(MIN_SPAWN_INTERVAL, BASE_SPAWN_INTERVAL / totalSpawnMultiplier);
            
            return new SpawnScalingData
            {
                SpawnInterval = scaledSpawnInterval,
                SpawnMultiplier = totalSpawnMultiplier
            };
        }
        
        // Get debug info for UI display
        public ScalingDebugInfo GetDebugInfo()
        {
            var spawnData = GetSpawnScaling();
            var flyingEnemyStats = GetScaledStats(EnemyType.Flying);
            
            return new ScalingDebugInfo
            {
                CurrentRound = _currentRound,
                RoundTime = _roundTime,
                SpawnInterval = spawnData.SpawnInterval,
                EnemyHealth = flyingEnemyStats.Health,
                EnemyDamage = flyingEnemyStats.Damage,
                TimeIntervals = _roundTime / TIME_SCALING_INTERVAL
            };
        }
        
        private BaseEnemyStats GetBaseStats(EnemyType enemyType)
        {
            return enemyType switch
            {
                EnemyType.Flying => new BaseEnemyStats
                {
                    Health = EnemyStats.FlyingEnemy.Health,
                    Damage = EnemyStats.FlyingEnemy.Damage,
                    Speed = EnemyStats.FlyingEnemy.Speed,
                    XPValue = EnemyStats.FlyingEnemy.XPValue,
                    CoinValue = EnemyStats.FlyingEnemy.CoinValue,
                    Size = EnemyStats.FlyingEnemy.Size
                },
                EnemyType.Ground => new BaseEnemyStats
                {
                    Health = EnemyStats.GroundEnemy.Health,
                    Damage = EnemyStats.GroundEnemy.Damage,
                    Speed = EnemyStats.GroundEnemy.Speed,
                    XPValue = EnemyStats.GroundEnemy.XPValue,
                    CoinValue = EnemyStats.GroundEnemy.CoinValue,
                    Size = EnemyStats.GroundEnemy.Size
                },
                EnemyType.Fast => new BaseEnemyStats
                {
                    Health = EnemyStats.FastEnemy.Health,
                    Damage = EnemyStats.FastEnemy.Damage,
                    Speed = EnemyStats.FastEnemy.Speed,
                    XPValue = EnemyStats.FastEnemy.XPValue,
                    CoinValue = EnemyStats.FastEnemy.CoinValue,
                    Size = EnemyStats.FastEnemy.Size
                },
                EnemyType.Tank => new BaseEnemyStats
                {
                    Health = EnemyStats.TankEnemy.Health,
                    Damage = EnemyStats.TankEnemy.Damage,
                    Speed = EnemyStats.TankEnemy.Speed,
                    XPValue = EnemyStats.TankEnemy.XPValue,
                    CoinValue = EnemyStats.TankEnemy.CoinValue,
                    Size = EnemyStats.TankEnemy.Size
                },
                _ => throw new ArgumentException($"Unknown enemy type: {enemyType}")
            };
        }
    }
    
    public enum EnemyType
    {
        Flying,
        Ground,
        Fast,
        Tank
    }
    
    public struct BaseEnemyStats
    {
        public float Health;
        public float Damage;
        public float Speed;
        public int XPValue;
        public int CoinValue;
        public int Size;
    }
    
    public struct EnemyScaledStats
    {
        public float Health;
        public float Damage;
        public float Speed;
        public int XPValue;
        public int CoinValue;
        public int Size;
    }
    
    public struct SpawnScalingData
    {
        public float SpawnInterval;
        public float SpawnMultiplier;
    }
    
    public struct ScalingDebugInfo
    {
        public int CurrentRound;
        public float RoundTime;
        public float SpawnInterval;
        public float EnemyHealth;
        public float EnemyDamage;
        public float TimeIntervals;
    }
}