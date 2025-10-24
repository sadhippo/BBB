using BBB.ItemSystem.Effects;
using System;

namespace BBB.ItemSystem
{
    public static class ItemEffectFactory
    {
        public static ItemEffect CreateEffect(ItemEffectType type)
        {
            return type switch
            {
                ItemEffectType.BounceBoots => new BounceBootsEffect(),
                ItemEffectType.DashCrystal => new DashCrystalEffect(),
                ItemEffectType.RapidFire => new RapidFireEffect(),
                ItemEffectType.MultiShot => new MultiShotEffect(),
                ItemEffectType.PiercingRounds => new PiercingRoundsEffect(),
                ItemEffectType.Magnet => new MagnetEffect(),
                
                // Placeholder effects for elemental items (can be implemented later)
                ItemEffectType.IceCrystal => new PlaceholderEffect(ItemEffectType.IceCrystal),
                ItemEffectType.ShockOrb => new PlaceholderEffect(ItemEffectType.ShockOrb),
                ItemEffectType.ExplosiveCharge => new PlaceholderEffect(ItemEffectType.ExplosiveCharge),
                ItemEffectType.BurnEffect => new PlaceholderEffect(ItemEffectType.BurnEffect),
                
                _ => throw new ArgumentException($"Unknown item effect type: {type}")
            };
        }
        
        public static string GetItemName(ItemEffectType type)
        {
            return type switch
            {
                ItemEffectType.BounceBoots => "Bounce Boots",
                ItemEffectType.DashCrystal => "Dash Crystal",
                ItemEffectType.RapidFire => "Rapid Fire",
                ItemEffectType.MultiShot => "Multi-Shot",
                ItemEffectType.PiercingRounds => "Piercing Rounds",
                ItemEffectType.IceCrystal => "Ice Crystal",
                ItemEffectType.ShockOrb => "Shock Orb",
                ItemEffectType.ExplosiveCharge => "Explosive Charge",
                ItemEffectType.BurnEffect => "Burn Effect",
                ItemEffectType.Magnet => "Magnet",
                _ => "Unknown Item"
            };
        }
        
        public static string GetItemDescription(ItemEffectType type)
        {
            return type switch
            {
                ItemEffectType.BounceBoots => "Jump 50% higher",
                ItemEffectType.DashCrystal => "Gain an extra jump",
                ItemEffectType.RapidFire => "Double fire rate",
                ItemEffectType.MultiShot => "Shoot extra projectile",
                ItemEffectType.PiercingRounds => "50% faster projectiles",
                ItemEffectType.IceCrystal => "Freeze enemies (WIP)",
                ItemEffectType.ShockOrb => "Stun enemies (WIP)",
                ItemEffectType.ExplosiveCharge => "Explosive damage (WIP)",
                ItemEffectType.BurnEffect => "Burn enemies (WIP)",
                ItemEffectType.Magnet => "Vacuum all pickups on screen",
                _ => "Unknown effect"
            };
        }
    }
    
    // Placeholder effect for items not yet implemented
    public class PlaceholderEffect : ItemEffect
    {
        public PlaceholderEffect(ItemEffectType type) : base(type, 10f)
        {
        }
        
        public override void Apply(Player player)
        {
            // Placeholder - could show a message or visual effect
            System.Console.WriteLine($"Applied {ItemEffectFactory.GetItemName(Type)} (placeholder effect)");
        }
        
        public override void Remove(Player player)
        {
            System.Console.WriteLine($"Removed {ItemEffectFactory.GetItemName(Type)} (placeholder effect)");
        }
    }
}