# BBB (Bubble Platformer)

A roguelike platformer built with MonoGame 3.8 / C# / .NET 8.0 where the entire world is made of destructible and buildable bubbles on a grid. Players navigate procedurally generated levels by shooting bubbles to match-3 and clear terrain or build new platforms.

## Tech Stack

- **Engine**: MonoGame 3.8 (DesktopGL)
- **Language**: C# (.NET 8.0)
- **Resolution**: 1024x768 virtual, scaled to 1920x1080 window with letterboxing
- **Build**: `dotnet build` / `dotnet run`

## Architecture

Component-based game architecture. `Game1.cs` is the entry point and orchestrates everything through manager classes.

### Core Loop (Game1.cs)

Game1 owns the main Update/Draw loop, a virtual resolution render target, and coordinates all managers:
- Creates `Player`, `BubbleWorld`, `CombatManager`, `UIManager`, `GameStateManager`, `WinZone`
- Handles pause state, debug hotkeys (F1-F7 for enemy tuning, 1-6 for player upgrades, B for backgrounds)
- Renders everything to a `RenderTarget2D` at virtual resolution, then scales to window

### Key Systems

| File | Purpose |
|------|---------|
| `GameConfig.cs` | Centralized constants: resolution, spawn bounds, player physics config, death zone |
| `GameStateManager.cs` | State machine: MainMenu → Playing → GameOver/Victory. Tracks current round |
| `BubbleWorld.cs` | The bubble grid (30x22). Handles grid operations, collision, structural physics, falling bubbles, projectile management |
| `Bubble.cs` | Individual bubble entity with color, grid position, anchor status |
| `LevelGenerator.cs` | Static class that procedurally generates levels into the bubble grid. Multiple `LevelType` variants |
| `Player.cs` | Player entity with FSM-based states (Idle, Run, Jump, Fall, Crouch), sprite animation, collision with bubble world |
| `PlayerStats.cs` | All player stats: health, speed, jump, combat stats, XP/leveling, coins. Defines `UpgradeType` enum |
| `CombatManager.cs` | Manages enemies, projectiles (player + boss), pickups (XP, coins, health, items), enemy spawning and scaling |
| `UIManager.cs` | Routes to UI screens, manages HUD. Tracks which `UIScreen` enum is active |
| `BackgroundManager.cs` | Loads and switches background textures |
| `TextureManager.cs` | Shared texture creation utilities |

### Player State Machine (PlayerStates/)

FSM pattern for player behavior:
- `PlayerStateMachine.cs` — state management
- `PlayerState.cs` — base state class
- `ConcreteStates.cs` — Idle, Run, Jump, Fall, Crouch states

### Enemies (Enemies/)

Inheritance hierarchy:
- `Enemy.cs` — abstract base: position, health, damage, XP/coin values, death timer
- `FlyingEnemy.cs` — basic flying enemy type
- `Boss.cs` — abstract boss base with weapon system, hover movement, multi-phase support
- `RobotBoss.cs`, `LaserBoss.cs` — concrete boss implementations
- `BossWeapon.cs` — weapon system for bosses
- `EnemyStats.cs` — static config for enemy stats with difficulty presets (Easy/Hard)

Scaling:
- `EnemyScalingManager.cs` — scales regular enemy stats per round
- `BossScalingManager.cs` — more aggressive boss scaling (separate from enemies)
- `BossRoundManager.cs` — determines when boss rounds occur

### Combat & Projectiles

- `CombatProjectile.cs` — player projectiles
- `BossProjectile.cs` — boss projectiles
- `BubbleProjectile.cs` — bubble-specific projectiles for the bubble world

### Weapons (Weapons/)

- `Weapon.cs` — abstract base: fire rate, projectile speed, damage, projectile count
- `PebbleBlaster.cs` — concrete weapon implementation

### Item System (ItemSystem/)

Temporary buff system (10-second duration) from enemy drops:
- `ItemEffect.cs` — abstract base + `ItemEffectType` enum (BounceBoots, DashCrystal, RapidFire, MultiShot, PiercingRounds, Magnet, elementals)
- `ItemEffectManager.cs` — tracks active effects on the player
- `ItemEffectFactory.cs` — factory for creating effects by type
- `Effects/` — concrete implementations: BounceBoots, DashCrystal, RapidFire, MultiShot, PiercingRounds, Magnet

### Pickups (Pickups/)

- `Pickup.cs` — abstract base with physics, bob animation, attraction behavior, unified 60f pickup range
- `XPPickup.cs`, `CoinPickup.cs`, `HealthPickup.cs`, `ItemPickup.cs`

### UI (UI/)

- `UIHelpers.cs` — shared drawing utilities
- `UI/Screens/` — screen implementations behind `IUIScreen` interface:
  - MainMenuScreen, GameOverScreen, VictoryScreen, PauseScreen
  - LevelUpScreen (with 1s interaction delay), StatsScreen, ShopScreen

### Progression

- `LevelUpManager.cs` — handles level-up upgrade choices
- `ShopManager.cs` — shop system between rounds
- `RoundType.cs` — defines round types (normal vs boss rounds)
- `WinZone.cs` — goal zone at top-right of level, visible after enemies cleared

## Naming Conventions

- Classes: PascalCase
- Methods: PascalCase
- Fields: _camelCase (underscore prefix)
- Properties: PascalCase
- Constants: UPPER_SNAKE_CASE

## Content Pipeline

Assets in `Content/` processed by MonoGame Content Builder:
- `player/` — player spritesheet
- `enemy/` — enemy sprites (some loaded directly from PNG, not through pipeline)
- `bubbles/` — bubble tilesheet
- `backgrounds/` — level backgrounds
- `powerups/` — powerup sprites
- Fonts: `DefaultFont.spritefont`, `LargeFont.spritefont`

## Known Issues / Active Work

See `DeveloperNotes.md` for playtest observations. Key open items:
- Bubble clip reload/replace mechanic needed
- Bubble connection/anchor logic has edge cases
- Some maps misalign the green finish platform with the win zone
- Elemental item effects are placeholder stubs
