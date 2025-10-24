using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BBB.Pickups
{
    public abstract class Pickup
{
    public Vector2 Position;
    public Vector2 Velocity;
    public bool IsActive;
    public float LifeTime;
    
    // Visual properties
    protected float _animationTimer;
    protected float _bobOffset;
    protected float _scale;
    protected Color _baseColor;
    
    // Unified pickup range for all pickup types
    protected const float PICKUP_RANGE = 60f;
    
    // Abstract properties that derived classes must define
    protected abstract int PickupSize { get; }
    protected abstract float MaxLifetime { get; }
    protected abstract float AttractionSpeed { get; }
    protected abstract float BobSpeed { get; }
    protected abstract float BobAmount { get; }
    protected abstract float GrowthSpeed { get; }
    protected abstract float FrictionMultiplier { get; }
    
    // Non-abstract pickup range - all pickups use the same range
    protected virtual float PickupRange => PICKUP_RANGE;
    
    protected Pickup(Vector2 startPosition, Color baseColor, float initialScale = 0.5f)
    {
        Position = startPosition;
        IsActive = true;
        LifeTime = 0f;
        _scale = initialScale;
        _baseColor = baseColor;
        
        // Add some random initial velocity for scatter effect
        Random random = new Random();
        float angle = (float)(random.NextDouble() * Math.PI * 2);
        float speed = GetRandomSpeed(random);
        Velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * speed;
    }
    
    protected virtual float GetRandomSpeed(Random random)
    {
        return 50f + (float)(random.NextDouble() * 50f);
    }
    
    public virtual void Update(GameTime gameTime, Player player)
    {
        if (!IsActive) return;
        
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        LifeTime += deltaTime;
        
        // Update animation
        _animationTimer += deltaTime * BobSpeed;
        _bobOffset = (float)Math.Sin(_animationTimer) * BobAmount;
        
        // Grow to full size
        if (_scale < 1.0f)
        {
            _scale += deltaTime * GrowthSpeed;
            if (_scale > 1.0f) _scale = 1.0f;
        }
        
        // Check if player is nearby for attraction
        float distanceToPlayer = Vector2.Distance(Position, player.Position);
        
        // Check for magnet effect - if active, vacuum ALL pickups on screen!
        bool hasMagnetEffect = player.ItemEffects.HasEffect(BBB.ItemSystem.ItemEffectType.Magnet);
        float effectiveRange = PickupRange;
        
        if (hasMagnetEffect)
        {
            // Magnet effect: attract ALL pickups from anywhere on screen
            effectiveRange = float.MaxValue; // Infinite range
        }
        
        if (distanceToPlayer <= effectiveRange)
        {
            // Move towards player
            Vector2 direction = player.Position - Position;
            if (direction.LengthSquared() > 0)
            {
                direction.Normalize();
                
                // Stronger attraction with magnet effect
                float attractionSpeed = hasMagnetEffect ? AttractionSpeed * 1.5f : AttractionSpeed;
                Velocity = direction * attractionSpeed;
            }
        }
        else
        {
            // Apply friction to slow down initial scatter velocity
            Velocity *= FrictionMultiplier;
        }
        
        // Update position
        Position += Velocity * deltaTime;
        
        // Remove if too old
        if (LifeTime > MaxLifetime)
        {
            IsActive = false;
        }
    }
    
    public bool CheckCollisionWithPlayer(Player player)
    {
        if (!IsActive) return false;
        
        Rectangle pickupBounds = GetBounds();
        Rectangle playerBounds = player.GetCollisionBounds();
        
        return pickupBounds.Intersects(playerBounds);
    }
    
    public Rectangle GetBounds()
    {
        int size = (int)(PickupSize * _scale);
        return new Rectangle(
            (int)(Position.X - size / 2),
            (int)(Position.Y - size / 2 + _bobOffset),
            size,
            size
        );
    }
    
    public virtual void Draw(SpriteBatch spriteBatch, Texture2D pixelTexture)
    {
        if (!IsActive) return;
        
        Rectangle bounds = GetBounds();
        
        // Draw main shape
        spriteBatch.Draw(pixelTexture, bounds, _baseColor);
        
        // Draw glow effects (can be overridden by derived classes)
        DrawGlowEffects(spriteBatch, pixelTexture, bounds);
        
        // Draw sparkle effects (can be overridden by derived classes)
        DrawSparkleEffects(spriteBatch, pixelTexture, bounds);
    }
    
    protected virtual void DrawGlowEffects(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds)
    {
        // Basic glow effect
        Rectangle glowBounds = new Rectangle(
            bounds.X - 2, bounds.Y - 2,
            bounds.Width + 4, bounds.Height + 4
        );
        spriteBatch.Draw(pixelTexture, glowBounds, _baseColor * 0.3f);
    }
    
    protected virtual void DrawSparkleEffects(SpriteBatch spriteBatch, Texture2D pixelTexture, Rectangle bounds)
    {
        // Basic sparkle effect
        if (_animationTimer % 1f < 0.1f)
        {
            Rectangle sparkleBounds = new Rectangle(
                bounds.X - 1, bounds.Y - 1,
                bounds.Width + 2, bounds.Height + 2
            );
            spriteBatch.Draw(pixelTexture, sparkleBounds, Color.White * 0.8f);
        }
    }
}}
