using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace BBB.PlayerStates
{
    public class PlayerIdleState : PlayerState
    {
        public PlayerIdleState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

        public override void Enter()
        {
            _player.Velocity = new Vector2(0, _player.Velocity.Y);
        }

        public override void HandleInput()
        {
            var keyboardState = Keyboard.GetState();

            if (keyboardState.IsKeyDown(Keys.LeftControl) || keyboardState.IsKeyDown(Keys.RightControl))
            {
                _stateMachine.ChangeState(_player.CrouchState);
            }
            else if (keyboardState.IsKeyDown(Keys.Space) || keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up))
            {
                 // Jump logic handled in Player.cs for now or moved here? 
                 // Better to call a Jump method on Player that checks conditions
                 if (_player.TryJump())
                 {
                     _stateMachine.ChangeState(_player.JumpState);
                 }
            }
            else if (keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left) || 
                     keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right))
            {
                _stateMachine.ChangeState(_player.RunState);
            }
        }

        public override void Update(GameTime gameTime)
        {
            // Apply gravity
            _player.ApplyGravity(gameTime);
            
            // Check if falling
            if (!_player.IsOnGround && _player.Velocity.Y > 0)
            {
                _stateMachine.ChangeState(_player.FallState);
            }
        }
    }

    public class PlayerRunState : PlayerState
    {
        public PlayerRunState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

        public override void HandleInput()
        {
            var keyboardState = Keyboard.GetState();

            if (keyboardState.IsKeyDown(Keys.LeftControl) || keyboardState.IsKeyDown(Keys.RightControl))
            {
                _stateMachine.ChangeState(_player.CrouchState);
                return;
            }

            if (keyboardState.IsKeyDown(Keys.Space) || keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up))
            {
                 if (_player.TryJump())
                 {
                     _stateMachine.ChangeState(_player.JumpState);
                     return;
                 }
            }

            bool left = keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left);
            bool right = keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right);

            if (left == right) // Both pressed or neither pressed
            {
                _stateMachine.ChangeState(_player.IdleState);
            }
            else
            {
                float moveSpeed = _player.Stats.MoveSpeed;
                if (left)
                {
                    _player.Velocity = new Vector2(-moveSpeed, _player.Velocity.Y);
                    _player.FacingRight = false;
                }
                else
                {
                    _player.Velocity = new Vector2(moveSpeed, _player.Velocity.Y);
                    _player.FacingRight = true;
                }
            }
        }

        public override void Update(GameTime gameTime)
        {
            _player.ApplyGravity(gameTime);

            if (!_player.IsOnGround && _player.Velocity.Y > 0)
            {
                _stateMachine.ChangeState(_player.FallState);
            }
        }
    }

    public class PlayerJumpState : PlayerState
    {
        public PlayerJumpState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

        public override void Enter()
        {
            // Initial jump velocity is applied by Player.TryJump() before entering, 
            // or we can do it here. Let's assume TryJump sets the velocity.
        }

        public override void HandleInput()
        {
            var keyboardState = Keyboard.GetState();
            
            // Air control
            bool left = keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left);
            bool right = keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right);
            
            float moveSpeed = _player.Stats.MoveSpeed;
            
            if (left && !right)
            {
                _player.Velocity = new Vector2(-moveSpeed, _player.Velocity.Y);
                _player.FacingRight = false;
            }
            else if (right && !left)
            {
                _player.Velocity = new Vector2(moveSpeed, _player.Velocity.Y);
                _player.FacingRight = true;
            }
            else
            {
                _player.Velocity = new Vector2(0, _player.Velocity.Y);
            }
            
            // Double jump check - only on fresh key press
            bool jumpPressed = (keyboardState.IsKeyDown(Keys.Space) || keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up));
            bool jumpWasPressed = (_player.PreviousKeyboardState.IsKeyDown(Keys.Space) || _player.PreviousKeyboardState.IsKeyDown(Keys.W) || _player.PreviousKeyboardState.IsKeyDown(Keys.Up));
            
            if (jumpPressed && !jumpWasPressed && _player.CanDoubleJump())
            {
                _player.DoDoubleJump();
                // Stay in JumpState, just reset velocity
            }
        }

        public override void Update(GameTime gameTime)
        {
            _player.ApplyGravity(gameTime);

            if (_player.Velocity.Y > 0)
            {
                _stateMachine.ChangeState(_player.FallState);
            }
            else if (_player.IsOnGround)
            {
                _stateMachine.ChangeState(_player.IdleState);
            }
        }
    }

    public class PlayerFallState : PlayerState
    {
        public PlayerFallState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

        public override void HandleInput()
        {
            var keyboardState = Keyboard.GetState();
            
            // Air control
            bool left = keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left);
            bool right = keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right);
            
            float moveSpeed = _player.Stats.MoveSpeed;
            
            if (left && !right)
            {
                _player.Velocity = new Vector2(-moveSpeed, _player.Velocity.Y);
                _player.FacingRight = false;
            }
            else if (right && !left)
            {
                _player.Velocity = new Vector2(moveSpeed, _player.Velocity.Y);
                _player.FacingRight = true;
            }
            else
            {
                _player.Velocity = new Vector2(0, _player.Velocity.Y);
            }

            // Coyote time jump or double jump - only on fresh key press
            bool jumpPressed = (keyboardState.IsKeyDown(Keys.Space) || keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up));
            bool jumpWasPressed = (_player.PreviousKeyboardState.IsKeyDown(Keys.Space) || _player.PreviousKeyboardState.IsKeyDown(Keys.W) || _player.PreviousKeyboardState.IsKeyDown(Keys.Up));
            
            if (jumpPressed && !jumpWasPressed && (_player.CanCoyoteJump() || _player.CanDoubleJump()))
            {
                if (_player.TryJump())
                {
                    _stateMachine.ChangeState(_player.JumpState);
                }
            }
        }

        public override void Update(GameTime gameTime)
        {
            _player.ApplyGravity(gameTime);

            if (_player.IsOnGround)
            {
                _stateMachine.ChangeState(_player.IdleState);
            }
        }
    }

    public class PlayerCrouchState : PlayerState
    {
        public PlayerCrouchState(Player player, PlayerStateMachine stateMachine) : base(player, stateMachine) { }

        public override void HandleInput()
        {
            var keyboardState = Keyboard.GetState();

            if (!keyboardState.IsKeyDown(Keys.LeftControl) && !keyboardState.IsKeyDown(Keys.RightControl))
            {
                _stateMachine.ChangeState(_player.IdleState);
                return;
            }

            // Crouch movement (slower)
            bool left = keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left);
            bool right = keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right);
            
            float moveSpeed = _player.Stats.MoveSpeed * 0.5f;
            
            if (left && !right)
            {
                _player.Velocity = new Vector2(-moveSpeed, _player.Velocity.Y);
                _player.FacingRight = false;
            }
            else if (right && !left)
            {
                _player.Velocity = new Vector2(moveSpeed, _player.Velocity.Y);
                _player.FacingRight = true;
            }
            else
            {
                _player.Velocity = new Vector2(0, _player.Velocity.Y);
            }
            
            // Can't jump while crouching usually, but if we want to allow it:
            // if (jump) ChangeState(JumpState);
        }

        public override void Update(GameTime gameTime)
        {
            _player.ApplyGravity(gameTime);
            
            if (!_player.IsOnGround)
            {
                _stateMachine.ChangeState(_player.FallState);
            }
        }
    }
}
