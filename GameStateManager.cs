using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace BBB
{
    public enum GameState
    {
        MainMenu,
        Playing,
        GameOver,
        Victory
    }
    
    public class GameStateManager
    {
        private GameState _currentState;
        private KeyboardState _previousKeyboardState;
        
        // Game over timer for smooth transitions
        private float _gameOverTimer;
        private const float GAME_OVER_DELAY = 1.0f; // 1 second delay before showing game over screen
        
        // Game round tracking (separate from player level)
        private int _currentRound;
        public int CurrentRound => _currentRound;
        
        // Round type system
        public RoundType CurrentRoundType => GetRoundType(_currentRound);
        
        // Restart callback
        public System.Action OnRestartRequested { get; set; }
        
        // Next round callback
        public System.Action OnNextLevelRequested { get; set; } // Keep name for compatibility
        
        // Start game callback
        public System.Action OnStartGameRequested { get; set; }
        
        // Return to menu callback
        public System.Action OnReturnToMenuRequested { get; set; }
        
        public GameState CurrentState => _currentState;
        public bool IsMainMenu => _currentState == GameState.MainMenu;
        public bool IsGameOver => _currentState == GameState.GameOver;
        public bool IsPlaying => _currentState == GameState.Playing;
        public bool IsVictory => _currentState == GameState.Victory;
        
        public GameStateManager()
        {
            _currentState = GameState.MainMenu;
            _previousKeyboardState = Keyboard.GetState();
            _gameOverTimer = 0f;
            _currentRound = 1;
        }
        
        public void Update(GameTime gameTime)
        {
            var keyboardState = Keyboard.GetState();
            
            switch (_currentState)
            {
                case GameState.MainMenu:
                    // Mouse interactions are now handled by UIManager
                    break;
                    
                case GameState.Playing:
                    // Game over is triggered externally by calling TriggerGameOver()
                    break;
                    
                case GameState.GameOver:
                    // Update game over timer
                    _gameOverTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                    // Mouse interactions are now handled by UIManager
                    break;
                    
                case GameState.Victory:
                    // Update victory timer
                    _gameOverTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                    // Mouse interactions are now handled by UIManager
                    break;
            }
            
            _previousKeyboardState = keyboardState;
        }
        
        public void TriggerGameOver()
        {
            if (_currentState == GameState.Playing)
            {
                _currentState = GameState.GameOver;
                _gameOverTimer = 0f;
            }
        }
        
        public void TriggerVictory()
        {
            if (_currentState == GameState.Playing)
            {
                System.Console.WriteLine("=== VICTORY TRIGGERED ===");
                _currentState = GameState.Victory;
                _gameOverTimer = 0f;
            }
        }
        
        public void RestartGame()
        {
            _currentState = GameState.Playing;
            _gameOverTimer = 0f;
            _currentRound = 1; // Reset to round 1
        }
        
        public void StartGame()
        {
            _currentState = GameState.Playing;
            _gameOverTimer = 0f;
            _currentRound = 1; // Start at round 1
        }
        
        public void ContinuePlaying()
        {
            // Resume playing without resetting round (for advancing to next round)
            _currentState = GameState.Playing;
            _gameOverTimer = 0f;
        }
        
        public void AdvanceRound()
        {
            _currentRound++;
            System.Console.WriteLine($"Advanced to round {_currentRound}");
        }
        
        public void ReturnToMenu()
        {
            _currentState = GameState.MainMenu;
            _gameOverTimer = 0f;
            _currentRound = 1; // Reset round when returning to menu
        }
        
        public bool IsBossRound()
        {
            return GetRoundType(_currentRound) == RoundType.Boss;
        }
        
        private RoundType GetRoundType(int roundNumber)
        {
            // Boss every 5 rounds (or round 1 for testing)
            if (roundNumber == 5 || roundNumber % 5 == 0)
                return RoundType.Boss;
            
            // Future: Add more round types
            // if (roundNumber % 10 == 3) return RoundType.Survival;
            // if (roundNumber % 10 == 7) return RoundType.Puzzle;
            
            return RoundType.Normal;
        }
        
        public string GetRoundTypeDescription()
        {
            return CurrentRoundType switch
            {
                RoundType.Boss => "BOSS FIGHT",
                RoundType.Survival => "SURVIVAL",
                RoundType.Puzzle => "PUZZLE",
                RoundType.Bonus => "BONUS",
                _ => "NORMAL"
            };
        }
        
        public bool CanShowRestartPrompt()
        {
            return (_currentState == GameState.GameOver || _currentState == GameState.Victory) && _gameOverTimer >= GAME_OVER_DELAY;
        }
        
        public float GetGameOverTimer()
        {
            return _gameOverTimer;
        }
    }
}