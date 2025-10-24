# Virtual Resolution Management Guide

## Overview
This game uses a virtual resolution system where the game renders at a fixed internal resolution and scales up to the actual window size. This provides consistent gameplay across different screen sizes while maintaining pixel-perfect graphics.

⚠️ **IMPORTANT**: Changing virtual resolution affects the ENTIRE game world, not just UI elements. The level generation, camera system, physics, and all gameplay elements are designed around the current resolution.

## Current Configuration

### Centralized Resolution Constants
Located in `GameConfig.cs` (single source of truth):
```csharp
public const int VIRTUAL_WIDTH = 1024;   // Internal render width (STABLE - DO NOT CHANGE)
public const int VIRTUAL_HEIGHT = 768;   // Internal render height (STABLE - DO NOT CHANGE)
public const int WINDOW_WIDTH = 1920;    // Actual window width
public const int WINDOW_HEIGHT = 1080;   // Actual window height
```

**✅ IMPROVEMENT**: All resolution values are now centralized in `GameConfig.cs`. No more scattered hardcoded values!

**⚠️ WARNING**: The 1024x768 resolution is now STABLE and should not be changed without extensive testing of all game systems.

### Scaling Calculation
The game uses uniform scaling to maintain aspect ratio:
```csharp
float scaleX = (float)WINDOW_WIDTH / VIRTUAL_WIDTH;   // ~3.0x
float scaleY = (float)WINDOW_HEIGHT / VIRTUAL_HEIGHT; // ~3.0x
float scale = Math.Min(scaleX, scaleY);               // Use smaller scale
```

## Common Virtual Resolutions

### Retro/Pixel Art Style
- **320x180** - Very retro, large pixels, minimal UI space
- **640x360** - Current setting, good balance for pixel art
- **960x540** - More UI space while maintaining retro feel

### Modern/Detailed Style  
- **1024x576** - Good for detailed graphics and complex UI
- **1280x720** - HD base resolution, lots of UI space
- **1600x900** - High detail, maximum UI flexibility

## UI Element Scaling Guidelines

### When Changing Resolution, Update These Elements:

#### Main Menu (`DrawMainMenuScreen`)
```csharp
// Title positioning
int titleY = [20-80];                    // Smaller res = smaller value
float titleScale = [0.8f-2.0f];         // Adjust based on available space

// Panel dimensions  
int panelWidth = [200-600];              // Scale with resolution width
int panelHeight = [150-500];             // Scale with resolution height

// Button dimensions
int buttonWidth = [80-250];              // Proportional to panel width
int buttonHeight = [20-60];              // Proportional to panel height
```

#### Game Over/Victory Screens
```csharp
// Panel sizing (should be ~50-70% of screen width)
int panelWidth = VIRTUAL_WIDTH * 0.6f;   
int panelHeight = VIRTUAL_HEIGHT * 0.7f;

// Button spacing
int buttonSpacing = [15-50];             // Smaller res = tighter spacing
```

#### HUD Elements (`DrawPlayerHUDContainer`)
```csharp
// HUD container (bottom-right corner)
int hudWidth = [120-300];                // Scale with resolution
int hudHeight = [60-150];                // Maintain proportions

// Health bar
int barWidth = [80-200];                 // Fit within HUD container
int barHeight = [8-20];                  // Readable but not too large
```

#### Stats Screen (`DrawStatsScreen`)
```csharp
// Stats panel (should fill most of screen)
int panelWidth = VIRTUAL_WIDTH * 0.8f;   
int panelHeight = VIRTUAL_HEIGHT * 0.85f;

// Column layout
int columnWidth = panelWidth / 2.5f;     // Two-column layout
```

## Font Scaling Guidelines

### Text Scale Multipliers by Resolution:
- **320x180**: Use 0.4f-0.8f scales
- **640x360**: Use 0.6f-1.2f scales  
- **960x540**: Use 0.8f-1.5f scales
- **1024x576**: Use 0.9f-1.6f scales
- **1280x720**: Use 1.0f-2.0f scales

### Text Hierarchy:
```csharp
// Large titles
float titleScale = VIRTUAL_WIDTH / 640f * 1.2f;

// Regular UI text  
float normalScale = VIRTUAL_WIDTH / 640f * 0.8f;

// Small labels/hints
float smallScale = VIRTUAL_WIDTH / 640f * 0.6f;
```

## Mouse Coordinate Transformation

The mouse coordinates must be converted from screen space to virtual space:

```csharp
private Vector2 ScreenToVirtualCoordinates(Vector2 screenPos)
{
    float virtualX = (screenPos.X - _destinationRectangle.X) * VIRTUAL_WIDTH / _destinationRectangle.Width;
    float virtualY = (screenPos.Y - _destinationRectangle.Y) * VIRTUAL_HEIGHT / _destinationRectangle.Height;
    return new Vector2(virtualX, virtualY);
}
```

