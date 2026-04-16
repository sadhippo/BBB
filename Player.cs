using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using BBB.ItemSystem;
using BBB.PlayerStates;

namespace BBB
{
    public class Player
    {
        private Texture2D _spriteSheet;
        private Vector2 _position;
        private Vector2 _velocity;
        
        // FSM
        public PlayerStateMachine StateMachine { get; private set; }
        public PlayerIdleState IdleState { get; private set; }
        public PlayerRunState RunState { get; private set; }
        public PlayerJumpState JumpState { get; private set; }
        public PlayerFallState FallState { get; private set; }
        public PlayerCrouchState CrouchState { get; private set; }

        // Exposed properties for FSM
        public Vector2 Velocity { get { return _velocity; } set { _velocity = value; } }
        public bool IsOnGround { get; private set; }
        public bool FacingRight { get { return _facingRight; } set { _facingRight = value; } }
        
        // Input state for FSM
        public KeyboardState CurrentKeyboardState { get; private set; }
        public KeyboardState PreviousKeyboardState { get; private set; }

        private float _coyoteTime;
        private int _currentJumps; // Track number of jumps used
        
        // Sprite animation properties
        private int _currentFrame;
        private int _frameWidth = 32;
        private int _frameHeight = 32;
        private int _totalFrames = 4;
        
        // Animation timing
        private float _animationTimer;
        private float _animationSpeed = 0.1f;
        
        // Bubble gun system
        private Queue<BubbleColor> _bubbleQueue;
        private BubbleColor _currentBubbleColor;
        private int _maxAmmo = 10;
        private Random _random;
        private KeyboardState _previousKeyboardState;
        private MouseState _previousMouseState;
        
        // Facing direction for shooting
        private bool _facingRight = true;
        
        // Player stats system
        public PlayerStats Stats { get; private set; }
        
        // Item system
        public ItemEffectManager ItemEffects { get; private set; }
        
        // Weapon system
        public Weapon CurrentWeapon { get; private set; }
        private CombatManager _combatManager;
        
        // Movement constants moved to GameConfig.PlayerConfig
        
        // Death zone is now handled by GameConfig
        
        // Collision box constants moved to GameConfig.PlayerConfig
        
        // Bubble destruction system (simpler than unstuck)
        private float _destructionFlashTimer = 0f;
        
        // Melee attack visual feedback
        private float _meleeFlashTimer = 0f;
        
        // Invulnerability system
        private float _invulnerabilityTimer = 0f;
        public bool IsInvulnerable => _invulnerabilityTimer > 0f;
        
        public Player(Vector2 startPosition)
        {
            _position = startPosition;
            _velocity = Vector2.Zero;
            IsOnGround = false;
            _coyoteTime = 0;
            _currentJumps = 0;
            
            // Initialize stats
            Stats = new PlayerStats();
            
            // Initialize item system
            ItemEffects = new ItemEffectManager(this);
            
            // Initialize bubble gun
            _random = new Random();
            _bubbleQueue = new Queue<BubbleColor>();
            _previousKeyboardState = Keyboard.GetState();
            _previousMouseState = Mouse.GetState();
            
            // Initialize weapon system
            CurrentWeapon = new PebbleBlaster();
            
            // Initialize FSM
            StateMachine = new PlayerStateMachine();
            IdleState = new PlayerIdleState(this, StateMachine);
            RunState = new PlayerRunState(this, StateMachine);
            JumpState = new PlayerJumpState(this, StateMachine);
            FallState = new PlayerFallState(this, StateMachine);
            CrouchState = new PlayerCrouchState(this, StateMachine);
            
            StateMachine.Initialize(IdleState);
            
            // Fill initial ammo queue
            RefillAmmo();
        }
        
        public void SetCombatManager(CombatManager combatManager)
        {
            _combatManager = combatManager;
        }
        
        public void LoadContent(Texture2D spriteSheet)
        {
            _spriteSheet = spriteSheet;
        }
        
