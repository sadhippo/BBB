# Bubble Platformer - Game Bible

## Core Concept

A roguelike platformer where the entire world is made of destructible/buildable bubbles. Players navigate through procedurally generated levels by strategically destroying and creating bubble formations, with each run offering new challenges and opportunities for creative problem-solving.

## Game Overview

### Genre
- Primary: Roguelike Platformer
- Secondary: Destructible Environment/Bubble Shooter
- Tertiary: Puzzle/Strategy

### Target Audience
- Primary: Ages 8-35
- Secondary: Casual and core gamers who enjoy creative mechanics

### Platform
- PC (MonoGame/C#)
- Potential for mobile/console expansion

### Core Philosophy
- No limits 
- Cool And Fun

## Core Mechanics

### Movement System
- **Standard Platforming**: Jump, run, crouch
- **Wall Interactions**: Potential wall-jumping or wall-sliding
- **Bubble-Assisted Movement**: Using bubbles as platforms or propulsion

### Bubble Shooting System
- **Aim & Shoot**: Mouse/analog stick aiming with trajectory preview
- **World Building**: Shoot bubbles to create new platforms and paths
- **World Destruction**: Match 3+ bubbles to clear sections of the level
- **Physics**: Bubbles affected by gravity, unsupported bubbles fall

### Bubble World Interactions
- **Terrain Modification**: Destroy walls, create bridges, open new paths
- **Strategic Clearing**: Remove obstacles while maintaining structural integrity
- **Creative Building**: Add bubbles to reach new areas or block hazards
- **Chain Reactions**: Large clearings can dramatically reshape the level

## Game World & Setting

### Theme
*[To be defined - suggestions: abstract bubble dimension, crystalline caves, soap bubble factory, dream world]*

### Roguelike Structure
- **Procedural Generation**: Each run creates new bubble world layouts
- **Run-Based Progression**: Permanent upgrades unlock between runs
- **Biome Progression**: Different themed areas with unique bubble behaviors
- **Meta-Progression**: Unlock new bubble colors, items, and starting loadouts

### Level Types
- **Exploration Chambers**: Large open areas requiring creative path-finding
- **Puzzle Vaults**: Dense bubble formations with specific clearing challenges  
- **Survival Arenas**: Enemies spawn while player modifies terrain for advantage
- **Boss Domains**: Unique bubble mechanics specific to each boss encounter

## Player Character

### "Homie" - The Protagonist
- **Appearance**: *[To be defined]*
- **Abilities**: 
  - Agile movement suited for platforming
  - Built-in bubble shooter (weapon/tool)
  - Potential special abilities unlocked through progression

### Character Progression

#### Per-Run Progression
- **Items Found**: Temporary upgrades that last for current run
- **Bubble Ammo**: Limited shots that must be managed strategically
- **Health/Energy**: Depletes from hazards and enemies

#### Meta-Progression (Between Runs)
- **Bubble Colors**: Unlock additional colors for more building/clearing options
- **Starting Loadout**: Begin runs with better items or more ammo
- **Movement Upgrades**: Permanent abilities like double jump, wall-climb
- **Shooter Improvements**: Better aim assist, trajectory preview, larger ammo capacity

## Bubble System Design

### Bubble Types (Color-Based Only)
1. **Standard Bubbles**: Red, Blue, Green, Yellow, Purple, Orange
   - Match 3+ of same color to pop and clear
   - Stick to surfaces temporarily
   - Pure matching challenge focus

2. **Special Matching Bubbles**:
   - **Rainbow Bubble**: Matches with any color
   - **Bomb Bubble**: When matched, destroys surrounding bubbles regardless of color
   - **Wild Bubble**: Changes color when shot to match nearby bubbles

### Bubble Platform Mechanics

#### Core Rules
- **All Bubbles Are Solid**: Player can stand on and collide with all bubbles
- **Grid-Based Bubbles**: Bubbles exist on 32x32 pixel grid for matching/building
- **Free Player Movement**: Player moves freely (not locked to grid) for smooth platforming
- **Coyote Time**: 0.2s grace period after bubbles destroyed to allow jump reaction
- **Limited Ammo**: Bubble shooting uses limited ammunition (refillable via pickups)
- **Structural Physics**: Unsupported bubbles fall when anchor connection is broken

#### Bubble World Physics
- **Structural Integrity**: Bubbles need connection to solid anchors or fall
- **Gravity Effects**: Unsupported bubble clusters collapse realistically  
- **Trajectory**: Arc-based shooting with gravity for precise placement
- **Attachment Rules**: Shot bubbles stick to adjacent bubbles and solid surfaces
- **Chain Reactions**: Large clearings can cause dramatic terrain shifts
- **Dynamic Terrain**: Falling bubbles create emergent challenges and opportunities

#### Collision Behavior
- **Player vs Bubbles**: Full collision on all sides (top, bottom, left, right)
- **Bubble Destruction**: Matching 3+ removes bubbles, player falls if standing on them
- **Shot Bubbles**: Stick to first valid surface hit (bubble or solid wall)
- **Falling Bubbles**: No collision while falling (pass through player)

## Item System Design

### Random drops from enemies, all short term buffs - 10seconds.
### Collectible Items (Provide Special Properties)
1. **Movement Items**:
   - **Bounce Boots**: Next few jumps have extra height/distance
   - **Dash Crystal**: Grants temporary float ability

2. **Bubble Shooter Items**:
   - **Rapid Fire**: Shoot bubbles faster for limited time
   - **Multi-Shot**: Double Projectiles
   - **Piercing Rounds**: Projectiles Pierce

3. **Environmental Items**: give balls elemental effects
   - **Ice Crystal**: Freezes water/enemies temporarily
   - **Shock Orb**: stuns enemies
   - **Explosive Charge**: Destroys bubbles and enemies in radius
   - **burns enemies**: Burns enemies 

4. **Utility Items**:
   - **Magnet**: Attracts nearby Pickups

## Level Design Philosophy

### Core Principles
1. **Mechanic Integration**: Every level uses both platforming and bubble shooting
2. **Progressive Complexity**: Introduce one new concept per level
3. **Multiple Solutions**: Allow creative problem-solving approaches
4. **Risk/Reward**: Optional challenging paths for better rewards

### Level Generation Structure

#### Core Layout (Bottom-Left to Top-Right)
- **Player Spawn**: Bottom-left corner on solid bubble floor
- **Exit Goal**: Top-right corner, requires traversal and puzzle-solving to reach
- **Vertical Progression**: Player must climb upward through bubble formations
- **Horizontal Expansion**: Wide enough for multiple paths and exploration

#### Structural Elements
1. **Solid Walls (Indestructible)**:
   - Left wall: Full height boundary
   - Right wall: Full height boundary
   - Bottom: Partial floor with gaps
   - Top: Ceiling at maximum height

2. **Bubble Floor**:
   - Starting platform at bottom-left (safe spawn area)
   - Scattered floor bubbles with gaps (creates initial challenge)
   - Connected to left wall anchor

3. **Bubble Platforms**:
   - Procedurally placed throughout vertical space
   - Various sizes and color patterns
   - Some connected to walls, some floating (require support)
   - Strategic placement creates multiple routes

4. **Anchor Points**:
   - Indestructible blocks at key structural positions
   - Provide stable attachment for bubble clusters
   - Create "safe zones" that can't collapse

#### Generation Principles
- **Guaranteed Path**: Always solvable route from spawn to exit
- **Multiple Solutions**: Alternative paths with varying difficulty
- **Resource Placement**: Bubble refills positioned to encourage exploration
- **Color Distribution**: Strategic color clustering for puzzle opportunities
- **Difficulty Scaling**: Higher sections have more complex formations

### World Elements

#### Non-Bubble Elements  
- **Hazards**: Spikes, energy fields, crushing mechanisms (often bubble-activated)
- **Collectibles**: Items, bubble refills, currency scattered throughout
- **Enemies**: Creatures that move through or interact with bubble terrain
- **Exit Portal**: Goal at top-right, activated when reached

## Enemy Design

### Enemy Categories
1. **Basic Enemies**: Simple movement patterns, defeated by bubbles
2. **Bubble Enemies**: Require specific bubble colors to defeat
3. **Armored Enemies**: Need multiple hits or special bubble types
4. **Flying Enemies**: Require precise aiming and timing

### Boss Encounters
- **Multi-Phase**: Combine platforming challenges with bubble puzzles
- **Unique Mechanics**: Each boss introduces new bubble interactions
- **Environmental Integration**: Use level geometry in boss fights

## Technical Considerations

### Performance Targets
- **60 FPS**: Smooth gameplay on target hardware
- **Responsive Controls**: <100ms input lag for shooting/jumping
- **Bubble Limit**: Maximum active bubbles to maintain performance

### Art Style
*[To be defined - suggestions: cartoon, pixel art, hand-drawn, 3D rendered]*

### Audio Design
- **Bubble Sounds**: Satisfying pop/match audio feedback
- **Music**: Upbeat, matches game's energy and theme
- **Environmental Audio**: Footsteps, ambient sounds, mechanical noises

## Roguelike Progression

### Run Structure
- **Depth Progression**: Descend through increasingly challenging biomes
- **Resource Management**: Limited bubble ammo forces strategic decisions
- **Risk/Reward**: Dangerous areas offer better items and upgrades
- **Multiple Paths**: Different routes through each biome with varying difficulty

### Meta-Progression Systems
- **Unlock Currency**: Earned through successful runs and objectives
- **Bubble Laboratory**: Spend currency to unlock new bubble colors
- **Equipment Vault**: Unlock starting items and permanent upgrades  
- **Biome Access**: Unlock new themed areas with unique mechanics
- **Challenge Modes**: Special run modifiers for experienced players

### Content Structure
- **Tutorial Biome**: Learn basic bubble world manipulation
- **Forest Biome**: Organic bubble formations, nature-themed hazards
- **Crystal Biome**: Geometric patterns, light-based puzzles
- **Factory Biome**: Mechanical elements, conveyor systems
- **Void Biome**: Abstract space, gravity-defying formations

## Questions for Discussion

1. **Setting & Theme**: What world/atmosphere appeals most?
2. **Difficulty Curve**: Casual-friendly vs. challenging gameplay focus?
3. **Bubble Variety**: How many bubble types feel right without overwhelming?
4. **Story Elements**: Minimal story vs. narrative-driven adventure?
5. **Multiplayer**: Single-player focus or cooperative/competitive modes?

## Implementation Roadmap

### Phase 1: Core Platforming (Current)
- [x] Basic player movement and jumping
- [x] Bubble grid system with color matching
- [x] Bubble destruction and falling physics
- [ ] Player collision with bubbles (all sides)
- [ ] Coyote time implementation
- [ ] Bubble shooting while moving

### Phase 2: Level Generation
- [ ] Procedural level generator (bottom-left to top-right)
- [ ] Solid wall boundaries (left, right, top, partial bottom)
- [ ] Bubble floor and platform placement
- [ ] Anchor point system
- [ ] Guaranteed solvable path algorithm
- [ ] Exit portal placement

### Phase 3: Shooting Mechanics
- [ ] Aim trajectory preview
- [ ] Bubble ammo system
- [ ] Bubble placement on shot
- [ ] Ammo refill pickups
- [ ] Color selection/cycling

### Phase 4: Polish & Balance
- [ ] Camera system (follow player, show relevant area)
- [ ] Visual feedback (bubble pop effects, falling animations)
- [ ] Sound effects (pop, land, shoot, jump)
- [ ] UI (ammo counter, health, objective marker)
- [ ] Difficulty tuning

### Phase 5: Roguelike Elements
- [ ] Run-based structure
- [ ] Meta-progression currency
- [ ] Unlock system
- [ ] Multiple biomes
- [ ] Items and power-ups

---

*This document is a living design reference. Update as the game evolves through development and playtesting.*