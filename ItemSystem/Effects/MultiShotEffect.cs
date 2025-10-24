using Microsoft.Xna.Framework;

namespace BBB.ItemSystem.Effects
{
    public class MultiShotEffect : ItemEffect
    {
        private int _originalProjectileCount;
        private const int EXTRA_PROJECTILES = 1; // Add one extra projectile
        
        public MultiShotEffect() : base(ItemEffectType.MultiShot, 10f)
        {
        }
        
        public override void Apply(Player player)
        {
            _originalProjectileCount = player.Stats.ProjectileCount;
            player.Stats.ProjectileCount += EXTRA_PROJECTILES;
        }
        
        public override void Remove(Player player)
        {
            // Subtract the bonus instead of resetting to original value
            // This preserves any permanent upgrades gained while the effect was active
            player.Stats.ProjectileCount -= EXTRA_PROJECTILES;
            
            // Ensure we don't go below 1 projectile
            if (player.Stats.ProjectileCount < 1)
            {
                player.Stats.ProjectileCount = 1;
            }
        }
    }
}