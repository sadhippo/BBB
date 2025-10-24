# Item System Implementation Guide

## Overview

The item system provides temporary buff items that drop from enemies and last for 10 seconds, as specified in the Game Bible. The system is designed to be easily expandable for adding new items.

## Architecture

### Core Components

1. **ItemEffect** (Abstract Base Class)
   - Defines the interface for all item effects
   - Handles duration tracking and lifecycle management
   - Located in `ItemSystem/ItemEffect.cs`

2. **ItemEffectManager**
   - Manages all active effects on the player
   - Handles effect application, removal, and updates
   - Prevents stacking of same effect types (refreshes duration instead)
   - Located in `ItemSystem/ItemEffectManager.cs`

3. **ItemPickup**
   - Visual pickup that spawns from enemies
   - Distinctive appearance with glowing effects and type-specific patterns
   - Located in `Pickups/ItemPickup.cs`

4. **ItemEffectFactory**
   - Creates item effects and provides metadata (names, descriptions)
   - Centralized place to add new item types
   - Located in `ItemSystem/ItemEffectFactory.cs`

## Currently Implemented Items (6 Total)

### Movement Items (Blue Theme)
- **Bounce Boots**: +50% jump height for 10 seconds
- **Dash Crystal**: +1 extra jump for 10 seconds

### Shooting Items (Orange/Red Theme)
- **Rapid Fire**: Double fire rate for 10 seconds
- **Multi-Shot**: +1 extra projectile for 10 seconds
- **Piercing Rounds**: +50% projectile speed for 10 seconds

### Utility Items (Green Theme)
- **Magnet**: Double pickup attraction range for 10 seconds

### Placeholder Items (For Future Implementation)
- **Ice Crystal**: Freeze enemies (placeholder)
- **Shock Orb**: Stun enemies (placeholder)
- **Explosive Charge**: Explosive damage (placeholder)
- **Burn Effect**: Burn enemies over time (placeholder)

## Drop Mechanics

- **Drop Rate**: 15% chance from any enemy death
- **Random Selection**: Picks randomly from available (non-placeholder) items
- **Visual Feedback**: Items have distinctive colors and animated patterns
- **Lifetime**: Items last 20 seconds before disappearing

## Integration Points

### Player Integration
- `Player.ItemEffects` property provides access to the effect manager
- Item effects are updated each frame and reset appropriately

### UI Integration
- **Buff Bar**: Colored squares under the health bar show active effects
  - Each effect has a unique color matching its pickup
  - Progress bar at bottom shows remaining time
  - Squares fade out in the last 2 seconds
  - Automatically appears/disappears as effects are gained/lost
- **Stats Panel**: Active effects are displayed in the stats panel (S key)
  - Shows item name and remaining time
  - Automatically adjusts layout when effects are active

### Combat Integration
- Items drop from enemies in `CombatManager.DropItemWithChance()`
- Pickup collision detection in `CombatManager.CheckCollisions()`
- Effect application happens automatically on pickup

## Adding New Items

### 1. Define the Effect Type
Add to `ItemEffectType` enum in `ItemSystem/ItemEffect.cs`:
```csharp
NewItemType,
```

### 2. Create the Effect Class
Create `ItemSystem/Effects/NewItemEffect.cs`:
```csharp
public class NewItemEffect : ItemEffect
{
    public NewItemEffect() : base(ItemEffectType.NewItemType, 10f) { }
    
    public override void Apply(Player player)
    {
        // Apply the effect
    }
    
    public override void Remove(Player player)
    {
        // Remove the effect
    }
}
```

### 3. Register in Factory
Add to `ItemEffectFactory.CreateEffect()`:
```csharp
ItemEffectType.NewItemType => new NewItemEffect(),
```

Add name and description:
```csharp
// In GetItemName()
ItemEffectType.NewItemType => "New Item Name",

// In GetItemDescription()  
ItemEffectType.NewItemType => "Effect description",
```

### 4. Add to Drop Pool
Add to available items array in `CombatManager.DropItemWithChance()`:
```csharp
ItemEffectType.NewItemType,
```

### 5. Optional: Custom Visual Pattern
Add case to `ItemPickup.DrawItemTypePattern()` for custom appearance.

## Technical Notes

### Effect Stacking
- Same effect types don't stack - new pickup refreshes duration
- Different effect types can be active simultaneously
- Maximum of 3 effects shown in UI (oldest effects still active)

### Performance
- Effects are updated once per frame
- Automatic cleanup of expired effects
- Minimal memory allocation during normal gameplay

### Persistence
- Effects are cleared on game restart
- Effects persist between levels (as per Game Bible design)
- Effect state is managed entirely in memory

## Future Enhancements

### Planned Features
1. **Elemental Effects**: Ice, Shock, Explosive, Burn effects on enemies
2. **Visual Feedback**: Player appearance changes when effects are active
3. **Sound Effects**: Audio feedback for pickup and effect activation
4. **Rarity System**: Different drop rates for different item tiers
5. **Combination Effects**: Special bonuses when certain items are active together

### Expansion Points
- Effect intensity scaling based on player level
- Longer duration items as rare drops
- Negative effects (curses) for risk/reward gameplay
- Item-specific particle effects and animations

## Testing

The system can be tested by:
1. Running the game and killing enemies
2. Looking for colorful, animated item pickups (15% drop rate)
3. Picking up items and observing:
   - **Buff Bar**: Colored squares appear under the health bar
   - **Gameplay Changes**: Jump height, fire rate, etc. change immediately
   - **Progress Indication**: White progress bars show remaining time
   - **Fade Effect**: Squares fade out in the last 2 seconds
4. Checking the stats panel (S key) for detailed effect information
5. Waiting 10 seconds to see effects expire

Items are immediately functional and provide clear visual and gameplay feedback through both the buff bar and gameplay mechanics.