        public void Update(GameTime gameTime, BubbleWorld bubbleWorld, Rectangle? virtualBounds = null, bool canProcessInput = true, bool mouseClickConsumed = false)
        {
            var keyboardState = Keyboard.GetState();
            var mouseState = Mouse.GetState();
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            // Update exposed keyboard state for FSM
            PreviousKeyboardState = _previousKeyboardState;
            CurrentKeyboardState = keyboardState;
            
            // Handle input via FSM
            if (canProcessInput && !mouseClickConsumed)
            {
                StateMachine.HandleInput();
            }
            
            // Update FSM (physics, transitions)
            StateMachine.Update(gameTime);
            
            // Update coyote time
            if (_coyoteTime > 0)
                _coyoteTime -= deltaTime;
            
            // Store old position
            Vector2 oldPosition = _position;
            
            // Apply horizontal movement with collision
            _position.X += _velocity.X * deltaTime;
            if (CheckBubbleCollision(bubbleWorld, out Vector2 correction))
            {
                _position.X = oldPosition.X; // Revert horizontal movement
                _velocity.X = 0;
            }
            
            // Apply vertical movement with collision
            _position.Y += _velocity.Y * deltaTime;
            if (CheckBubbleCollision(bubbleWorld, out correction))
            {
                if (_velocity.Y > 0) // Falling down, hit ground
                {
                    _position.Y = oldPosition.Y;
                    _velocity.Y = 0;
                    IsOnGround = true;
                    _coyoteTime = 0;
                    _currentJumps = 0; // Reset jump count when landing
                }
                else if (_velocity.Y < 0) // Moving up, hit ceiling
                {
                    _position.Y = oldPosition.Y;
                    _velocity.Y = 0;
                }
            }
            else
            {
                // Not colliding, check if we just left the ground
                if (IsOnGround)
                {
                    _coyoteTime = GameConfig.PlayerConfig.COYOTE_TIME_DURATION;
                }
                IsOnGround = false;
            }
            
            // Update invulnerability timer
            if (_invulnerabilityTimer > 0f)
            {
                _invulnerabilityTimer -= deltaTime;
                if (_invulnerabilityTimer < 0f)
                    _invulnerabilityTimer = 0f;
            }
            
            // Update item effects
            ItemEffects.Update(gameTime);
            
            // Handle bubble destruction system
            HandleBubbleDestruction(bubbleWorld, deltaTime);
            
            // Check for fall death
            if (CheckFallDeath())
            {
                // Kill player instantly
                Stats.Health = 0;
                System.Console.WriteLine("Player fell into the abyss!");
            }
            
            // Update weapon
            if (CurrentWeapon != null)
            {
                CurrentWeapon.Update(gameTime);
            }
            
            // Handle weapon shooting (auto-fire towards cursor)
            if (canProcessInput && !mouseClickConsumed)
            {
                HandleWeaponShooting(mouseState, virtualBounds);
                
                // Handle bubble shooting (left click)
                HandleShooting(mouseState, bubbleWorld, virtualBounds);
                
                // Handle melee attack (F key)
                HandleMeleeAttack(keyboardState, mouseState, bubbleWorld, virtualBounds);
                
                // Handle reload (R key)
                HandleReload(keyboardState);
            }
            
            // Store previous input states
            _previousKeyboardState = keyboardState;
            _previousMouseState = mouseState;
        }

        // Helper methods for FSM
        public void ApplyGravity(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _velocity.Y += GameConfig.PlayerConfig.GRAVITY * deltaTime;
            if (_velocity.Y > GameConfig.PlayerConfig.MAX_FALL_SPEED)
                _velocity.Y = GameConfig.PlayerConfig.MAX_FALL_SPEED;
        }

        public bool TryJump()
        {
            if (IsOnGround || _coyoteTime > 0)
            {
                _velocity.Y = -Stats.GetEffectiveJumpSpeed();
                IsOnGround = false;
                _coyoteTime = 0;
                _currentJumps = 1;
                return true;
            }
            else if (_currentJumps < Stats.MaxJumps)
            {
                _velocity.Y = -Stats.GetEffectiveJumpSpeed();
                _currentJumps++;
                return true;
            }
            return false;
        }

