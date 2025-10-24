using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using BBB.Pickups;
using BBB.ItemSystem;

namespace BBB
{
    public class CombatManager
    {
        private List<CombatProjectile> _projectiles;
        private List<BossProjectile> _bossProjectiles;
        private List<Enemy> _enemies;
        private List<XPPickup> _xpPickups;
        private List<CoinPickup> _coinPickups;
        private List<HealthPickup> _healthPickups;
        private List<ItemPickup> _itemPickups;
        private Player _player;
        private Texture2D _pixelTexture;
        private Texture2D _flyingEnemyTexture;
        private GameStateManager _gameStateManager;
        private BubbleWorld _bubbleWorld;
        private BossRoundManager _bossRoundManager;
        private EnemyScalingManager _scalingManager;
        
        private Random _random;
        
        // Enemy spawning (now dynamic based on scaling)
        private float _enemySpawnTimer;
        
        // Statistics tracking
        private int _enemiesKilled = 0;
        
        public CombatManager(Player player, GameStateManager gameStateManager, BubbleWorld bubbleWorld)
        {
            _player = player;
            _gameStateManager = gameStateManager;
            _bubbleWorld = bubbleWorld;
            _pixelTexture = TextureManager.GetTexture("pixel"); // Use shared pixel texture
            _projectiles = new List<CombatProjectile>();
            _bossProjectiles = new List<BossProjectile>();
            _enemies = new List<Enemy>();
            _xpPickups = new List<XPPickup>();
            _coinPickups = new List<CoinPickup>();
            _healthPickups = new List<HealthPickup>();
            _itemPickups = new List<ItemPickup>();
            _random = new Random();
            _enemiesKilled = 0;
            
            // Initialize boss round manager
            _bossRoundManager = new BossRoundManager(gameStateManager, player, bubbleWorld);
            
            // Initialize enemy scaling manager
            _scalingManager = new EnemyScalingManager();
            
            // Don't spawn initial enemy here - wait for textures to be loaded
        }
        
        public void LoadEnemyTextures(Texture2D flyingEnemyTexture, Texture2D robotBossTexture = null)
        {
            _flyingEnemyTexture = flyingEnemyTexture;
            
            // Load boss textures into boss round manager
            _bossRoundManager.LoadTextures(robotBossTexture);
            
            // Apply texture to existing enemies
            foreach (var enemy in _enemies)
            {
                if (enemy is FlyingEnemy flyingEnemy && _flyingEnemyTexture != null)
                {
                    flyingEnemy.LoadContent(_flyingEnemyTexture);
                    System.Console.WriteLine("Applied texture to existing flying enemy");
                }
            }
            
            System.Console.WriteLine($"Flying enemy texture loaded: {_flyingEnemyTexture != null}");
            System.Console.WriteLine($"Robot boss texture loaded: {robotBossTexture != null}");
            
            // Now spawn initial enemy with texture loaded
            SpawnEnemy();
        }
        
        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // Update scaling manager with current round and time
            _scalingManager.Update(deltaTime, _gameStateManager.CurrentRound);
            
            // Update based on round type
            if (_gameStateManager.IsBossRound())
            {
                // Boss round logic
                _bossRoundManager.Update(gameTime);
            }
            else
            {
                // Normal round logic
                UpdateEnemySpawning(deltaTime);
                UpdateEnemies(gameTime);
            }
            
            // Update projectiles (always)
            UpdateProjectiles(gameTime);
            
            // Update pickups (always)
            UpdateXPPickups(gameTime);
            UpdateCoinPickups(gameTime);
            UpdateHealthPickups(gameTime);
            UpdateItemPickups(gameTime);
            
            // Check collisions
            CheckCollisions();
            
            // Clean up inactive objects
            CleanupInactiveObjects();
        }
        
        private void UpdateEnemySpawning(float deltaTime)
        {
            _enemySpawnTimer += deltaTime;
            
            // Get current scaling data
            var spawnScaling = _scalingManager.GetSpawnScaling();
            
            if (_enemySpawnTimer >= spawnScaling.SpawnInterval)
            {
                // Calculate how many enemies to spawn based on round time
                // Every 20 seconds, spawn one additional enemy
                float roundTime = _scalingManager.GetRoundTime();
                int enemiesToSpawn = 1 + (int)(roundTime / 20f);
                
                // Spawn multiple enemies
                for (int i = 0; i < enemiesToSpawn; i++)
                {
                    SpawnEnemy();
                }
                
                _enemySpawnTimer = 0f;
            }
        }
        
