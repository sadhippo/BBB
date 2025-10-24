using Microsoft.Xna.Framework;
using System;

namespace BBB.ItemSystem
{
    public enum ItemEffectType
    {
        // Movement effects
        BounceBoots,
        DashCrystal,
        
        // Shooting effects
        RapidFire,
        MultiShot,
        PiercingRounds,
        
        // Elemental effects
        IceCrystal,
        ShockOrb,
        ExplosiveCharge,
        BurnEffect,
        
        // Utility effects
        Magnet
    }
    
    public abstract class ItemEffect
    {
        public ItemEffectType Type { get; protected set; }
        public float Duration { get; protected set; }
        public float RemainingTime { get; protected set; }
        public bool IsActive => RemainingTime > 0f;
        
        protected ItemEffect(ItemEffectType type, float duration = 10f)
        {
            Type = type;
            Duration = duration;
            RemainingTime = duration;
        }
        
        public virtual void Update(GameTime gameTime)
        {
            if (RemainingTime > 0f)
            {
                RemainingTime -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (RemainingTime <= 0f)
                {
                    RemainingTime = 0f;
                    OnEffectEnd();
                }
            }
        }
        
        public virtual void Apply(Player player) { }
        public virtual void Remove(Player player) { }
        protected virtual void OnEffectEnd() { }
        
        // Get progress as 0.0 to 1.0 for UI display
        public float GetProgress()
        {
            if (Duration <= 0f) return 0f;
            return RemainingTime / Duration;
        }
    }
}