        public bool CanDoubleJump()
        {
            return _currentJumps < Stats.MaxJumps;
        }

        public void DoDoubleJump()
        {
            if (_currentJumps < Stats.MaxJumps)
            {
                _velocity.Y = -Stats.GetEffectiveJumpSpeed();
                _currentJumps++;
            }
        }

        public bool CanCoyoteJump()
        {
            return _coyoteTime > 0;
        }
        
        private void HandleBubbleDestruction(BubbleWorld bubbleWorld, float deltaTime)
        {
            Rectangle playerBounds = GetCollisionBounds();
            bool destroyedAnyBubbles = false;
            
            // Check for overlapping bubbles and destroy them
            var allBubbles = bubbleWorld.GetAllBubbles();
            foreach (var bubble in allBubbles)
            {
                if (bubble.IsFalling) continue; // Don't destroy falling bubbles
                
                Rectangle bubbleBounds = bubble.GetBounds();
                
                // Check for overlap (any intersection means destruction)
                if (playerBounds.Intersects(bubbleBounds))
                {
                    // Destroy the bubble by marking it for removal
                    if (bubbleWorld.DestroyBubbleAt(bubble.GridPosition))
                    {
                        destroyedAnyBubbles = true;
                        System.Console.WriteLine($"Destroyed bubble at grid position ({bubble.GridPosition.X}, {bubble.GridPosition.Y})");
                    }
                }
            }
            
            // Visual feedback when bubbles are destroyed
            if (destroyedAnyBubbles)
            {
                _destructionFlashTimer = GameConfig.PlayerConfig.DESTRUCTION_FLASH_DURATION;
            }
            
            // Update flash timers
            if (_destructionFlashTimer > 0)
            {
                _destructionFlashTimer -= deltaTime;
            }
            
            if (_meleeFlashTimer > 0)
            {
                _meleeFlashTimer -= deltaTime;
            }
        }
        
        private bool CheckBubbleCollision(BubbleWorld bubbleWorld, out Vector2 correction)
        {
            correction = Vector2.Zero;
            Rectangle playerBounds = GetCollisionBounds();
            
            var allBubbles = bubbleWorld.GetAllBubbles();
            foreach (var bubble in allBubbles)
            {
                // Skip falling bubbles
                if (bubble.IsFalling)
                    continue;
                
                Rectangle bubbleBounds = bubble.GetBounds();
                if (playerBounds.Intersects(bubbleBounds))
                {
                    return true;
                }
            }
            
            return false;
        }
        
        public Rectangle GetCollisionBounds()
        {
            if (IsCrouching)
            {
                return new Rectangle(
                    (int)(_position.X + GameConfig.PlayerConfig.COLLISION_OFFSET_X),
                    (int)(_position.Y + GameConfig.PlayerConfig.CROUCH_COLLISION_OFFSET_Y),
                    GameConfig.PlayerConfig.COLLISION_WIDTH,
                    GameConfig.PlayerConfig.CROUCH_COLLISION_HEIGHT
                );
            }
            else
            {
                return new Rectangle(
                    (int)(_position.X + GameConfig.PlayerConfig.COLLISION_OFFSET_X),
                    (int)(_position.Y + GameConfig.PlayerConfig.COLLISION_OFFSET_Y),
                    GameConfig.PlayerConfig.COLLISION_WIDTH,
                    GameConfig.PlayerConfig.COLLISION_HEIGHT
                );
            }
        }
        
        public void TriggerInvulnerability()
        {
            _invulnerabilityTimer = GameConfig.PlayerConfig.INVULNERABILITY_DURATION;
        }
        