        private void SpawnEnemy()
        {
            // Spawn enemy at random position on screen edges
            Vector2 spawnPosition;
            
            int side = _random.Next(4); // 0=top, 1=right, 2=bottom, 3=left
            
            spawnPosition = GameConfig.GetRandomSpawnPosition(_random, side);
            
            // Get scaled stats for the enemy
            var scaledStats = _scalingManager.GetScaledStats(EnemyType.Flying);
            
            // Create enemy with scaled stats
            Enemy enemy = new FlyingEnemy(spawnPosition, scaledStats);
            if (enemy is FlyingEnemy flyingEnemy && _flyingEnemyTexture != null)
            {
                flyingEnemy.LoadContent(_flyingEnemyTexture);
            }
            _enemies.Add(enemy);
        }
        
        private Enemy FindNearestEnemy()
        {
            Enemy nearest = null;
            float nearestDistance = float.MaxValue;
            
            foreach (var enemy in _enemies)
            {
                if (!enemy.IsAlive) continue;
                
                float distance = Vector2.Distance(_player.Position, enemy.Position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = enemy;
                }
            }
            
            return nearest;
        }
        
        private void UpdateProjectiles(GameTime gameTime)
        {
            foreach (var projectile in _projectiles)
            {
                projectile.Update(gameTime);
                
                // Remove projectiles that are off screen
                if (GameConfig.IsOffScreen(projectile.Position))
                {
                    projectile.IsActive = false;
                }
            }
        }
        
        private void UpdateEnemies(GameTime gameTime)
        {
            foreach (var enemy in _enemies)
            {
                enemy.Update(gameTime, _player);
            }
        }
        
        private void UpdateXPPickups(GameTime gameTime)
        {
            foreach (var pickup in _xpPickups)
            {
                pickup.Update(gameTime, _player);
            }
        }
        
        private void UpdateCoinPickups(GameTime gameTime)
        {
            foreach (var pickup in _coinPickups)
            {
                pickup.Update(gameTime, _player);
            }
        }
        
        private void UpdateHealthPickups(GameTime gameTime)
        {
            foreach (var pickup in _healthPickups)
            {
                pickup.Update(gameTime, _player);
            }
        }
        
        private void UpdateItemPickups(GameTime gameTime)
        {
            foreach (var pickup in _itemPickups)
            {
                pickup.Update(gameTime, _player);
            }
        }
        
        private void CheckCollisions()
        {
            // Check projectile vs enemy collisions (regular enemies)
            foreach (var projectile in _projectiles)
            {
                if (!projectile.IsActive || !projectile.IsPlayerProjectile) continue;
                
                // Check regular enemies
                foreach (var enemy in _enemies)
                {
                    if (enemy.CheckCollisionWithProjectile(projectile))
                    {
                        bool wasAlive = enemy.IsAlive;
                        enemy.TakeDamage(projectile.Damage);
                        
                        // Drop XP and coins if enemy was killed
                        if (wasAlive && !enemy.IsAlive)
                        {
                            DropXP(enemy.Position, enemy.XPValue);
                            DropCoins(enemy.Position, enemy.CoinValue);
                            DropHealthWithChance(enemy.Position);
                            DropItemWithChance(enemy.Position);
                            _enemiesKilled++;
                        }
                        
                        projectile.IsActive = false;
                        break;
                    }
                }
                
                // Check boss (if boss round)
                if (_gameStateManager.IsBossRound() && projectile.IsActive)
                {
                    if (_bossRoundManager.CheckBossCollisionWithProjectile(projectile))
                    {
                        _bossRoundManager.DamageBoss(projectile.Damage, DropXP, DropCoins, DropHealthWithChance);
                        projectile.IsActive = false;
                    }
                }
            }
            
            // Check enemy vs player collisions (regular enemies)
            foreach (var enemy in _enemies)
            {
                if (enemy.CheckCollisionWithPlayer(_player))
                {
                    if (_player.IsInvulnerable) continue;
                    
                    bool playerSurvived = _player.Stats.TakeDamage((int)enemy.Damage);
                    _player.TriggerInvulnerability();
                    
                    // Regular enemies: kamikaze style
                    if (enemy.IsAlive)
                    {
                        DropXP(enemy.Position, enemy.XPValue);
                        DropHealthWithChance(enemy.Position);
                        DropItemWithChance(enemy.Position);
                        enemy.IsAlive = false;
                        _enemiesKilled++;
                    }
                    
                    if (!playerSurvived)
                    {
                        HandlePlayerDeath();
                    }
                }
            }
            
            // Check boss collisions (if boss round)
            if (_gameStateManager.IsBossRound())
            {
                // Boss vs player collision
                if (_bossRoundManager.CheckBossCollisionWithPlayer())
                {
                    if (!_player.IsInvulnerable)
                    {
                        bool playerSurvived = _player.Stats.TakeDamage(30); // Boss contact damage
                        _player.TriggerInvulnerability();
                        
                        if (!playerSurvived)
                        {
                            HandlePlayerDeath();
                        }
                    }
                }
                
                // Boss projectiles vs player/bubbles
                _bossRoundManager.CheckCollisions(HandlePlayerDeath, DropXP, DropCoins, DropHealthWithChance);
            }
            
            // Check XP pickup vs player collisions
            foreach (var pickup in _xpPickups)
            {
                if (pickup.CheckCollisionWithPlayer(_player))
                {
                    _player.Stats.GainXP(pickup.XPValue);
                    pickup.IsActive = false;
                }
            }
            
            // Check coin pickup vs player collisions
            foreach (var pickup in _coinPickups)
            {
                if (pickup.CheckCollisionWithPlayer(_player))
                {
                    _player.Stats.GainCoins(pickup.CoinValue);
                    pickup.IsActive = false;
                }
            }
            
            // Check health pickup vs player collisions
            foreach (var pickup in _healthPickups)
            {
                if (pickup.CheckCollisionWithPlayer(_player))
                {
                    _player.Stats.Heal(pickup.HealthValue);
                    pickup.IsActive = false;
                }
            }
            
            // Check item pickup vs player collisions
            foreach (var pickup in _itemPickups)
            {
                if (pickup.CheckCollisionWithPlayer(_player))
                {
                    var effect = ItemEffectFactory.CreateEffect(pickup.ItemType);
                    _player.ItemEffects.AddEffect(effect);
                    pickup.IsActive = false;
                    
                    System.Console.WriteLine($"Player picked up: {ItemEffectFactory.GetItemName(pickup.ItemType)}");
                }
            }
        }
        
