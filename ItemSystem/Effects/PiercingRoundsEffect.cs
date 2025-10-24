using Microsoft.Xna.Framework;

namespace BBB.ItemSystem.Effects
{
    public class PiercingRoundsEffect : ItemEffect
    {
        private float _originalProjectileSpeed;
        private const float SPEED_MULTIPLIER = 1.5f; // 50% faster projectiles
        
        public PiercingRoundsEffect() : base(ItemEffectType.PiercingRounds, 10f)
        {
        }
        
        public override void Apply(Player player)
        {
            _originalProjectileSpeed = player.Stats.ProjectileSpeedMultiplier;
            player.Stats.ProjectileSpeedMultiplier *= SPEED_MULTIPLIER;
        }
        
        public override void Remove(Player player)
        {
            // Divide by the multiplier instead of resetting to original value
            // This preserves any permanent upgrades gained while the effect was active
            player.Stats.ProjectileSpeedMultiplier /= SPEED_MULTIPLIER;
            
            // Ensure we don't go below a reasonable minimum
            if (player.Stats.ProjectileSpeedMultiplier < 0.5f)
            {
                player.Stats.ProjectileSpeedMultiplier = 0.5f;
            }
        }
    }
}