        private void UpdateAnimation(float deltaTime)
        {
            _animationTimer += deltaTime;
            
            if (_animationTimer >= _animationSpeed)
            {
                _animationTimer = 0;
                
                // Choose frame based on state
                if (IsCrouching)
                {
                    _currentFrame = 3; // Use frame 3 for crouching (you can adjust this)
                }
                else if (IsJumping || !IsOnGround)
                {
                    _currentFrame = 1; // Jump frame at (1,0)
                }
                else if (_velocity.X != 0)
                {
                    // Cycle through walking frames (0, 2 for example, skip 1 and 3)
                    if (_currentFrame == 0) _currentFrame = 2;
                    else _currentFrame = 0;
                }
                else
                {
                    _currentFrame = 0; // Idle frame at (0,0)
                }
            }
        }
        
        public void Draw(SpriteBatch spriteBatch)
        {
            if (_spriteSheet != null)
            {
                // Calculate source rectangle for current frame
                Rectangle sourceRectangle = new Rectangle(
                    _currentFrame * _frameWidth, 
                    0, 
                    _frameWidth, 
                    _frameHeight
                );
                
                // Flip sprite based on facing direction
                SpriteEffects spriteEffect = _facingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                
                // Calculate color with flash effects
                Color drawColor = Color.White;
                
                // Invulnerability flash (highest priority - flicker effect)
                if (_invulnerabilityTimer > 0)
                {
                    // Flicker between visible and semi-transparent
                    float flickerSpeed = 10f;
                    if ((int)(_invulnerabilityTimer * flickerSpeed) % 2 == 0)
                    {
                        drawColor = Color.White * 0.3f; // Semi-transparent
                    }
                }
                else if (_destructionFlashTimer > 0)
                {
                    // Flash between white and yellow to indicate bubble destruction
                    float flashIntensity = _destructionFlashTimer / GameConfig.PlayerConfig.DESTRUCTION_FLASH_DURATION;
                    drawColor = Color.Lerp(Color.White, Color.Yellow, (float)Math.Sin(_destructionFlashTimer * 15) * 0.5f + 0.5f);
                }
                else if (_meleeFlashTimer > 0)
                {
                    // Flash between white and orange to indicate melee attack
                    float flashIntensity = _meleeFlashTimer / GameConfig.PlayerConfig.MELEE_FLASH_DURATION;
                    drawColor = Color.Lerp(Color.White, Color.Orange, (float)Math.Sin(_meleeFlashTimer * 20) * 0.5f + 0.5f);
                }
                
                spriteBatch.Draw(
                    _spriteSheet,
                    _position,
                    sourceRectangle,
                    drawColor,
                    0f,
                    Vector2.Zero,
                    1f,
                    spriteEffect,
                    0f
                );
            }
        }     
   
        private void HandleWeaponShooting(MouseState mouseState, Rectangle? virtualBounds = null)
        {
            if (CurrentWeapon == null || _combatManager == null) return;
            
            // Weapon auto-fires continuously towards cursor (replaces old auto-shooter)
            // Convert mouse position to virtual coordinates
            Vector2 mousePos = ConvertMouseToVirtual(mouseState, virtualBounds);
            
            // Get shooting position (center of player)
            Vector2 shootPosition = _position + new Vector2(16, 16);
            
            // Update facing direction based on cursor
            _facingRight = mousePos.X > _position.X;
            
            // Fire weapon towards cursor
            CurrentWeapon.Fire(shootPosition, mousePos, Stats, _combatManager);
        }
        