## Files That Need Updates When Changing Resolution

### Primary File (ONLY ONE!):
1. **GameConfig.cs** - Update VIRTUAL_WIDTH/HEIGHT constants (single source of truth)

### Secondary Files (may need UI layout adjustments):
2. **UIManager.cs** - Adjust UI panel sizes and positioning if needed
3. **LevelUpManager.cs** - Adjust upgrade option layouts if needed

### Files That Auto-Update (no changes needed):
- **Game1.cs** - Uses GameConfig constants
- **Player.cs** - Uses GameConfig methods
- **BubbleWorld.cs** - Uses GameConfig bounds
- **CombatManager.cs** - Uses GameConfig spawn methods
- **BossRoundManager.cs** - Uses GameConfig methods
- **WinZone.cs** - Uses GameConfig bounds

## Testing Checklist

When changing virtual resolution, test these areas:

### UI Elements:
- [ ] Main menu buttons are clickable and properly sized
- [ ] Game over/victory screens fit properly
- [ ] Stats screen is readable and well-organized
- [ ] Pause screen fits without overflow
- [ ] HUD elements are visible but not intrusive
- [ ] All text is readable at the target window size

### Gameplay Elements:
- [ ] Player movement feels appropriate for screen size
- [ ] Level boundaries work correctly
- [ ] Enemy spawn positions are valid
- [ ] Projectiles travel appropriate distances
- [ ] Win zone is positioned correctly
- [ ] Bubble physics feel right for the scale

### Mouse Interaction:
- [ ] All menu buttons respond to clicks
- [ ] Hover effects work correctly
- [ ] Click detection is accurate across the screen

## Recommended Resolution Changes

### For Better UI Experience:
- **Current**: 640x360 (very cramped UI)
- **Recommended**: 960x540 or 1024x576
- **Benefit**: More space for readable text and comfortable button sizes

### For Retro Aesthetic:
- **Keep**: 640x360 but increase font scales
- **Alternative**: 480x270 with larger UI elements
- **Benefit**: Maintains pixel art feel with better readability

## Quick Resolution Change Process

1. Update constants in `Game1.cs` and `UIManager.cs`
2. Adjust UI panel sizes (multiply by resolution ratio)
3. Adjust button sizes (multiply by resolution ratio)  
4. Adjust font scales (multiply by resolution ratio)
5. Test all menu screens
6. Test mouse interaction
7. Test gameplay boundaries
8. Fine-tune spacing and sizes as needed

## Example: Changing from 640x360 to 960x540

```csharp
// Resolution multiplier: 960/640 = 1.5x

// Old values (640x360):
int panelWidth = 300;
int buttonWidth = 120;
float textScale = 0.8f;

// New values (960x540):
int panelWidth = 450;      // 300 * 1.5
int buttonWidth = 180;     // 120 * 1.5  
float textScale = 1.2f;    // 0.8 * 1.5
```

This systematic approach ensures all UI elements scale proportionally and maintain usability.
## Les
sons Learned

### Why Resolution Changes Are Complex

Changing virtual resolution affects much more than UI elements:

1. **Level Generation**: Bubble worlds, platforms, and level boundaries are designed for 1024x768
2. **Camera System**: Viewport and camera bounds expect the current resolution
3. **Physics & Collision**: Movement speeds, jump distances, and collision detection are tuned for the current scale
4. **Enemy Spawning**: Spawn positions and movement patterns are calibrated for the current world size
5. **Game Balance**: Difficulty scaling, projectile speeds, and timing are balanced for the current viewport

### Recommended Approach for UI Improvements

Instead of changing virtual resolution, consider these alternatives:

1. **UI Scaling**: Adjust font sizes and UI element scales without changing the base resolution
2. **Responsive Layouts**: Make UI elements adapt to different aspect ratios while keeping the same resolution
3. **UI Density**: Reduce padding and spacing in UI elements to fit more content
4. **Hierarchical Information**: Use collapsible sections or tabbed interfaces for complex UI

### If You Must Change Resolution

If changing resolution is absolutely necessary:

1. **Test Everything**: Every game system needs thorough testing
2. **Update Level Generation**: Adjust bubble world generation parameters
3. **Rebalance Gameplay**: Movement speeds, enemy spawn rates, projectile speeds
4. **Update Camera System**: Ensure proper viewport bounds and camera behavior
5. **Test All Screens**: Main menu, gameplay, pause, game over, victory screens
6. **Performance Testing**: Different resolutions may have different performance characteristics

### Current Status

The game is now stable at 1024x768 with:
- ✅ Centralized configuration in GameConfig.cs
- ✅ Mouse-based menu system working correctly
- ✅ All gameplay systems functioning properly
- ✅ UI elements properly scaled and positioned

**Recommendation**: Focus on UI improvements within the current resolution rather than changing the base resolution.