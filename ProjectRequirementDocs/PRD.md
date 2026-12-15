# Tidal Rush product requirements

Tidal Rush is a portrait memory game for short mobile sessions. Players race the clock to match nautical symbols, unlock levels and improve their personal records. The first ten levels reduce the time limit. Later levels increase board size and introduce rotated symbols.

The project aims to deliver a polished iOS game and document a repeatable Unity workflow from setup through store submission. Android remains a possible later target. See the [README](../README.md) for Editor setup and the [backlog](BACKLOG.md) for implementation status.

## Current round rules

1. Start a round with shuffled, face-down cards and a running countdown. Tap or click two cards to make one move.
2. A pair must share both symbol and orientation. Matches remain visible. A mismatch locks input for 0.7 seconds before the cards turn back over.
3. A hint reveals a random face-down pair for 1.5 seconds without adding a move. The timer keeps running. Retry restores the level's full hint allowance.
4. Pause stops the countdown and blocks card selection. The countdown turns orange and pulses during the final five seconds.
5. Match all pairs before time runs out to win. A timeout ends the round without unlocking another level.

## Level progression

[Level assets](../Assets/ScriptableObjects/) define the level number, time limit and dimensions. [GameManager](../Assets/Scripts/GameManager.cs) supplies hint allowances and allowed rotations. Board dimensions below are columns × rows. The time limit must never fall below 15 seconds.

| Level | Seconds | Board | Pairs | Hints | Allowed rotations |
|---:|---:|---|---:|---:|---|
| 1 | 60 | 4 × 4 | 8 | 3 | 0° |
| 2 | 50 | 4 × 4 | 8 | 3 | 0° |
| 3 | 45 | 4 × 4 | 8 | 3 | 0° |
| 4 | 38 | 4 × 4 | 8 | 2 | 0° |
| 5 | 32 | 4 × 4 | 8 | 2 | 0° |
| 6 | 27 | 4 × 4 | 8 | 2 | 0° |
| 7 | 23 | 4 × 4 | 8 | 1 | 0° |
| 8 | 20 | 4 × 4 | 8 | 1 | 0° |
| 9 | 17 | 4 × 4 | 8 | 1 | 0° |
| 10 | 15 | 4 × 4 | 8 | 0 | 0° |
| 11 | 15 | 4 × 5 | 10 | 0 | 0°, 180° |
| 12 | 15 | 4 × 6 | 12 | 0 | 0°, 180° |
| 13 | 15 | 5 × 6 | 15 | 0 | 0°, 90°, 180°, 270° |
| 14 | 15 | 6 × 6 | 18 | 0 | 0°, 90°, 180°, 270° |
| 15 | 15 | 6 × 7 | 21 | 0 | 0°, 90°, 180°, 270° |

## Stars and local progress

A win earns one to three stars. The score combines the fraction of time left with move efficiency.

`score = 0.4 × (seconds remaining / time limit) + 0.6 × (pairs / moves)`

| Winning score | Stars |
|---|---:|
| At least 0.75 | 3 |
| At least 0.45 and below 0.75 | 2 |
| Below 0.45 | 1 |

The result panel shows the current run's stars and remaining time. [ProgressData](../Assets/Scripts/ProgressData.cs) saves the highest unlocked level, best stars and fastest successful completion time per level in PlayerPrefs. Reset Progress returns the player to level 1 and clears star and time records while preserving audio preferences.

Elapsed time is the level time limit minus the remaining countdown at the final match. It excludes pauses and includes time spent on hints and mismatches. Compare fractional seconds before display rounding. Only a faster win replaces a time record, independently of stars. Older saves gain their first time record on the next win for each level.

## Current navigation

MainMenu shows PLAY at level 1 and CONTINUE after unlocking level 2. Both load MainGame at the highest unlocked level. A win unlocks the next level up to level 15. Continue starts the next board directly and currently repeats level 15 after the final win. A loss offers Retry and Back to Menu. The map link on the win panel is visual only.

## Planned navigation and acceptance criteria

The [level map](Screenshots/SS7%20-%20Level%20Map.png) will open from the main menu and after every completed round, including losses. Keep the result panels for the round summary. Show the player's position on the map before starting another board.

| Event | Expected map behavior |
|---|---|
| First visit | Focus level 1. Show all 15 levels in order along a scrollable path. Lock levels 2 through 15. |
| Returning player | Focus the highest unlocked level. Show saved best stars, completed levels and locked nodes. Allow selection of any unlocked level. |
| First win at the current frontier | Save the result, reveal stars on the completed node, light the path and animate the next unlock. Focus the new level and offer PLAY. |
| Timeout | Return to the attempted level and offer RETRY. Preserve all previous stars and unlocks. |
| Replay | Keep the selection separate from the highest unlocked level. Update only improved records. Do not repeat an unlock animation for an already open level. |
| Final win | Show completion and total stars out of 45. Return to the completed map with replay and menu access. Never unlock level 16 or automatically restart level 15. |
| Return from Settings | Restore the map selection unless progress was reset. After reset, focus level 1 and clear previous results. |

Opening level 15 and completing it are separate milestones. A saved win on level 15 establishes completion. For example, with level 10 unlocked, replaying level 3 must leave levels 1 through 10 available even after a restart.

The map will show personal best times. Add fewest moves per level while preserving existing saves. Calculate the total star count from each level's best result so repeated wins cannot inflate it.

## Scope and validation

The first release focuses on one sequential mode, local progress, level selection and replay. Multiplayer, leaderboards, purchases, ads, daily events and unlockable themes remain outside the initial scope. Audio preferences and event hooks exist. Effects and music playback are planned separately.

- Verify all 15 boards on a real iOS device, including touch targets, safe areas and the final 21-pair board. A Mac or cloud build service is needed for the iOS build.
- Playtest the 15-second boards, the star thresholds and hint allowances. Check that players can distinguish rotated versions of nearly symmetric icons such as the compass.
- Verify save retention across restarts, losses, replays and the final win. Confirm that an intentional reset clears progress.
- Keep level authoring repeatable. The shared [level catalog](../Assets/Resources/LevelCatalog.asset) defines the order and upper limit for gameplay and progress.
- Follow the [brand guide](BRAND.md) for typography, color, motion and audio direction.