        private void HandleShooting(MouseState mouseState, BubbleWorld bubbleWorld, Rectangle? virtualBounds = null)
        {
            // Shoot bubbles on left mouse click
            if (mouseState.LeftButton == ButtonState.Pressed && 
                _previousMouseState.LeftButton == ButtonState.Released)
            {
                if (_bubbleQueue.Count > 0)
                {
                    // Convert mouse position to virtual coordinates
                    Vector2 mousePos = ConvertMouseToVirtual(mouseState, virtualBounds);
                    Vector2 shootDirection = mousePos - _position;
                    
                    // Get shooting position (slightly in front of player)
                    Vector2 shootOffset = _facingRight ? new Vector2(20, 0) : new Vector2(-20, 0);
                    Vector2 shootPosition = _position + shootOffset;
                    
                    // Create and shoot projectile
                    bubbleWorld.ShootBubble(shootPosition, shootDirection, _currentBubbleColor);
                    
                    // Use ammo
                    UseAmmo();
                }
            }
            
            // Cycle colors with right mouse click or Q key
            if ((mouseState.RightButton == ButtonState.Pressed && 
                 _previousMouseState.RightButton == ButtonState.Released) ||
                (Keyboard.GetState().IsKeyDown(Keys.Q) && 
                 !_previousKeyboardState.IsKeyDown(Keys.Q)))
            {
                CycleToNextColor();
            }
        }
        
        private void RefillAmmo()
        {
            _bubbleQueue.Clear();
            
            // Fill queue with random colors (excluding Anchor)
            for (int i = 0; i < _maxAmmo; i++)
            {
                BubbleColor randomColor = (BubbleColor)_random.Next(0, 5); // 0-4 (Red to Purple, excluding Anchor)
                _bubbleQueue.Enqueue(randomColor);
            }
            
            // Set current color to first in queue
            if (_bubbleQueue.Count > 0)
            {
                _currentBubbleColor = _bubbleQueue.Peek();
            }
        }
        
        private void UseAmmo()
        {
            if (_bubbleQueue.Count > 0)
            {
                _bubbleQueue.Dequeue(); // Remove used bubble
                
                if (_bubbleQueue.Count > 0)
                {
                    _currentBubbleColor = _bubbleQueue.Peek(); // Get next color
                }
                else
                {
                    // Out of ammo - could refill automatically or require pickup
                    RefillAmmo(); // For now, auto-refill
                }
            }
        }
        
        private void CycleToNextColor()
        {
            if (_bubbleQueue.Count > 1)
            {
                // Move current color to back of queue
                BubbleColor currentColor = _bubbleQueue.Dequeue();
                _bubbleQueue.Enqueue(currentColor);
                
                // Update current color
                _currentBubbleColor = _bubbleQueue.Peek();
            }
        }
        
        private void HandleMeleeAttack(KeyboardState keyboardState, MouseState mouseState, BubbleWorld bubbleWorld, Rectangle? virtualBounds)
        {
            // F key for melee attack
            if (keyboardState.IsKeyDown(Keys.F) && !_previousKeyboardState.IsKeyDown(Keys.F))
            {
                // Get mouse position in world space
                Vector2 mousePos = ConvertMouseToVirtual(mouseState, virtualBounds);
                Vector2 playerCenter = _position + new Vector2(16, 16); // Center of player
                Vector2 aimDir = mousePos - playerCenter;
                
                if (aimDir != Vector2.Zero)
                    aimDir.Normalize();
                else
                    aimDir = _facingRight ? Vector2.UnitX : -Vector2.UnitX;

                float attackRange = GameConfig.PlayerConfig.MELEE_ATTACK_RANGE;
                float bestScore = float.MinValue;
                Bubble bestBubble = null;

                var allBubbles = bubbleWorld.GetAllBubbles();
                foreach (var bubble in allBubbles)
                {
                    if (bubble.IsFalling) continue;

                    Vector2 toBubble = bubble.Position - playerCenter;
                    float distSq = toBubble.LengthSquared();
                    
                    // Must be within range
                    if (distSq > attackRange * attackRange) continue;

                    Vector2 dirToBubble = Vector2.Normalize(toBubble);
                    float dot = Vector2.Dot(aimDir, dirToBubble);
                    
                    // Must be generally in front (cone check)
                    if (dot > GameConfig.PlayerConfig.MELEE_ATTACK_CONE_DOT)
                    {
                        // Score based on distance (closer is better)
                        // We prioritize the closest bubble that is in the aim cone
                        float score = -distSq; 
                        
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestBubble = bubble;
                        }
                    }
                }

                if (bestBubble != null)
                {
                    // Destroy the bubble
                    if (bubbleWorld.DestroyBubbleAt(bestBubble.GridPosition))
                    {
                        System.Console.WriteLine($"Melee attack destroyed bubble at ({bestBubble.GridPosition.X}, {bestBubble.GridPosition.Y})");
                        _meleeFlashTimer = GameConfig.PlayerConfig.MELEE_FLASH_DURATION; // Visual feedback
                    }
                }
            }
        }
        
