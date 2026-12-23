# Tidal Rush

Tidal Rush is a portrait memory game for mobile. Find every pair before time runs out. The first ten levels give you progressively less time. Later boards introduce larger grids and rotated symbols across two passages.

## Direction

The current 30-level build includes Rush, an offline logbook and two voyages through three regions. Stop 8 offers a choice between matching and Chart the Channel. Match three clean pairs in a row to earn two seconds, up to twice per round. After level 3, tap Mira's lantern or **LOGBOOK** to try Lighthouse Echo. Repeat the signals to earn a harbor stamp or choose **SAIL ON** to return to the map. The [roadmap](ProjectRequirementDocs/ROADMAP.md) tracks [balance tests](ProjectRequirementDocs/BALANCE.md) and remaining player and device checks.

Open **COLLECTION** on the map to preview and equip backs, see harbor badges or browse records. Unlock new backs at 15, 35, 60 and 90 stars. Equipping a back never spends stars.

Choose **Settings** then **How to Play** for nine untimed exercises. Turn tips and map invitations on or off there. Skipping the first practice pair takes you straight to level 1 and switches off automatic tips.

- **Settings > Reduce Motion** keeps the sea still and replaces flips, pulses and transitions with immediate feedback. Pair marks and time warnings remain visible. See the [stage 8 screen comparison](ProjectRequirementDocs/Stage8/README.md).

The launch plan keeps the whole voyage free and offline. A later optional collection of visual themes would fund new content without changing the odds, time budget or access to the ending.

## Run in the Unity Editor

1. Install Git LFS. Use Unity Hub to install Unity **6000.5.9f1**. The project pins the Editor version in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
2. Run `git lfs install` before cloning the repository. If you already have a checkout, run `git lfs pull` from the repository root to fetch the tracked assets.
3. In Unity Hub, add the folder containing `Assets`, `Packages` and `ProjectSettings`. Open it and let Unity finish importing assets and resolving packages.
4. Keep the active build target on **Standalone** for development. iOS is the intended release platform. Selecting iOS without the support module can block Play Mode.
5. Open [MainMenu.unity](Assets/Scenes/MainMenu.unity), set the Game view to **9:16** and enter Play Mode. Select **PLAY** on a fresh save or **CONTINUE** on a returning save to open the level map.

## How to play

The first valid card or hint starts the clock. Click or tap two cards. A pair must have the same symbol and orientation. Matches stay visible. A mismatch briefly locks input before the cards turn back over. The timer turns orange and pulses in the final five seconds.

Levels 1 through 10 use a 4 × 4 board. Level 11 introduces 180° rotations and level 13 adds 90° and 270° rotations. The compass, shell and treasure map stay upright. See the [level table](ProjectRequirementDocs/PRD.md#level-progression) for all 30 boards, timers and hint allowances.

**Hints** reveal a pair for 1.5 seconds without adding a move. Levels 1 to 3 start with three hints. Later levels start with one or two. See the [level table](ProjectRequirementDocs/PRD.md#level-progression) for all 30 allowances. **Pause** freezes the timer, animations and pending reveals and blocks card selection.

Practice at a rest stop uses four pairs without a timer. The summary shows pairs, moves and misses. Choose **TRY AGAIN** for another practice deal or **LEVEL MAP** to leave. Practice leaves stars and records unchanged.

## Progress and saves

- Winning earns a star. Beat the move target for two and meet both the move and time targets for three. Results show your time, moves, bests and next goal. A newly unlocked level animates once on return to the map. Winning level 30 shows **GAME COMPLETE**, total stars out of 90 and a choice of **LEVEL MAP** or **MAIN MENU**.
- When time runs out, review matches found, pairs left, best matches and moves. Choose **RETRY** to replay immediately or **LEVEL MAP** to return to the attempted level. **BACK TO MENU** exits directly to the main menu.
- [ProgressData](Assets/Scripts/ProgressData.cs) stores the highest unlocked level in PlayerPrefs. Each level tracks best stars, fastest winning time and fewest moves in a win independently. Paused time is excluded. First-action records are stored separately from legacy times.
- **Settings > Reset Progress** asks for confirmation before returning to level 1 and clearing stars, records, card backs, badges, stamps and journal pages. Preferences are retained.
- **Settings** saves music, sound effects and optional vibration independently. Pause also controls music and effects. See the [soundtrack, source and test notes](ProjectRequirementDocs/AUDIO.md).

## Level map

[LevelMap](Assets/Scenes/LevelMap.unity) normally focuses the highest unlocked level. Drag the route to see completed levels, best stars and locks. Tap an unlocked node to open its board or route choices. The double ring marks the current target. **PLAY** and **RETRY** show the target level even when it scrolls out of view. **LOGBOOK** stays in place and shows **NEW PAGE** for a new invitation. After a loss, **RETRY** targets the attempted level even during a replay. The Settings back arrow restores the previous screen, including map position and retry selection. Reset clears that selection.

## Project guide

The game uses C#, URP 2D, the new Input System and TextMeshPro with Manrope SDF fonts. See the [package manifest](Packages/manifest.json) for dependencies.

| Location | Contents |
|---|---|
| [Scenes](Assets/Scenes/) | MainMenu, MainGame, Settings and LevelMap |
| [Scripts](Assets/Scripts/) | GameManager, card behavior, menu controllers and local preferences |
| [Level assets](Assets/ScriptableObjects/) | One LevelData asset per level with its number, time limit, rows and columns |
| [Prefabs](Assets/Prefabs/) | The shared card and UI buttons |

## Documentation

- [Stage 12.5 review](ProjectRequirementDocs/Stage12/README.md) links the updated screens, regression checks and open device tests.
- [Roadmap](ProjectRequirementDocs/ROADMAP.md) lists milestones, release decisions and the next task.
- [Voyage design](ProjectRequirementDocs/VOYAGE.md) covers pacing, activities, stories, rewards, commercial safeguards and playtests.
- [Backlog](ProjectRequirementDocs/BACKLOG.md) tracks implementation status, known issues and manual checks.
- [Product requirements](ProjectRequirementDocs/PRD.md) explain game rules and design goals.
- [Brand guide](ProjectRequirementDocs/BRAND.md) covers visuals, motion and UI copy.
- [Screen references](ProjectRequirementDocs/Screenshots/) show the approved design direction.
- [Build guide](ProjectRequirementDocs/CLAUDE_CODE_BUILD_GUIDE.md) records the original development workflow.