        private void HandlePlayerDeath()
        {
            // Trigger game over state
            _gameStateManager.TriggerGameOver();
        }
        
        private void CleanupInactiveObjects()
        {
            // Remove inactive projectiles
            _projectiles.RemoveAll(p => !p.IsActive);
            
            // Remove inactive boss projectiles
            _bossProjectiles.RemoveAll(p => !p.IsActive);
            
            // Remove inactive enemies (includes dead enemies after cleanup timer)
            _enemies.RemoveAll(e => !e.IsActive);
            
            // Remove inactive XP pickups
            _xpPickups.RemoveAll(p => !p.IsActive);
            
            // Remove inactive coin pickups
            _coinPickups.RemoveAll(p => !p.IsActive);
            
            // Remove inactive health pickups
            _healthPickups.RemoveAll(p => !p.IsActive);
            
            // Remove inactive item pickups
            _itemPickups.RemoveAll(p => !p.IsActive);
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            // Draw projectiles
            foreach (var projectile in _projectiles)
            {
                projectile.Draw(spriteBatch, _pixelTexture);
            }
            
            // Draw boss (if boss round)
            if (_gameStateManager.IsBossRound())
            {
                _bossRoundManager.Draw(spriteBatch);
            }
            
            // Draw regular enemies
            foreach (var enemy in _enemies)
            {
                enemy.Draw(spriteBatch, _pixelTexture);
            }
            
            // Draw XP pickups
            foreach (var pickup in _xpPickups)
            {
                pickup.Draw(spriteBatch, _pixelTexture);
            }
            
            // Draw coin pickups
            foreach (var pickup in _coinPickups)
            {
                pickup.Draw(spriteBatch, _pixelTexture);
            }
            
            // Draw health pickups
            foreach (var pickup in _healthPickups)
            {
                pickup.Draw(spriteBatch, _pixelTexture);
            }
            
            // Draw item pickups
            foreach (var pickup in _itemPickups)
            {
                pickup.Draw(spriteBatch, _pixelTexture);
            }
        }
        
        // Create a player projectile (used by weapon system)
        public void CreatePlayerProjectile(Vector2 position, Vector2 direction, float speed, float damage)
        {
            CombatProjectile projectile = new CombatProjectile(
                position,
                direction,
                speed,
                damage,
                true
            );
            
            _projectiles.Add(projectile);
        }
        
        // Get stats for UI display
        public int GetAliveEnemyCount()
        {
            return _enemies.Count(e => e.IsAlive);
        }
        
        public int GetProjectileCount()
        {
            return _projectiles.Count;
        }
        
        public int GetXPPickupCount()
        {
            return _xpPickups.Count;
        }
        
        public int GetCoinPickupCount()
        {
            return _coinPickups.Count;
        }
        
        public int GetHealthPickupCount()
        {
            return _healthPickups.Count;
        }
        