        private void HandleReload(KeyboardState keyboardState)
        {
            // R key for reload
            if (keyboardState.IsKeyDown(Keys.R) && !_previousKeyboardState.IsKeyDown(Keys.R))
            {
                RefillAmmo();
                System.Console.WriteLine("Reloaded bubble clip!");
            }
        }

        private bool CheckFallDeath()
        {
            // Check if player has fallen below the death zone
            return GameConfig.IsBelowDeathZone(_position.Y);
        }
        
        private Vector2 ConvertMouseToVirtual(MouseState mouseState, Rectangle? virtualBounds)
        {
            if (virtualBounds.HasValue)
            {
                var bounds = virtualBounds.Value;
                // Convert screen mouse position to virtual resolution coordinates
                float scaleX = (float)GameConfig.VIRTUAL_WIDTH / bounds.Width;
                float scaleY = (float)GameConfig.VIRTUAL_HEIGHT / bounds.Height;
                
                float virtualX = (mouseState.X - bounds.X) * scaleX;
                float virtualY = (mouseState.Y - bounds.Y) * scaleY;
                
                return new Vector2(virtualX, virtualY);
            }
            else
            {
                // Fallback to direct mouse position
                return new Vector2(mouseState.X, mouseState.Y);
            }
        }
        
        // Reset player for complete game restart (lose all progress)
        public void ResetForRestart(Vector2 startPosition)
        {
            _position = startPosition;
            _velocity = Vector2.Zero;
            IsOnGround = false;
            _coyoteTime = 0;
            _currentJumps = 0;
            _facingRight = true;
            _currentFrame = 0;
            _animationTimer = 0;
            
            // Reset flash effects
            _destructionFlashTimer = 0f;
            _meleeFlashTimer = 0f;
            
            // Reset stats (complete reset)
            Stats.ResetForRestart();
            
            // Reset item effects
            ItemEffects.ResetForRestart();
            
            // Reset weapon
            CurrentWeapon = new PebbleBlaster();
            
            // Reset bubble gun
            RefillAmmo();
            
            // Reset FSM
            StateMachine.Initialize(IdleState);
        }
        
        // Reset player for next level (preserve progression)
        public void ResetForNextLevel(Vector2 startPosition)
        {
            _position = startPosition;
            _velocity = Vector2.Zero;
            IsOnGround = false;
            _coyoteTime = 0;
            _currentJumps = 0;
            _facingRight = true;
            _currentFrame = 0;
            _animationTimer = 0;
            
            // Reset flash effects
            _destructionFlashTimer = 0f;
            _meleeFlashTimer = 0f;
            
            // Reset stats (preserve progression)
            Stats.ResetForNextLevel();
            
            // Keep item effects between levels
            ItemEffects.ResetForNextLevel();
            
            // Weapon persists between levels but reset its fire timer
            if (CurrentWeapon != null)
            {
                CurrentWeapon.ResetState();
            }
            
            // Reset bubble gun
            RefillAmmo();
            
            // Reset FSM
            StateMachine.Initialize(IdleState);
        }
        
        public Vector2 Position => _position;
        public bool IsJumping => StateMachine.CurrentState == JumpState;
        // IsOnGround is now a property
        public bool IsCrouching => StateMachine.CurrentState == CrouchState;
        // FacingRight is now a property
        public BubbleColor CurrentBubbleColor => _currentBubbleColor;
        public int AmmoCount => _bubbleQueue.Count;
        public Queue<BubbleColor> BubbleQueue => _bubbleQueue;
    }
}