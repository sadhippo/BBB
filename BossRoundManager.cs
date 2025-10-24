using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace BBB
{
    public class BossRoundManager
    {
        private GameStateManager _gameStateManager;
        private Player _player;
        private BubbleWorld _bubbleWorld;
        
        // Boss tracking
        private Boss _currentBoss;
        private bool _bossSpawned;
        private bool _bossDefeated;
        
        // Boss projectiles
        private List<BossProjectile> _bossProjectiles;
        
        // Boss scaling system
        private BossScalingManager _bossScalingManager;
        
        // Textures
        private Texture2D _robotBossTexture;
        private Texture2D _pixelTexture;
        
        public bool IsBossSpawned => _bossSpawned;
        public bool IsBossDefeated => _bossDefeated;
        public bool IsBossAlive => _currentBoss != null && _currentBoss.IsAlive;
        
        // Expose boss scaling debug info
        public BossScalingDebugInfo GetBossScalingDebugInfo() => _bossScalingManager.GetDebugInfo();
        
        public BossRoundManager(GameStateManager gameStateManager, Player player, BubbleWorld bubbleWorld)
        {
            _gameStateManager = gameStateManager;
            _player = player;
            _bubbleWorld = bubbleWorld;
            _bossProjectiles = new List<BossProjectile>();
            _bossScalingManager = new BossScalingManager();
            _pixelTexture = TextureManager.GetTexture("pixel");
        }
        
        public void LoadTextures(Texture2D robotBossTexture)
        {
            _robotBossTexture = robotBossTexture;
        }
        
        public void StartBossRound()
        {
            _bossSpawned = false;
            _bossDefeated = false;
            _currentBoss = null;
            _bossProjectiles.Clear();
            
            // Update boss scaling for current round
            _bossScalingManager.SetRound(_gameStateManager.CurrentRound);
            
            System.Console.WriteLine("=== BOSS ROUND STARTED ===");
        }
        
        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // Update boss scaling system
            _bossScalingManager.Update(deltaTime, _gameStateManager.CurrentRound);
            
            // Spawn boss if not spawned yet
            if (!_bossSpawned && !_bossDefeated)
            {
                SpawnBoss();
            }
            
            // Update boss
            if (_currentBoss != null && _currentBoss.IsActive)
            {
                _currentBoss.Update(gameTime, _player);
                
                // Check if boss was defeated
                if (_currentBoss.IsAlive == false && !_bossDefeated)
                {
                    _bossDefeated = true;
                    OnBossDefeated();
                }
            }
            
            // Update boss projectiles
            UpdateBossProjectiles(gameTime);
        }
        
        private void SpawnBoss()
        {
            // Determine which boss to spawn based on round number
            Boss boss = CreateBossForRound(_gameStateManager.CurrentRound);
            
            if (boss != null)
            {
                _currentBoss = boss;
                _currentBoss.OnProjectileSpawned += OnBossProjectileSpawned;
                _bossSpawned = true;
                
                System.Console.WriteLine($"=== BOSS SPAWNED === Round: {_gameStateManager.CurrentRound}, Type: {boss.GetType().Name}");
            }
        }
        
        private Boss CreateBossForRound(int roundNumber)
        {
            // Spawn position at center top
            Vector2 spawnPosition = new Vector2(512, -100);
            
            // Get scaled boss stats
            var scaledStats = _bossScalingManager.GetScaledStats(BossType.Robot);
            
            // For now, always spawn RobotBoss with scaled stats
            // In the future, you can add logic to spawn different bosses based on round
            // Example:
            // if (roundNumber == 10) return new LaserBoss(spawnPosition);
            // if (roundNumber == 15) return new TankBoss(spawnPosition);
            
            RobotBoss boss = new RobotBoss(spawnPosition, scaledStats);
            
            if (_robotBossTexture != null)
            {
                boss.LoadContent(_robotBossTexture);
            }
            
            System.Console.WriteLine($"Boss spawned with scaled stats - Health: {scaledStats.Health:F1}, Damage: {scaledStats.Damage:F1}");
            
            return boss;
        }
        
        private void OnBossDefeated()
        {
            System.Console.WriteLine("=== BOSS DEFEATED ===");
            // Future: Add special effects, rewards, etc.
        }
        
        private void OnBossProjectileSpawned(BossProjectile projectile)
        {
            _bossProjectiles.Add(projectile);
        }
        
        private void UpdateBossProjectiles(GameTime gameTime)
        {
            foreach (var projectile in _bossProjectiles)
            {
                projectile.Update(gameTime);
                
                // Remove projectiles that are off screen
                if (GameConfig.IsOffScreen(projectile.Position))
                {
                    projectile.IsActive = false;
                }
            }
            
            // Clean up inactive projectiles
            _bossProjectiles.RemoveAll(p => !p.IsActive);
        }
        
        public void CheckCollisions(System.Action onPlayerDeath, System.Action<Vector2, int> dropXP, System.Action<Vector2, int> dropCoins, System.Action<Vector2> dropHealth)
        {
            // Check boss projectile collisions with player
            foreach (var projectile in _bossProjectiles)
            {
                if (!projectile.IsActive) continue;
                
                bool hitSomething = false;
                
                // Check collision with bubbles first
                var allBubbles = _bubbleWorld.GetAllBubbles();
                foreach (var bubble in allBubbles)
                {
                    if (projectile.CheckCollisionWithBubble(bubble))
                    {
                        _bubbleWorld.DestroyBubbleAt(bubble.GridPosition);
                        projectile.IsActive = false;
                        hitSomething = true;
                        break;
                    }
                }
                
                if (hitSomething) continue;
                
                // Check collision with player
                if (projectile.CheckCollisionWithPlayer(_player))
                {
                    if (!_player.IsInvulnerable)
                    {
                        bool playerSurvived = _player.Stats.TakeDamage((int)projectile.Damage);
                        _player.TriggerInvulnerability();
                        
                        if (!playerSurvived)
                        {
                            onPlayerDeath?.Invoke();
                        }
                    }
                    
                    projectile.IsActive = false;
                }
            }
            
            // Check player projectiles hitting boss
            // This is handled by CombatManager, but we track the defeat here
        }
        
        public bool CheckBossCollisionWithProjectile(CombatProjectile projectile)
        {
            if (_currentBoss == null || !_currentBoss.IsActive || !_currentBoss.IsAlive)
                return false;
            
            return _currentBoss.CheckCollisionWithProjectile(projectile);
        }
        
        public void DamageBoss(float damage, System.Action<Vector2, int> dropXP, System.Action<Vector2, int> dropCoins, System.Action<Vector2> dropHealth)
        {
            if (_currentBoss == null || !_currentBoss.IsAlive) return;
            
            bool wasAlive = _currentBoss.IsAlive;
            _currentBoss.TakeDamage(damage);
            
            // Drop rewards if boss was killed
            if (wasAlive && !_currentBoss.IsAlive)
            {
                dropXP?.Invoke(_currentBoss.Position, _currentBoss.XPValue);
                dropCoins?.Invoke(_currentBoss.Position, _currentBoss.CoinValue);
                dropHealth?.Invoke(_currentBoss.Position);
                _bossDefeated = true;
                OnBossDefeated();
            }
        }
        
        public bool CheckBossCollisionWithPlayer()
        {
            if (_currentBoss == null || !_currentBoss.IsActive || !_currentBoss.IsAlive)
                return false;
            
            return _currentBoss.CheckCollisionWithPlayer(_player);
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            // Draw boss projectiles
            foreach (var projectile in _bossProjectiles)
            {
                projectile.Draw(spriteBatch, _pixelTexture);
            }
            
            // Draw boss
            if (_currentBoss != null && _currentBoss.IsActive)
            {
                _currentBoss.Draw(spriteBatch, _pixelTexture);
            }
        }
        
        public void Reset()
        {
            _bossSpawned = false;
            _bossDefeated = false;
            _currentBoss = null;
            _bossProjectiles.Clear();
        }
        
        public int GetBossProjectileCount()
        {
            return _bossProjectiles.Count;
        }
    }
}