        public int GetItemPickupCount()
        {
            return _itemPickups.Count;
        }
        
        public int GetEnemiesKilled()
        {
            return _enemiesKilled;
        }
        
        public bool IsBossDefeated()
        {
            return _gameStateManager.IsBossRound() && _bossRoundManager.IsBossDefeated;
        }
        
        public bool CanShowWinZone()
        {
            // On boss rounds, only show win zone after boss is defeated
            // On regular rounds, always show win zone
            if (_gameStateManager.IsBossRound())
            {
                return _bossRoundManager.IsBossDefeated;
            }
            return true;
        }
        
        // Get scaling debug info for UI
        public ScalingDebugInfo GetScalingDebugInfo()
        {
            return _scalingManager.GetDebugInfo();
        }
        
        // Reset for game restart
        public void ResetForRestart()
        {
            _projectiles.Clear();
            _bossProjectiles.Clear();
            _enemies.Clear();
            _xpPickups.Clear();
            _coinPickups.Clear();
            _healthPickups.Clear();
            _itemPickups.Clear();
            _enemiesKilled = 0;
            _enemySpawnTimer = 0f;
            
            // Reset scaling manager for new round
            _scalingManager.SetRound(_gameStateManager.CurrentRound);
            
            // Reset boss round manager
            _bossRoundManager.Reset();
            
            // Start appropriate round type
            if (_gameStateManager.IsBossRound())
            {
                _bossRoundManager.StartBossRound();
            }
            else
            {
                // Spawn initial enemy for normal rounds
                SpawnEnemy();
            }
        }
        
        // Reset for new round (keeps progress)
        public void ResetForNewRound()
        {
            _projectiles.Clear();
            _bossProjectiles.Clear();
            _enemies.Clear();
            _xpPickups.Clear();
            _coinPickups.Clear();
            _healthPickups.Clear();
            _itemPickups.Clear();
            _enemiesKilled = 0;
            _enemySpawnTimer = 0f;
            
            // Reset scaling manager for new round
            _scalingManager.SetRound(_gameStateManager.CurrentRound);
            
            // Reset boss round manager
            _bossRoundManager.Reset();
            
            // Start appropriate round type
            if (_gameStateManager.IsBossRound())
            {
                _bossRoundManager.StartBossRound();
            }
            else
            {
                // Spawn initial enemy for normal rounds
                SpawnEnemy();
            }
        }
        
        private void DropXP(Vector2 position, int xpValue)
        {
            // Drop multiple XP orbs, each worth 1 XP
            for (int i = 0; i < xpValue; i++)
            {
                // Add some random offset so orbs don't stack exactly
                Vector2 offset = new Vector2(
                    (float)(_random.NextDouble() - 0.5) * 40f,
                    (float)(_random.NextDouble() - 0.5) * 40f
                );
                
                XPPickup pickup = new XPPickup(position + offset, 1);
                _xpPickups.Add(pickup);
            }
        }
        
        private void DropCoins(Vector2 position, int totalCoins)
        {
            // Drop individual coins worth 1 gold each
            int numPickups = totalCoins; // Each pickup is worth 1 coin
            
            for (int i = 0; i < numPickups; i++)
            {
                // Spread coins around the enemy position
                float angle = (float)(i * (Math.PI * 2) / numPickups);
                Vector2 offset = new Vector2(
                    (float)Math.Cos(angle) * 15f,
                    (float)Math.Sin(angle) * 15f
                );
                
                // Each coin pickup is worth exactly 1 gold
                CoinPickup pickup = new CoinPickup(position + offset, 1);
                _coinPickups.Add(pickup);
            }
        }
        
        private void DropHealthWithChance(Vector2 position)
        {
            // 20% chance to drop health pickup
            if (_random.NextDouble() < 0.2)
            {
                HealthPickup pickup = new HealthPickup(position, 20);
                _healthPickups.Add(pickup);
            }
        }
        
        private void DropItemWithChance(Vector2 position)
        {
            // 15% chance to drop item pickup
            if (_random.NextDouble() < 0.15)
            {
                // Get all available item types (excluding placeholders for now)
                var availableItems = new[]
                {
                    ItemEffectType.BounceBoots,
                    ItemEffectType.DashCrystal,
                    ItemEffectType.RapidFire,
                    ItemEffectType.MultiShot,
                    ItemEffectType.PiercingRounds,
                    ItemEffectType.Magnet
                };
                
                // Pick random item
                var randomItem = availableItems[_random.Next(availableItems.Length)];
                ItemPickup pickup = new ItemPickup(position, randomItem);
                _itemPickups.Add(pickup);
            }
        }
    }
}