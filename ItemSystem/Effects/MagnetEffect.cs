using Microsoft.Xna.Framework;

namespace BBB.ItemSystem.Effects
{
    public class MagnetEffect : ItemEffect
    {
        // This effect vacuums ALL pickups on screen towards the player
        // The actual implementation will be in the pickup Update methods
        public const float MAGNET_RANGE_MULTIPLIER = 2f; // Not used anymore - now vacuums everything
        
        public MagnetEffect() : base(ItemEffectType.Magnet, 10f)
        {
        }
        
        public override void Apply(Player player)
        {
            // The effect is checked by pickups during their update
        }
        
        public override void Remove(Player player)
        {
            // No cleanup needed
        }
    }
}