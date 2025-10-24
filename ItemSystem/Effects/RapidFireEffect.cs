using Microsoft.Xna.Framework;

namespace BBB.ItemSystem.Effects
{
    public class RapidFireEffect : ItemEffect
    {
        private float _originalFireRate;
        private const float FIRE_RATE_MULTIPLIER = 2f; // Double fire rate
        
        public RapidFireEffect() : base(ItemEffectType.RapidFire, 10f)
        {
        }
        
        public override void Apply(Player player)
        {
            _originalFireRate = player.Stats.FireRate;
            player.Stats.FireRate *= FIRE_RATE_MULTIPLIER;
        }
        
        public override void Remove(Player player)
        {
            // Divide by the multiplier instead of resetting to original value
            // This preserves any permanent upgrades gained while the effect was active
            player.Stats.FireRate /= FIRE_RATE_MULTIPLIER;
            
            // Ensure we don't go below a reasonable minimum
            if (player.Stats.FireRate < 0.5f)
            {
                player.Stats.FireRate = 0.5f;
            }
        }
    }
}