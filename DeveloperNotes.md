# Things i notice while playing
## player
### ✅ FIXED: increase pickup range very slightly, some pick ups cant be grabbed in the bubble next to them
- Consolidated all pickup ranges to 60f (coins, XP, and health now use same range)

## enemies
### ✅ FIXED: Dropping 5 coins worth 5 gold apiece - should be dropping 2 coins worth 1 gold apiece
- Changed enemy CoinValue from 3 to 2
- Modified DropCoins method to drop individual coins worth 1 gold each

## bosses
### ✅ FIXED: bosses need their own scaling seperate from enenmies. if they have scaling, need to make it scale harder
- Created BossScalingManager with more aggressive scaling than regular enemies
- Boss health scales +25% per round (vs 15% for enemies)
- Boss damage scales +20% per round (vs 10% for enemies)
- Scaling is round-based only, no time-based scaling during fights

## UI
### ✅ FIXED: Need to add a second when levelup screens spawn so they can't be interacted with so the player doesnt accidently click the wrong option
- Added 1-second interaction delay when level up screen appears
- Shows simple "Please wait..." message during delay (no countdown timer)
- Fixed mouse coordinate transformation for level up screen clicks
- Level up screen now supports both keyboard (1-3 keys) and mouse interactions
### ✅ FIXED: Need to change game over screen to have next level and exit be a selectable menu interacted with mouse pointer and remove keyboard interaction
- Converted all menu screens (Main Menu, Game Over, Victory) to use mouse-based button interactions
- Removed keyboard interactions from menus (except debug keys F1-F7, L, etc. during gameplay)
- Added hover effects and visual feedback for menu buttons
- Menu buttons include: Start Game, Restart Game, Next Round, Return to Menu, Exit Game
- Created centralized GameConfig.cs for resolution management (prevents scattered hardcoded values)
- Fixed mouse coordinate transformation for proper click detection
- Maintained stable 1024x768 virtual resolution to preserve game world integrity

##Bubbles
### feels bad to not have needed color in bubble-clip. need a reload/replace clip
### (task difficulty - hard) Need to check connection logic, dont fall when individual connectors are destroyed, fall later when a mach3 is made
### Some Spawn without an anchor still 

## Items
### ✅ FIXED:  Need to implement items
### ✅ FIXED: MultiShot powerup effect doesn't expire correctly after 10 seconds
- Fixed MultiShotEffect, RapidFireEffect, and PiercingRoundsEffect to properly handle expiration
- Effects now subtract their bonus instead of resetting to original values
- This preserves permanent upgrades gained while temporary effects were active
- Prevents projectile count from resetting to 1 when MultiShot expires
### ✅ FIXED: Magnet powerup effect wasn't working properly
- Changed Magnet effect from "double pickup range" to "vacuum ALL pickups on screen"
- Now provides much more dramatic and noticeable effect
- All coins, XP orbs, and health pickups are attracted from anywhere on screen
- 50% faster attraction speed when magnet is active

## Maps
### Some maps have the green finishing platform in a different spot than the golden finishing zone. it is because the genertor tried to move the finishing zone to different places depending on the zone. 
