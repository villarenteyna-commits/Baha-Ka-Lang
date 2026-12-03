# Baha Ka Lang: Bayanihan Rescue

| | |
|---|---|
| **Student** | Louisse Glaze C. Villarente (23-11023) |
| **Game title** | Baha Ka Lang: Bayanihan Rescue |
| **Theme** | Disaster Risk Reduction and Management |
| **Platform** | Android (landscape) |
| **Engine version** | Unity 6000.5.8f1 (Universal Render Pipeline 2D) |
| **Repository** | https://github.com/villarenteyna-commits/Baha-Ka-Lang |
| **Release** | v2.0 (tag `v2.0`, APK attached to the GitHub release) |

## About the game
You are a rescuer in a flooded Filipino barangay. Rescue all residents and collect all relief supplies, picking up trash along the way, then follow the EVACUATION sign to the evacuation center. Avoid debris, whirlpools, and live electric wires: each hit costs 1 health. At 0 health it's Game Over.

## Installation
1. Copy `Villarente_PA2.apk` to an Android phone.
2. Open it and allow "Install unknown apps" if asked.
3. Launch **Baha Ka Lang**.

To run from source: open the project in Unity Hub with Unity 6000.5.8f1 and press Play in `Assets/Scenes/MainMenu.unity`.

## Controls
- **Phone:** on-screen arrow buttons to move; Pause button at the top.
- **PC/Editor:** WASD or arrow keys.

## Features
- Main Menu with one uniform button column: Start Mission, How to Play, Player, Settings, Leaderboard, Credits, Exit
- How to Play, Game, Mission Complete (with rank) and Game Over scenes
- Score, health, rescued/supplies/trash counters, pop-up messages
- Pause menu with Resume, Restart and Main Menu
- **Player profile:** player name, high score, games played, missions completed (saved on device)
- **Local leaderboard:** Top 5 runs saved on device
- **Settings:** music volume, sound-effects volume, vibration on/off, reset progress
- **Credits** with third-party and AI-assisted resource acknowledgements
- Vibration feedback when hit by a hazard

## Player-data component
`PlayerDataManager.cs` stores a `PlayerProfile` object as JSON in `PlayerPrefs` (local device storage). Reads and writes are wrapped in `try/catch`; corrupted or missing data falls back to a fresh profile. Player names are validated (no empty names, letters/numbers only, max 12 characters).

## Known limitations
- Leaderboard is local to one device (no online/cloud leaderboard).
- Save data is stored with PlayerPrefs and is not encrypted.

## Credits and AI disclosure
See the in-game **Credits** screen. Some artwork was generated with ChatGPT (OpenAI). The player profile, leaderboard, settings, and credits scripts were written with help from Claude (Anthropic), then reviewed and tested by the developer.
