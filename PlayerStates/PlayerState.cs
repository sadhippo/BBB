using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace BBB.PlayerStates
{
    public abstract class PlayerState
    {
        protected Player _player;
        protected PlayerStateMachine _stateMachine;

        public PlayerState(Player player, PlayerStateMachine stateMachine)
        {
            _player = player;
            _stateMachine = stateMachine;
        }

        public virtual void Enter() { }
        public virtual void Exit() { }
        public virtual void HandleInput() { }
        public virtual void Update(GameTime gameTime) { }
    }
}
