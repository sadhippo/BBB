# Main Menu Implementation

## Overview
Added a main menu screen that displays when the game starts and can be returned to on death.

## Changes Made

### GameStateManager.cs
- Added `MainMenu` state to the `GameState` enum
- Changed initial state from `Playing` to `MainMenu`
- Added `OnStartGameRequested` callback for starting the game from menu
- Added `OnReturnToMenuRequested` callback for returning to menu from game over
- Added `IsMainMenu` property to check if in main menu state
- Added `StartGame()` method to transition from menu to playing
- Added `ReturnToMenu()` method to transition back to menu
- Updated game over state to handle 'M' key for returning to menu

### Game1.cs
- Connected `OnStartGameRequested` callback to new `StartGame()` method
- Connected `OnReturnToMenuRequested` callback to new `ReturnToMenu()` method
- Updated pause logic to include main menu state
- `StartGame()` - Starts a fresh game from the main menu
- `ReturnToMenu()` - Returns to main menu (loses all progress)

### UIManager.cs
- Added `MainMenu` to the `UIScreen` enum
- Added `DrawMainMenuScreen()` method with:
  - Game title "BUBBLE BATTLE BONANZA"
  - Blinking "Press SPACE to Start" prompt
  - How to play instructions
  - Controls reference
- Updated `Update()` to show main menu when in main menu state
- Updated `Draw()` to render main menu screen
- Updated game over screen to show "Press M to Return to Menu" option
- Updated UI switching logic to exclude main menu state

## Controls

### Main Menu
- **SPACE** - Start Game
- **ESC** - Exit Game

### Game Over Screen
- **R** - Restart (New Game, lose all progress)
- **M** - Return to Menu
- **ESC** - Exit Game

### Victory Screen
- **SPACE** - Next Level (Keep Progress)
- **R** - Restart (New Game, lose all progress)
- **ESC** - Exit Game

## Flow
1. Game starts → Main Menu
2. Press SPACE → Game starts
3. Player dies → Game Over screen with options to restart or return to menu
4. Press M on Game Over → Returns to Main Menu
5. Press R on Game Over → Restarts game directly (bypasses menu)
