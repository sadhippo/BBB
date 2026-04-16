using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace BBB;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Player _player;
    private Texture2D _playerSpriteSheet;
    private BubbleWorld _bubbleWorld;
    private Texture2D _pixelTexture;
    private CombatManager _combatManager;
    private UIManager _uiManager;
    private SpriteFont _defaultFont;
    private SpriteFont _largeFont;
    private GameStateManager _gameStateManager;
    private WinZone _winZone;
    private Texture2D _backgroundTexture;
    private Texture2D _bubbleTilesheet;
    private Texture2D _flyingEnemyTexture;
    private Texture2D _robotBossTexture;
    
    // Pause system
    private bool _isPaused = false;
    private KeyboardState _previousKeyboardState;
    private MouseState _previousMouseState;
    
    // Virtual resolution system
    private RenderTarget2D _renderTarget;
    private Rectangle _destinationRectangle;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // Set up window size for virtual resolution
        _graphics.PreferredBackBufferWidth = GameConfig.WINDOW_WIDTH;
        _graphics.PreferredBackBufferHeight = GameConfig.WINDOW_HEIGHT;
        
        // Ensure 32-bit color depth and proper surface format
        _graphics.PreferredBackBufferFormat = SurfaceFormat.Color;
        _graphics.PreferredDepthStencilFormat = DepthFormat.Depth24Stencil8;
        _graphics.GraphicsProfile = GraphicsProfile.Reach;
        
        _graphics.ApplyChanges();
        
        // Calculate scaling for virtual resolution
        CalculateDestinationRectangle();

        // Initialize bubble world (30x22 grid to use more screen space)
        // Offset reduced to 16 pixels from edges to maximize playable area
        _bubbleWorld = new BubbleWorld(30, 22, new Vector2(16, 16));
        
        // Initialize player at bottom-left spawn
        // Position: 2 bubbles from left (16 + 2*32 = 80), on top of floor (16 + 20*32 = 656)
        _player = new Player(new Vector2(80, 624));
        
        // Initialize game state manager
        _gameStateManager = new GameStateManager();
        _gameStateManager.OnRestartRequested = RestartGame;
        _gameStateManager.OnNextLevelRequested = AdvanceToNextLevel;
        _gameStateManager.OnStartGameRequested = StartGame;
        _gameStateManager.OnReturnToMenuRequested = ReturnToMenu;
        
        // Initialize keyboard state
        _previousKeyboardState = Keyboard.GetState();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Load player spritesheet
        _playerSpriteSheet = Content.Load<Texture2D>("player/greenplayer_spritesheet");
        _player.LoadContent(_playerSpriteSheet);

        // Load fonts
        _defaultFont = Content.Load<SpriteFont>("DefaultFont");
        _largeFont = Content.Load<SpriteFont>("LargeFont");

        // Load backgrounds using BackgroundManager
        BackgroundManager.LoadBackgrounds(Content);
        _backgroundTexture = BackgroundManager.GetCurrentBackground();
        
        // Load bubble tilesheet
        _bubbleTilesheet = Content.Load<Texture2D>("bubbles/bubbles");
        
        // Load flying enemy sprite (not in content pipeline)
        _flyingEnemyTexture = LoadTextureFromFile("Content/enemy/flyingrobot.png");
        
        // Load robot boss sprite (not in content pipeline)
        _robotBossTexture = LoadTextureFromFile("Content/enemy/robotboss.png");

        // Create shared textures using TextureManager
        _pixelTexture = TextureManager.CreatePixelTexture(GraphicsDevice);
        
        // Create render target for virtual resolution with proper format
        _renderTarget = new RenderTarget2D(
            GraphicsDevice, 
            GameConfig.VIRTUAL_WIDTH, 
            GameConfig.VIRTUAL_HEIGHT, 
            false, 
            SurfaceFormat.Color, 
            DepthFormat.None, 
            0, 
            RenderTargetUsage.DiscardContents
        );
        
        // Load bubble world content with background and tilesheet
        _bubbleWorld.LoadContent(GraphicsDevice, _backgroundTexture, _bubbleTilesheet);
        
        // Generate level (start with classic type)
        _bubbleWorld.GenerateLevel(LevelType.Classic);
        
        // Initialize combat manager (don't spawn initial enemy yet)
        _combatManager = new CombatManager(_player, _gameStateManager, _bubbleWorld);
        
        // Connect combat manager to player for weapon system
        _player.SetCombatManager(_combatManager);
        
        // Load enemy textures first, then let combat manager spawn enemies
        _combatManager.LoadEnemyTextures(_flyingEnemyTexture, _robotBossTexture);
        
        // Initialize UI manager
        _uiManager = new UIManager(_pixelTexture, _defaultFont, _largeFont, _player, _gameStateManager, _combatManager, _destinationRectangle);
        
        // Show main menu on startup
        _uiManager.ShowMainMenu();
        
        // Initialize win zone (positioned on top of the green square in upper right)
        // Green square is at grid positions (gridWidth-5 to gridWidth, 0 to 3)
        // Convert to world position: center of the green area
        Vector2 winZonePosition = new Vector2(
            16 + (30 - 2.5f) * 32, // Center of green area horizontally
            16 + 1.5f * 32         // Center of green area vertically
        );
        _winZone = new WinZone(winZonePosition, 40f); // 40 pixel radius
        _winZone.LoadContent(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        var keyboardState = Keyboard.GetState();
        var mouseState = Mouse.GetState();
        
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboardState.IsKeyDown(Keys.Escape))
            Exit();

        // Update game state manager
        _gameStateManager.Update(gameTime);
        
        // Handle game restart (R key is handled by GameStateManager for game over state)
        
        // Update UI Manager (handles pause, stats screen, etc.)
        _uiManager.Update(gameTime, mouseState, _previousMouseState);
        
        // Check if game should be paused (when UI screens are open, game is over, victory, or in main menu)
        _isPaused = _uiManager.IsScreenOpen() || _gameStateManager.IsGameOver || _gameStateManager.IsVictory || _gameStateManager.IsMainMenu;
        
        // Handle upgrade hotkeys (for testing) - only when no UI screens are open
        if (!_isPaused)
        {
            // Player upgrades
            if (keyboardState.IsKeyDown(Keys.D1) && !_previousKeyboardState.IsKeyDown(Keys.D1))
                _player.Stats.UpgradeSpeed();
            if (keyboardState.IsKeyDown(Keys.D2) && !_previousKeyboardState.IsKeyDown(Keys.D2))
                _player.Stats.UpgradeJump();
            if (keyboardState.IsKeyDown(Keys.D3) && !_previousKeyboardState.IsKeyDown(Keys.D3))
                _player.Stats.UpgradeHealth();
            if (keyboardState.IsKeyDown(Keys.D4) && !_previousKeyboardState.IsKeyDown(Keys.D4))
                _player.Stats.UpgradeArmor();
            if (keyboardState.IsKeyDown(Keys.D5) && !_previousKeyboardState.IsKeyDown(Keys.D5))
                _player.Stats.UpgradeProjectiles();
            if (keyboardState.IsKeyDown(Keys.D6) && !_previousKeyboardState.IsKeyDown(Keys.D6))
                _player.Stats.UpgradeFireRate();
            
            // Enemy adjustment hotkeys (for testing)
            if (keyboardState.IsKeyDown(Keys.F1) && !_previousKeyboardState.IsKeyDown(Keys.F1))
            {
                EnemyStats.FlyingEnemy.Speed *= 0.8f; // Make 20% slower
                System.Console.WriteLine($"Flying enemy speed reduced to: {EnemyStats.FlyingEnemy.Speed:F1}");
            }
            if (keyboardState.IsKeyDown(Keys.F2) && !_previousKeyboardState.IsKeyDown(Keys.F2))
            {
                EnemyStats.FlyingEnemy.Speed *= 1.25f; // Make 25% faster
                System.Console.WriteLine($"Flying enemy speed increased to: {EnemyStats.FlyingEnemy.Speed:F1}");
            }
            if (keyboardState.IsKeyDown(Keys.F3) && !_previousKeyboardState.IsKeyDown(Keys.F3))
            {
                EnemyStats.FlyingEnemy.Health *= 0.8f; // Make 20% weaker
                System.Console.WriteLine($"Flying enemy health reduced to: {EnemyStats.FlyingEnemy.Health:F1}");
            }
            if (keyboardState.IsKeyDown(Keys.F4) && !_previousKeyboardState.IsKeyDown(Keys.F4))
            {
                EnemyStats.FlyingEnemy.Health *= 1.25f; // Make 25% stronger
                System.Console.WriteLine($"Flying enemy health increased to: {EnemyStats.FlyingEnemy.Health:F1}");
            }
            if (keyboardState.IsKeyDown(Keys.F5) && !_previousKeyboardState.IsKeyDown(Keys.F5))
            {
                EnemyStats.Global.SetEasyMode();
                System.Console.WriteLine("Enemy difficulty set to EASY mode");
            }
            if (keyboardState.IsKeyDown(Keys.F6) && !_previousKeyboardState.IsKeyDown(Keys.F6))
            {
                EnemyStats.Global.SetHardMode();
                System.Console.WriteLine("Enemy difficulty set to HARD mode");
            }
            if (keyboardState.IsKeyDown(Keys.F7) && !_previousKeyboardState.IsKeyDown(Keys.F7))
            {
                EnemyStats.ResetToDefaults();
                System.Console.WriteLine("All enemy stats reset to defaults");
            }
            
            // Background switching hotkeys
            if (keyboardState.IsKeyDown(Keys.B) && !_previousKeyboardState.IsKeyDown(Keys.B))
            {
                // Cycle through available backgrounds
                var backgrounds = BackgroundManager.GetAvailableBackgrounds();
                if (backgrounds.Count > 0)
                {
                    int currentIndex = backgrounds.IndexOf(BackgroundManager.GetCurrentBackgroundName());
                    int nextIndex = (currentIndex + 1) % backgrounds.Count;
                    BackgroundManager.SetBackground(backgrounds[nextIndex]);
                    
                    // Update the background texture
                    _backgroundTexture = BackgroundManager.GetCurrentBackground();
                    _bubbleWorld.SetBackground(_backgroundTexture);
                }
            }
            
            // Level type switching hotkeys (for testing)
            if (keyboardState.IsKeyDown(Keys.F2) && !_previousKeyboardState.IsKeyDown(Keys.F2))
            {
                // Cycle through level types
                var levelTypes = Enum.GetValues<LevelType>();
                var currentType = _bubbleWorld.GetCurrentLevelType();
                int currentIndex = Array.IndexOf(levelTypes, currentType);
                int nextIndex = (currentIndex + 1) % levelTypes.Length;
                
                _bubbleWorld.GenerateLevel(levelTypes[nextIndex]);
                
                // Reset player position
                _player.ResetForNextLevel(new Vector2(80, 624));
                
                // Reset combat manager
                _combatManager.ResetForNewRound();
                
                // Reset win zone
                _winZone.LoadContent(GraphicsDevice);
                
                System.Console.WriteLine($"Switched to level type: {levelTypes[nextIndex]}");
            }
            
            // Generate random level hotkey (for testing)
            if (keyboardState.IsKeyDown(Keys.F1) && !_previousKeyboardState.IsKeyDown(Keys.F1))
            {
                _bubbleWorld.GenerateRandomLevel(_gameStateManager.CurrentRound);
                
                // Reset player position
                _player.ResetForNextLevel(new Vector2(80, 624));
                
                // Reset combat manager
                _combatManager.ResetForNewRound();
                
                // Reset win zone
                _winZone.LoadContent(GraphicsDevice);
                
                System.Console.WriteLine($"Generated random level: {_bubbleWorld.GetCurrentLevelType()}");
            }
        }

        // Only update game logic if not paused and game is playing
        if (!_isPaused && _gameStateManager.IsPlaying)
        {
            // Update player with bubble world for collision
            // Only allow input processing when game is playing and no UI screens are blocking
            bool canProcessInput = _gameStateManager.IsPlaying && !_uiManager.IsScreenOpen();
            _player.Update(gameTime, _bubbleWorld, _destinationRectangle, canProcessInput, _uiManager.WasMouseClickConsumed());

            // Update bubble world
            _bubbleWorld.Update(gameTime);
            
            // Update combat system
            _combatManager.Update(gameTime);
            
            // Update win zone (only if it should be visible)
            if (_combatManager.CanShowWinZone())
            {
                _winZone.Update(gameTime);
                
                // Check for victory condition (only trigger once)
                if (_winZone.CheckPlayerCollision(_player) && _gameStateManager.IsPlaying)
                {
                    System.Console.WriteLine("Player reached win zone!");
                    _gameStateManager.TriggerVictory();
                    _uiManager.ShowVictory();
                }
            }
            
            // Check for player death (backup check in case combat manager doesn't catch it)
            if (_player.Stats.Health <= 0)
            {
                _gameStateManager.TriggerGameOver();
                _uiManager.ShowGameOver();
            }
        }

        // Store previous keyboard state
        _previousKeyboardState = keyboardState;
        _previousMouseState = mouseState;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // Render to virtual resolution render target
        GraphicsDevice.SetRenderTarget(_renderTarget);
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise);
        
        // Draw bubble world first (background)
        _bubbleWorld.Draw(_spriteBatch);
        
        // Draw combat elements (projectiles and enemies)
        _combatManager.Draw(_spriteBatch);
        
        // Draw win zone (above bubbles but below player) - only if it should be visible
        if (_combatManager.CanShowWinZone())
        {
            _winZone.Draw(_spriteBatch);
        }
        
        // Draw player on top
        _player.Draw(_spriteBatch);
        
        // Draw UI (handled by UIManager)
        _uiManager.Draw(_spriteBatch);
        
        _spriteBatch.End();

        // Render the virtual resolution to the actual screen
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise);
        _spriteBatch.Draw(_renderTarget, _destinationRectangle, Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
    
    private void CalculateDestinationRectangle()
    {
        float scale = GameConfig.UniformScale;
        
        int scaledWidth = (int)(GameConfig.VIRTUAL_WIDTH * scale);
        int scaledHeight = (int)(GameConfig.VIRTUAL_HEIGHT * scale);
        
        int offsetX = (GameConfig.WINDOW_WIDTH - scaledWidth) / 2;
        int offsetY = (GameConfig.WINDOW_HEIGHT - scaledHeight) / 2;
        
        _destinationRectangle = new Rectangle(offsetX, offsetY, scaledWidth, scaledHeight);
    }
    
    private void RestartGame()
    {
        // Reset player to starting position and stats (FULL RESET - lose all progress)
        Vector2 startPosition = new Vector2(80, 624);
        _player.ResetForRestart(startPosition);
        
        // Reset bubble world (start fresh with classic level)
        _bubbleWorld.GenerateLevel(LevelType.Classic);
        
        // Reset combat manager
        _combatManager.ResetForRestart();
        
        // Reset game state
        _gameStateManager.RestartGame();
        
        // Close any open UI screens
        _uiManager.CloseAllScreens();
        
        // Reset win zone (reload content to reset animations)
        _winZone.LoadContent(GraphicsDevice);
    }
    
    private void AdvanceToNextLevel()
    {
        // Advance to next round
        _gameStateManager.AdvanceRound();
        
        // Reset player to starting position but KEEP progression (XP, level, coins, upgrades)
        Vector2 startPosition = new Vector2(80, 624);
        _player.ResetForNextLevel(startPosition);
        
        // Generate new random level
        _bubbleWorld.GenerateRandomLevel();
        System.Console.WriteLine($"Generated random level: {_bubbleWorld.GetCurrentLevelType()}");
        
        // Reset combat manager for new round (clear enemies and projectiles, update scaling)
        _combatManager.ResetForNewRound();
        
        // Continue playing (don't reset round counter)
        _gameStateManager.ContinuePlaying();
        
        // Close any open UI screens (including victory screen)
        _uiManager.CloseAllScreens();
        
        // Reset win zone
        _winZone.LoadContent(GraphicsDevice);
        
        System.Console.WriteLine($"Advanced to Round {_gameStateManager.CurrentRound}! Player Level: {_player.Stats.Level}, Coins: {_player.Stats.Coins}");
    }
    
    private void StartGame()
    {
        // Start fresh game from main menu
        Vector2 startPosition = new Vector2(80, 624);
        _player.ResetForRestart(startPosition);
        
        // Generate level (start with classic type)
        _bubbleWorld.GenerateLevel(LevelType.Classic);
        
        // Reset combat manager
        _combatManager.ResetForRestart();
        
        // Start game
        _gameStateManager.StartGame();
        
        // Close any open UI screens
        _uiManager.CloseAllScreens();
        
        // Reset win zone
        _winZone.LoadContent(GraphicsDevice);
        
        System.Console.WriteLine("Game started from main menu!");
    }
    
    private void ReturnToMenu()
    {
        // Return to main menu (lose all progress)
        _gameStateManager.ReturnToMenu();
        
        // Show main menu
        _uiManager.ShowMainMenu();
        
        System.Console.WriteLine("Returned to main menu");
    }
    
    private Texture2D LoadTextureFromFile(string filePath)
    {
        try
        {
            System.Console.WriteLine($"Attempting to load texture from: {filePath}");
            using (var fileStream = System.IO.File.OpenRead(filePath))
            {
                var texture = Texture2D.FromStream(GraphicsDevice, fileStream);
                System.Console.WriteLine($"Successfully loaded texture: {texture.Width}x{texture.Height}");
                return texture;
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Failed to load texture from {filePath}: {ex.Message}");
            // Return a fallback 1x1 white texture
            return TextureManager.CreatePixelTexture(GraphicsDevice);
        }
    }
}
