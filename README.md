# Tidal Rush

Tidal Rush is a portrait memory game for mobile. Find every pair before time runs out. The first ten levels give you progressively less time. The last five keep the timer at 15 seconds and add more cards and rotated symbols.

## Direction

The description below covers the current 15-level build. The [active roadmap](ProjectRequirementDocs/ROADMAP.md) starts with a difficulty study at 6.1. The [voyage design](ProjectRequirementDocs/VOYAGE.md) proposes three regions, a streak bonus, short signal and navigation games, a sailor's logbook and earned card backs. These features are planned.

The launch plan keeps the whole voyage free and offline. A later optional collection of visual themes would fund new content without changing the odds, time budget or access to the ending.

## Run in the Unity Editor

1. Install Git LFS. Use Unity Hub to install Unity **6000.5.9f1**. The project pins the Editor version in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
2. Run `git lfs install` before cloning the repository. If you already have a checkout, run `git lfs pull` from the repository root to fetch the tracked assets.
3. In Unity Hub, add the folder containing `Assets`, `Packages` and `ProjectSettings`. Open it and let Unity finish importing assets and resolving packages.
4. Keep the active build target on **Standalone** for development. iOS is the intended release platform. Selecting iOS without the support module can block Play Mode.
5. Open [MainMenu.unity](Assets/Scenes/MainMenu.unity), set the Game view to **9:16** and enter Play Mode. Select **PLAY** on a fresh save or **CONTINUE** on a returning save to open the level map.

## How to play

Click or tap two cards. A pair must have the same symbol and orientation. Matches stay visible. A mismatch briefly locks input before the cards turn back over. The timer turns orange and pulses in the final five seconds.

Levels 1 through 10 use a 4 × 4 board. Level 11 introduces 180° rotations and level 13 adds 90° and 270° rotations. The compass, shell and treasure map stay upright. See the [level table](ProjectRequirementDocs/PRD.md#level-progression) for all 15 boards, timers and hint allowances.

**Hints** reveal a pair for 1.5 seconds without adding a move. Each round starts with three hints on levels 1 to 3, two on levels 4 to 6, one on levels 7 to 9 and none from level 10 onward. **Pause** freezes the timer, animations and pending reveals and blocks card selection.

## Progress and saves

- Winning awards one to three stars based on time remaining and move efficiency. A newly unlocked level animates once on return to the map. Winning level 15 shows **GAME COMPLETE**, total stars out of 45 and a choice of **LEVEL MAP** or **MAIN MENU**.
- When time runs out, review matches found, pairs left, best matches and moves. Choose **LEVEL MAP** to return to the attempted level, then **RETRY** to start a fresh board. **BACK TO MENU** exits directly to the main menu.
- [ProgressData](Assets/Scripts/ProgressData.cs) stores the highest unlocked level in PlayerPrefs. Each level tracks best stars, fastest winning time and fewest moves in a win independently. Paused time is excluded.
- **Settings > Reset Progress** asks for confirmation before returning to level 1 and clearing stars, times, move and match records. Music and sound effect preferences are saved separately. Audio playback is still pending.

## Level map

[LevelMap](Assets/Scenes/LevelMap.unity) normally focuses the highest unlocked level. Drag the route to see completed levels, best stars and locks. Tap any unlocked node to start that board. **PLAY** starts the highest unlocked level. After a loss, **RETRY** targets the attempted level even during a replay. The Settings back arrow restores the previous screen, including map position and retry selection. Reset clears that selection.

## Project guide

The game uses C#, URP 2D, the new Input System and TextMeshPro with Manrope SDF fonts. See the [package manifest](Packages/manifest.json) for dependencies.

| Location | Contents |
|---|---|
| [Scenes](Assets/Scenes/) | MainMenu, MainGame, Settings and LevelMap |
| [Scripts](Assets/Scripts/) | GameManager, card behavior, menu controllers and local preferences |
| [Level assets](Assets/ScriptableObjects/) | One LevelData asset per level with its number, time limit, rows and columns |
| [Prefabs](Assets/Prefabs/) | The shared card and UI buttons |

## Documentation

- [Roadmap](ProjectRequirementDocs/ROADMAP.md) lists milestones, release decisions and the next task.
- [Voyage design](ProjectRequirementDocs/VOYAGE.md) covers pacing, activities, stories, rewards, commercial safeguards and playtests.
- [Backlog](ProjectRequirementDocs/BACKLOG.md) tracks implementation status, known issues and manual checks.
- [Product requirements](ProjectRequirementDocs/PRD.md) explain game rules and design goals.
- [Brand guide](ProjectRequirementDocs/BRAND.md) covers visuals, motion and UI copy.
- [Screen references](ProjectRequirementDocs/Screenshots/) show the approved design direction.
- [Build guide](ProjectRequirementDocs/CLAUDE_CODE_BUILD_GUIDE.md) records the original development workflow.
