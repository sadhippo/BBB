using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB.Pickups
{
    public class XPPickup : Pickup
    {
        public int XPValue;
        
        protected override int PickupSize => 8;
        protected override float MaxLifetime => 30f;

        protected override float AttractionSpeed => 300f;
        protected override float BobSpeed => 4f;
        protected override float BobAmount => 2f;
        protected override float GrowthSpeed => 2f;
        protected override float FrictionMultiplier => 0.95f;
        
        public XPPickup(Vector2 startPosition, int xpValue = 1) 
            : base(startPosition, Color.CornflowerBlue, 0.5f)
        {
            XPValue = xpValue; // Use the passed value, don't override it
        }
    }
}