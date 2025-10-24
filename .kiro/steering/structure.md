# Project Structure & Architecture

## Core Architecture Pattern
The project follows a **component-based game architecture** with clear separation of concerns:

- **Game1.cs**: Main game loop, initialization, and high-level coordination
- **Manager Classes**: Handle specific game systems (CombatManager, UIManager, etc.)
- **Entity Classes**: Game objects with behavior (Player, Enemy, Bubble, etc.)
- **System Classes**: Shared functionality and utilities

## Folder Organization

### Root Level Files
- **Game1.cs**: Main game class and entry point
- **Player.cs**: Player entity and controls
- **BubbleWorld.cs**: Core bubble grid system and physics
- **Manager Classes**: System coordinators (CombatManager, UIManager, etc.)
- **Config Classes**: GameConfig.cs, PlayerStats.cs for centralized settings

### Organized Folders
```
Enemies/           # Enemy entities and AI
├── Enemy.cs       # Base enemy class
├── Boss.cs        # Base boss class  
├── FlyingEnemy.cs # Specific enemy types
└── EnemyStats.cs  # Enemy configuration

ItemSystem/        # Power-up and item effects
├── ItemEffect.cs  # Base effect class
├── ItemEffectManager.cs
└── Effects/       # Specific item implementations

Pickups/           # Collectible items
├── Pickup.cs      # Base pickup class
└── [Type]Pickup.cs # Specific pickup types

Weapons/           # Player weapon system
├── Weapon.cs      # Base weapon class
└── [Type].cs      # Specific weapon implementations

Content/           # Game assets
├── player/        # Player sprites
├── enemy/         # Enemy sprites  
├── bubbles/       # Bubble textures
└── backgrounds/   # Background images
```

## Naming Conventions
- **Classes**: PascalCase (Player, BubbleWorld, CombatManager)
- **Methods**: PascalCase (Update, Draw, LoadContent)
- **Fields**: camelCase with underscore prefix (_position, _velocity)
- **Properties**: PascalCase (Health, Position, IsActive)
- **Constants**: UPPER_SNAKE_CASE (BUBBLE_SIZE, MAX_HEALTH)

## Key Design Patterns

### Manager Pattern
System managers coordinate related functionality:
- `CombatManager`: Handles enemies, projectiles, combat logic
- `UIManager`: Manages all UI screens and HUD elements
- `GameStateManager`: Controls game flow and state transitions

### Component System
Entities use composition over inheritance:
- `Player` has `PlayerStats`, `ItemEffectManager`, `Weapon`
- `Enemy` has `EnemyStats`, movement behaviors
- `Bubble` has color, physics properties, grid position

### Factory Pattern
Used for creating game objects:
- `ItemEffectFactory`: Creates item effects by type
- `LevelGenerator`: Creates procedural level layouts

## File Naming
- **Entity Classes**: Singular nouns (Player.cs, Enemy.cs, Bubble.cs)
- **Manager Classes**: [System]Manager.cs (CombatManager.cs, UIManager.cs)
- **Effect Classes**: [Name]Effect.cs (BounceBootsEffect.cs, MagnetEffect.cs)
- **Documentation**: UPPER_SNAKE_CASE.md (GAME_BIBLE.md, LEVEL_SYSTEM_GUIDE.md)

## Code Organization Principles
- **Single Responsibility**: Each class has one clear purpose
- **Dependency Injection**: Managers receive dependencies in constructors
- **Event-Driven**: Use callbacks for loose coupling (OnRestartRequested, etc.)
- **Centralized Config**: GameConfig.cs contains all resolution and game constants