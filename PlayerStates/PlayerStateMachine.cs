using Microsoft.Xna.Framework;

namespace BBB.PlayerStates
{
    public class PlayerStateMachine
    {
        public PlayerState CurrentState { get; private set; }

        public void Initialize(PlayerState startingState)
        {
            CurrentState = startingState;
            CurrentState.Enter();
        }

        public void ChangeState(PlayerState newState)
        {
            if (CurrentState == newState) return;

            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState.Enter();
        }

        public void Update(GameTime gameTime)
        {
            CurrentState?.Update(gameTime);
        }
        
        public void HandleInput()
        {
            CurrentState?.HandleInput();
        }
    }
}
