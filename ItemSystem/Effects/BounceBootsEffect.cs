using Microsoft.Xna.Framework;

namespace BBB.ItemSystem.Effects
{
    public class BounceBootsEffect : ItemEffect
    {
        private float _originalJumpHeight;
        private const float JUMP_BOOST_MULTIPLIER = 1.5f; // 50% more jump height
        
        public BounceBootsEffect() : base(ItemEffectType.BounceBoots, 10f)
        {
        }
        
        public override void Apply(Player player)
        {
            _originalJumpHeight = player.Stats.JumpHeight;
            player.Stats.JumpHeight *= JUMP_BOOST_MULTIPLIER;
        }
        
        public override void Remove(Player player)
        {
            player.Stats.JumpHeight = _originalJumpHeight;
        }
    }
}