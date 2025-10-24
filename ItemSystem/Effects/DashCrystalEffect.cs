using Microsoft.Xna.Framework;

namespace BBB.ItemSystem.Effects
{
    public class DashCrystalEffect : ItemEffect
    {
        private int _originalMaxJumps;
        private const int EXTRA_JUMPS = 1; // Add one extra jump
        
        public DashCrystalEffect() : base(ItemEffectType.DashCrystal, 10f)
        {
        }
        
        public override void Apply(Player player)
        {
            _originalMaxJumps = player.Stats.MaxJumps;
            player.Stats.MaxJumps += EXTRA_JUMPS;
        }
        
        public override void Remove(Player player)
        {
            player.Stats.MaxJumps = _originalMaxJumps;
        }
    }
}