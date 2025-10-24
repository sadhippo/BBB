# Level System Guide

## Overview

The new level system allows for procedurally generated levels with different designs and challenges. Each level type offers unique gameplay mechanics while maintaining the core bubble-shooting platformer experience.

## Level Types

### 1. Classic
- **Description**: The original bottom-left to top-right platformer style
- **Features**: Staircase-like platforms, spawn platform, exit platform
- **Challenge**: Standard platforming with bubble shooting

### 2. WallBarrier
- **Description**: A big wall across the middle that blocks direct progress
- **Features**: 
  - Thick wall spanning most of the level height
  - Strategic gaps that require puzzle-solving to access
  - Building materials placed near gaps
- **Challenge**: Players must figure out how to get through or around the wall using bubble mechanics

### 3. DenseWall
- **Description**: Very dense wall variation with multiple barriers and tight spaces
- **Features**:
  - Multiple thick walls creating complex barrier system
  - Very small strategic gaps requiring precise building
  - Limited building materials forcing resource management
  - Narrow passages and overhangs
  - Single-bubble stepping stones (no anchor support)
- **Challenge**: Advanced wall navigation with extreme precision and resource conservation

### 4. Maze
- **Description**: Dense bubble formations creating maze-like paths
- **Features**: Vertical walls, horizontal passages, multiple routes
- **Challenge**: Navigation and pathfinding through complex bubble structures

### 5. Islands
- **Description**: Scattered floating platforms with large gaps
- **Features**: Isolated bubble islands, stepping stones, emphasis on jumping
- **Challenge**: Precise platforming and strategic bubble placement for bridging gaps

### 6. Vertical
- **Description**: Tall narrow level emphasizing vertical movement
- **Features**: Central climbing shaft, alternating platforms, wall-mounted platforms
- **Challenge**: Vertical navigation and climbing skills

### 7. Spiral
- **Description**: Curved path spiraling upward from center
- **Features**: Spiral-shaped platform arrangement, gradual outward expansion
- **Challenge**: Following the spiral path while managing bubble resources

### 8. Chambers
- **Description**: Multiple rooms connected by passages
- **Features**: 4 distinct chambers, connecting corridors, room-based challenges
- **Challenge**: Multi-stage progression through different areas

### 9. Bridge
- **Description**: Long horizontal level with bridge-building challenges
- **Features**: Platform segments with gaps, building materials, alternative routes
- **Challenge**: Bridge construction and horizontal traversal

## Level Progression

The level system introduces new level types gradually based on round number:

- **Round 1**: Classic only
- **Round 2+**: Islands available
- **Round 3+**: WallBarrier available
- **Round 4+**: Vertical available
- **Round 5+**: DenseWall available
- **Round 6+**: Bridge available
- **Round 7+**: Maze available
- **Round 8+**: Spiral available
- **Round 9+**: Chambers available

## Testing Controls

During development, you can test different level types using these hotkeys:

- **L Key**: Cycle through all level types manually
- **R Key**: Generate a random level appropriate for current round
- **B Key**: Cycle through backgrounds (existing feature)

## Technical Implementation

### Core Components

1. **LevelType.cs**: Enum defining all available level types
2. **LevelGenerator.cs**: Static class containing generation algorithms for each level type
3. **BubbleWorld.cs**: Updated to use the new level generation system

### Key Methods

- `LevelGenerator.GenerateLevel()`: Main generation method that dispatches to specific generators
- `LevelGenerator.GetRandomLevelType(roundNumber)`: Returns appropriate random level type for progression
- `BubbleWorld.GenerateLevel(LevelType)`: Generates specific level type
- `BubbleWorld.GenerateRandomLevel(roundNumber)`: Generates random level for round progression

### Common Elements

All level types include:
- **Spawn Platform**: Safe starting area at bottom-left with anchor support
- **Exit Platform**: Green-colored goal area (usually top-right, varies by type)
- **Anchor Blocks**: Indestructible structural support points
- **Strategic Bubble Placement**: Colors and patterns designed for puzzle-solving

## Design Philosophy

Each level type follows these principles:

1. **Guaranteed Solvability**: Every level has at least one path from spawn to exit
2. **Multiple Solutions**: Alternative approaches encourage creativity
3. **Progressive Difficulty**: Later level types introduce more complex challenges
4. **Resource Management**: Bubble ammunition placement encourages strategic thinking
5. **Structural Integrity**: Anchor blocks prevent complete level collapse

## Future Expansion

The system is designed for easy expansion. To add new level types:

1. Add new enum value to `LevelType.cs`
2. Create generation method in `LevelGenerator.cs`
3. Add case to the main switch statement
4. Update progression system if desired

## Balancing Notes

- **Anchor Placement**: Critical for preventing level collapse and maintaining playability
- **Color Distribution**: Strategic clustering enables puzzle opportunities
- **Gap Sizing**: Balanced to be challenging but not impossible
- **Material Availability**: Building materials placed near areas where they're needed